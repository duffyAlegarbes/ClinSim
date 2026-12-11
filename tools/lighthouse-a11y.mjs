#!/usr/bin/env node
// Lighthouse accessibility audit for every route (Phase 16 acceptance: score >= 90 on each page).
// Start the app (dotnet watch, or a published build behind a static server), then:
//   node tools/lighthouse-a11y.mjs [baseUrl] [--categories=accessibility,performance] [--min=90] [--mobile] [--routes=a,b]
// --mobile uses Lighthouse's phone emulation (simulated slow 4G, 4x CPU slowdown) instead of desktop.
// Performance runs also print FCP, LCP, TBT, CLS and time to interactive.
// Static hosts that answer deep links with 404 (GitHub Pages) make Lighthouse refuse the page; audit a
// server that returns index.html with 200 instead.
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
const mobile = args.includes('--mobile');

const ALL_ROUTES = ['', 'scenarios', 'briefing/respiratory-distress', 'simulation', 'anatomy', 'pnle',
  'review', 'review/decks/starter', 'review/study', 'challenges', 'progress', 'debrief', 'credits'];
const ROUTES = opt('routes', null)?.split(',').map(r => r === '/' ? '' : r) ?? ALL_ROUTES;
const settings = mobile
  ? { maxWaitForLoad: 90000 } // Lighthouse defaults: mobile, simulated throttling
  : { formFactor: 'desktop', screenEmulation: { disabled: true }, throttlingMethod: 'provided', maxWaitForLoad: 60000 };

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
      { extends: 'lighthouse:default', settings });
    const scores = categories.map(c => `${c} ${Math.round((lhr.categories[c]?.score ?? 0) * 100)}`);
    const low = categories.some(c => (lhr.categories[c]?.score ?? 0) * 100 < min);
    failed ||= low;
    console.log(`${low ? 'x' : '+'} /${route}  ${scores.join('  ')}`);
    if (categories.includes('performance')) {
      const m = id => lhr.audits[id]?.numericValue;
      const sec = v => v == null ? '-' : `${(v / 1000).toFixed(1)} s`;
      console.log(`    FCP ${sec(m('first-contentful-paint'))}  LCP ${sec(m('largest-contentful-paint'))}  TTI ${sec(m('interactive'))}  TBT ${Math.round(m('total-blocking-time') ?? 0)} ms  CLS ${(m('cumulative-layout-shift') ?? 0).toFixed(3)}`);
    }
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
