#!/usr/bin/env node
// Batch 2, Phase 25 acceptance in headless Edge/Chrome. Start the app first, then:
//   node tools/smoke-assignments.mjs [baseUrl] [screenshotDir]
// The full loop: an instructor assigns a quiz and a case, a student does both (the case handed in after being
// offline), the server grades, the instructor grades the reflection, the student sees the grade, and the gradebook
// is exported. Phase 26: an FDAR note during the case, the ISBAR handoff with its check, and a care plan, all graded.
// Test text only. Uses its own local database.

import { chromium } from 'playwright-core';
import fs from 'node:fs';
import { randomUUID } from 'node:crypto';
import { devices } from './lib/devices.mjs';
import { startServer } from './lib/local-supabase.mjs';

const base = (process.argv[2] ?? 'http://localhost:5086').replace(/\/$/, '');
const shots = process.argv[3] ?? null;
const api = await startServer();
const person = async (email, name, role, number = '') => {
  const id = await api.addUser(email, 'test-password', { full_name: name, student_number: number, consent_version: '2026-12' });
  await api.db.query(`update public.profiles set role = $2 where id = $1`, [id, role]);
  return id;
};
const profId = await person('prof@school.test', 'Prof Reyes', 'instructor');
const anaId = await person('ana@school.test', 'Ana Peña', 'student', '2023-0001');
const benId = await person('ben@school.test', 'Ben Diaz', 'student', '2023-0002');
const classId = await api.rpc(profId, 'create_class', { p_name: 'NCM 112', p_section: 'A', p_term: '1st' });
const code = (await api.rpc(profId, 'my_classes'))[0].joinCode;
for (const id of [anaId, benId]) await api.rpc(id, 'join_class', { p_code: code });
const items = Array.from({ length: 4 }, (_, i) => ({ id: `q${i}`, kind: 'single', stem: `Question ${i + 1}?`, options: ['right', 'wrong', 'also wrong'], correct: [0], rationale: `SECRET because ${i + 1}`, reference: 'Book', npArea: i < 2 ? 'NP1' : 'NP3', difficulty: 'easy' }));
await api.rpc(profId, 'save_content', { p_id: randomUUID(), p_kind: 'quiz', p_title: 'Quiz one', p_body: { items }, p_sources: '[]', p_base: 0 });

const browser = await chromium.launch({ channel: process.env.BROWSER_CHANNEL ?? 'msedge', headless: true });
const results = [];
const errors = [];
const check = (name, ok, detail = '') => { results.push(!!ok); console.log(`${ok ? 'PASS' : 'FAIL'} ${name}${detail ? ` (${detail})` : ''}`); };
const device = devices({ browser, api, base, shots, errors });

try {
  // ---------- assign ----------
  const prof = await device('instructor');
  const p = prof.page;
  await prof.signIn('prof@school.test', 'test-password');
  await p.waitForSelector('[data-role=instructor]');
  await prof.go('classes', '[data-open-class]');
  await p.click('[data-open-class]');
  const assign = async (text, fill) => {
    await p.click('[data-new-assignment]');
    await p.waitForSelector('[data-assign-form]');
    const value = await p.locator('#as-content option', { hasText: text }).first().getAttribute('value');
    await p.selectOption('#as-content', value);
    await fill?.();
    await p.click('[data-assign]');
    await p.waitForSelector('[data-notice=info]');
  };
  await p.waitForSelector('[data-new-assignment]');
  await assign('Quiz one', async () => { await p.fill('#as-points', '20'); await p.locator('#as-points').blur(); await p.fill('#as-limit', '30'); await p.locator('#as-limit').blur(); await prof.shot('assign-form'); });
  await assign('Hypoglycemia', async () => { await p.fill('#as-title', 'Assigned case'); await p.click('[data-preset="ISBAR handoff"]'); });
  check('a quiz and a case are assigned', (await p.locator('[data-assignment]').count()) === 2);

  // ---------- the student: quiz ----------
  const ana = await device('student');
  const s = ana.page;
  await ana.signIn('ana@school.test', 'test-password');
  await ana.synced();
  await ana.go('', '[data-assigned-home]');
  check('Home shows what is assigned', (await s.locator('[data-assigned-home] [data-my-assignment]').count()) === 2);
  await ana.shot('home-assigned');
  await s.click('[data-my-assignment="Quiz one"]');
  let sent = '';
  s.on('response', async (r) => { if (/start_assignment/.test(r.url())) sent += await r.text().catch(() => ''); });
  await s.click('[data-start-assignment]');
  await s.waitForSelector('[data-quiz-question="4"]');
  check('the browser never receives the answers', sent.length > 0 && !/SECRET|"correct"/.test(sent));
  check('the time left is shown', /^(30:00|29:\d\d) left$/.test(await s.textContent('[data-time-left]')));
  const choose = (n, text) => s.locator(`[data-quiz-question="${n}"] label`, { hasText: new RegExp(`^\\s*${text}\\s*$`) }).locator('input').check();
  for (const n of [1, 2, 3]) await choose(n, 'right');
  await s.waitForTimeout(1500);
  await s.reload();
  await s.waitForSelector('[data-start-assignment]:has-text("Continue")');
  await s.click('[data-start-assignment]');
  await s.waitForSelector('[data-quiz-question="4"]');
  check('after a reload the answers are still there', (await s.locator('[data-quiz-question] input:checked').count()) === 3);
  await ana.shot('quiz');
  await s.click('[data-hand-in]');
  check('it warns about a question without an answer', /1 question has no answer/.test(await s.textContent('[data-assigned]')));
  await choose(4, 'wrong');
  await s.click('[data-hand-in]');
  await s.waitForSelector('[data-grade-summary]');
  check('graded at once: 3 of 4, 15 of 20 points', /15 of 20 points[\s\S]*3 of 4 questions right/.test(await s.textContent('[data-grade-summary]')));
  check('rationales show after handing in', /SECRET because/.test(await s.textContent('[data-reviewed-item="1"]')));
  await ana.shot('quiz-result');

  // ---------- the student: case, handed in after being offline ----------
  await ana.go('assignments', '[data-my-assignment="Assigned case"]');
  await s.click('[data-my-assignment="Assigned case"]');
  await s.click('[data-start-assignment]');
  await s.waitForSelector('[data-assigned-bar]');
  await s.waitForSelector('[data-case-actions]');
  await s.waitForTimeout(1500);
  await s.click('[data-tab=report]');
  await s.click('[data-action=document] button');
  await s.waitForSelector('[data-chart-dialog]');
  const clock = () => s.locator('text=/Live telemetry/').textContent();
  const before = await clock();
  await s.waitForTimeout(2500);
  check('the clock stops while charting', before === (await clock()), before.trim());
  await s.fill('#fdar-focus', 'Low blood sugar');
  await s.click('[data-chip=readings]');
  await s.fill('#fdar-action', 'Checked the glucose.');
  await s.locator('#fdar-action').blur();
  await ana.shot('chart');
  await s.click('[data-save-chart]');
  await s.waitForSelector('[data-chart-dialog]', { state: 'detached' });
  await s.waitForTimeout(2500);
  check('and runs again after', before !== (await clock()));
  await ana.context.setOffline(true);
  await s.locator('button:has-text("End")').first().click();
  await s.waitForSelector('[data-hand-in-state=waiting]');
  check('offline, the debrief says it is not handed in yet', true);
  await s.fill('[data-reflection]', 'I would check the glucose first.');
  await s.locator('[data-reflection]').blur();
  await s.fill('#h-situation', 'She was confused and sweating.');
  await s.locator('#h-situation').blur();
  check('the handoff check says what is missing', (await s.waitForSelector('[data-handoff-check]')) && (await s.locator('[data-handoff-item][data-found=false]').count()) >= 4 && (await s.locator('[data-handoff-item][data-found=true]').count()) === 1);
  await s.click('[data-part=plans] summary');
  await s.click('[data-add-plan]');
  await s.fill('#p0-diagnosis', 'Risk for unstable blood sugar');
  await s.locator('#p0-diagnosis').blur();
  await s.click('[data-add-intervention]');
  check('a care plan takes more interventions', (await s.locator('[data-intervention]').count()) === 2);
  await ana.shot('write-up');
  await s.waitForSelector('[data-saved]');
  await ana.context.setOffline(false);
  await s.waitForSelector('[data-hand-in-state=done]', { timeout: 30000 });
  check('back online it is handed in', true);

  // ---------- grading ----------
  await p.click('[data-class-tab="To grade"]');
  await p.waitForSelector('[data-grade="Ana Peña"]');
  check('the reflection is in the grading queue', /I would check the glucose first/.test(await p.textContent('[data-grade="Ana Peña"]')));
  const written = (await p.textContent('[data-grade="Ana Peña"] [data-written]')).replace(/\s+/g, ' ');
  check('with the note, the care plan and the handoff', /Low blood sugar.*HR \d+\/min.*Risk for unstable blood sugar.*confused and sweating/.test(written), written.slice(0, 400));
  await p.click('[data-student-log] summary');
  check('and what the student did', /Document the assessment/.test(await p.textContent('[data-student-log]')));
  await prof.shot('grading');
  const score = p.locator('[data-score]');
  await score.nth(1).fill('5');
  await score.nth(1).blur();
  await score.first().fill('12');
  await score.first().blur();
  await p.click('[data-save-grade]');
  check('too many points are refused', /must be 0 to 10/.test(await p.waitForSelector('[data-grade] [data-notice=error]').then((e) => e.textContent())));
  await score.first().fill('8');
  await score.first().blur();
  await p.fill('[data-grade] textarea', 'Good priority.');
  await p.locator('[data-grade] textarea').blur();
  await p.click('[data-save-grade]');
  await p.waitForSelector('[data-queue-empty]');
  await ana.go('assignments', '[data-my-assignment="Assigned case"]');
  check('the student sees the case as done', /Done/.test(await s.textContent('[data-my-assignment="Assigned case"]')));
  await s.click('[data-my-assignment="Assigned case"]');
  await s.click('[data-attempt-result]');
  check('with the comment', /Good priority/.test(await s.waitForSelector('[data-comment]').then((e) => e.textContent())));

  // ---------- gradebook, export, analysis ----------
  await p.click('[data-class-tab=Gradebook]');
  await p.waitForSelector('[data-gradebook]');
  const cells = (await p.locator('[data-grade-row="Ana Peña"] td, [data-grade-row="Ana Peña"] th').allTextContents()).map((c) => c.trim());
  check('the gradebook adds quiz, case and written points', cells.slice(-3).join() === '15,13,28', cells.join(' | '));
  await prof.shot('gradebook');
  const download = async (selector) => { const [d] = await Promise.all([p.waitForEvent('download'), p.click(selector)]); return [d.suggestedFilename(), fs.readFileSync(await d.path())]; };
  const [csvName, csv] = await download('[data-export-csv]');
  check('CSV export', csvName === 'gradebook-ncm-112.csv' && csv.toString('utf8').includes(`Ana Peña,2023-0001,15,`), csvName);
  const [xlsxName, xlsx] = await download('[data-export-xlsx]');
  check('Excel export is a zip package', xlsxName.endsWith('.xlsx') && xlsx.subarray(0, 2).toString() === 'PK' && xlsx.length > 500, `${xlsx.length} bytes`);
  await p.click('[data-class-tab=Mastery]');
  check('mastery by area', /50%[\s\S]*of 2|100%/.test(await p.waitForSelector('[data-mastery="Ana Peña"]').then((e) => e.textContent())));
  await p.click('[data-class-tab=Assignments]');
  await p.click('[data-assignment="Quiz one"] [data-report]');
  await p.waitForSelector('[data-item="4"]');
  const difficulties = await p.locator('[data-difficulty]').allTextContents();
  check('item analysis: three right, one wrong', difficulties.filter((d) => d === '1.00').length === 3 && difficulties.filter((d) => d === '0.00').length === 1, difficulties.join());
  await prof.shot('analysis');
  await prof.go(`classes/${classId}`, '[data-assignment="Assigned case"]');
  await p.click('[data-assignment="Assigned case"] [data-report]');
  await p.waitForSelector('[data-ranking="Actions missed"] li');
  check('case analysis lists the missed actions', true);
  await ana.go('progress', '[data-my-mastery] [data-area]');
  check('Progress shows the quiz results', true);
} catch (e) {
  check('the flow finished', false, String(e).slice(0, 500));
}
check('no console errors', errors.length === 0, [...new Set(errors)].slice(0, 5).join(' | '));
await browser.close();
await api.close();
console.log(`${results.filter(Boolean).length}/${results.length} passed`);
process.exit(results.every(Boolean) ? 0 : 1);
