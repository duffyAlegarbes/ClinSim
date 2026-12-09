#!/usr/bin/env node
// Lighthouse accessibility audit for every route (Phase 16 acceptance: score >= 90 on each page).
// Start the app (dotnet watch, or a published build behind a static server), then:
//   node tools/lighthouse-a11y.mjs [baseUrl] [--categories=accessibility,best-practices] [--min=90]
// Uses Microsoft Edge through Playwright (BROWSER_CHANNEL=chrome for Chrome). Exits 1 if any page scores below --min.
// Prints each failing audit with the first offending element so it can be fixed.

import lighthouse from 'lighthouse';
import { chromium } from 'playwright-core';

const args = process.argv.slice(2);
const base = (args.find(a => !a.startsWith('--')) ?? 'http://localhost:5086/').replace(/\/?$/, '/');
const opt = (name, def) => args.find(a => a.startsWith(`--${name}=`))?.split('=')[1] ?? def;
const categories = opt('categories', 'accessibility').split(',');
const min = Number(opt('min', '90'));
const all = args.includes('--all'); // list every offending element, not just the first

export const ROUTES = ['', 'scenarios', 'briefing/respiratory-distress', 'simulation', 'anatomy', 'pnle',
  'review', 'challenges', 'progress', 'results', 'credits'];

const PORT = Number(opt('port', '9333'));
const browser = await chromium.launch({
  channel: process.env.BROWSER_CHANNEL ?? 'msedge',
  headless: true,
  args: [`--remote-debugging-port=${PORT}`, '--use-angle=swiftshader', '--enable-unsafe-swiftshader'],
});

let failed = false;
try {
  for (const route of ROUTES) {
    const url = base + route;
    const { lhr } = await lighthouse(url, { port: PORT, onlyCategories: categories, output: 'json', logLevel: 'error' },
      { extends: 'lighthouse:default', settings: { formFactor: 'desktop', screenEmulation: { disabled: true }, throttlingMethod: 'provided', maxWaitForLoad: 60000 } });
    const scores = categories.map(c => `${c} ${Math.round((lhr.categories[c]?.score ?? 0) * 100)}`);
    const low = categories.some(c => (lhr.categories[c]?.score ?? 0) * 100 < min);
    failed ||= low;
    console.log(`${low ? 'x' : '+'} /${route}  ${scores.join('  ')}`);
    for (const c of categories) {
      for (const ref of lhr.categories[c]?.auditRefs ?? []) {
        const a = lhr.audits[ref.id];
        if (ref.weight === 0 || a.score === null || a.score === 1) continue;
        const items = a.details?.items ?? [];
        const where = i => String(i?.node?.snippet ?? i?.source?.url ?? i?.url ?? '').slice(0, 160);
        console.log(`    - ${a.id}: ${a.title}  ${where(items[0])}${!all && items.length > 1 ? `  (+${items.length - 1} more)` : ''}`);
        if (all) for (const i of items.slice(1)) console.log(`        ${where(i)}`);
      }
    }
  }
} finally {
  await browser.close();
}
process.exit(failed ? 1 : 0);
