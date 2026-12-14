#!/usr/bin/env node
// Batch 2, Phase 23 acceptance in headless Edge/Chrome. Start the app first, then:
//   node tools/smoke-accounts.mjs [baseUrl] [screenshotDir]
// Uses its own local database (tools/lib/local-supabase.mjs); no Supabase account is needed and
// wwwroot/data/backend.json is not changed. An instructor is approved and creates a class, a student joins by
// code, work done offline uploads later and appears on a second device, and the account can be deleted.

import { chromium } from 'playwright-core';
import fs from 'node:fs';
import path from 'node:path';
import { startServer } from './lib/local-supabase.mjs';

const base = (process.argv[2] ?? 'http://localhost:5086').replace(/\/$/, '');
const shots = process.argv[3] ?? null;
const api = await startServer();
const dean = await api.addUser('dean@school.test', 'dean-password', { full_name: 'Dean Lim', consent_version: '2026-12' });
await api.db.query(`update public.profiles set role = 'admin' where id = $1`, [dean]);

const browser = await chromium.launch({ channel: process.env.BROWSER_CHANNEL ?? 'msedge', headless: true });
const results = [];
const errors = [];
const check = (name, ok, detail = '') => { results.push(!!ok); console.log(`${ok ? 'PASS' : 'FAIL'} ${name}${detail ? ` (${detail})` : ''}`); };

/** A separate browser profile: its own storage, like another computer. */
const device = async (name) => {
  const context = await browser.newContext({ viewport: { width: 1200, height: 900 }, acceptDownloads: true });
  await context.route('**/data/backend.json', (r) => r.fulfill({ json: { url: api.url, publishableKey: 'sb_publishable_test' } }));
  const page = await context.newPage();
  page.on('pageerror', (e) => errors.push(`${name}: ${e}`));
  page.on('console', (m) => m.type() === 'error' && !/ERR_INTERNET_DISCONNECTED|status of 400/.test(m.text()) && errors.push(`${name}: ${m.text()}`));
  const go = async (route, ready) => { await page.goto(`${base}/${route}`); await page.waitForSelector(ready, { timeout: 60000 }); };
  const signIn = async (email, password) => {
    await go('account', '[data-sign-in]');
    await page.fill('#email', email);
    await page.fill('#password', password);
    await page.click('[data-sign-in] button[type=submit]');
  };
  const signUp = async (f) => {
    await go('account', '[data-tab=sign-up]');
    await page.click('[data-tab=sign-up]');
    await page.fill('#full-name', f.name);
    await page.fill('#email', f.email);
    await page.fill('#password', f.password);
    if (f.number) await page.fill('#student-number', f.number);
    if (f.teach) await page.check('#wants-instructor');
    if (f.consent !== false) await page.check('#consent');
    await page.click('[data-sign-up] button[type=submit]');
  };
  const shot = async (file) => { if (!shots) return; fs.mkdirSync(shots, { recursive: true }); await page.screenshot({ path: path.join(shots, `${file}.png`), fullPage: true }); };
  const synced = () => page.waitForSelector('[data-sync-state=Synced]', { timeout: 20000 });
  return { context, page, go, signIn, signUp, shot, synced };
};

try {
  const prof = await device('instructor');
  await prof.signUp({ name: 'Prof Reyes', email: 'prof@school.test', password: 'prof-password', teach: true, consent: false });
  check('sign-up needs consent', /privacy notice/.test(await prof.page.textContent('[data-notice=error]')));
  await prof.shot('account-sign-up');
  await prof.page.check('#consent');
  await prof.page.click('[data-sign-up] button[type=submit]');
  await prof.page.waitForSelector('[data-instructor-pending]');
  check('a new instructor waits for approval as a student', (await prof.page.getAttribute('[data-role]', 'data-role')) === 'student');
  await prof.go('classes', '[data-join]');
  check('before approval there is no create-class form', (await prof.page.$('[data-create-class]')) === null);

  const admin = await device('admin');
  await admin.signIn('dean@school.test', 'wrong-password');
  check('a wrong password is refused', /not right/.test(await admin.page.waitForSelector('[data-notice=error]').then((e) => e.textContent())));
  await admin.signIn('dean@school.test', 'dean-password');
  await admin.page.waitForSelector('[data-role=admin]');
  await admin.go('admin', '[data-user="prof@school.test"]');
  await admin.shot('admin');
  await admin.page.click('[data-user="prof@school.test"] [data-approve]');
  await admin.page.waitForSelector('[data-notice=info]');
  check('the admin approves the instructor', /now an instructor/.test(await admin.page.textContent('[data-notice=info]')));

  await prof.go('account', '[data-sync-now]');
  await prof.page.click('[data-sync-now]');
  await prof.page.waitForSelector('[data-role=instructor]');
  await prof.go('classes', '[data-create-class]');
  await prof.page.fill('#class-name', 'NCM 112');
  await prof.page.fill('#class-section', 'BSN 3-A');
  await prof.page.click('[data-create-class]');
  const code = await prof.page.waitForSelector('[data-join-code]').then((e) => e.textContent());
  check('the instructor creates a class with a code', /^[A-Z0-9]{8}$/.test(code), code);

  const lab = await device('student, first device');
  await lab.signUp({ name: 'Ana Cruz', email: 'ana@school.test', password: 'ana-password', number: '2023-0001' });
  await lab.synced();
  await lab.shot('account-signed-in');
  await lab.go('classes', '[data-join]');
  await lab.page.fill('#join-code', 'NOTACODE');
  await lab.page.click('[data-join]');
  check('a wrong code is explained', /No open class/.test(await lab.page.waitForSelector('[data-notice=error]').then((e) => e.textContent())));
  await lab.page.fill('#join-code', code.toLowerCase());
  await lab.page.click('[data-join]');
  await lab.page.waitForSelector('[data-class="NCM 112"]');
  check('the student joins by code', true);
  await prof.go('classes', '[data-roster-toggle]');
  await prof.page.click('[data-roster-toggle]');
  check('the instructor sees the student', /Ana Cruz.*2023-0001/.test(await prof.page.waitForSelector('[data-roster]').then((e) => e.textContent())));
  await prof.shot('classes-instructor');

  // Offline: run a case and write a reflection. No page load happens, so it works without the service worker.
  await lab.go('simulation/hypoglycemia-t2dm', '[data-end-simulation], button:has-text("End")');
  await lab.page.waitForTimeout(1500);
  await lab.context.setOffline(true);
  await lab.page.waitForSelector('[data-offline-pill]');
  check('the header shows Offline when the connection drops', true);
  await lab.page.locator('button:has-text("End")').first().click();
  await lab.page.waitForSelector('[data-debrief]');
  await lab.page.fill('[data-reflection]', 'I would check glucose sooner.');
  await lab.page.locator('[data-reflection]').blur();
  await lab.page.waitForSelector('[data-saved]');
  const uploads = async () => Number((await api.db.query('select count(*) as n from public.attempts')).rows[0].n);
  check('offline, the attempt waits on the device', (await uploads()) === 0);
  await lab.context.setOffline(false);
  for (let i = 0; i < 40 && (await uploads()) === 0; i++) await lab.page.waitForTimeout(500);
  check('back online it uploads by itself', (await uploads()) === 1);

  
  await lab.go('progress', '[data-attempt="hypoglycemia-t2dm"]');
  check('the attempt is in the history', true);

  const phone = await device('student, second device');
  await phone.signIn('ana@school.test', 'ana-password');
  await phone.synced();
  await phone.go('progress', '[data-attempt="hypoglycemia-t2dm"]');
  check('the data survives a device change', /in your account/.test(await phone.page.textContent('[data-attempt]')));

  // Another person on the first device
  await lab.go('account', '[data-sign-out]');
  await lab.page.click('[data-sign-out]');
  await lab.page.click('[data-sign-out-keep]');
  await lab.page.waitForSelector('[data-tab=sign-up]');
  await lab.signUp({ name: 'Ben Diaz', email: 'ben@school.test', password: 'ben-password' });
  await lab.page.waitForSelector('[data-other-account]');
  check('the next person is told the device holds other work', (await uploads()) === 1);
  await lab.page.click('[data-take-over]');
  await lab.synced();
  await lab.go('progress', '[data-attempts]');
  check('after taking over, the first person\'s work is gone', (await lab.page.$('[data-attempt]')) === null);

  await lab.go('account', '[data-role], [data-tab=sign-in]');
  check('and the second person is still signed in after a reload', (await lab.page.$('[data-role]')) !== null);

  // Data rights
  await phone.go('account', '[data-export]');
  const [download] = await Promise.all([phone.page.waitForEvent('download'), phone.page.click('[data-export]')]);
  const mine = JSON.parse(fs.readFileSync(await download.path(), 'utf8'));
  check('download my data', mine.profile.full_name === 'Ana Cruz' && mine.attempts.length === 1 && mine.attempts[0].reflection.includes('glucose'));
  await phone.page.click('[data-delete]');
  await phone.page.fill('#confirm-delete', 'DELETE');
  await phone.page.click('[data-delete-confirm]');
  await phone.page.waitForSelector('[data-tab=sign-in]');
  check('deleting the account removes the data on the server', (await uploads()) === 0);
  await phone.signIn('ana@school.test', 'ana-password');
  check('the deleted account cannot sign in', /not right/.test(await phone.page.waitForSelector('[data-notice=error]').then((e) => e.textContent())));
} catch (e) {
  check('the flow finished', false, e.message.split('\n').slice(0, 3).join(' '));
}
check('no console errors', errors.length === 0, errors.slice(0, 5).join(' | '));
await browser.close();
await api.close();
console.log(`${results.filter(Boolean).length}/${results.length} passed`);
process.exit(results.every(Boolean) ? 0 : 1);
