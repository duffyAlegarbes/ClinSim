#!/usr/bin/env node
// Phase 15 acceptance for /simulation in headless Edge/Chrome (playwright-core). Start the app first, then:
//   node tools/smoke-simulation-layout.mjs [baseUrl] [screenshotDir]
// Desktop (1440x1000): the title names the scenario's organ; the stage column is about 60% of the
// width with the rail beside it; organ status and monitor show the same engine numbers; no tab is
// clipped; zoom buttons move the camera; ordering from a condition card opens the finding and
// reaches the event log. Phone (390x844): the stage comes before the monitor row; the monitor row
// scrolls sideways; the patient and log sheets open and close; the AI button does not cover the
// sheet bar. No console errors.

import { chromium } from 'playwright-core';
import fs from 'node:fs';
import path from 'node:path';

const base = process.argv[2] ?? 'http://localhost:5086';
const shots = process.argv[3] ?? null;
const channel = process.env.BROWSER_CHANNEL ?? 'msedge';

const browser = await chromium.launch({ channel, headless: true, args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
const results = [];
const errors = [];
const check = (name, ok, detail = '') => results.push({ name, ok: !!ok, detail });
const shot = async (page, name, fullPage = false) => {
  if (!shots) return;
  fs.mkdirSync(shots, { recursive: true });
  await page.screenshot({ path: path.join(shots, `${name}.png`), fullPage });
};
const open = async (viewport, label) => {
  const page = await browser.newPage({ viewport });
  page.on('console', (m) => m.type() === 'error' && errors.push(`${label}: ${m.text()}`));
  page.on('pageerror', (e) => errors.push(`${label}: ${e}`));
  page.on('response', (r) => r.status() >= 400 && errors.push(`${label}: HTTP ${r.status()} ${r.url()}`));
  await page.goto(`${base}/simulation`, { waitUntil: 'networkidle' });
  await page.waitForSelector('[data-page-title]', { timeout: 60000 });
  await page.click('[data-stage-mode=body]'); // Phase 19: the stage opens on the bedside
  await page.waitForSelector('[data-anatomy-viewer] canvas', { timeout: 90000 }).catch(() => {});
  await page.waitForTimeout(1500);
  return page;
};
const box = (page, sel) => page.locator(sel).first().boundingBox();

// ---------- desktop ----------
{
  const page = await open({ width: 1440, height: 1000 }, 'desktop');
  const title = (await page.textContent('[data-page-title]')).replace(/\s+/g, ' ').trim();
  check('desktop: title names the organ', title === 'General indicators of the Lungs', title);

  const stage = await box(page, '[data-stage]');
  const rail = await box(page, '[data-sheet=case]');
  const layout = await box(page, '[data-simulation-layout]');
  const share = stage.width / layout.width;
  check('desktop: stage column is about 60% wide', share > 0.5 && share < 0.65, `${Math.round(share * 100)}%`);
  // The stage column starts with the Bedside/Body switch (Phase 19); the rail lines up with it.
  const column = await box(page, '[data-stage-switch]');
  check('desktop: rail sits beside the stage', rail.x > stage.x + stage.width && Math.abs(rail.y - column.y) < 40, `stage column y ${Math.round(column.y)}, rail y ${Math.round(rail.y)}`);

  const monitor = await page.textContent('[data-vital=pleth]');
  const organ = await page.textContent('[data-status-row=oxygenation] [data-status-value]');
  check('desktop: organ status matches the monitor', monitor === organ, `monitor ${monitor}, organ status ${organ}`);

  const clipped = await page.$$eval('[data-sheet=case] button', (bs) => bs.filter((b) => b.scrollWidth > b.clientWidth + 1).map((b) => b.textContent.trim()));
  check('desktop: no clipped tabs or buttons in the rail', clipped.length === 0, clipped.join(', '));

  const camera = () => page.evaluate(() => {
    const v = document.querySelector('[data-anatomy-viewer]')?.anatomyViewer ?? null;
    return v ? v.camera.position.distanceTo(v.controls.target) : null;
  });
  const before = await camera();
  if (before != null) {
    await page.click('[data-zoom=in]');
    await page.waitForTimeout(600);
    const after = await camera();
    check('desktop: zoom in moves the camera closer', after < before, `${before.toFixed(3)} -> ${after.toFixed(3)}`);
  } else {
    await page.click('[data-zoom=in]');
    check('desktop: zoom buttons present and enabled', await page.isEnabled('[data-zoom=out]'));
  }

  await page.click('[data-condition=abg]');
  await page.waitForTimeout(300);
  check('desktop: ABG card opens the finding', (await page.textContent('[data-finding-detail]'))?.includes('PaCO₂'));
  check('desktop: ABG order reaches the event log', (await page.textContent('[data-sheet=log]')).includes('Arterial Blood Gas'));
  check('desktop: no sheet bar on large screens', !(await page.isVisible('[data-sheet-bar]')));
  await shot(page, 'simulation-desktop', true);
  await page.close();
}

// ---------- phone ----------
{
  const page = await open({ width: 390, height: 844 }, 'phone');
  const stage = await box(page, '[data-stage]');
  const monitor = await box(page, '[data-vitals-monitor]');
  check('phone: stage comes before the monitor row', stage.y < monitor.y, `stage y ${Math.round(stage.y)}, monitor y ${Math.round(monitor.y)}`);

  const scroll = await page.$eval('[data-vitals-monitor]', (el) => ({ sw: el.scrollWidth, cw: el.clientWidth }));
  check('phone: monitor row scrolls sideways', scroll.sw > scroll.cw, `${scroll.sw} > ${scroll.cw}`);
  const pageWidth = await page.evaluate(() => document.documentElement.scrollWidth);
  check('phone: page itself does not scroll sideways', pageWidth <= 390, `${pageWidth}px`);

  check('phone: rail is hidden until opened', !(await page.isVisible('[data-patient-summary]')));
  await shot(page, 'simulation-phone');

  const bar = await box(page, '[data-sheet-bar]');
  const fab = await box(page, '[data-ai-fab]');
  check('phone: AI button does not cover the sheet bar', !fab || fab.y + fab.height <= bar.y + 1, fab ? `fab bottom ${Math.round(fab.y + fab.height)}, bar top ${Math.round(bar.y)}` : 'no fab');

  await page.click('[data-open-sheet=case]');
  await page.waitForTimeout(400);
  check('phone: patient sheet opens', await page.isVisible('[data-patient-summary]'));
  await shot(page, 'simulation-phone-case');
  await page.click('[data-sheet=case] [data-close-sheet]');
  await page.waitForTimeout(400);
  check('phone: patient sheet closes', !(await page.isVisible('[data-patient-summary]')));

  await page.click('[data-open-sheet=log]');
  await page.waitForTimeout(400);
  check('phone: event log sheet opens', await page.isVisible('[data-sheet=log] [data-close-sheet]'));
  await page.click('[data-sheet-backdrop]', { position: { x: 20, y: 20 } });
  await page.waitForTimeout(400);
  check('phone: backdrop closes the sheet', !(await page.isVisible('[data-sheet=log] [data-close-sheet]')));
  await page.close();
}

check('no console errors', errors.length === 0, errors.join(' | '));
await browser.close();

let failed = false;
for (const r of results) {
  failed ||= !r.ok;
  console.log(`${r.ok ? 'PASS' : 'FAIL'} ${r.name}${r.detail ? ` (${r.detail})` : ''}`);
}
process.exit(failed ? 1 : 0);
