#!/usr/bin/env node
// Smoke-test the monitor waveforms on /simulation in headless Edge/Chrome (playwright-core).
// Start the app first (dotnet run --launch-profile http), then:
//   node tools/smoke-waveforms.mjs [baseUrl] [screenshotDir]
// Checks: four trace canvases sized to their cards, each draws a trace that moves,
// and no console errors.

import { chromium } from 'playwright-core';
import fs from 'node:fs';
import path from 'node:path';

const base = process.argv[2] ?? 'http://localhost:5086';
const shots = process.argv[3] ?? null;
const channel = process.env.BROWSER_CHANNEL ?? 'msedge';

const browser = await chromium.launch({ channel, headless: true, args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
const page = await browser.newPage({ viewport: { width: 1440, height: 1000 } });
const errors = [];
page.on('console', (m) => m.type() === 'error' && errors.push(m.text()));
page.on('pageerror', (e) => errors.push(String(e)));
page.on('response', (r) => r.status() >= 400 && errors.push(`HTTP ${r.status()}: ${r.url()}`));

await page.goto(`${base}/simulation`, { waitUntil: 'networkidle' });
await page.waitForSelector('canvas[data-waveform]', { timeout: 30000 });
// Let the 3D viewer finish loading first: in headless software rendering it blocks the main thread.
await page.waitForFunction(() => !document.body.innerText.includes('Loading 3D model'), null, { timeout: 60000 }).catch(() => {});
await page.waitForTimeout(4000);

/** Per canvas: size, drawn (non-transparent) pixel count and a cheap content hash. */
const snapshot = () =>
  page.$$eval('canvas[data-waveform]', (els) =>
    els.map((c) => {
      const d = c.getContext('2d').getImageData(0, 0, c.width, c.height).data;
      let drawn = 0, hash = 0;
      for (let i = 3; i < d.length; i += 4) {
        if (d[i] > 0) { drawn++; hash = (hash * 31 + i) | 0; }
      }
      const card = c.parentElement.getBoundingClientRect();
      return { type: c.dataset.waveform, w: c.clientWidth, h: c.clientHeight, cardW: card.width, drawn, hash };
    }));

const a = await snapshot();
await page.waitForTimeout(700);
const b = await snapshot();
if (shots) {
  fs.mkdirSync(shots, { recursive: true });
  await (await page.$('[data-vitals-monitor]')).screenshot({ path: path.join(shots, 'waveforms.png') });
}
await browser.close();

let failed = a.length !== 4;
console.log(`${a.length === 4 ? 'PASS' : 'FAIL'} four waveform canvases (${a.length})`);
for (let i = 0; i < a.length; i++) {
  const fills = a[i].w >= a[i].cardW - 1 && a[i].h >= 40;
  // Enough line for several seconds of sweep (resp runs at 6.25 mm/s, the others at 25 mm/s).
  const draws = a[i].drawn > (a[i].type === 'resp' ? 80 : a[i].w);
  const moves = a[i].hash !== b[i].hash;
  const ok = fills && draws && moves;
  failed ||= !ok;
  console.log(`${ok ? 'PASS' : 'FAIL'} ${a[i].type}: ${a[i].w}x${a[i].h} px, ${a[i].drawn} drawn px, ${moves ? 'moving' : 'static'}`);
}
console.log(`${errors.length ? 'FAIL' : 'PASS'} console errors ${errors.length}`);
errors.forEach((e) => console.log(`   ${e}`));
process.exit(failed || errors.length ? 1 : 0);
