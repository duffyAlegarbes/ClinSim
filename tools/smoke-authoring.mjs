#!/usr/bin/env node
// Batch 2, Phase 24 acceptance in headless Edge/Chrome. Start the app first, then:
//   node tools/smoke-authoring.mjs [baseUrl] [screenshotDir]
// An instructor builds a 3-state case and a 20-question quiz with the forms only, corrects an anatomy note and links
// another part, and a second instructor reviews them. A student then runs the case and reads the note in Learn.
// Everything written here is test text, not clinical content. Uses its own local database.

import { chromium } from 'playwright-core';
import { devices } from './lib/devices.mjs';
import { startServer } from './lib/local-supabase.mjs';

const base = (process.argv[2] ?? 'http://localhost:5086').replace(/\/$/, '');
const shots = process.argv[3] ?? null;
const api = await startServer();
const person = async (email, name, role) => {
  const id = await api.addUser(email, 'test-password', { full_name: name, consent_version: '2026-12' });
  await api.db.query(`update public.profiles set role = $2, licence_no = '0123' where id = $1`, [id, role]);
};
await person('prof@school.test', 'Prof Reyes', 'instructor');
await person('peer@school.test', 'Prof Tan', 'instructor');
await person('ana@school.test', 'Ana Cruz', 'student');

const browser = await chromium.launch({ channel: process.env.BROWSER_CHANNEL ?? 'msedge', headless: true });
const results = [];
const errors = [];
const check = (name, ok, detail = '') => { results.push(!!ok); console.log(`${ok ? 'PASS' : 'FAIL'} ${name}${detail ? ` (${detail})` : ''}`); };
const device = devices({ browser, api, base, shots, errors });

try {
  const prof = await device('author');
  const p = prof.page;
  await prof.signIn('prof@school.test', 'test-password');
  await p.waitForSelector('[data-role=instructor]');

  const start = async (kind, title, from) => {
    await prof.go('author', '[data-create-content]');
    await p.selectOption('#new-kind', kind);
    if (from) await p.selectOption('#new-from', from);
    if (title) await p.fill('#new-title', title);
    await p.click('[data-create-content]');
    await p.waitForSelector('[data-author-item] h1');
    return p.url().split('/').pop();
  };
  const blocking = async () => (await p.waitForTimeout(500), Number(await p.getAttribute('[data-problems]', 'data-problems')));
  const tick = (group, ...texts) => texts.reduce((w, t) => w.then(() => p.locator(`[data-check-group="${group}"] label`, { hasText: t }).locator('input').check()), Promise.resolve());
  const save = async () => { await p.click('[data-save-content]'); await p.waitForSelector('[data-save-state]:has-text("Saved.")'); };
  const submit = async () => { await p.click('[data-submit-review]'); await p.waitForSelector('[data-item-status=in_review]'); };

  // ---------- a case, with the forms only ----------
  const caseId = await start('case', 'Test case: low glucose');
  check('an empty case lists what to fix', (await blocking()) > 8, `${await blocking()}`);
  check('it cannot be sent for review yet', await p.isDisabled('[data-submit-review]'));
  await p.fill('#item-sources', 'Test source');
  await p.fill('#case-description', 'A made-up patient for a test.');
  await p.selectOption('#case-organ', { index: 1 });
  await p.fill('#pt-name', 'Liza Test');
  await p.fill('#pt-age', '40');
  await p.selectOption('#pt-gender', 'Female');
  await p.fill('#pt-complaint', 'Feels faint.');
  await p.selectOption('[data-params=baseline] [data-add-param]', 'glucose');
  await p.fill('[data-params=baseline] [data-param=glucose] input', '50');

  await p.click('[data-case-tab=Actions]');
  await p.selectOption('#use-action', 'glucose-check');
  await p.click('[data-add-common]');
  await p.click('[data-add-action]');
  await p.fill('#a0-label', 'Ask about the last meal');
  await p.selectOption('#a0-category', 'assess');
  await p.click('[data-add-action]');
  await p.fill('#a0-label', 'Give juice');
  await p.click('[data-add-effect]');
  await p.selectOption('#a0-e0-param', 'glucose');
  await p.selectOption('#a0-e0-kind', 'change');
  await p.fill('#a0-e0-value', '40');
  await p.click('[data-add-action]');
  await p.fill('#a0-label', 'Give insulin');
  await p.check('[data-distractor]');
  await p.fill('#a0-feedback', 'It lowers the glucose more.');

  await p.click('[data-case-tab=Findings]');
  await p.click('[data-add-finding]');
  await p.fill('#f0-label', 'Last meal');
  await p.selectOption('#f0-kind', 'interview');
  await p.fill('#f0-text', 'No food since last night.');
  await p.click('[data-case-tab=Actions]');
  await p.locator('[data-open-action]', { hasText: 'Ask about the last meal' }).click();
  await tick('a2-reveals', 'Last meal');

  await p.click('[data-case-tab=States]');
  for (const [n, label, kind] of [[1, 'Worse', 'worsening'], [2, 'Better', 'resolved']]) {
    await p.click('[data-add-state]');
    await p.fill(`#s${n}-label`, label);
    await p.selectOption(`#s${n}-kind`, kind);
    await p.selectOption(`[data-params=s${n}-targets] [data-add-param]`, 'glucose');
    await p.fill(`[data-params=s${n}-targets] [data-param=glucose] input`, n === 1 ? '30' : '110');
    await p.locator(`[data-state="${label}"] [data-add-transition]`).click();
    await p.selectOption(`#t${n - 1}-kind`, n === 1 ? 'time' : 'action');
    if (n === 1) await p.fill('#t0-after', '120'); else await p.selectOption('#t1-action', { label: 'Give juice' });
    await p.locator(`#t${n - 1}-message`).fill(`${label} now.`);
  }
  await p.click('[data-case-tab=Objectives]');
  const objectives = [['Notice the low glucose', 'noticing', 'Check capillary'], ['Find the cause', 'interpreting', 'Ask about'], ['Treat it', 'responding', 'Give juice']];
  for (const [i, [text, rubric, action]] of objectives.entries()) {
    await p.click('[data-add-objective]');
    await p.fill(`#o${i}-text`, text);
    await p.selectOption(`#o${i}-rubric`, rubric);
    await tick(`o${i}-evidence`, action);
  }
  await p.click('[data-add-critical]');
  await p.fill('#c0-within', '120');
  await tick('c0-actions', 'Give juice');
  await p.fill('#c0-reason', 'Low glucose harms the brain.');
  await p.fill('#takeaways', 'Check, treat, check again.');
  await p.locator('#takeaways').blur();
  check('the finished case passes every check', (await blocking()) === 0, await p.textContent('[data-problems] ul').catch(() => ''));
  await save();
  await prof.shot('author-case');

  await p.click('[data-preview]');
  await p.waitForSelector('[data-preview-bar]');
  await p.waitForSelector('[data-case-actions]');
  check('the preview runs in the simulator', /Test case: low glucose/.test(await p.textContent('main')));
  const act = async (page, label) => {
    const row = page.locator('[data-case-actions] [data-action]', { hasText: label });
    for (const tab of await page.locator('[data-case-actions] [data-tab]').all()) { if (await row.count()) break; await tab.click(); }
    await row.locator('button').first().click();
  };
  await act(p, 'Check capillary');
  check('a finding shows the glucose from the engine', /\b50\b/.test(await p.waitForSelector('[data-finding-id=glucose-reading]').then((e) => e.textContent())));
  await act(p, 'Give juice');
  await p.waitForFunction(() => /Better/.test(document.querySelector('main').textContent));
  check('the action moves the patient to the next state', true);
  await p.click('[data-preview-bar] a');
  await p.waitForSelector(`[data-author-item]`);
  check('back in the builder nothing is lost', (await blocking()) === 0 && /Saved|version/.test(await p.textContent('[data-author-item]')));
  await submit();
  check('a finished case is sent for review', true);

  // ---------- a 20-question quiz ----------
  await start('quiz', 'Test quiz');
  await p.fill('#item-sources', 'Test source');
  const csv = 'stem,options,correct,rationale,reference,npArea\n' + Array.from({ length: 19 }, (_, i) => `Question ${i + 1}?,Yes|No|Maybe,${(i % 3) + 1},Because ${i + 1}.,Test book,NP1`).join('\n');
  await p.setInputFiles('#quiz-import', { name: 'quiz.csv', mimeType: 'text/csv', buffer: Buffer.from(csv) });
  await p.waitForSelector('[data-question="19"]');
  await p.click('[data-add-question]');
  await p.fill('#q19-stem', 'Which two are vital signs?');
  await p.selectOption('#q19-kind', 'multiple');
  for (const [i, text] of ['Pulse', 'Eye colour', 'Temperature', 'Shoe size'].entries()) await p.fill(`[data-question="20"] [data-option="${i}"]`, text);
  await p.check('[data-question="20"] [data-correct="0"]');
  await p.check('[data-question="20"] [data-correct="2"]');
  check('a question without a rationale is not ready', (await blocking()) === 2, `${await blocking()}`);
  await p.fill('#q19-rationale', 'Both are measured at each round.');
  await p.fill('#q19-reference', 'Test book');
  await p.locator('#q19-reference').blur();
  check('the 20-question quiz passes every check', (await blocking()) === 0);
  await save();
  await prof.shot('author-quiz');

  // ---------- correct a built-in note ----------
  await start('note', '', 'left-ventricle');
  const partsBefore = await p.locator('[data-part]').count();
  check('a built-in note brings its linked parts', partsBefore > 0, `${partsBefore}`);
  await p.fill('#item-sources', 'Test source');
  await p.fill('#note-clinical', 'TEST CORRECTION by an instructor.');
  await p.fill('#part-search', 'femur');
  await p.click('[data-add-part="Femur.l"]');
  await save();
  await submit();

  // ---------- review ----------
  const peer = await device('reviewer');
  const r = peer.page;
  await peer.signIn('peer@school.test', 'test-password');
  await r.waitForSelector('[data-role=instructor]');
  await peer.go('author', '[data-review-queue] a');
  check('the second instructor has both in the queue', (await r.locator('[data-review-queue] li').count()) === 2);
  await peer.shot('author-queue');
  await r.click('[data-review-queue] a:has-text("Test case")');
  await r.waitForSelector('[data-approve]');
  await r.click('[data-case-tab=Objectives]');
  check('the reviewer reads but cannot edit', await r.isDisabled('#o0-text') && !(await r.$('[data-save-content]')));
  await r.click('[data-approve]');
  await r.waitForSelector('[data-review-queue] a:has-text("Left Ventricle")');
  await r.click('[data-review-queue] a');
  await r.waitForSelector('[data-approve]');
  await r.click('[data-approve]');
  await r.waitForSelector('[data-my-content]');

  // ---------- the student ----------
  const student = await device('student');
  const s = student.page;
  await student.signIn('ana@school.test', 'test-password');
  await student.synced();
  await student.go('author', '[data-author] a[href=account]');
  check('a student cannot open the authoring pages', (await s.$('[data-create-content]')) === null);
  await student.go('scenarios', `[data-case-card="c-${caseId}"]`);
  check('the case is in the library as Faculty Verified', /Faculty Verified/.test(await s.textContent(`[data-case-card="c-${caseId}"]`)));
  await student.go(`briefing/c-${caseId}`, '[data-start-case]');
  await student.shot('student-briefing');
  await s.click('[data-start-case]');
  await s.waitForSelector('[data-case-actions]');
  await act(s, 'Check capillary');
  await act(s, 'Ask about');
  await act(s, 'Give juice');
  await s.locator('button:has-text("End")').first().click();
  await s.waitForSelector('[data-debrief]');
  check('the student passes the case', (await s.getAttribute('[data-outcome]', 'data-outcome')) === 'pass');
  await student.go('anatomy?structure=Femur.l', '[data-part-card], canvas');
  const card = await s.waitForFunction(() => document.querySelector('main')?.textContent.includes('TEST CORRECTION'), null, { timeout: 90000 }).then(() => true, () => false);
  check('the corrected note shows on the extra part in Learn', card && /Faculty Verified/.test(await s.textContent('main')));
  await student.shot('student-note');

  // Taken back: the case leaves the library, and its old link says so.
  await prof.go(`author/${caseId}`, '[data-author-item] h1');
  await p.click('button:has-text("Unpublish")');
  await p.waitForSelector('[data-save-state]:has-text("no longer")');
  await student.go('scenarios', '[data-case-card]');
  await s.waitForTimeout(1500);
  await student.go(`briefing/c-${caseId}`, '[data-case-gone], [data-start-case]');
  check('an unpublished case is gone for students', (await s.$('[data-case-gone]')) !== null);
} catch (e) {
  check('finished without an error', false, String(e).slice(0, 600));
}

check('no page errors', errors.length === 0, [...new Set(errors)].slice(0, 5).join(' | '));
await browser.close();
await api.close?.();
console.log(`${results.filter(Boolean).length}/${results.length} checks passed`);
process.exit(results.every(Boolean) ? 0 : 1);
