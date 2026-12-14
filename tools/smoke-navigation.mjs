#!/usr/bin/env node
// Batch 2, Phase 19 acceptance in headless Edge/Chrome (playwright-core). Start the app first, then:
//   node tools/smoke-navigation.mjs [baseUrl] [screenshotDir]
// A first-time student reaches a running case in two clicks from Home; the header has four
// destinations; Home then offers "Continue"; the guide stays dismissed; cases without a built
// simulation say so; the Review link stays active on every Review page. No console errors.

import { chromium } from 'playwright-core';
import fs from 'node:fs';
import path from 'node:path';

const base = (process.argv[2] ?? 'http://localhost:5086').replace(/\/$/, '');
const shots = process.argv[3] ?? null;
const channel = process.env.BROWSER_CHANNEL ?? 'msedge';

const browser = await chromium.launch({ channel, headless: true, args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
const context = await browser.newContext({ viewport: { width: 1440, height: 1000 } }); // fresh storage: a first visit
const page = await context.newPage();
const results = [];
const errors = [];
const check = (name, ok, detail = '') => results.push({ name, ok: !!ok, detail });
const shot = async (name) => {
  if (!shots) return;
  fs.mkdirSync(shots, { recursive: true });
  await page.screenshot({ path: path.join(shots, `${name}.png`) });
};
page.on('console', (m) => m.type() === 'error' && errors.push(m.text()));
page.on('pageerror', (e) => errors.push(String(e)));

// 1. First visit
await page.goto(`${base}/`, { waitUntil: 'networkidle' });
await page.waitForSelector('[data-primary-action]', { timeout: 60000 });
const links = await page.$$eval('[data-primary-nav] a', (as) => as.map((a) => a.innerText.trim().replace(/\s*\d+$/, '')));
check('header: four destinations', links.join(',') === 'Home,Learn,Practice,Review', links.join(','));
check('home: first-visit guide shown', await page.isVisible('[data-first-run-guide]'));
check('home: start button', (await page.textContent('[data-primary-action]')).includes('Start your first case'));
await shot('nav-home-first-visit');

// 2. Two clicks to a running case
await page.click('[data-primary-action]'); // click 1
await page.waitForSelector('[data-start-case]', { timeout: 60000 });
check('click 1 opens the briefing', page.url().endsWith('/briefing/respiratory-distress'), page.url());
await page.click('[data-start-case]'); // click 2
await page.waitForSelector('[data-bedside-viewport] canvas', { timeout: 90000 }).catch(() => {});
check('click 2 opens the running case', page.url().endsWith('/simulation/respiratory-distress'), page.url());
check('the case runs: bedside canvas and monitor', (await page.$('[data-bedside-viewport] canvas')) && (await page.$('[data-vitals-monitor]')));
check('the case shows what to do', await page.isVisible('[data-task-prompt]'));
await shot('nav-simulation');

// 3. Back home: continue, guide still there until dismissed
await page.click('[data-primary-nav] a:has-text("Home")');
await page.waitForSelector('[data-primary-action]', { timeout: 60000 });
check('home: offers to continue the case', (await page.textContent('[data-primary-action]')).includes('Continue this case'));
await page.click('[data-dismiss-guide]');
await page.waitForTimeout(500); // the setting is stored just after the click
await page.reload({ waitUntil: 'networkidle' });
await page.waitForSelector('[data-primary-action]', { timeout: 60000 });
check('home: guide stays dismissed after reload', !(await page.isVisible('[data-first-run-guide]')));

// 4. Every case runs on case engine v2; an unknown id shows a notice instead of another case
await page.goto(`${base}/simulation/dengue-warning-signs`, { waitUntil: 'networkidle' });
await page.waitForSelector('[data-case-actions]', { timeout: 60000 });
check('dengue case runs with the monitor and its own actions', !!(await page.$('[data-vitals-monitor]')) && !!(await page.$('[data-case-state]')));
check('dengue case without a bedside scene starts on Body', (await page.getAttribute('[data-stage-mode=body]', 'aria-pressed')) === 'true');
await page.goto(`${base}/simulation/no-such-case`, { waitUntil: 'networkidle' });
await page.waitForSelector('h1', { timeout: 60000 });
check('unknown case shows a notice, not another case', await page.isVisible('[data-not-playable]'));
check('unknown case does not start the monitor', !(await page.$('[data-vitals-monitor]')));

// 5. Review link active on every Review page
for (const route of ['review', 'review/pnle', 'review/challenges']) {
  await page.goto(`${base}/${route}`, { waitUntil: 'networkidle' });
  await page.waitForSelector('[data-review-tabs]', { timeout: 60000 });
  const active = await page.$eval('[data-primary-nav] a:has-text("Review")', (a) => a.classList.contains('text-studio-blue'));
  check(`/${route}: Review is the active destination`, active);
}

check('no console errors', errors.length === 0, errors.slice(0, 3).join(' | '));
await browser.close();

let failed = false;
for (const r of results) {
  failed ||= !r.ok;
  console.log(`${r.ok ? 'PASS' : 'FAIL'} ${r.name}${r.detail ? ` (${r.detail})` : ''}`);
}
process.exit(failed ? 1 : 0);
