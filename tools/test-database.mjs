#!/usr/bin/env node
// Runs supabase/migrations on a real Postgres (PGlite, in memory) and checks the security rules:
//   node tools/test-database.mjs
import { createDb } from './lib/local-supabase.mjs';
import fs from 'node:fs';
import { randomUUID } from 'node:crypto';

const { db, as, rpc, addUser } = await createDb();
let failed = 0;
let passed = 0;
const ok = (name, v, detail = '') => { if (v) passed++; else failed++; console.log(`${v ? 'PASS' : 'FAIL'} ${name}${v ? '' : ` (${detail})`}`); };
const rejects = async (name, p, match) => {
  try { const v = await p; ok(name, false, `was allowed: ${JSON.stringify(v)?.slice(0, 120)}`); } catch (e) { ok(name, match.test(e.message), e.message); }
};
const consent = { consent_version: 'test' };
const ana = await addUser('ana@school.test', 'x', { full_name: 'Ana Cruz', student_number: '1', ...consent, role: 'admin' });
const ben = await addUser('ben@school.test', 'x', { full_name: 'Ben Diaz', ...consent });
const prof = await addUser('prof@school.test', 'x', { full_name: 'Prof Reyes', wants_instructor: 'true', ...consent });
const rival = await addUser('rival@school.test', 'x', { full_name: 'Other Prof', ...consent });
const dean = await addUser('dean@school.test', 'x', { full_name: 'Dean', ...consent });
const noConsent = await addUser('new@school.test', 'x', { full_name: 'No Consent' });
await db.query(`update public.profiles set role = 'admin' where id = $1`, [dean]); // as the setup guide does

// ---------- Phase 23: roles ----------
ok('a role in the sign-up data is ignored', (await rpc(ana, 'get_me')).role === 'student');
const profMe = await rpc(prof, 'get_me');
ok('asking to teach only sets a flag', profMe.instructorRequested && profMe.role === 'student');
await rejects('a student cannot create a class', rpc(ana, 'create_class', { p_name: 'X', p_section: '', p_term: '' }), /approved instructor/);
await rejects('a student cannot change roles', rpc(ana, 'set_user_role', { p_user: ana, p_role: 'admin' }), /Only an admin/);
await rejects('a student cannot list users', rpc(ana, 'list_users', { p_search: '' }), /Only an admin/);
await rpc(dean, 'set_user_role', { p_user: prof, p_role: 'instructor' });
await rpc(dean, 'set_user_role', { p_user: rival, p_role: 'instructor' });
await rejects('an admin cannot change their own role', rpc(dean, 'set_user_role', { p_user: dean, p_role: 'student' }), /own role/);
ok('user search treats % as text', (await rpc(dean, 'list_users', { p_search: '%' })).length === 0);

// Anonymous callers and direct writes
for (const t of ['profiles', 'classes', 'enrolments', 'attempts', 'user_data'])
  await rejects(`anonymous cannot read ${t}`, as(null, (tx) => tx.query(`select * from public.${t}`)), /permission denied/);
await rejects('anonymous cannot call functions', rpc(null, 'my_classes'), /permission denied/);
await rejects('no direct profile update', as(ana, (tx) => tx.query(`update public.profiles set role = 'admin'`)), /permission denied/);
await rejects('no direct enrolment insert', as(ana, (tx) => tx.query('insert into public.enrolments values (gen_random_uuid(), $1)', [ana])), /permission denied/);
await rejects('private helpers are not callable', as(ana, (tx) => tx.query('select private.new_join_code()')), /permission denied/);
await rejects('consent is needed before data is stored', rpc(noConsent, 'join_class', { p_code: 'X' }), /privacy notice/);
await rpc(noConsent, 'accept_privacy', { p_version: 'v1' });
ok('accepting the notice unlocks the account', Array.isArray(await rpc(noConsent, 'my_classes')));

// Classes
const cls = await rpc(prof, 'create_class', { p_name: 'NCM 112', p_section: 'A', p_term: '1st' });
const code = (await rpc(prof, 'my_classes'))[0].joinCode;
ok('join code is 8 clear characters', /^[A-HJKMNP-Z2-9]{8}$/.test(code), code);
await rejects('a wrong code is refused', rpc(ana, 'join_class', { p_code: 'WRONG999' }), /No open class/);
ok('a student joins with the code (any case, with spaces)', (await rpc(ana, 'join_class', { p_code: ` ${code.slice(0, 4).toLowerCase()} ${code.slice(4)}` })).name === 'NCM 112');
await rpc(ana, 'join_class', { p_code: code });
const roster = await rpc(prof, 'class_roster', { p_class: cls });
ok('joining twice enrols once', roster.length === 1 && roster[0].fullName === 'Ana Cruz');
ok('students do not see the join code', (await rpc(ana, 'my_classes'))[0].joinCode === null);
ok('students cannot read it from the table either', (await as(ana, (tx) => tx.query('select * from public.classes'))).rows.length === 0);
await rejects('a student cannot read the roster', rpc(ana, 'class_roster', { p_class: cls }), /approved instructor/);
for (const [fn, args] of [['class_roster', {}], ['new_class_code', {}], ['delete_class', {}], ['archive_class', { p_archived: true }], ['remove_student', { p_student: ana }]])
  await rejects(`another instructor cannot call ${fn}`, rpc(rival, fn, { p_class: cls, ...args }), /do not teach/);
const visible = async (u) => (await as(u, (tx) => tx.query('select full_name from public.profiles'))).rows.map((r) => r.full_name).sort().join();
ok('a student sees only their own profile', (await visible(ana)) === 'Ana Cruz', await visible(ana));
ok('an instructor sees their students, not others', (await visible(prof)) === 'Ana Cruz,Prof Reyes', await visible(prof));
const newCode = await rpc(prof, 'new_class_code', { p_class: cls });
await rejects('the old code stops working', rpc(ben, 'join_class', { p_code: code }), /No open class/);
await rpc(prof, 'archive_class', { p_class: cls, p_archived: true });
await rejects('an archived class cannot be joined', rpc(ben, 'join_class', { p_code: newCode }), /No open class/);
await rpc(prof, 'archive_class', { p_class: cls, p_archived: false });

// Attempts
const id = randomUUID();
const attempt = { id, kind: 'case', contentId: 'dengue-warning-signs', finishedAt: '2099-01-01T00:00:00Z', elapsedSeconds: 300, log: { performed: ['a'] }, deviceResult: { met: 1 }, reflection: 'one' };
await rpc(ana, 'submit_attempt', { p_attempt: attempt });
await rpc(ana, 'submit_attempt', { p_attempt: { ...attempt, log: { performed: ['cheat'] }, deviceResult: { met: 9 }, reflection: 'two' } });
const mine = await rpc(ana, 'my_attempts');
ok('a resent attempt keeps its log and only updates the notes', mine.length === 1 && mine[0].log.performed[0] === 'a' && mine[0].deviceResult.met === 1 && mine[0].reflection === 'two', JSON.stringify(mine));
ok('a future finish time is capped', new Date(mine[0].finishedAt) <= new Date(Date.now() + 5000));
await rejects('another student cannot take over an attempt id', rpc(ben, 'submit_attempt', { p_attempt: attempt }), /another account/);
ok('practice attempts are private, even from the instructor', (await as(prof, (tx) => tx.query('select * from public.attempts'))).rows.length === 0);
await rejects('no direct attempt update', as(ana, (tx) => tx.query(`update public.attempts set log = '{}'`)), /permission denied/);

// Sync
const push = (u, v, base) => rpc(u, 'push_user_data', { p_key: 'flashcards', p_value: { v }, p_base: base });
ok('first save', (await push(ana, 1, 0)).revision === 1);
ok('second save', (await push(ana, 2, 1)).revision === 2);
const clash = await push(ana, 'old', 1);
ok('a stale save returns the current copy', clash.saved === false && clash.revision === 2 && clash.value.v === 2, JSON.stringify(clash));
ok('saved data is private', (await rpc(ben, 'pull_user_data', { p_key: 'flashcards' })) === null);

// ---------- Phase 24: content ----------
const note = randomUUID();
const save = (u, v, base, sources = ['OpenStax A&P 2e']) => rpc(u, 'save_content', { p_id: note, p_kind: 'note', p_title: 'Liver', p_body: { v }, p_sources: JSON.stringify(sources), p_base: base });
const review = (u, v, approve = true, comment = '') => rpc(u, 'review_content', { p_id: note, p_version: v, p_approve: approve, p_comment: comment });
const published = async (u) => rpc(u, 'published_content');
await rejects('a student cannot write content', save(ana, 1, 0), /approved instructor/);
await save(prof, 1, 0, []);
await rejects('content cannot be read from the table', as(prof, (tx) => tx.query('select * from public.content')), /permission denied/);
await rejects('published versions cannot be read from the table', as(ana, (tx) => tx.query('select * from public.content_versions')), /permission denied/);
await rejects('another instructor cannot edit it', save(rival, 'x', 1), /Only the author/);
await rejects('another instructor cannot open a draft', rpc(rival, 'get_content', { p_id: note }), /not found/);
await rejects('review needs a source', rpc(prof, 'submit_for_review', { p_id: note, p_version: 1 }), /at least one source/);
await save(prof, 2, 1);
await rejects('a stale window cannot overwrite', save(prof, 'old', 1), /another window/);
await rejects('a draft cannot be approved', review(rival, 2), /not waiting/);
await rpc(prof, 'submit_for_review', { p_id: note, p_version: 2 });
ok('it is in the other instructor\'s queue, not the author\'s', (await rpc(rival, 'review_queue')).length === 1 && (await rpc(prof, 'review_queue')).length === 0);
await rejects('the author cannot approve their own work', review(prof, 2), /Someone else/);
await rejects('a student cannot approve', review(ana, 2), /approved instructor/);
await rejects('sending back needs a comment', review(rival, 2, false), /what needs to change/);
await rejects('a version the reviewer did not read cannot be approved', review(rival, 1), /changed this/);
await review(rival, 2, false, 'Fix the pearl');
ok('sent back as a draft with the comment', (await rpc(prof, 'get_content', { p_id: note })).reviewComment === 'Fix the pearl' && (await published(ana)).length === 0);
await save(prof, 3, 2);
await rpc(prof, 'submit_for_review', { p_id: note, p_version: 3 });
await rpc(rival, 'update_profile', { p_full_name: 'Other Prof', p_student_number: '', p_licence_no: '0123' });
await review(rival, 3);
const pub = (await published(ana))[0];
ok('published with the reviewer, licence, date and source', pub.body.v === 3 && pub.reviewedBy === 'Other Prof, PRC licence 0123' && /^\d{4}-\d\d-\d\d$/.test(pub.reviewedOn) && pub.sources.length === 1, JSON.stringify(pub));
await save(prof, 4, 3);
ok('editing starts a new draft; students keep the reviewed version', (await published(ana))[0].body.v === 3 && (await rpc(prof, 'get_content', { p_id: note })).status === 'draft');
const quizId = randomUUID();
const quizBody = { items: [{ id: 'q1', stem: 'S', options: ['a', 'b'], correct: [1], rationale: 'because' }] };
await rpc(prof, 'save_content', { p_id: quizId, p_kind: 'quiz', p_title: 'Quiz', p_body: quizBody, p_sources: JSON.stringify(['x']), p_base: 0 });
await rpc(prof, 'submit_for_review', { p_id: quizId, p_version: 1 });
await rpc(rival, 'review_content', { p_id: quizId, p_version: 1, p_approve: true, p_comment: '' });
ok('a published quiz and its answers never appear in the student list', (await published(ana)).every((c) => c.kind !== 'quiz'));
await rejects('a student cannot open the quiz', rpc(ana, 'get_content', { p_id: quizId }), /approved instructor/);
await rejects('another instructor cannot unpublish', rpc(rival, 'unpublish_content', { p_id: note }), /not found/);
await rpc(dean, 'unpublish_content', { p_id: note });
ok('an admin can unpublish', (await published(ana)).length === 0);

// ---------- Phase 26: written work of a practice attempt ----------
const practice = { id: randomUUID(), kind: 'case', contentId: 'respiratory-distress', finishedAt: new Date().toISOString(), elapsedSeconds: 5, log: { actions: [] }, written: { plans: [{ goal: 'A' }] } };
await rpc(ana, 'submit_attempt', { p_attempt: practice });
await rpc(ana, 'submit_attempt', { p_attempt: { ...practice, written: { plans: [{ goal: 'B' }] } } });
ok('care plans go up with the attempt, and the latest version counts', (await rpc(ana, 'my_attempts')).find((a) => a.id === practice.id).written.plans[0].goal === 'B');
await rejects('written work has a size limit', rpc(ana, 'submit_attempt', { p_attempt: { ...practice, written: { x: 'y'.repeat(120000) } } }), /too large/);
await rejects('written work is an object', rpc(ana, 'submit_attempt', { p_attempt: { ...practice, written: [1] } }), /check constraint/);

// ---------- Phase 25: assignments ----------
await rpc(ben, 'join_class', { p_code: (await rpc(prof, 'my_classes'))[0].joinCode });
const quiz = randomUUID();
const items = [
  { id: 'q1', kind: 'single', stem: 'One', options: ['a', 'b', 'c', 'd'], correct: [2], rationale: 'SECRET-WHY', reference: 'R', npArea: 'NP1' },
  { id: 'q2', kind: 'multiple', stem: 'Two', options: ['a', 'b', 'c', 'd'], correct: [0, 3], rationale: 'SECRET-WHY', reference: 'R', npArea: 'NP1' },
  { id: 'q3', kind: 'truefalse', stem: 'Three', options: ['True', 'False'], correct: [1], rationale: 'SECRET-WHY', reference: 'R', npArea: 'NP3' },
];
await rpc(prof, 'save_content', { p_id: quiz, p_kind: 'quiz', p_title: 'Quiz 1', p_body: { items }, p_sources: '[]', p_base: 0 });
await rejects('a student cannot list what can be assigned', rpc(ana, 'assignable'), /approved instructor/);
ok('an instructor can assign their own draft quiz', (await rpc(prof, 'assignable')).some((c) => c.id === quiz && c.mine && !c.reviewed));
ok('but not see the draft of another', !(await rpc(rival, 'assignable')).some((c) => c.id === quiz));
const assign = (u, o) => rpc(u, 'assign_content', { p: { classId: cls, kind: 'quiz', contentId: quiz, title: 'Quiz 1', points: 30, ...o } });
await rejects('a student cannot assign', assign(ana, {}), /approved instructor/);
await rejects('only the class teacher can assign', assign(rival, {}), /do not teach/);
await rejects('showing answers after closing needs a closing date', assign(prof, { rationales: 'after_close' }), /check constraint/);
const inAnHour = new Date(Date.now() + 3600e3).toISOString();
const asg = await assign(prof, { maxAttempts: 2, closesAt: inAnHour, timeLimitMinutes: 30, rationales: 'after_close' });
const mineOf = async (u, id) => (await rpc(u, 'my_assignments')).find((a) => a.id === id);
ok('students of the class see the assignment', (await mineOf(ana, asg))?.maxAttempts === 2);
ok('others do not', (await rpc(dean, 'my_assignments')).length === 0);
await rejects('someone outside the class cannot start it', rpc(rival, 'start_assignment', { p_id: asg }), /not found/);
const paper = await rpc(ana, 'start_assignment', { p_id: asg });
ok('the paper has every question and no answers', paper.items.length === 3 && !/SECRET|correct|rationale/.test(JSON.stringify(paper)), JSON.stringify(paper));
ok('the server keeps the time', paper.secondsLeft > 1700 && paper.secondsLeft <= 1800);
const again = await rpc(ana, 'start_assignment', { p_id: asg });
ok('starting again continues the same paper', again.id === paper.id && JSON.stringify(again.items) === JSON.stringify(paper.items));
await rejects('the tables are closed to students', as(ana, (tx) => tx.query('select * from public.submissions')), /permission denied/);
await rejects('so is the key', as(ana, (tx) => tx.query('select snapshot from public.assignments')), /permission denied/);
const pick = (p, right) => Object.fromEntries(p.items.map((q) => {
  const key = items.find((i) => i.id === q.id);
  const texts = key.correct.map((c) => key.options[c]);
  return [q.id, q.options.map((o, i) => (texts.includes(o) === (right ? true : false) ? i : -1)).filter((i) => i >= 0)];
}));
const answers = pick(paper, true);
answers.q2 = answers.q2.slice(0, 1); // half of a several-answers question is not right
await rejects('another student cannot answer for them', rpc(ben, 'submit_quiz', { p_id: paper.id, p_answers: answers }), /not found/);
await rejects('nor open the attempt', rpc(ben, 'my_submission', { p_id: paper.id }), /not found/);
await rpc(ana, 'submit_quiz', { p_id: paper.id, p_answers: answers });
const seen = await rpc(ana, 'my_submission', { p_id: paper.id });
ok('graded by the server: 2 of 3 right', seen.right === 2 && seen.total === 3 && Number(seen.autoPoints) === 20, JSON.stringify(seen));
ok('answers stay hidden until it closes', seen.answersShown === false && !/SECRET/.test(JSON.stringify(seen)));
await rpc(ana, 'submit_quiz', { p_id: paper.id, p_answers: pick(paper, true) });
ok('a second hand-in changes nothing', (await rpc(ana, 'my_submission', { p_id: paper.id })).right === 2);
await rejects('answers cannot change after handing in', rpc(ana, 'save_answers', { p_id: paper.id, p_answers: {} }), /already finished/);

// The time runs out with the browser closed: the saved answers count, later ones do not.
const second = await rpc(ana, 'start_assignment', { p_id: asg });
await rpc(ana, 'save_answers', { p_id: second.id, p_answers: pick(second, true) });
await db.query(`update public.submissions set due_at = now() - interval '5 minutes' where id = $1`, [second.id]);
await rejects('no saving after the time', rpc(ana, 'save_answers', { p_id: second.id, p_answers: {} }), /time is over/);
await rpc(ana, 'submit_quiz', { p_id: second.id, p_answers: {} });
ok('late answers are ignored, saved ones are graded', (await rpc(ana, 'my_submission', { p_id: second.id })).right === 3);
await rejects('the attempt limit holds', rpc(ana, 'start_assignment', { p_id: asg }), /all your attempts/);
const bens = await rpc(ben, 'start_assignment', { p_id: asg });
await db.query(`update public.submissions set due_at = now() - interval '5 minutes' where id = $1`, [bens.id]);
let book = await rpc(prof, 'gradebook', { p_class: cls });
const cell = (name, id) => book.students.find((s) => s.fullName === name).cells[id];
ok('the gradebook keeps the best attempt', Number(cell('Ana Cruz', asg).score) === 30 && cell('Ana Cruz', asg).attempts === 2, JSON.stringify(book));
ok('an abandoned quiz is closed and counted', Number(cell('Ben Diaz', asg).score) === 0);
for (const [fn, args] of [['gradebook', { p_class: cls }], ['grading_queue', { p_class: cls, p_graded: false }], ['mastery', { p_class: cls }], ['class_assignments', { p_class: cls }], ['assignment_results', { p_id: asg }], ['delete_assignment', { p_id: asg }]]) {
  await rejects(`a student cannot call ${fn}`, rpc(ana, fn, args), /approved instructor/);
  await rejects(`another instructor cannot call ${fn}`, rpc(rival, fn, args), /do not teach|not found/);
}
const first = await rpc(prof, 'assignment_results', { p_id: asg });
ok('item analysis uses first attempts', first.attempts.length === 2 && first.attempts[0].result.right === 2 && first.items[0].correct[0] === 2);
const area = (await rpc(ana, 'mastery', { p_class: null })).reduce((m, r) => ({ ...m, [r.area]: [Number(r.right), Number(r.total)] }), {});
ok('mastery counts right answers per area', JSON.stringify(area) === '{"NP1":[3,4],"NP3":[2,2]}', JSON.stringify(area));
await rejects('closed means closed', (async () => {
  const shut = await assign(prof, { opensAt: new Date(Date.now() - 7200e3).toISOString(), closesAt: new Date(Date.now() - 3600e3).toISOString() });
  return rpc(ana, 'start_assignment', { p_id: shut });
})(), /is closed/);
ok('answers show after closing', await (async () => {
  await db.query(`update public.assignments set opens_at = now() - interval '2 hours', closes_at = now() - interval '1 second' where id = $1`, [asg]);
  const r = await rpc(ana, 'my_submission', { p_id: paper.id });
  return r.answersShown && r.items.length === 3 && r.items[0].rationale === 'SECRET-WHY' && r.items.every((i) => Array.isArray(i.chosen));
})());

// A case: graded from the log, with a written part for the instructor. The expected results come from the C# engine.
const runs = JSON.parse(fs.readFileSync(new URL('../tests/ClinSim.Tests/fixtures/case-grading.json', import.meta.url), 'utf8'));
let same = 0;
for (const run of runs) {
  const g = (await db.query('select private.grade_case($1, $2, $3) as g', [run.key, JSON.stringify(run.log), run.elapsed])).rows[0].g;
  const got = JSON.stringify([g.objectives.filter((o) => o.met).map((o) => o.id), [...g.critical].sort(), g.passed]);
  const want = JSON.stringify([run.met, [...run.critical].sort(), run.passed]);
  if (got === want) same++; else console.log(`  ${run.name}: server ${got}, app ${want}`);
}
ok(`server and app grade ${runs.length} runs of the built-in cases the same`, runs.length >= 30 && same === runs.length, `${same}`);
const rubric = [{ id: 'r1', text: 'Reflection', points: 10 }];
const caseAsg = await rpc(prof, 'assign_content', { p: { classId: cls, kind: 'case', title: 'Case', points: 50, rubric, snapshot: { caseId: 'x', key: runs[0].key } } });
const run1 = await rpc(ana, 'start_assignment', { p_id: caseAsg });
await rpc(ana, 'submit_case', { p_id: run1.id, p_log: JSON.stringify(runs[0].log), p_elapsed: runs[0].elapsed, p_written: { reflection: 'first' } });
await rpc(ana, 'submit_case', { p_id: run1.id, p_log: '[]', p_elapsed: 0, p_written: { reflection: 'better', charts: [{ focus: 'Pain' }] } });
const queue = await rpc(prof, 'grading_queue', { p_class: cls, p_graded: false });
ok('the written part waits for the instructor, with the latest text', queue.length === 1 && queue[0].written.reflection === 'better' && queue[0].result.total > 0, JSON.stringify(queue));
ok('the instructor sees the charting and what the student did', queue[0].written.charts[0].focus === 'Pain' && queue[0].log.length === runs[0].log.length && queue[0].caseId === 'x');
book = await rpc(prof, 'gradebook', { p_class: cls });
ok('the gradebook marks it as pending', cell('Ana Cruz', caseAsg).pending === true);
await rejects('points cannot be above the criterion', rpc(prof, 'grade_submission', { p_id: run1.id, p_scores: { r1: 11 }, p_comment: '' }), /must be 0 to 10/);
await rejects('another instructor cannot grade it', rpc(rival, 'grade_submission', { p_id: run1.id, p_scores: { r1: 5 }, p_comment: '' }), /not found/);
await rpc(prof, 'grade_submission', { p_id: run1.id, p_scores: { r1: 8 }, p_comment: 'Good insight' });
const graded = await rpc(ana, 'my_submission', { p_id: run1.id });
ok('the student sees the grade and the comment', graded.graded && Number(graded.writtenScore) === 8 && graded.comment === 'Good insight');
await rpc(ana, 'submit_case', { p_id: run1.id, p_log: '[]', p_elapsed: 0, p_written: { reflection: 'changed after grading' } });
ok('graded work cannot be changed', (await rpc(ana, 'my_submission', { p_id: run1.id })).written.reflection === 'better');
ok('the data export has assigned work', (await rpc(ana, 'export_my_data')).assignedWork.length === 3);

// ---------- 0005: fixes from the security review ----------
await rpc(prof, 'unpublish_content', { p_id: quizId });
await rpc(prof, 'submit_for_review', { p_id: quizId, p_version: 1 });
await rpc(rival, 'review_content', { p_id: quizId, p_version: 1, p_approve: true, p_comment: '' });
ok('unpublished content can be approved again unchanged', (await rpc(prof, 'get_content', { p_id: quizId })).status === 'published');
const ago = (ms) => new Date(Date.now() - ms).toISOString();
const early = await assign(prof, { maxAttempts: 2, opensAt: ago(7200e3), closesAt: inAnHour, rationales: 'after_close' });
const open1 = await rpc(ben, 'start_assignment', { p_id: early });
const change = (o) => rpc(prof, 'change_assignment', { p_id: early, p_opens: ago(7200e3), p_closes: inAnHour, p_attempts: 2, ...o });
await rejects('the closing date must be after the opening date', change({ p_closes: ago(9000e3) }), /after the opening/);
await rejects('answers after closing need a closing date', change({ p_closes: null }), /needs a closing date/);
await rejects('attempts have a range', change({ p_attempts: 0 }), /1 to 20/);
await change({ p_closes: ago(300e3) });
await rejects('closing early also ends the attempts in progress', rpc(ben, 'save_answers', { p_id: open1.id, p_answers: {} }), /time is over/);
await rpc(prof, 'gradebook', { p_class: cls }); // closes what ran out
await change({});
await rpc(prof, 'archive_class', { p_class: cls, p_archived: true });
await rejects('no new attempt in an archived class', rpc(ben, 'start_assignment', { p_id: early }), /archived/);
await rpc(prof, 'archive_class', { p_class: cls, p_archived: false });
const lateCase = await rpc(prof, 'assign_content', { p: { classId: cls, kind: 'case', title: 'Late', points: 50, rubric, closesAt: inAnHour, snapshot: { caseId: 'x', key: runs[0].key } } });
const lateRun = await rpc(ben, 'start_assignment', { p_id: lateCase });
const write = (reflection) => rpc(ben, 'submit_case', { p_id: lateRun.id, p_log: '[]', p_elapsed: 1, p_written: { reflection } });
const isLate = async () => (await rpc(ben, 'my_submission', { p_id: lateRun.id })).late;
await write('on time');
await db.query(`update public.assignments set opens_at = now() - interval '2 hours', closes_at = now() - interval '1 hour' where id = $1`, [lateCase]);
await write('on time');
ok('the same text sent again is not late', (await isLate()) === false);
await write('rewritten');
ok('written work changed after closing is late', (await isLate()) === true);
for (const [log, written] of [['[{"id":null}]', {}], ['[5]', {}], ['[]', { charts: null }], ['[]', { plans: [null] }]]) {
  const p = await db.query(`insert into public.submissions (assignment_id, student_id, attempt_no) values ($1, $2, 9) returning id`, [lateCase, ben]);
  await rejects(`malformed work is refused: ${log} ${JSON.stringify(written)}`, rpc(ben, 'submit_case', { p_id: p.rows[0].id, p_log: log, p_elapsed: 1, p_written: written }), /could not be read/);
  await db.query('delete from public.submissions where id = $1', [p.rows[0].id]);
}
const handedIn = async () => (await rpc(prof, 'class_assignments', { p_class: cls })).find((a) => a.id === lateCase).submitted;
const before = await handedIn();
await rpc(ben, 'leave_class', { p_class: cls });
ok('a student who left is not counted as handed in', before === 1 && (await handedIn()) === 0);
await rpc(dean, 'set_user_role', { p_user: prof, p_role: 'student' });
ok('an instructor whose role was taken away no longer sees students', (await visible(prof)) === 'Prof Reyes', await visible(prof));
await rpc(dean, 'set_user_role', { p_user: prof, p_role: 'instructor' });

// ---------- Privacy rights ----------
const exported = await rpc(ana, 'export_my_data');
ok('export has the profile, class, attempt and decks', exported.profile.full_name === 'Ana Cruz' && exported.classesJoined.length === 1 && exported.attempts.length === 2 && exported.savedData.length === 1);
await rejects('an instructor with classes cannot delete the account', rpc(prof, 'delete_my_account'), /still have classes/);
await rejects('the only admin cannot delete the account', rpc(dean, 'delete_my_account'), /only admin/);
await rpc(ana, 'delete_my_account');
const left = await db.query(`select (select count(*) from public.profiles where id = $1) + (select count(*) from public.attempts where user_id = $1)
  + (select count(*) from public.user_data where user_id = $1) + (select count(*) from public.enrolments where student_id = $1) as n`, [ana]);
ok('deleting an account removes everything', Number(left.rows[0].n) === 0);
await db.query(`update public.classes set archived_at = now() - interval '2 years' where id = $1`, [cls]);
ok('retention removes long-archived classes', (await rpc(dean, 'purge_old_data')).classes === 1);

console.log(`\n${passed} passed, ${failed} failed`);
process.exit(failed ? 1 : 0);
