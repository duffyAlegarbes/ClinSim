#!/usr/bin/env node
// Phase 18 offline test against a PUBLISHED build (the service worker only exists after dotnet publish):
//   dotnet publish -c Release -o <out>, serve <out>/wwwroot, then
//   node tools/smoke-offline.mjs <baseUrl>
// Works under a sub-path too (GitHub Pages: http://host/ClinSim/).
//
// 1. First visit online: the service worker installs and precaches the shell.
// 2. Open /simulation once so its 3D models are cached lazily.
// 3. Go offline: the dashboard, case library, a deep link and the already-viewed 3D system must still
//    load, with the 3D canvas drawing from cache.
// On localhost the app removes service workers unless localStorage "clinsim-sw" is "on"; this test sets it.

import { chromium } from 'playwright-core';

const base = (process.argv[2] ?? 'http://localhost:5150/').replace(/\/?$/, '/');
const channel = process.env.BROWSER_CHANNEL ?? 'msedge';
const results = [];
const check = (name, ok, detail = '') => results.push({ name, ok: !!ok, detail });

const browser = await chromium.launch({ channel, headless: true, args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
const context = await browser.newContext({ viewport: { width: 1440, height: 1000 }, serviceWorkers: 'allow' });
await context.addInitScript(() => localStorage.setItem('clinsim-sw', 'on'));
const page = await context.newPage();
const errors = [];
page.on('pageerror', e => errors.push(String(e)));

// 1. Online: install the worker.
await page.goto(base, { waitUntil: 'networkidle' });
await page.waitForSelector('h1', { timeout: 60000 });
const sw = await page.evaluate(async () => {
  const reg = await Promise.race([navigator.serviceWorker.ready, new Promise(r => setTimeout(() => r(null), 60000))]);
  if (!reg) return null;
  // Wait until the worker is active (install = precache finished).
  for (let i = 0; i < 120 && !reg.active; i++) await new Promise(r => setTimeout(r, 500));
  const keys = await caches.keys();
  const shell = keys.find(k => k.startsWith('clinsim-shell-'));
  const count = shell ? (await (await caches.open(shell)).keys()).length : 0;
  return { scope: reg.scope, state: reg.active?.state, keys, count };
});
check('service worker installs', sw?.state === 'activated' || sw?.state === 'activating', JSON.stringify(sw?.state));
check('shell precached', sw?.count > 50, `${sw?.count ?? 0} files in ${sw?.keys?.join(', ')}`);

// Reload so the page is controlled by the worker, then open the 3D page once (lazy model cache).
await page.reload({ waitUntil: 'networkidle' });
const controlled = await page.evaluate(() => !!navigator.serviceWorker.controller);
check('page is controlled by the worker', controlled);
await page.goto(base + 'simulation', { waitUntil: 'networkidle' });
await page.click('[data-stage-mode=body]', { timeout: 90000 }); // Phase 19: open the 3D organs
await page.waitForSelector('[data-anatomy-viewer] canvas', { timeout: 90000 }).catch(() => {});
await page.waitForFunction(() => !document.body.innerText.includes('Loading 3D model'), null, { timeout: 90000 }).catch(() => {});
// The whole-body viewer (Phase 20) too: its systems must be there offline after one visit.
const bodyReady = () => page.waitForSelector('[data-body-canvas] canvas, [data-body] canvas, canvas', { timeout: 90000 }).then(() => page.waitForLoadState('networkidle')).then(() => page.waitForTimeout(4000));
await page.goto(base + 'anatomy', { waitUntil: 'networkidle' });
await bodyReady();
const lazy = await page.evaluate(async () => {
  const key = (await caches.keys()).find(k => k.startsWith('clinsim-lazy-'));
  if (!key) return [];
  return (await (await caches.open(key)).keys()).map(r => new URL(r.url).pathname.split('/').slice(-2).join('/'));
});
check('body system cached after first view', lazy.some(u => /^body\/.*\.glb$/.test(u)));
check('3D models cached after first view', lazy.some(u => u.endsWith('.glb')), lazy.filter(u => /\.(glb|hdr)$/.test(u)).join(', '));

// 3. Offline.
await context.setOffline(true);
for (const route of ['', 'scenarios', 'briefing/respiratory-distress', 'anatomy', 'simulation']) {
  const failed = [];
  // Requests cancelled by the navigation itself (ERR_ABORTED) are not offline failures.
  const onFail = r => r.failure()?.errorText !== 'net::ERR_ABORTED' && failed.push(r.url());
  page.on('requestfailed', onFail);
  const ok = await page.goto(base + route, { waitUntil: 'load', timeout: 60000 }).then(() => true).catch(e => String(e));
  const h1 = ok === true ? await page.waitForSelector('h1', { timeout: 60000 }).then(e => e.textContent()).catch(() => null) : null;
  check(`offline: /${route} loads`, h1, h1 ? h1.trim().replace(/\s+/g, ' ').slice(0, 50) : ok);
  if (route === 'simulation') {
    await page.click('[data-stage-mode=body]', { timeout: 60000 }).catch(() => {});
    await page.waitForSelector('[data-anatomy-viewer] canvas', { timeout: 60000 }).catch(() => {});
    await page.waitForFunction(() => !document.body.innerText.includes('Loading 3D model'), null, { timeout: 60000 }).catch(() => {});
    const state = await page.evaluate(() => document.querySelector('[data-anatomy-viewer]')?.parentElement?.innerText ?? '');
    const canvas = await page.$('[data-anatomy-viewer] canvas');
    check('offline: 3D model loads from cache', canvas && !/failed to load|Model not installed/.test(state), canvas ? (/failed to load|Model not installed/.exec(state)?.[0] ?? 'canvas drawn') : 'no canvas');
  }
  // Same-origin requests that failed offline (fonts and other origins are allowed to fail).
  const sameOrigin = failed.filter(u => u.startsWith(base));
  check(`offline: /${route} needs nothing uncached`, sameOrigin.length === 0, sameOrigin.slice(0, 4).join(', '));
  page.off('requestfailed', onFail);
}
check('no page errors', errors.length === 0, errors.slice(0, 3).join(' | '));

await browser.close();
for (const r of results) console.log(`${r.ok ? 'PASS' : 'FAIL'} ${r.name}${r.detail ? ` (${r.detail})` : ''}`);
const failedCount = results.filter(r => !r.ok).length;
console.log(`${results.length - failedCount}/${results.length} checks passed`);
process.exit(failedCount ? 1 : 0);
