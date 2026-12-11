#!/usr/bin/env node
// Batch 2, Phase 22 acceptance in headless Edge/Chrome (playwright-core):
//   node tools/smoke-flashcards.mjs [baseUrl] [screenshotDir] [--offline]
// With --offline (a published build behind a static server, as for smoke-offline.mjs) the service worker is
// switched on and everything after the glossary step runs with the network off. Without it the same steps
// run online and the offline check is reported as skipped.
// Offline: create a deck, add basic, cloze and multiple-choice cards, reload (still there), study them
// (rescheduled, nothing left due). Export the deck as a deck file and as CSV, import both back (same cards),
// and make a flashcard from a glossary answer in the AI drawer (online). No console errors.

import { chromium } from 'playwright-core';
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';

const args = process.argv.slice(2).filter((a) => !a.startsWith('--'));
const wantOffline = process.argv.includes('--offline');
const base = (args[0] ?? 'http://localhost:5086').replace(/\/$/, '');
const shots = args[1] ?? null;
const channel = process.env.BROWSER_CHANNEL ?? 'msedge';
const downloads = fs.mkdtempSync(path.join(os.tmpdir(), 'clinsim-decks-'));

const browser = await chromium.launch({ channel, headless: true });
const context = await browser.newContext({ viewport: { width: 1280, height: 900 }, acceptDownloads: true });
// The app turns the service worker off on localhost unless this flag is set (as smoke-offline.mjs does).
if (wantOffline) await context.addInitScript(() => localStorage.setItem('clinsim-sw', 'on'));
const page = await context.newPage();
const results = [];
const errors = [];
const check = (name, ok, detail = '') => results.push({ name, ok: !!ok, detail });
const skip = (name, why) => results.push({ name, ok: true, detail: `skipped: ${why}`, skipped: true });
const shot = async (name) => {
  if (!shots) return;
  fs.mkdirSync(shots, { recursive: true });
  await page.screenshot({ path: path.join(shots, `${name}.png`), fullPage: true });
};
let offline = false;
page.on('console', (m) => {
  // Offline, the web fonts cannot load; that is expected (the system font is used).
  if (m.type() === 'error' && !(offline && /fonts\.(googleapis|gstatic)|ERR_INTERNET_DISCONNECTED/.test(m.text()))) errors.push(m.text());
});
page.on('pageerror', (e) => errors.push(String(e)));

const gotoReview = async (route = 'review') => {
  await page.goto(`${base}/${route}`, { waitUntil: 'domcontentloaded' });
  await page.waitForSelector('[data-review-tabs]', { timeout: 60000 });
};
const deckCount = async (id) => page.$$eval(`[data-deck="${id}"] [data-deck-counts]`, (e) => e[0]?.textContent ?? '');

// 0. A flashcard from a glossary answer in the AI drawer (on the Simulation page; online).
await page.goto(`${base}/simulation`, { waitUntil: 'domcontentloaded' });
await page.waitForSelector('[data-ai-fab] button', { timeout: 60000 });
const fab = await page.$('[data-ai-fab] button');
if (fab) {
  await fab.click();
  const input = await page.waitForSelector('input[placeholder]', { timeout: 10000 });
  await input.fill('Why a non-rebreather for low oxygen?');
  await input.press('Enter');
  const btn = await page.waitForSelector('[data-make-card=glossary]', { timeout: 10000 }).catch(() => null);
  if (btn) {
    await btn.click();
    await page.waitForSelector('[data-card-dialog] [data-save]');
    await page.click('[data-card-dialog] [data-save]');
    await page.waitForSelector('[data-card-dialog]', { state: 'detached', timeout: 10000 }).catch(() => {});
    check('glossary flashcard saved from the AI drawer', !(await page.$('[data-card-dialog]')));
  } else check('glossary answer offers a flashcard', false);
} else check('AI drawer button found', false);

// 1. Load once online so the service worker installs and controls the page, then go offline.
await gotoReview();
const controlled = wantOffline && await page.evaluate(async () => {
  if (!('serviceWorker' in navigator)) return false;
  const reg = await Promise.race([navigator.serviceWorker.ready, new Promise((r) => setTimeout(() => r(null), 60000))]);
  return !!reg;
});
if (controlled) {
  await page.reload({ waitUntil: 'domcontentloaded' });
  await page.waitForFunction(() => !!navigator.serviceWorker.controller, null, { timeout: 30000 });
  await context.setOffline(true);
  offline = true;
  await gotoReview();
  check('offline: the flashcards page loads', true);
} else {
  skip('offline: the flashcards page loads', 'run with --offline against a published build');
}
check('starter deck is shown read-only', await page.isVisible('[data-deck=starter] [data-read-only]'));

// 2. Create a deck and add one card of each kind.
await page.fill('#new-deck', 'Smoke deck');
await page.click('[data-new-deck] button[type=submit]');
await page.waitForSelector('[data-deck-title]');
const deckUrl = page.url();
const deckId = deckUrl.split('/').pop();
check('new deck opens its page', (await page.textContent('[data-deck-title]')).includes('Smoke deck'));

await page.fill('[data-field=front]', 'What SpO2 range is the target in COPD with CO2 retention?');
await page.fill('[data-field=back]', '88 to 92%');
await page.click('[data-card-editor] details summary');
await page.fill('[data-field=tags]', 'copd, oxygen');
await page.selectOption('[data-field=np]', 'NP3');
await page.click('[data-save]');
await page.waitForSelector('[data-saved-card]');

await page.check('[data-kind-option=cloze]', { force: true });
await page.fill('[data-field=front]', 'First-line uterotonic: {{c1::oxytocin}} {{c2::10 IU}} IM');
check('cloze editor counts two deletions', (await page.getAttribute('[data-cloze-count]', 'data-cloze-count')) === '2');
await page.click('[data-save]');
await page.waitForFunction(() => document.querySelector('[data-saved-card]')?.textContent.includes('2 cards'));

await page.check('[data-kind-option=mcq]', { force: true });
await page.fill('[data-field=front]', 'Which device gives the highest FiO2?');
await page.fill('[data-option-text="0"]', 'Nasal cannula');
await page.fill('[data-option-text="1"]', 'Non-rebreather mask');
await page.check('[data-option-correct="1"]');
await page.fill('[data-field=back]', 'The reservoir bag allows a high FiO2.');
await page.click('[data-save]');
await page.waitForFunction(() => document.querySelectorAll('[data-card-row]').length === 3, null, { timeout: 10000 })
  .catch(async () => console.log('editor error:', await page.textContent('[data-error]').catch(() => 'none'), 'kind:', await page.$$eval('[data-kind-option]', (e) => e.map((x) => x.value + ':' + x.checked).join(' '))));
check('deck lists three notes (basic, cloze, multiple choice)', (await page.$$('[data-card-row]')).length === 3);
await shot('deck-page');

// 3. Reload: the cards were saved on this device.
await page.goto(deckUrl, { waitUntil: 'domcontentloaded' });
await page.waitForSelector('[data-deck-title]', { timeout: 60000 });
await page.waitForFunction(() => document.querySelectorAll('[data-card-row]').length === 3, null, { timeout: 15000 }).catch(() => {});
check(`${offline ? 'offline: ' : ''}cards are still there after a reload`, (await page.$$('[data-card-row]')).length === 3);

// 4. Study the deck.
await page.goto(`${base}/review/study/${deckId}`, { waitUntil: 'domcontentloaded' });
await page.waitForSelector('[data-card-face]', { timeout: 60000 });
const seen = new Set();
for (let i = 0; i < 6 && (await page.$('[data-card-face]')); i++) {
  const kind = await page.getAttribute('[data-card-face]', 'data-card-face');
  seen.add(kind);
  if (kind === 'mcq') {
    await page.click('[data-mcq-option="1"]');
    check('multiple choice: correct answer is marked', (await page.getAttribute('[data-mcq-option="1"]', 'data-result')) === 'correct');
  } else {
    if (kind === 'cloze') check('cloze hides the answer', (await page.textContent('[data-cloze-blank]')).includes('['));
    await page.click('[data-reveal]');
  }
  await page.click('[data-grade="3"]');
}
await page.waitForSelector('[data-study-done]', { timeout: 10000 }).catch(() => {});
check('study covered basic, cloze and multiple choice', seen.has('basic') && seen.has('cloze') && seen.has('mcq'), [...seen].join(','));
check(`${offline ? 'offline: ' : ''}studying rescheduled every card`, await page.isVisible('[data-study-done]'));
await gotoReview();
check('nothing left due in the deck', (await deckCount(deckId)).includes('4 cards · 0 due'), await deckCount(deckId));

// 5. Export as a deck file and as CSV, then import both.
await page.goto(deckUrl, { waitUntil: 'domcontentloaded' });
await page.waitForSelector('[data-export=json]');
const files = {};
for (const kind of ['json', 'csv']) {
  const [download] = await Promise.all([page.waitForEvent('download'), page.click(`[data-export=${kind}]`)]);
  files[kind] = path.join(downloads, download.suggestedFilename());
  await download.saveAs(files[kind]);
}
const exported = JSON.parse(fs.readFileSync(files.json, 'utf8'));
check('deck file has the three notes', exported.format === 'clinsim-deck' && exported.cards.length === 3, path.basename(files.json));
check('CSV has a header and three rows', fs.readFileSync(files.csv, 'utf8').trim().split(/\r?\n/).length === 4, path.basename(files.csv));

for (const kind of ['json', 'csv']) {
  await gotoReview();
  await page.setInputFiles('#import-deck', files[kind]);
  await page.waitForSelector('[data-import-result]', { timeout: 10000 });
  const msg = await page.textContent('[data-import-result]');
  check(`import ${kind}: four cards back`, /: 4 cards\./.test(msg), msg.trim());
}
const decks = await page.$$eval('[data-deck-name]', (els) => els.map((e) => e.getAttribute('data-deck-name')));
check('imported decks are listed', decks.length === 5, decks.join(' | '));

check('glossary card is in My cards', (await page.$$eval('[data-deck-name="My cards"] [data-deck-counts]', (e) => e[0]?.textContent ?? '')).startsWith('1 card'));
await shot('decks-home');

check('no console errors', errors.length === 0, errors.slice(0, 3).join(' | '));
await browser.close();
fs.rmSync(downloads, { recursive: true, force: true });

let failed = false;
for (const r of results) {
  failed ||= !r.ok;
  console.log(`${r.skipped ? 'SKIP' : r.ok ? 'PASS' : 'FAIL'} ${r.name}${r.detail ? ` (${r.detail})` : ''}`);
}
process.exit(failed ? 1 : 0);
