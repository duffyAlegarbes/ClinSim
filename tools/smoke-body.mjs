#!/usr/bin/env node
// Batch 2, Phase 20 acceptance in headless Edge/Chrome (playwright-core). Start the app first, then:
//   node tools/smoke-body.mjs [baseUrl] [screenshotDir]
// /anatomy opens the whole body with the bones; every system loads on demand (load time and
// triangles are printed: the performance profile); search selects a structure in a system that was
// not loaded yet and lists the cases that use it; opacity, regions and organ links from a case work;
// the organ close-up still dissects. Fails on console errors.

import { chromium } from 'playwright-core';
import fs from 'node:fs';
import path from 'node:path';

const base = (process.argv[2] ?? 'http://localhost:5086').replace(/\/$/, '');
const shots = process.argv[3] ?? null;
const channel = process.env.BROWSER_CHANNEL ?? 'msedge';

const browser = await chromium.launch({ channel, headless: true, args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
const results = [];
const errors = [];
const profile = [];
const check = (name, ok, detail = '') => results.push({ name, ok: !!ok, detail });
const shot = async (page, name) => {
  if (!shots) return;
  fs.mkdirSync(shots, { recursive: true });
  await page.screenshot({ path: path.join(shots, `${name}.png`) });
};
const open = async (route) => {
  const page = await browser.newPage({ viewport: { width: 1440, height: 1000 } });
  page.on('console', (m) => m.type() === 'error' && errors.push(`${route}: ${m.text()}`));
  page.on('pageerror', (e) => errors.push(`${route}: ${e}`));
  page.on('response', (r) => r.status() >= 400 && errors.push(`${route}: HTTP ${r.status()} ${r.url()}`));
  await page.goto(`${base}/${route}`, { waitUntil: 'networkidle' });
  await page.waitForSelector('[data-body-workspace] [data-anatomy-viewer] canvas', { timeout: 90000 });
  await page.waitForFunction(() => document.querySelector('[data-system=skeletal] button')?.disabled === false, null, { timeout: 120000 });
  return page;
};
const viewer = (page, fn) => page.evaluate(fn);
const info = (page) => viewer(page, () => {
  const v = document.querySelector('[data-anatomy-viewer]').anatomyViewer;
  return { roles: v.models.map((m) => m.role), selected: v.selectedPart, label: v.selectedPart ? v.labelOf(v.parts.get(v.selectedPart)) : null };
});
const trianglesDrawn = (page) => viewer(page, () => {
  const v = document.querySelector('[data-anatomy-viewer]').anatomyViewer;
  v.renderer.render(v.scene, v.camera);
  return v.renderer.info.render.triangles;
});

// 0. Background download: after the bones, the other systems download quietly (not into the scene);
//    low-data mode downloads nothing extra. Fresh contexts, so nothing is cached yet.
const bodyGlbs = (page) => {
  const seen = new Set();
  page.on('request', (r) => { const u = new URL(r.url()).pathname; if (u.includes('/models/zanatomy/body/') && u.endsWith('.glb')) seen.add(u.split('/').pop().replace('.glb', '')); });
  return seen;
};
{
  const ctx = await browser.newContext({ viewport: { width: 1440, height: 1000 } });
  const page = await ctx.newPage();
  page.on('console', (m) => m.type() === 'error' && errors.push(`prefetch: ${m.text()}`));
  const seen = bodyGlbs(page);
  await page.goto(`${base}/anatomy`, { waitUntil: 'networkidle' });
  await page.waitForFunction(() => document.querySelector('[data-system=skeletal] button')?.disabled === false, null, { timeout: 120000 });
  const t0 = Date.now();
  while (seen.size < 7 && Date.now() - t0 < 120000) await page.waitForTimeout(500);
  const roles = await info(page);
  check('the other systems download in the background', seen.size === 7, [...seen].join(', '));
  check('background downloads stay out of the scene', roles.roles.join() === 'skeletal', roles.roles.join());
  check('no download size or spinner while systems are off', !(await page.textContent('[data-body-systems]')).includes('MB') && !(await page.$('[data-system-loading]')));
  await ctx.close();
}
{
  const ctx = await browser.newContext({ viewport: { width: 1440, height: 1000 } });
  const page = await ctx.newPage();
  await page.goto(`${base}/progress`, { waitUntil: 'networkidle' });
  await page.click('[data-low-data-toggle]');
  await page.waitForFunction(() => document.querySelector('[data-low-data-toggle]')?.getAttribute('aria-checked') === 'true');
  const seen = bodyGlbs(page);
  await page.getByRole('link', { name: 'Learn' }).first().click();
  await page.click('[data-load-3d]', { timeout: 60000 });
  await page.waitForFunction(() => document.querySelector('[data-system=skeletal] button')?.disabled === false, null, { timeout: 120000 });
  await page.waitForTimeout(5000);
  check('low-data mode: no background downloads', [...seen].join() === 'skeletal', [...seen].join(', '));
  await ctx.close();
}

// 1. Whole body with the bones, then every system on demand
{
  const page = await open('anatomy');
  check('/anatomy opens the whole body', await page.isVisible('[data-body-workspace]'));
  check('bones load with the page', (await info(page)).roles.join() === 'skeletal', (await info(page)).roles.join());
  profile.push({ system: 'skeletal (with page)', seconds: null, triangles: await trianglesDrawn(page) });

  const systems = await page.$$eval('[data-system]', (els) => els.map((e) => e.getAttribute('data-system')));
  for (const id of systems.filter((s) => s !== 'skeletal')) {
    const t0 = Date.now();
    await page.click(`[data-system=${id}] button`);
    await page.waitForFunction((s) => document.querySelector(`[data-system=${s}] button`)?.getAttribute('aria-pressed') === 'true'
      && !document.querySelector(`[data-system=${s}] [data-system-loading]`), id, { timeout: 180000 }).catch(() => {});
    const seconds = (Date.now() - t0) / 1000;
    const roles = (await info(page)).roles;
    check(`${id}: loads on demand`, roles.includes(id), `${seconds.toFixed(1)} s`);
    profile.push({ system: id, seconds, triangles: await trianglesDrawn(page) });
  }
  check('all seven systems loaded', (await info(page)).roles.length === 7, (await info(page)).roles.join(', '));
  await page.waitForTimeout(500);
  const fps = await viewer(page, () => new Promise((resolve) => {
    let n = 0;
    const t0 = performance.now();
    const step = () => (++n < 30 ? requestAnimationFrame(step) : resolve(1000 * n / (performance.now() - t0)));
    requestAnimationFrame(step);
  }));
  profile.push({ system: 'all on: frames per second (software WebGL)', seconds: null, triangles: Math.round(fps) });
  await shot(page, 'body-all-systems');

  // Fascia wraps the muscles: hidden until asked for, and "show all" keeps it that way.
  const fascia = () => viewer(page, () => {
    const v = document.querySelector('[data-anatomy-viewer]').anatomyViewer;
    const sheets = [];
    v.root.traverse((o) => o.userData.isCovering && sheets.push(o.visible));
    return { total: sheets.length, shown: sheets.filter(Boolean).length, shading: v.aoStrength.value };
  });
  let sheets = await fascia();
  check('fascia is hidden at first', sheets.total > 0 && sheets.shown === 0, `${sheets.shown} of ${sheets.total} shown`);
  await page.click('[data-coverings]');
  sheets = await fascia();
  check('"Fascia and membranes" shows it', sheets.shown === sheets.total, `${sheets.shown} of ${sheets.total} shown`);
  await page.click('[data-coverings]');
  await viewer(page, () => { const v = document.querySelector('[data-anatomy-viewer]').anatomyViewer; v.isolatePart(v.findPart('Sartorius muscle.l', 'muscular')); });
  const isolated = await fascia();
  await viewer(page, () => document.querySelector('[data-anatomy-viewer]').anatomyViewer.resetView());
  sheets = await fascia();
  check('crease shading softens while a part is isolated, then returns', isolated.shading < 1 && sheets.shading === 1 && sheets.shown === 0);

  // Hide one: it leaves the scene drawing but stays loaded.
  await page.click('[data-system=muscular] button');
  const hidden = await viewer(page, () => document.querySelector('[data-anatomy-viewer]').anatomyViewer.modelByRole('muscular').object.visible);
  check('hiding a system keeps it loaded but invisible', hidden === false);

  // Opacity
  await page.$eval('[data-opacity=nervous]', (el) => { el.value = '30'; el.dispatchEvent(new Event('change', { bubbles: true })); });
  await page.waitForTimeout(300);
  const opacity = await viewer(page, () => document.querySelector('[data-anatomy-viewer]').anatomyViewer.modelByRole('nervous').object.userData.opacity);
  check('opacity slider makes a system see-through', Math.abs(opacity - 0.3) < 0.01, String(opacity));

  // Region
  const before = await viewer(page, () => document.querySelector('[data-anatomy-viewer]').anatomyViewer.controls.target.y);
  await page.click('[data-region=head-neck]');
  // The camera tweens over frames; software WebGL renders few frames, so wait for the tween to finish.
  await page.waitForFunction(() => { const v = document.querySelector('[data-anatomy-viewer]').anatomyViewer; return v.tween.active && v.tween.active.toT.y > 0.5; }, null, { timeout: 5000 }).catch(() => {});
  await page.waitForFunction(() => !document.querySelector('[data-anatomy-viewer]').anatomyViewer.tween.active, null, { timeout: 30000 }).catch(() => {});
  const after = await viewer(page, () => document.querySelector('[data-anatomy-viewer]').anatomyViewer.controls.target.y);
  check('"Head and neck" moves the camera up', after > before + 0.3, `${before.toFixed(2)} -> ${after.toFixed(2)}`);
  await page.close();
}

// 2. Search a structure in a system that is not loaded yet; the card lists its cases
{
  const page = await open('anatomy');
  const t0 = Date.now();
  await page.fill('[data-body-search]', 'kid');
  await page.waitForSelector('[data-result="Kidney.l"]', { timeout: 10000 });
  check('search: "kid" shows Kidney (left) after 3 letters', true, `${Date.now() - t0} ms`);
  await page.press('[data-body-search]', 'Enter');
  await page.waitForSelector('[data-part-card=structure]', { timeout: 120000 }).catch(() => {});
  const card = await page.textContent('[data-part-card=structure]').catch(() => '');
  check('Enter loads the organs system and selects the kidney', (await info(page)).label === 'Kidney (left)' && (await info(page)).roles.includes('visceral'), (await info(page)).label);
  check('the kidney opens the "Kidneys" study notes', card.includes('Kidneys') && card.includes('Mga Bato') && card.includes('Clinical Relevance'), card.trim().replace(/\s+/g, ' ').slice(0, 60));
  await page.waitForSelector('[data-related-cases] a', { timeout: 10000 }).catch(() => {});
  const cases = await page.$$eval('[data-related-cases] a', (as) => as.map((a) => a.getAttribute('href')));
  check('the card lists the case that uses the kidneys', cases.length > 0 && cases.every((h) => h.startsWith('briefing/')), cases.join(', '));

  await page.fill('[data-body-search]', 'fem');
  await page.click('[data-result="Femur.l"]');
  await page.waitForTimeout(800);
  check('clicking a result selects it in 3D', (await info(page)).label === 'Femur (left)', (await info(page)).label);
  check('a bone used by no case says so', (await page.textContent('[data-related]')).includes('No case uses this structure yet'));
  await page.waitForSelector('[data-part-card=structure]', { timeout: 10000 }).catch(() => {});
  const femur = (await page.textContent('[data-part-card=structure]').catch(() => '')) ?? '';
  check('a bone opens its own study note', femur.includes('Femur (left)') && /thigh bone/i.test(femur) && femur.includes('buto ng hita'), femur.trim().replace(/\s+/g, ' ').slice(0, 80));
  await shot(page, 'body-search-femur');

  // A nerve in a system that is not loaded yet opens its own note too
  await page.fill('[data-body-search]', 'sciatic n');
  await page.waitForSelector('[data-result="Sciatic nerve.r"]', { timeout: 10000 });
  await page.click('[data-result="Sciatic nerve.r"]');
  await page.waitForFunction(() => document.querySelector('[data-part-card=structure]')?.textContent.includes('Sciatic nerve (right)'), null, { timeout: 120000 }).catch(() => {});
  const nerve = (await page.textContent('[data-part-card=structure]').catch(() => '')) ?? '';
  check('a nerve opens its own study note', nerve.includes('Sciatic nerve (right)') && /dorsogluteal/i.test(nerve), nerve.trim().replace(/\s+/g, ' ').slice(0, 80));
  await shot(page, 'body-search-sciatic');
  await page.close();
}

// 3. From a case: the briefing opens the body at the organ
{
  const page = await browser.newPage({ viewport: { width: 1440, height: 1000 } });
  page.on('console', (m) => m.type() === 'error' && errors.push(`briefing: ${m.text()}`));
  await page.goto(`${base}/briefing/respiratory-distress`, { waitUntil: 'networkidle' });
  await page.click('[data-see-in-body]');
  await page.waitForSelector('[data-body-organ=respiratory]', { timeout: 60000 });
  await page.waitForFunction(() => {
    const v = document.querySelector('[data-anatomy-viewer]')?.anatomyViewer;
    return v && v.models.some((m) => m.role === 'visceral') && v.highlighted.size > 0;
  }, null, { timeout: 180000 }).catch(() => {});
  const state = await viewer(page, () => {
    const v = document.querySelector('[data-anatomy-viewer]').anatomyViewer;
    return { roles: v.models.map((m) => m.role), highlighted: v.highlighted.size, bones: v.modelByRole('skeletal')?.object.userData.opacity, y: v.controls.target.y };
  });
  check('case organ: organs system loaded and lungs highlighted', state.roles.includes('visceral') && state.highlighted > 0, `${state.highlighted} meshes`);
  check('case organ: bones ghosted so the lungs show', state.bones <= 0.31, String(state.bones));
  await shot(page, 'body-case-lungs');
  await page.close();
}

// 4. Organ close-up still dissects
{
  const page = await browser.newPage({ viewport: { width: 1440, height: 1000 } });
  page.on('console', (m) => m.type() === 'error' && errors.push(`organs: ${m.text()}`));
  await page.goto(`${base}/anatomy?view=organs`, { waitUntil: 'networkidle' });
  await page.waitForSelector('[role=treeitem]', { timeout: 90000 }).catch(() => {});
  check('organ close-up: structure tree', (await page.$$('[role=treeitem]')).length > 1);
  const options = await page.$$eval('select option', (os) => os.map((o) => o.value));
  check('organ close-up: the whole body is not in the organ list', !options.includes('body'), options.join(', '));
  await page.close();
}

check('no console errors', errors.length === 0, errors.slice(0, 3).join(' | '));
await browser.close();

console.log('Performance profile (headless, software WebGL; a GPU is much faster):');
for (const p of profile) console.log(`  ${p.system}: ${p.seconds != null ? `${p.seconds.toFixed(1)} s, ` : ''}${p.triangles.toLocaleString()}${p.system.includes('frames') ? '' : ' triangles drawn'}`);
let failed = false;
for (const r of results) {
  failed ||= !r.ok;
  console.log(`${r.ok ? 'PASS' : 'FAIL'} ${r.name}${r.detail ? ` (${r.detail})` : ''}`);
}
process.exit(failed ? 1 : 0);
