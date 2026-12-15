#!/usr/bin/env node
// Phase 14/14b acceptance in headless Edge/Chrome (playwright-core). Start the app first, then:
//   node tools/smoke-bedside.mjs [baseUrl] [screenshotDir]
// Checks: the 3D patient loads; the engine's signs reach the viewer (cyanosis, accessory muscles,
// distressed face); the stethoscope changes the left hand; auscultation shows a finding; clicking
// the face in the 3D view applies the NRB (picking by bone); dropping the pulse oximeter on the
// finger in the 3D view applies it; the SpO2 response eases the signs; skin tones swap; every
// action reaches the event log; devices without a model say "Model not installed"; no console errors.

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
const VIEW = '[data-bedside-viewport]';
const CANVAS_HOST = `${VIEW} [role=img]`;
const shot = async (name, selector = VIEW) => {
  if (!shots) return;
  fs.mkdirSync(shots, { recursive: true });
  await (await page.$(selector)).screenshot({ path: path.join(shots, `${name}.png`) });
};
const logText = () => page.evaluate(() => document.body.innerText);
const spo2 = async () => Number(await page.textContent('[data-vital=pleth]'));
const state = () => page.evaluate((sel) => document.querySelector(sel).bedsideViewer?.getState(), CANVAS_HOST);
const regionPoint = async (region) => {
  await page.locator(CANVAS_HOST).scrollIntoViewIfNeeded();
  await page.waitForTimeout(400);
  return projectRegion(region);
};
const projectRegion = (region) => page.evaluate(([sel, r]) => document.querySelector(sel).bedsideViewer?.projectRegion(r), [CANVAS_HOST, region]);
const deviceOk = async (id) => {
  const el = await page.$(`[data-device=${id}]`);
  if (!el) return false;
  const s = await el.getAttribute('data-model-state');
  return s === 'ready' || (s === 'missing' && (await el.textContent()).includes('Model not installed'));
};

await page.goto(`${base}/simulation`, { waitUntil: 'networkidle' });
await page.waitForSelector('[data-bedside] [data-equipment=stethoscope]', { timeout: 60000 });
await page.locator(VIEW).scrollIntoViewIfNeeded();
await page.waitForSelector(`${VIEW}[data-viewer-state=ready]`, { timeout: 90000 }).catch(() => {});
check('3D patient loaded', (await page.getAttribute(VIEW, 'data-viewer-state')) === 'ready', await page.getAttribute(VIEW, 'data-viewer-state'));
await page.waitForTimeout(2500); // morphs ease in
await shot('bedside-baseline');

let s = await state();
check('baseline: cyanosis reaches the shader', s?.cyanosis > 0, `mix ${s?.cyanosis}`);
check('baseline: accessory muscles listed', await page.$('[data-sign=accessory-muscles]'));
check('baseline: distressed face (inner brows up)', s?.morph?.browInnerUp > 0.3, `browInnerUp ${s?.morph?.browInnerUp}`);
const breaths = [];
for (let i = 0; i < 12; i++) {
  breaths.push((await state()).breath);
  await page.waitForTimeout(250);
}
check('breathing moves the chest', Math.max(...breaths) - Math.min(...breaths) > 0.001, breaths.map((b) => b.toFixed(4)).join(' '));

await page.click('[data-equipment=stethoscope]');
await page.waitForTimeout(400);
check('stethoscope changes the left hand', (await page.getAttribute('[data-hand=left]', 'data-holding')) === 'stethoscope');
check('event log: picked up stethoscope', (await logText()).includes('Picked up stethoscope'));
check('holding the stethoscope highlights the chest', (await state()).activeRegions.includes('chest'));

await page.click('[data-point=ant-lower-r]');
check('auscultation shows a finding', (await page.textContent('[data-finding]'))?.includes('Diminished breath sounds'));
check('event log: auscultation', (await logText()).includes('Auscultation, Right lower zone'));

// NRB: pick it up, then click the face in the 3D view.
const before = await spo2();
await page.click('[data-equipment=nrb-mask]');
await page.waitForTimeout(300);
const face = await regionPoint('face');
const picked = await page.evaluate(([sel, p]) => document.querySelector(sel).bedsideViewer?.regionAt(p.x, p.y), [CANVAS_HOST, face]);
await page.mouse.click(face.x, face.y);
await page.waitForTimeout(500);
check('clicking the face in 3D applies the NRB', /non-rebreather/i.test(await logText()), `point ${Math.round(face.x)},${Math.round(face.y)} picks ${picked}`);
check('NRB device shown or reported', await deviceOk('nrb-mask'));
await shot('bedside-nrb');

// Drag the pulse oximeter from the tray onto the right index finger in the 3D view.
// Put the tray item at the bottom of the screen first so the finger is on screen too: a scroll
// in the middle of an HTML drag cancels it.
await page.$eval('[data-equipment=pulse-oximeter]', (el) => el.scrollIntoView({ block: 'end' }));
await page.waitForTimeout(400);
// A stepped mouse drag: a single jump to the target can end the HTML drag before the canvas sees dragover
// when frames are slow (software WebGL). Measure the finger after the hover (which can scroll), and use a
// point near its projected centre that really picks the finger: the hand rests on the breathing chest.
await page.hover('[data-equipment=pulse-oximeter]');
const finger = await page.evaluate((sel) => {
  const v = document.querySelector(sel).bedsideViewer;
  const c = v.projectRegion('finger');
  for (let r = 0; r <= 12; r += 3)
    for (const [dx, dy] of [[0, 0], [r, 0], [-r, 0], [0, r], [0, -r], [r, r], [-r, -r], [r, -r], [-r, r]])
      if (v.regionAt(c.x + dx, c.y + dy) === 'finger') return { x: c.x + dx, y: c.y + dy };
  return c;
}, CANVAS_HOST);
await page.mouse.down();
await page.mouse.move(finger.x, finger.y, { steps: 12 });
await page.waitForTimeout(150);
await page.mouse.up();
const applied = await page
  .waitForFunction(() => document.body.innerText.includes('Applied pulse oximeter'), null, { timeout: 3000 })
  .then(() => true, () => false);
const fingerPicks = await page.evaluate(([sel, p]) => document.querySelector(sel).bedsideViewer?.regionAt(p.x, p.y), [CANVAS_HOST, finger]);
check('dropping on the finger in 3D applies the pulse oximeter', applied, `finger ${Math.round(finger.x)},${Math.round(finger.y)} picks ${fingerPicks}`);
let oxOk = false;
for (let i = 0; i < 10 && !(oxOk = await deviceOk('pulse-oximeter')); i++) await page.waitForTimeout(300);
check('pulse oximeter device shown or reported', oxOk);

await page.waitForTimeout(12000);
const after = await spo2();
check('SpO2 rises after the NRB', after > before, `${before}% -> ${after}%`);
check('patient eases: accessory muscles gone', !(await page.$('[data-sign=accessory-muscles]')));
s = await state();
check('patient eases: less cyanosis in the shader', s.cyanosis === 0 || s.cyanosis < 0.1, `mix ${s.cyanosis}`);
await shot('bedside-recovered');

if (await page.$('[data-remove=nrb-mask]')) await page.click('[data-remove=nrb-mask]');
check('event log: NRB discontinued', /Discontinued: Oxygen by non-rebreather/i.test(await logText()));

for (const tone of ['light', 'light-medium', 'medium', 'medium-dark', 'dark']) {
  await page.selectOption('[data-skin-tone]', tone);
  await page.waitForTimeout(600);
  if (tone === 'dark') check('skin tone swaps the texture', (await state()).tone === 'dark');
  await shot(`bedside-tone-${tone}`, CANVAS_HOST);
}

// Phase 27: the hypoglycemia case has its own bedside with the glucometer and the IV line.
await page.goto(`${base}/simulation/hypoglycemia-t2dm`, { waitUntil: 'load' });
await page.waitForSelector(`${CANVAS_HOST} canvas`, { timeout: 90000 });
await page.waitForFunction(() => !document.querySelector('[data-bedside-viewport]').innerText.includes('Loading'), null, { timeout: 90000 });
check('hypoglycemia: sweating shows with normal oxygen', await page.waitForSelector('[data-sign=diaphoresis]').then(() => true));
check('hypoglycemia: no empty auscultation map', (await page.getByText('Pick up the stethoscope to listen').count()) === 0);
await page.click('[data-equipment=glucometer]');
await page.click('[data-region=finger]');
const reading = await page.textContent('[data-feedback]');
check('hypoglycemia: the glucometer gives the engine\'s value', /\d+ mg\/dL/.test(reading), reading.replace(/\s+/g, ' ').trim());
check('hypoglycemia: and counts as the case action', await page.waitForSelector('[data-action=glucose-check][data-done=true]').then(() => true));
await page.click('[data-equipment=iv-set]');
await page.click('[data-region=forearm]');
check('hypoglycemia: IV access placed', /IV access placed/.test(await page.textContent('[data-feedback]')));
await page.waitForTimeout(1500);
await shot('bedside-hypoglycemia', CANVAS_HOST);

// Patients of their own, never the default patient in their place. listen: the stethoscope's feedback title,
// or null when the case records no auscultation (the stethoscope is then unavailable).
for (const [id, patient, listen, devices] of [
  ['pediatric-asthma', 'boy', /Breath sounds/, ['pulse-oximeter', 'bp-cuff', 'nasal-cannula']],
  ['community-acquired-pneumonia', 'older-woman', /Breath sounds/, ['pulse-oximeter', 'bp-cuff', 'nasal-cannula', 'iv-set']],
  ['pulmonary-tuberculosis', 'man', /Breath sounds/, ['pulse-oximeter', 'bp-cuff', 'nasal-cannula']],
  ['dengue-warning-signs', 'man', /Breath sounds/, ['pulse-oximeter', 'bp-cuff', 'iv-set', 'urine-bag']],
  ['acute-gastroenteritis', 'man', null, ['pulse-oximeter', 'iv-set', 'urine-bag']],
  ['hypertensive-urgency', 'older-man', /Heart sounds/, ['pulse-oximeter', 'bp-cuff', 'iv-set']],
  ['postpartum-hemorrhage', 'young-woman', null, ['pulse-oximeter', 'bp-cuff', 'iv-set', 'urine-bag']],
]) {
  await page.goto(`${base}/simulation/${id}`, { waitUntil: 'load' });
  await page.waitForSelector(`${VIEW}[data-viewer-state=ready]`, { timeout: 90000 }).catch(() => {});
  const shown = await page.evaluate((sel) => document.querySelector(sel).bedsideViewer?.patientConfig, CANVAS_HOST);
  check(`${id}: its own patient`, shown?.model === `models/bedside/${patient}.glb`, shown?.model);
  if (listen) {
    await page.click('[data-equipment=stethoscope]');
    await page.click('[data-region=chest]');
    const heard = await page.textContent('[data-feedback]');
    check(`${id}: the stethoscope gives the case's finding`, listen.test(heard), heard.replace(/\s+/g, ' ').trim().slice(0, 80));
  }
  for (const d of devices) {
    await page.click(`[data-equipment=${d}]`);
    await page.click(`[data-region=${{ 'pulse-oximeter': 'finger', 'bp-cuff': 'upper-arm', 'nasal-cannula': 'face', 'iv-set': 'forearm', 'urine-bag': 'groin' }[d]}]`);
    await page.waitForSelector(`[data-device=${d}][data-model-state=ready]`, { state: 'attached', timeout: 30000 }).catch(() => {});
    check(`${id}: ${d} on the patient`, await deviceOk(d));
  }
  await page.waitForTimeout(1500);
  await shot(`bedside-${id}`, CANVAS_HOST);
}

check('no console errors', errors.length === 0, errors.join(' | '));
await browser.close();

let failed = false;
for (const r of results) {
  failed ||= !r.ok;
  console.log(`${r.ok ? 'PASS' : 'FAIL'} ${r.name}${r.detail ? ` (${r.detail})` : ''}`);
}
process.exit(failed ? 1 : 0);
