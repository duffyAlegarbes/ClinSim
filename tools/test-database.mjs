#!/usr/bin/env node
// Runs supabase/migrations on a real Postgres (PGlite, in memory) and checks the security rules:
//   node tools/test-database.mjs
import { createDb } from './lib/local-supabase.mjs';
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

// ---------- Privacy rights ----------
const exported = await rpc(ana, 'export_my_data');
ok('export has the profile, class, attempt and decks', exported.profile.full_name === 'Ana Cruz' && exported.classesJoined.length === 1 && exported.attempts.length === 1 && exported.savedData.length === 1);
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
