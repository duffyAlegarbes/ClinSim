#!/usr/bin/env node
// Smoke-test the 3D viewer pages in headless Edge/Chrome (playwright-core, no browser download).
// Start the app first (dotnet run --launch-profile http), then:
//   node tools/smoke-viewer.mjs [baseUrl] [screenshotDir]
// Fails if a page logs console errors, has no canvas, or shows a model error.

import { chromium } from 'playwright-core';
import fs from 'node:fs';
import path from 'node:path';

const base = process.argv[2] ?? 'http://localhost:5086';
const shots = process.argv[3] ?? null;
const channel = process.env.BROWSER_CHANNEL ?? 'msedge';
const pages = ['anatomy', 'simulation'];

const browser = await chromium.launch({ channel, headless: true, args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
let failed = false;

for (const route of pages) {
  const page = await browser.newPage({ viewport: { width: 1440, height: 1000 } });
  const errors = [];
  page.on('console', (m) => m.type() === 'error' && errors.push(m.text()));
  page.on('pageerror', (e) => errors.push(String(e)));
  page.on('requestfailed', (r) => errors.push(`request failed: ${r.url()}`));
  page.on('response', (r) => r.status() >= 400 && errors.push(`HTTP ${r.status()}: ${r.url()}`));

  await page.goto(`${base}/${route}`, { waitUntil: 'networkidle' });
  // Phase 19: the Simulation stage opens on the bedside; switch to the 3D organs.
  if (route === 'simulation') await page.click('[data-stage-mode=body]', { timeout: 60000 });
  await page.waitForSelector('[data-anatomy-viewer] canvas', { timeout: 30000 }).catch(() => {});
  // Wait for the loading overlay to go away (ready or error).
  await page.waitForFunction(() => !document.body.innerText.includes('Loading 3D model'), null, { timeout: 60000 }).catch(() => {});
  await page.waitForTimeout(1500);

  const canvas = await page.$('[data-anatomy-viewer] canvas');
  // Only the anatomy viewer's own overlay (the bedside lists its optional models separately).
  const text = await page.evaluate(() => document.querySelector('[data-anatomy-viewer]')?.parentElement?.innerText ?? '');
  const status = /Model not installed|failed to load|3D view unavailable/.exec(text)?.[0] ?? 'ready';
  const size = canvas ? await canvas.evaluate((c) => `${c.width}x${c.height}`) : 'none';

  if (shots) {
    fs.mkdirSync(shots, { recursive: true });
    await page.screenshot({ path: path.join(shots, `${route}.png`) });
  }

  const ok = canvas && status === 'ready' && errors.length === 0;
  failed ||= !ok;
  console.log(`${ok ? 'PASS' : 'FAIL'} /${route}: canvas ${size}, viewer ${status}, console errors ${errors.length}`);
  for (const e of errors) console.log(`   ${e}`);
  await page.close();
}

await browser.close();
process.exit(failed ? 1 : 0);
