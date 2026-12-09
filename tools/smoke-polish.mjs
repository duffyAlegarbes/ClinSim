#!/usr/bin/env node
// Phase 16 smoke test: organ images on the dashboard hero and every case card load in a real
// browser, the compact navigation works on a phone, and no route shows emoji.
// Start the app first, then:
//   node tools/smoke-polish.mjs [baseUrl]

import { chromium } from 'playwright-core';

const base = (process.argv[2] ?? 'http://localhost:5086').replace(/\/$/, '');
const channel = process.env.BROWSER_CHANNEL ?? 'msedge';
const ROUTES = ['', 'scenarios', 'briefing/respiratory-distress', 'simulation', 'anatomy', 'pnle', 'review', 'challenges', 'progress', 'results', 'credits'];
const EMOJI = /[☀-➿⭐↺⏰-⏺]|\p{Extended_Pictographic}/u;

const browser = await chromium.launch({ channel, headless: true, args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
const results = [];
const errors = [];
const check = (name, ok, detail = '') => results.push({ name, ok: !!ok, detail });

async function open(route, viewport = { width: 1440, height: 1000 }) {
  const page = await browser.newPage({ viewport });
  page.on('console', m => m.type() === 'error' && errors.push(`/${route}: ${m.text()}`));
  page.on('pageerror', e => errors.push(`/${route}: ${e}`));
  page.on('response', r => r.status() >= 400 && errors.push(`/${route}: HTTP ${r.status()} ${r.url()}`));
  await page.goto(`${base}/${route}`, { waitUntil: 'networkidle' });
  await page.waitForSelector('h1', { timeout: 60000 });
  return page;
}

async function images(page) {
  await page.waitForFunction(() => [...document.querySelectorAll('[data-organ-image] img')].every(i => i.complete), null, { timeout: 30000 }).catch(() => {});
  return page.$$eval('[data-organ-image]', els => els.map(e => ({
    stage: e.dataset.organImage,
    ok: !!e.querySelector('img') && e.querySelector('img').naturalWidth > 0,
    missing: e.textContent.includes('Image not installed'),
  })));
}

// Dashboard hero
{
  const page = await open('');
  await page.waitForSelector('[data-dashboard-hero] [data-organ-image]', { timeout: 30000 }).catch(() => {});
  const hero = await page.$eval('[data-dashboard-hero]', e => e.innerText).catch(() => '');
  check('dashboard: hero shows the active case', hero.includes('Acute Respiratory Distress'), hero.split('\n')[0]);
  const imgs = await images(page);
  check('dashboard: hero organ image loads', imgs.length === 1 && imgs[0].ok, JSON.stringify(imgs));
  const order = await page.evaluate(() => {
    const all = document.body.innerHTML;
    return all.indexOf('data-dashboard-hero') < all.indexOf('Clinical Diagnostic Coach');
  });
  check('dashboard: hero comes before the coach', order);
  await page.close();
}

// Case library
{
  const page = await open('scenarios');
  await page.waitForSelector('[data-case-card]', { timeout: 30000 }).catch(() => {});
  const cards = await page.$$eval('[data-case-card]', els => els.length);
  const imgs = await images(page);
  const bad = imgs.filter(i => !i.ok);
  check('scenarios: every case card has an image', cards > 0 && imgs.length === cards, `${imgs.length}/${cards}`);
  check('scenarios: every image loads', bad.length === 0, bad.map(b => b.stage).join(', '));
  await page.close();
}

// Compact navigation on a phone
{
  const page = await open('', { width: 390, height: 844 });
  const nav = page.locator('[data-compact-nav]');
  check('phone: compact navigation visible', await nav.isVisible());
  await nav.getByText('Case Library').click();
  await page.waitForURL(/scenarios$/, { timeout: 10000 }).catch(() => {});
  check('phone: compact navigation navigates', page.url().endsWith('/scenarios'), page.url());
  await page.close();
}

// No emoji on any route; keyboard focus is visible
for (const route of ROUTES) {
  const page = await open(route);
  await page.waitForTimeout(800);
  const text = await page.evaluate(() => document.body.innerText);
  const hit = [...text].find(ch => EMOJI.test(ch));
  check(`/${route}: no emoji`, !hit, hit ? `found U+${hit.codePointAt(0).toString(16).toUpperCase()}` : '');
  if (route === '') {
    await page.keyboard.press('Tab');
    await page.keyboard.press('Tab');
    const outline = await page.evaluate(() => {
      const s = getComputedStyle(document.activeElement);
      return `${s.outlineStyle} ${s.outlineWidth}`;
    });
    check('keyboard focus ring is visible', !outline.startsWith('none') && !outline.endsWith(' 0px'), outline);
  }
  await page.close();
}

check('no console errors', errors.length === 0, errors.slice(0, 5).join(' | '));
await browser.close();

for (const r of results) console.log(`${r.ok ? 'PASS' : 'FAIL'} ${r.name}${r.detail ? ` (${r.detail})` : ''}`);
const failed = results.filter(r => !r.ok).length;
console.log(`${results.length - failed}/${results.length} checks passed`);
process.exit(failed ? 1 : 0);
