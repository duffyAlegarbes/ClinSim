#!/usr/bin/env node
// Interaction smoke test for the dissection tools in headless Edge/Chrome (playwright-core).
// Start the app first (dotnet run --launch-profile http), then:
//   node tools/smoke-dissection.mjs [baseUrl] [screenshotDir]
// Checks: structure tree fills, clicking the model shows a part card, tree selection,
// isolate/show all, cut plane, and the Simulation page Overview/Dissect switch. Fails on console errors.

import { chromium } from 'playwright-core';
import fs from 'node:fs';
import path from 'node:path';

const base = process.argv[2] ?? 'http://localhost:5086';
const shots = process.argv[3] ?? null;
const channel = process.env.BROWSER_CHANNEL ?? 'msedge';

const browser = await chromium.launch({ channel, headless: true, args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
const results = [];
const check = (name, ok, detail = '') => results.push({ name, ok: !!ok, detail });

async function open(route) {
  const page = await browser.newPage({ viewport: { width: 1440, height: 1100 } });
  page.errors = [];
  page.on('console', (m) => m.type() === 'error' && page.errors.push(m.text()));
  page.on('pageerror', (e) => page.errors.push(String(e)));
  page.on('response', (r) => r.status() >= 400 && page.errors.push(`HTTP ${r.status()}: ${r.url()}`));
  await page.goto(`${base}/${route}`, { waitUntil: 'networkidle' });
  return page;
}

async function waitReady(page) {
  await page.waitForSelector('[data-anatomy-viewer] canvas', { timeout: 30000 });
  await page.waitForFunction(() => !document.body.innerText.includes('Loading 3D model'), null, { timeout: 60000 });
  await page.waitForSelector('[role=treeitem]', { timeout: 30000 });
  await page.waitForTimeout(1000);
}

async function shot(page, name) {
  if (!shots) return;
  fs.mkdirSync(shots, { recursive: true });
  await page.screenshot({ path: path.join(shots, `${name}.png`) });
}

/** Click near the canvas centre until a part card appears (models are centred, so this should hit). */
async function clickModel(page) {
  const box = await (await page.$('[data-anatomy-viewer] canvas')).boundingBox();
  for (const [dx, dy] of [[0, 0], [0.05, 0.05], [-0.05, 0], [0, -0.08], [0.08, 0]]) {
    await page.mouse.click(box.x + box.width * (0.5 + dx), box.y + box.height * (0.5 + dy));
    await page.waitForTimeout(300);
    if (await page.$('[data-part-card]')) return true;
  }
  return false;
}

// ---- /anatomy ----
{
  const page = await open('anatomy?view=organs');
  await waitReady(page);
  const rows = await page.$$eval('[role=treeitem]', (els) => els.length);
  check('anatomy: tree lists parts', rows > 1, `${rows} rows`);

  check('anatomy: click on model shows part card', await clickModel(page));
  check('anatomy: tree mirrors 3D pick', await page.$('[role=treeitem][aria-selected=true]'));

  await page.click('button:has-text("Isolate")');
  await page.waitForTimeout(400);
  const hiddenRows = await page.$$eval('[role=treeitem].opacity-50', (els) => els.length);
  check('anatomy: isolate hides other parts', hiddenRows > 0, `${hiddenRows} hidden rows`);
  await shot(page, 'anatomy-isolate');

  await page.click('button:has-text("Show all")');
  await page.waitForTimeout(300);
  check('anatomy: show all restores parts', (await page.$$('[role=treeitem].opacity-50')).length === 0);

  await page.click('button[aria-pressed]:has-text("Off")');
  await page.click('button[role=radio]:has-text("Coronal")');
  await page.$eval('input[type=range][min="-1"]', (el) => { el.value = '0.2'; el.dispatchEvent(new Event('input', { bubbles: true })); });
  await page.waitForTimeout(500);
  const coronal = await page.getAttribute('button[role=radio]:has-text("Coronal")', 'aria-checked');
  const clipOn = await page.getAttribute('button[aria-pressed]:has-text("On")', 'aria-pressed').catch(() => null);
  check('anatomy: cut plane on, coronal axis', clipOn === 'true' && coronal === 'true', `on=${clipOn} coronal=${coronal}`);
  await shot(page, 'anatomy-clip');

  // Keyboard: focus the tree and select with Enter.
  await page.click('button:has-text("Reset dissection")');
  await page.focus('[role=treeitem][tabindex="0"]');
  await page.keyboard.press('ArrowDown');
  await page.keyboard.press('Enter');
  await page.waitForTimeout(300);
  check('anatomy: keyboard select shows card', await page.$('[data-part-card]'));

  // Switch organ system.
  await page.selectOption('select', 'respiratory');
  await page.waitForFunction(() => !document.body.innerText.includes('Loading 3D model'), null, { timeout: 60000 });
  await page.waitForSelector('[role=treeitem]', { timeout: 30000 });
  check('anatomy: stage selector loads lungs', (await page.$$('[role=treeitem]')).length > 1);
  await shot(page, 'anatomy-respiratory');

  check('anatomy: no console errors', page.errors.length === 0, page.errors.join(' | '));
  await page.close();
}

// ---- /simulation ----
{
  const page = await open('simulation');
  // Phase 19: the stage opens on the bedside; switch to the 3D organs.
  await page.click('[data-stage-mode=body]');
  await page.waitForSelector('[data-anatomy-viewer] canvas', { timeout: 30000 });
  await page.click('button[aria-pressed]:has-text("Dissect")');
  await waitReady(page);
  check('simulation: dissect mode shows tree', (await page.$$('[role=treeitem]')).length > 1);
  check('simulation: one viewer canvas', (await page.$$('[data-anatomy-viewer] canvas')).length === 1);
  check('simulation: click on model shows part card', await clickModel(page));
  await shot(page, 'simulation-dissect');

  await page.click('button[aria-pressed]:has-text("Overview")');
  await page.waitForTimeout(1500);
  check('simulation: overview restores single viewer', (await page.$$('[data-anatomy-viewer] canvas')).length === 1 && !(await page.$('[role=tree]')));
  check('simulation: no console errors', page.errors.length === 0, page.errors.join(' | '));
  await page.close();
}

await browser.close();
let failed = false;
for (const r of results) {
  failed ||= !r.ok;
  console.log(`${r.ok ? 'PASS' : 'FAIL'} ${r.name}${r.detail ? ` (${r.detail})` : ''}`);
}
process.exit(failed ? 1 : 0);
