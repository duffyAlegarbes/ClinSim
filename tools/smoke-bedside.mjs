#!/usr/bin/env node
// Phase 14 acceptance in headless Edge/Chrome (playwright-core). Start the app first, then:
//   node tools/smoke-bedside.mjs [baseUrl] [screenshotDir]
// Checks: the stethoscope changes the left hand; auscultation shows a finding; applying the NRB
// shows the mask, starts the SpO2 response and eases the patient's signs; drag-and-drop works;
// every action appears in the event log; no console errors.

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

const results = [];
const check = (name, ok, detail = '') => results.push({ name, ok: !!ok, detail });
const shot = async (name) => {
  if (!shots) return;
  fs.mkdirSync(shots, { recursive: true });
  await (await page.$('[data-bedside]')).screenshot({ path: path.join(shots, `${name}.png`) });
};
const logText = () => page.evaluate(() => document.body.innerText);
const spo2 = async () => Number(await page.textContent('[data-vital=pleth]'));

await page.goto(`${base}/simulation`, { waitUntil: 'networkidle' });
await page.waitForSelector('[data-bedside] [data-equipment=stethoscope]', { timeout: 60000 });
await page.waitForTimeout(1000);
await shot('bedside-baseline');

check('baseline: cyanosis drawn', Number(await page.getAttribute('[data-patient-figure]', 'data-cyanosis')) > 0);
check('baseline: accessory muscles drawn', await page.$('[data-sign=accessory-muscles]'));

await page.click('[data-equipment=stethoscope]');
check('stethoscope changes the left hand', (await page.getAttribute('[data-hand=left]', 'data-holding')) === 'stethoscope');
check('event log: picked up stethoscope', (await logText()).includes('Picked up stethoscope'));

await page.click('[data-point=ant-lower-r]');
check('auscultation shows a finding', (await page.textContent('[data-finding]'))?.includes('Diminished breath sounds'));
check('event log: auscultation', (await logText()).includes('Auscultation, Right lower zone'));

const before = await spo2();
await page.click('[data-equipment=nrb-mask]');
await page.click('[data-region=face]');
check('NRB mask drawn on the patient', await page.$('[data-device=nrb-mask]'));
check('event log: NRB applied', (await logText()).includes('Applied intervention: Non-Rebreather'));
await shot('bedside-nrb');

// Drag the pulse oximeter from the tray onto the finger.
await page.dragAndDrop('[data-equipment=pulse-oximeter]', '[data-region=finger]');
check('drag and drop applies the pulse oximeter', await page.$('[data-device=pulse-oximeter]'));
check('event log: pulse oximeter reading', (await logText()).includes('Applied pulse oximeter'));

await page.waitForTimeout(12000);
const after = await spo2();
check('SpO2 rises after the NRB', after > before, `${before}% -> ${after}%`);
check('patient eases: accessory muscles gone', !(await page.$('[data-sign=accessory-muscles]')));
await shot('bedside-recovered');

await page.click('[data-remove=nrb-mask]');
check('event log: NRB discontinued', (await logText()).includes('Discontinued intervention: Non-Rebreather'));

await page.selectOption('[data-skin-tone]', 'dark');
await page.waitForTimeout(200);
if (shots) await (await page.$('[data-patient-figure]')).screenshot({ path: path.join(shots, 'bedside-dark.png') });

check('no console errors', errors.length === 0, errors.join(' | '));
await browser.close();

let failed = false;
for (const r of results) {
  failed ||= !r.ok;
  console.log(`${r.ok ? 'PASS' : 'FAIL'} ${r.name}${r.detail ? ` (${r.detail})` : ''}`);
}
process.exit(failed ? 1 : 0);
