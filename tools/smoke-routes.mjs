#!/usr/bin/env node
// Phase 18 smoke test: every route loads with no console errors or failed requests, the 3D viewer
// canvas renders (and is not blank) on the 3D pages, and every class on the page has a CSS rule in
// the built Tailwind stylesheet (catches classes the Tailwind build did not see).
// Start the app (or serve a publish folder), then:
//   node tools/smoke-routes.mjs [baseUrl]

import { chromium } from 'playwright-core';
import sharp from 'sharp';

const base = (process.argv[2] ?? 'http://localhost:5086').replace(/\/$/, '');
const channel = process.env.BROWSER_CHANNEL ?? 'msedge';
export const ROUTES = ['', 'dashboard', 'scenarios', 'briefing/respiratory-distress', 'briefing/dengue-warning-signs', 'simulation',
  'simulation/respiratory-distress', 'simulation/dengue-warning-signs', 'anatomy', 'pnle', 'review', 'review/decks/starter', 'review/study',
  'review/pnle', 'review/challenges',
  'challenges', 'progress', 'debrief', 'credits', 'curriculum'];
// The canvas each 3D route must draw (the Simulation stage opens on the bedside since Phase 19).
const VIEWER_ROUTES = new Map([
  ['simulation', '[data-bedside-viewport] canvas'],
  ['simulation/respiratory-distress', '[data-bedside-viewport] canvas'],
  ['anatomy', '[data-anatomy-viewer] canvas'],
]);
// Classes that are hooks for JS, custom CSS files or Tailwind modifiers, not utilities.
const HOOKS = /^(group|peer|active|archealth-nav|viewer-|bs-|sr-only$)/;

const browser = await chromium.launch({ channel, headless: true, args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
const results = [];
const check = (name, ok, detail = '') => results.push({ name, ok: !!ok, detail });

for (const route of ROUTES) {
  const page = await browser.newPage({ viewport: { width: 1440, height: 1000 } });
  const errors = [];
  // Static hosts (GitHub Pages) answer a deep link with 404.html and status 404; that page boots the
  // app, so a 404 on the top-level document itself is expected. Anything else is an error.
  const url = `${base}/${route}`;
  const isDoc = u => u === url || u === url + '/';
  page.on('console', m => m.type() === 'error' && !isDoc(m.location()?.url ?? '') && errors.push(m.text()));
  page.on('pageerror', e => errors.push(String(e)));
  page.on('requestfailed', r => errors.push(`request failed: ${r.url()}`));
  page.on('response', r => r.status() >= 400 && !(r.request().isNavigationRequest() && isDoc(r.url())) && errors.push(`HTTP ${r.status()} ${r.url()}`));

  const t0 = Date.now();
  await page.goto(url, { waitUntil: 'networkidle' });
  const h1 = await page.waitForSelector('h1', { timeout: 60000 }).then(e => e.textContent()).catch(() => null);
  const ms = Date.now() - t0;
  check(`/${route}: renders`, h1, `${(h1 ?? 'no h1').trim().replace(/\s+/g, ' ').slice(0, 50)}, ${ms} ms`);

  if (VIEWER_ROUTES.has(route)) {
    const canvas = await page.waitForSelector(VIEWER_ROUTES.get(route), { timeout: 60000 }).catch(() => null);
    await page.waitForFunction(() => !document.body.innerText.includes('Loading 3D model'), null, { timeout: 60000 }).catch(() => {});
    await page.waitForTimeout(1500);
    let detail = 'no canvas';
    let ok = false;
    if (canvas) {
      const { channels } = await sharp(await canvas.screenshot()).stats();
      const spread = Math.max(...channels.slice(0, 3).map(c => c.stdev));
      ok = spread > 8; // a blank canvas is one flat colour
      detail = `pixel stdev ${spread.toFixed(1)}`;
    }
    check(`/${route}: 3D canvas draws`, ok, detail);
  }

  const missing = await page.evaluate((hooks) => {
    const re = new RegExp(hooks);
    const known = new Set();
    for (const sheet of document.styleSheets) {
      let rules;
      try { rules = sheet.cssRules; } catch { continue; } // cross-origin (fonts)
      const walk = (list) => {
        for (const r of list) {
          if (r.selectorText) for (const m of r.selectorText.matchAll(/\.((?:\\.|[\w-])+)/g)) known.add(m[1].replace(/\\(.)/g, '$1'));
          if (r.cssRules) walk(r.cssRules);
        }
      };
      walk(rules);
    }
    const out = new Set();
    for (const el of document.querySelectorAll('[class]')) {
      if (el.closest('svg') && el.tagName !== 'svg') continue;
      for (const c of (typeof el.className === 'string' ? el.className : el.getAttribute('class')).split(/\s+/)) {
        if (c && !known.has(c) && !re.test(c)) out.add(c);
      }
    }
    return [...out];
  }, HOOKS.source);
  check(`/${route}: every class has a CSS rule`, missing.length === 0, missing.slice(0, 12).join(' '));
  check(`/${route}: no console errors`, errors.length === 0, errors.slice(0, 3).join(' | '));
  await page.close();
}

// Low-data mode: turn it on from Progress, then /anatomy shows the still image and downloads no models
// until "Load 3D model" is pressed.
{
  const page = await browser.newPage({ viewport: { width: 1440, height: 1000 } });
  await page.goto(`${base}/progress`, { waitUntil: 'networkidle' });
  const toggle = page.locator('[data-low-data-toggle]');
  if ((await toggle.getAttribute('aria-checked')) !== 'true') await toggle.click();
  await page.waitForFunction(() => document.querySelector('[data-low-data-toggle]')?.getAttribute('aria-checked') === 'true');
  const models = [];
  page.on('request', r => /\.(glb|hdr)$/.test(new URL(r.url()).pathname) && models.push(r.url()));
  await page.getByRole('link', { name: 'Learn' }).first().click(); // in-app navigation keeps the setting cached
  await page.waitForSelector('[data-low-data] img', { timeout: 30000 }).catch(() => {});
  await page.waitForTimeout(1500);
  const img = await page.$eval('[data-low-data] img', i => i.complete && i.naturalWidth > 0).catch(() => false);
  check('low-data: /anatomy shows the organ image', img);
  check('low-data: no 3D models downloaded', models.length === 0, models.slice(0, 3).join(', '));
  await page.click('[data-load-3d]');
  const canvas = await page.waitForSelector('[data-anatomy-viewer] canvas', { timeout: 60000 }).then(() => true).catch(() => false);
  check('low-data: "Load 3D model" starts the viewer', canvas && models.length > 0, `${models.length} model requests`);
  // Leave the setting off for the next run.
  await page.goto(`${base}/progress`, { waitUntil: 'networkidle' });
  if ((await page.locator('[data-low-data-toggle]').getAttribute('aria-checked')) === 'true') await page.click('[data-low-data-toggle]');
  await page.close();
}

await browser.close();
for (const r of results) console.log(`${r.ok ? 'PASS' : 'FAIL'} ${r.name}${r.detail ? ` (${r.detail})` : ''}`);
const failed = results.filter(r => !r.ok).length;
console.log(`${results.length - failed}/${results.length} checks passed`);
process.exit(failed ? 1 : 0);
