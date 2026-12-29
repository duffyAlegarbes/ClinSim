#!/usr/bin/env node
// Batch 2, Phase 21 acceptance in headless Edge/Chrome (playwright-core). Start the app first, then:
//   node tools/smoke-cases.mjs [baseUrl] [screenshotDir]
// Every case (wwwroot/data/cases) runs in the browser on case engine v2: the state badge shows, the
// vitals finding uses the monitor's numbers, the Analyse questions and one medication check are answered
// correctly through the dialog, auscultation plays a sound (synthesised lungs, CirCor heart), and the
// debrief shows every objective as met or not with evidence. No console errors.
// Correct answers are read from the case files, the same data the app uses.
// CASE_IDS=id,id runs only those cases (a slow computer can take over ten minutes for all of them).

import { chromium } from 'playwright-core';
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const casesDir = path.join(root, 'wwwroot', 'data', 'cases');
const base = (process.argv[2] ?? 'http://localhost:5086').replace(/\/$/, '');
const shots = process.argv[3] ?? null;
const channel = process.env.BROWSER_CHANNEL ?? 'msedge';

const catalog = JSON.parse(fs.readFileSync(path.join(casesDir, 'actions.json'), 'utf8'));
const ids = fs.readdirSync(casesDir).filter((f) => f.endsWith('.json') && f !== 'actions.json' && f !== 'case.schema.json').map((f) => f.replace(/\.json$/, ''))
  .filter((id) => !process.env.CASE_IDS || process.env.CASE_IDS.split(',').includes(id));

/** The case's actions with catalogue defaults and the shared medication questions, like CaseService.Resolve. */
function resolve(def) {
  return def.actions.map((a) => {
    const from = a.use ? catalog.actions.find((c) => c.id === a.use) ?? {} : {};
    const r = { ...from, ...a, choices: [...(a.choices ?? [])], requires: a.requires ?? [] };
    if (r.category === 'medicate' && !r.distractor) {
      for (const s of [...catalog.medicationChoices].reverse()) if (!r.choices.some((c) => c.id === s.id)) r.choices.unshift(s);
    }
    return r;
  });
}
const tabOf = (category) => ({ assess: 'assess', interpret: 'analyse', intervene: 'act', medicate: 'medicate' })[category] ?? 'report';

const browser = await chromium.launch({ channel, headless: true, args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--autoplay-policy=no-user-gesture-required'] });
const context = await browser.newContext({ viewport: { width: 1440, height: 1000 } });
const page = await context.newPage();
const results = [];
const errors = [];
const check = (name, ok, detail = '') => results.push({ name, ok: !!ok, detail });
const shot = async (name) => {
  if (!shots) return;
  fs.mkdirSync(shots, { recursive: true });
  await page.screenshot({ path: path.join(shots, `${name}.png`), fullPage: true });
};
page.on('console', (m) => m.type() === 'error' && errors.push(m.text()));
page.on('pageerror', (e) => errors.push(String(e)));
let heartFetched = false;
page.on('response', (r) => { if (r.url().includes('/audio/heart/') && r.ok()) heartFetched = true; });

async function act(action) {
  await page.click(`[data-tab=${tabOf(action.category)}]`);
  await page.click(`[data-action="${action.id}"] > button`);
}

async function answerDialog(action) {
  await page.waitForSelector(`[data-choice-dialog="${action.id}"]`, { timeout: 10000 });
  for (const c of action.choices) {
    const i = c.options.findIndex((o) => o.correct);
    await page.check(`[data-choice="${c.id}"] [data-option="${i}"]`);
  }
  await page.click('[data-submit]');
  await page.waitForSelector('[data-choice-result]', { timeout: 10000 });
  const text = (await page.textContent('[data-choice-result]')) ?? '';
  await page.click('[data-close]');
  return text;
}

for (const id of ids) {
  const def = JSON.parse(fs.readFileSync(path.join(casesDir, `${id}.json`), 'utf8'));
  const actions = resolve(def);
  await page.goto(`${base}/simulation/${id}`, { waitUntil: 'networkidle' });
  await page.waitForSelector('[data-case-actions]', { timeout: 60000 });

  const state = await page.getAttribute('[data-case-state]', 'data-case-state');
  check(`${id}: starts in the case's initial state`, state === (def.initialState ?? 'baseline'), state ?? 'none');

  // Vitals finding uses the engine numbers shown on the monitor.
  await page.click('[data-tab=assess]');
  await page.click('[data-action=vitals] > button');
  await page.waitForSelector('[data-finding-id=vitals]');
  const monitorSpo2 = (await page.textContent('[data-vital=pleth]'))?.trim();
  const finding = (await page.textContent('[data-finding-id=vitals]')) ?? '';
  check(`${id}: vitals finding matches the monitor`, monitorSpo2 && finding.includes(`SpO₂ ${monitorSpo2}%`), `${monitorSpo2} | ${finding.slice(0, 90)}`);

  // Analyse: every question answered correctly.
  for (const a of actions.filter((x) => x.category === 'interpret' && x.choices.length > 0)) {
    await act(a);
    const result = await answerDialog(a);
    check(`${id}: ${a.id} answered correctly`, !/review|safety/i.test(result), result.trim().slice(0, 80));
  }

  // One medication through the 10 rights check (prerequisites first).
  const med = actions.find((x) => x.category === 'medicate' && !x.distractor && x.choices.length > 0);
  if (med) {
    for (const r of med.requires) await act(actions.find((x) => x.id === r));
    await act(med);
    const ten = await page.isVisible('[data-ten-rights]');
    const result = await answerDialog(med);
    check(`${id}: ${med.id} given after the medication check`, ten && !/safety/i.test(result), result.trim().slice(0, 80));
    check(`${id}: no critical banner after correct medication`, !(await page.isVisible('[data-critical-banner]')));
  }

  // Auscultation sounds.
  for (const [actionId, type] of [['auscultate-lungs', 'lung'], ['auscultate-heart', 'heart']]) {
    if (!actions.some((x) => x.id === actionId)) continue;
    await page.click('[data-tab=assess]');
    await page.click(`[data-action=${actionId}] > button`);
    const listen = `[data-sound=${type}] [data-listen]`;
    await page.waitForSelector(listen, { timeout: 10000 });
    await page.click(listen);
    await page.waitForFunction((sel) => document.querySelector(sel)?.textContent.includes('Stop'), listen, { timeout: 10000 }).catch(() => {});
    check(`${id}: ${type} sound plays`, (await page.textContent(listen)).includes('Stop'));
    if (type === 'lung') {
      // Vesicular, wheeze, crackles and bronchial play the real recording (audio/lung); the rest are synthesised.
      const pattern = await page.getAttribute('[data-sound=lung]', 'data-pattern');
      // The button says Stop from the click; the caption names the recording once it has loaded.
      if (['vesicular', 'wheeze', 'crackles', 'bronchial'].includes(pattern)) {
        await page.waitForFunction(() => document.querySelector('[data-sound=lung] [data-sound-source]')?.textContent.includes(';'), null, { timeout: 15000 }).catch(() => {});
      }
      const source = await page.getAttribute('[data-sound=lung] [data-sound-source]', 'data-sound-source');
      const caption = (await page.textContent('[data-sound=lung] [data-sound-source]')).trim();
      const recorded = ['vesicular', 'wheeze', 'crackles', 'bronchial'].includes(pattern);
      check(`${id}: ${pattern} lung sound is ${recorded ? 'the recording' : 'synthesised'}`, source === (recorded ? 'recording' : 'synthesised') && (!recorded || /;/.test(caption)), caption);
    }
    await page.click(listen);
  }
  if (id === 'respiratory-distress') await shot('case-respiratory');

  // End and debrief.
  await page.click('button:has-text("End simulation and debrief")');
  await page.waitForSelector('[data-debrief]', { timeout: 30000 });
  const objectives = await page.$$eval('[data-objective]', (els) => els.map((e) => ({ met: e.getAttribute('data-met'), evidence: e.querySelectorAll('[data-evidence], [data-missing]').length })));
  check(`${id}: debrief lists every objective`, objectives.length === def.objectives.length, `${objectives.length}/${def.objectives.length}`);
  check(`${id}: each objective is met or not, with evidence`, objectives.every((o) => (o.met === 'true' || o.met === 'false') && o.evidence > 0));
  check(`${id}: debrief has the four PEARLS phases`, (await page.$$('[data-pearls]')).length === 4);
  if (id === 'respiratory-distress') {
    await page.fill('[data-reflection]', 'I would give oxygen sooner.');
    await page.click('[data-pearls=summary] h2');
    await page.waitForSelector('[data-saved]', { timeout: 5000 }).catch(() => {});
    check('reflection is saved on this device', await page.isVisible('[data-saved]'));
    const card = await page.$('[data-make-card]');
    if (card) {
      await card.click();
      await page.waitForSelector('[data-card-dialog] [data-save]', { timeout: 5000 }).catch(() => {});
      await page.click('[data-card-dialog] [data-save]').catch(() => {});
      await page.waitForFunction(() => document.querySelector('[data-make-card]')?.textContent.includes('added'), null, { timeout: 5000 }).catch(() => {});
      check('make a flashcard opens the editor and adds the card', (await card.textContent()).includes('added'));
    }
    await shot('debrief-respiratory');
  }
}
if (ids.includes('respiratory-distress')) check('heart sound recordings were fetched', heartFetched);

check('no console errors', errors.length === 0, errors.slice(0, 3).join(' | '));
await browser.close();

let failed = false;
for (const r of results) {
  failed ||= !r.ok;
  console.log(`${r.ok ? 'PASS' : 'FAIL'} ${r.name}${r.detail ? ` (${r.detail})` : ''}`);
}
process.exit(failed ? 1 : 0);
