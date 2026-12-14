// Browser profiles for the smoke tests that need accounts: each one is like another computer, signed in to the
// local database of local-supabase.mjs.
import fs from 'node:fs';
import path from 'node:path';

export const devices = ({ browser, api, base, shots, errors }) => async (name) => {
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
