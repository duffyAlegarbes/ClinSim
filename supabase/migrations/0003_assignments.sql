-- ClinSim Phase 25: assignments, grading, gradebook and analytics.
--
--  * An assignment keeps its own copy of the content (snapshot), so later edits never change what students were graded on.
--  * Students get quiz questions without the answers. Only the server compares answers with the key.
--  * A case runs on the student's device. The server checks the uploaded action log against the case's objectives and
--    critical actions again; it cannot prove that the log itself is honest.
--  * The instructor grades the written part. Students see a grade when the instructor saves it.

create table public.assignments (
  id uuid primary key default gen_random_uuid(),
  class_id uuid not null references public.classes (id) on delete cascade,
  content_id uuid references public.content (id) on delete set null,
  kind text not null check (kind in ('case', 'quiz')),
  title text not null check (char_length(title) between 1 and 200),
  instructions text not null default '' check (char_length(instructions) <= 4000),
  -- quiz: {items: [...]} with the key. case: {caseId, body (an instructor's case), key: {objectives, critical, checks, continuous, labels}}.
  snapshot jsonb not null,
  reviewed boolean not null default false,
  opens_at timestamptz not null default now(),
  closes_at timestamptz,
  time_limit_minutes int check (time_limit_minutes between 1 and 600),
  max_attempts int not null default 1 check (max_attempts between 1 and 20),
  shuffle boolean not null default true,
  rationales text not null default 'after_submit' check (rationales in ('after_submit', 'after_close')),
  points numeric not null default 100 check (points between 0 and 1000),
  -- The written part: [{id, text, points}]. Empty: graded automatically only.
  rubric jsonb not null default '[]' check (jsonb_typeof(rubric) = 'array'),
  created_at timestamptz not null default now(),
  check (closes_at is null or closes_at > opens_at),
  check (rationales <> 'after_close' or closes_at is not null)
);
create index assignments_class on public.assignments (class_id, created_at desc);

create table public.submissions (
  id uuid primary key default gen_random_uuid(),
  assignment_id uuid not null references public.assignments (id) on delete cascade,
  student_id uuid not null references public.profiles (id) on delete cascade,
  attempt_no int not null,
  started_at timestamptz not null default now(),
  due_at timestamptz,
  submitted_at timestamptz,
  late boolean not null default false,
  -- quiz: the order shown, [{i: question, o: [option order]}], so a reload shows the same paper.
  item_order jsonb,
  answers jsonb not null default '{}',
  log jsonb,
  result jsonb,
  auto_score numeric check (auto_score between 0 and 1),
  written jsonb not null default '{}',
  written_scores jsonb,
  written_score numeric,
  comment text not null default '',
  graded_by uuid references public.profiles (id) on delete set null,
  graded_at timestamptz,
  unique (assignment_id, student_id, attempt_no)
);
create unique index submissions_open on public.submissions (assignment_id, student_id) where submitted_at is null;
create index submissions_student on public.submissions (student_id);

alter table public.assignments enable row level security;
alter table public.submissions enable row level security;
-- No policies and no grants: the functions below are the only way in.
revoke all on public.assignments, public.submissions from anon, authenticated;

-- ---------- helpers ----------

create function private.require_assignment(p_id uuid) returns public.assignments
language plpgsql stable security definer set search_path = '' as $$
declare a public.assignments;
begin
  perform private.require_instructor();
  select * into a from public.assignments where id = p_id;
  if a.id is null or not private.teaches(a.class_id) then raise exception 'This assignment was not found.'; end if;
  return a;
end $$;

create function private.rubric_points(p_rubric jsonb) returns numeric
language sql immutable set search_path = '' as
$$ select coalesce(sum((r ->> 'points')::numeric), 0) from jsonb_array_elements(p_rubric) r $$;

create function private.sorted_ints(p jsonb) returns int[]
language sql immutable set search_path = '' as
$$ select coalesce(array_agg(distinct x::int order by x::int), '{}') from jsonb_array_elements_text(case when jsonb_typeof(p) = 'array' then p else '[]'::jsonb end) x $$;

-- Grades a quiz from the answers saved on the server. All-or-nothing per question, also for several right answers.
create function private.finish_quiz(p_submission uuid, p_late boolean) returns void
language plpgsql security definer set search_path = '' as $$
declare s public.submissions; a public.assignments; v_items jsonb := '[]'; e jsonb; q jsonb; v_chosen int[]; v_right boolean; n_right int := 0; n int := 0;
begin
  select * into s from public.submissions where id = p_submission for update;
  if s.id is null or s.submitted_at is not null then return; end if;
  select * into a from public.assignments where id = s.assignment_id;
  for e in select x from jsonb_array_elements(s.item_order) with ordinality t(x, k) order by k loop
    q := a.snapshot -> 'items' -> (e ->> 'i')::int;
    -- Answers are positions in the shuffled options: turn them back into the author's order.
    select coalesce(array_agg(distinct (e -> 'o' ->> d)::int), '{}') into v_chosen
    from unnest(private.sorted_ints(s.answers -> (q ->> 'id'))) d where d >= 0 and d < jsonb_array_length(e -> 'o');
    select array_agg(c order by c) into v_chosen from unnest(v_chosen) c;
    v_right := coalesce(v_chosen, '{}') = private.sorted_ints(q -> 'correct');
    n := n + 1;
    if v_right then n_right := n_right + 1; end if;
    v_items := v_items || jsonb_build_object('id', q ->> 'id', 'chosen', to_jsonb(coalesce(v_chosen, '{}')), 'right', v_right);
  end loop;
  update public.submissions set submitted_at = now(), late = p_late, result = jsonb_build_object('items', v_items, 'right', n_right, 'total', n),
    auto_score = case when n = 0 then 0 else round(n_right::numeric / n, 6) end where id = s.id;
end $$;

-- A quiz whose time ran out (browser closed) is graded with what was saved.
create function private.close_expired(p_assignment uuid, p_student uuid) returns void
language plpgsql security definer set search_path = '' as $$
declare v uuid;
begin
  for v in select s.id from public.submissions s join public.assignments a on a.id = s.assignment_id
    where s.submitted_at is null and a.kind = 'quiz' and s.due_at < now() - interval '1 minute'
      and (p_assignment is null or s.assignment_id = p_assignment) and (p_student is null or s.student_id = p_student)
  loop perform private.finish_quiz(v, false); end loop;
end $$;

-- The same rules as Services/CaseScorer.cs and the engine's critical actions (tests compare the two).
create function private.grade_case(p_key jsonb, p_log jsonb, p_elapsed int) returns jsonb
language plpgsql immutable set search_path = '' as $$
declare o jsonb; c jsonb; ev text; v_met boolean; v_anchor int; v_anchor_s int; v_within int;
  v_objectives jsonb := '[]'; v_critical jsonb := '[]'; n_met int := 0; n int := 0; v_fail boolean;
begin
  for o in select * from jsonb_array_elements(coalesce(p_key -> 'objectives', '[]')) loop
    v_within := (o ->> 'withinSeconds')::int;
    v_anchor := 0; v_anchor_s := 0;
    v_met := jsonb_array_length(coalesce(o -> 'evidence', '[]')) > 0;
    if jsonb_array_length(coalesce(o -> 'afterAny', '[]')) > 0 then
      select k, (x ->> 'seconds')::int into v_anchor, v_anchor_s from jsonb_array_elements(p_log) with ordinality t(x, k)
      where (o -> 'afterAny') ? (x ->> 'id') and (x ->> 'correct')::boolean order by k limit 1;
      if v_anchor is null then v_met := false; end if;
    end if;
    if v_met then
      for ev in select * from jsonb_array_elements_text(o -> 'evidence') loop
        if not exists (select 1 from jsonb_array_elements(p_log) with ordinality t(x, k)
          where k > v_anchor and x ->> 'id' = ev and (x ->> 'correct')::boolean
            and (v_within is null or (x ->> 'seconds')::int - v_anchor_s <= v_within)) then v_met := false; end if;
      end loop;
    end if;
    n := n + 1;
    if v_met then n_met := n_met + 1; end if;
    v_objectives := v_objectives || jsonb_build_object('id', o ->> 'id', 'met', v_met);
  end loop;

  for c in select * from jsonb_array_elements(coalesce(p_key -> 'critical', '[]')) loop
    v_within := (c ->> 'withinSeconds')::int;
    if c ->> 'kind' = 'must-not' then
      v_fail := exists (select 1 from jsonb_array_elements(p_log) x where (c -> 'actions') ? (x ->> 'id')
        -- a wrong drug, dose, route or patient was stopped before it was given
        and not exists (select 1 from jsonb_array_elements_text(coalesce(x -> 'wrong', '[]')) w where coalesce(p_key -> 'checks', '[]') ? ((x ->> 'id') || ':' || w)));
    else
      v_fail := not exists (select 1 from jsonb_array_elements(p_log) x where (c -> 'actions') ? (x ->> 'id')
        and (v_within is null or (x ->> 'seconds')::int <= v_within)
        -- done right, or switched on (a device, an infusion) with a mistake that did not stop it
        and ((x ->> 'correct')::boolean or (coalesce(p_key -> 'continuous', '[]') ? (x ->> 'id')
          and not exists (select 1 from jsonb_array_elements_text(coalesce(x -> 'wrong', '[]')) w where coalesce(p_key -> 'checks', '[]') ? ((x ->> 'id') || ':' || w)))))
        and (v_within is null or p_elapsed > v_within);
    end if;
    if v_fail then v_critical := v_critical || to_jsonb(c ->> 'id'); end if;
  end loop;
  -- A wrong answer in a safety check fails the case too.
  v_critical := v_critical || coalesce((select jsonb_agg(distinct (x ->> 'id') || ':' || w)
    from jsonb_array_elements(p_log) x, jsonb_array_elements_text(coalesce(x -> 'wrong', '[]')) w
    where coalesce(p_key -> 'checks', '[]') ? ((x ->> 'id') || ':' || w)), '[]'::jsonb);

  return jsonb_build_object('objectives', v_objectives, 'critical', v_critical, 'right', n_met, 'total', n,
    'passed', n > 0 and jsonb_array_length(v_critical) = 0 and n_met >= ceil(n * 0.7));
end $$;

create function private.shows_answers(a public.assignments, s public.submissions) returns boolean
language sql stable set search_path = '' as
$$ select s.submitted_at is not null and (a.rationales = 'after_submit' or a.closes_at < now()) $$;

-- ---------- instructor ----------

-- What the caller can assign: their own cases and quizzes, and everyone's reviewed ones. No quiz text is sent.
create function public.assignable() returns jsonb
language plpgsql stable security definer set search_path = '' as $$
declare v uuid := private.require_instructor();
begin
  return coalesce((select jsonb_agg(jsonb_build_object('id', c.id, 'kind', c.kind, 'title', c.title, 'mine', c.owner_id is not distinct from v,
      'reviewed', c.published_version is not null and (c.owner_id is distinct from v or c.published_version = c.version)) order by c.title)
    from public.content c where c.kind in ('case', 'quiz') and (c.owner_id = v or c.published_version is not null)), '[]'::jsonb);
end $$;

create function public.assign_content(p jsonb) returns uuid
language plpgsql security definer set search_path = '' as $$
declare v uuid; c public.content; v_snapshot jsonb; v_reviewed boolean := false; v_id uuid; r jsonb; v_title text := trim(coalesce(p ->> 'title', ''));
begin
  v := private.require_class((p ->> 'classId')::uuid);
  if v_title = '' then raise exception 'Give the assignment a title.'; end if;
  if p ->> 'contentId' is not null then
    select * into c from public.content where id = (p ->> 'contentId')::uuid;
    if c.id is null or (c.owner_id is distinct from v and c.published_version is null) then raise exception 'This content was not found.'; end if;
    if c.kind <> p ->> 'kind' then raise exception 'This content cannot be assigned.'; end if;
    v_reviewed := c.published_version is not null and (c.owner_id is distinct from v or c.published_version = c.version);
  end if;
  if p ->> 'kind' = 'quiz' then
    if c.id is null then raise exception 'Choose a quiz.'; end if;
    if v_reviewed then select body into v_snapshot from public.content_versions where content_id = c.id and version = c.published_version;
    else v_snapshot := c.body; end if;
    if jsonb_array_length(coalesce(v_snapshot -> 'items', '[]')) = 0 then raise exception 'This quiz has no questions yet.'; end if;
    if exists (select 1 from jsonb_array_elements(v_snapshot -> 'items') q
        where jsonb_array_length(coalesce(q -> 'correct', '[]')) = 0 or jsonb_array_length(coalesce(q -> 'options', '[]')) < 2) then
      raise exception 'Every question needs its options and a right answer.'; end if;
  else
    v_snapshot := p -> 'snapshot';
    if v_snapshot is null or jsonb_array_length(coalesce(v_snapshot -> 'key' -> 'objectives', '[]')) = 0 then raise exception 'This case has no objectives to grade.'; end if;
    if octet_length(v_snapshot::text) > 1000000 then raise exception 'This case is too large.'; end if;
  end if;
  for r in select * from jsonb_array_elements(coalesce(p -> 'rubric', '[]')) loop
    if trim(coalesce(r ->> 'text', '')) = '' or trim(coalesce(r ->> 'id', '')) = '' or coalesce((r ->> 'points')::numeric, 0) <= 0 then
      raise exception 'Every grading criterion needs a text and points.'; end if;
  end loop;
  insert into public.assignments (class_id, content_id, kind, title, instructions, snapshot, reviewed, opens_at, closes_at, time_limit_minutes,
      max_attempts, shuffle, rationales, points, rubric)
  values ((p ->> 'classId')::uuid, c.id, p ->> 'kind', left(v_title, 200), left(coalesce(p ->> 'instructions', ''), 4000), v_snapshot, v_reviewed,
      coalesce((p ->> 'opensAt')::timestamptz, now()), (p ->> 'closesAt')::timestamptz, (p ->> 'timeLimitMinutes')::int,
      coalesce((p ->> 'maxAttempts')::int, 1), coalesce((p ->> 'shuffle')::boolean, true), coalesce(p ->> 'rationales', 'after_submit'),
      coalesce((p ->> 'points')::numeric, 100), coalesce(p -> 'rubric', '[]'))
  returning id into v_id;
  return v_id;
end $$;

create function public.class_assignments(p_class uuid) returns jsonb
language plpgsql security definer set search_path = '' as $$
begin
  perform private.require_class(p_class);
  return coalesce((select jsonb_agg(jsonb_build_object('id', a.id, 'title', a.title, 'kind', a.kind, 'reviewed', a.reviewed, 'opensAt', a.opens_at,
      'closesAt', a.closes_at, 'timeLimitMinutes', a.time_limit_minutes, 'maxAttempts', a.max_attempts, 'points', a.points,
      'writtenPoints', private.rubric_points(a.rubric),
      'submitted', (select count(distinct s.student_id) from public.submissions s where s.assignment_id = a.id and s.submitted_at is not null),
      'toGrade', (select count(*) from public.submissions s where s.assignment_id = a.id and s.submitted_at is not null and s.graded_at is null and jsonb_array_length(a.rubric) > 0))
      order by a.created_at desc) from public.assignments a where a.class_id = p_class), '[]'::jsonb);
end $$;

-- Dates and attempts can change after assigning. The questions and points cannot, so every student gets the same.
create function public.change_assignment(p_id uuid, p_opens timestamptz, p_closes timestamptz, p_attempts int) returns void
language plpgsql security definer set search_path = '' as $$
begin
  perform private.require_assignment(p_id);
  update public.assignments set opens_at = p_opens, closes_at = p_closes, max_attempts = p_attempts where id = p_id;
end $$;

create function public.delete_assignment(p_id uuid) returns void
language plpgsql security definer set search_path = '' as $$
begin
  perform private.require_assignment(p_id);
  delete from public.assignments where id = p_id;
end $$;

-- Written work that waits for a grade (or, with p_graded, work already graded, to correct a grade).
create function public.grading_queue(p_class uuid, p_graded boolean) returns jsonb
language plpgsql security definer set search_path = '' as $$
begin
  perform private.require_class(p_class);
  return coalesce((select jsonb_agg(jsonb_build_object('id', s.id, 'assignment', a.title, 'kind', a.kind, 'student', p.full_name, 'attemptNo', s.attempt_no,
      'submittedAt', s.submitted_at, 'late', s.late, 'written', s.written, 'rubric', a.rubric, 'scores', s.written_scores, 'comment', s.comment,
      'autoScore', s.auto_score, 'points', a.points, 'result', s.result, 'graded', s.graded_at is not null) order by s.submitted_at)
    from public.submissions s join public.assignments a on a.id = s.assignment_id join public.profiles p on p.id = s.student_id
    where a.class_id = p_class and s.submitted_at is not null and jsonb_array_length(a.rubric) > 0 and (s.graded_at is not null) = p_graded), '[]'::jsonb);
end $$;

create function public.grade_submission(p_id uuid, p_scores jsonb, p_comment text) returns void
language plpgsql security definer set search_path = '' as $$
declare v uuid := private.require_instructor(); s public.submissions; a public.assignments; r jsonb; v_total numeric := 0; x numeric;
begin
  select * into s from public.submissions where id = p_id for update;
  if s.id is null then raise exception 'This work was not found.'; end if;
  a := private.require_assignment(s.assignment_id);
  if s.submitted_at is null then raise exception 'The student has not finished yet.'; end if;
  for r in select * from jsonb_array_elements(a.rubric) loop
    x := (p_scores ->> (r ->> 'id'))::numeric;
    if x is null then raise exception 'Give points for: %', r ->> 'text'; end if;
    if x < 0 or x > (r ->> 'points')::numeric then raise exception 'Points for "%" must be 0 to %.', r ->> 'text', r ->> 'points'; end if;
    v_total := v_total + x;
  end loop;
  update public.submissions set written_scores = p_scores, written_score = v_total, comment = left(coalesce(p_comment, ''), 4000),
    graded_by = v, graded_at = now() where id = p_id;
end $$;

-- One row per student, one cell per assignment: their best finished attempt.
create function public.gradebook(p_class uuid) returns jsonb
language plpgsql security definer set search_path = '' as $$
begin
  perform private.require_class(p_class);
  perform private.close_expired(a.id, null) from public.assignments a where a.class_id = p_class;
  return jsonb_build_object(
    'assignments', coalesce((select jsonb_agg(jsonb_build_object('id', a.id, 'title', a.title, 'kind', a.kind, 'points', a.points,
        'writtenPoints', private.rubric_points(a.rubric)) order by a.created_at) from public.assignments a where a.class_id = p_class), '[]'::jsonb),
    'students', coalesce((select jsonb_agg(jsonb_build_object('id', p.id, 'fullName', p.full_name, 'studentNumber', p.student_number,
        'cells', coalesce((select jsonb_object_agg(b.assignment_id, b.cell) from (
            select distinct on (s.assignment_id) s.assignment_id, jsonb_build_object('score', round(s.auto_score * a.points, 2) + coalesce(s.written_score, 0),
              'pending', jsonb_array_length(a.rubric) > 0 and s.graded_at is null, 'late', s.late, 'attempts', count(*) over (partition by s.assignment_id)) as cell
            from public.submissions s join public.assignments a on a.id = s.assignment_id
            where a.class_id = p_class and s.student_id = p.id and s.submitted_at is not null
            order by s.assignment_id, round(s.auto_score * a.points, 2) + coalesce(s.written_score, 0) desc, s.attempt_no) b), '{}'::jsonb)) order by p.full_name, p.id)
      from public.enrolments e join public.profiles p on p.id = e.student_id where e.class_id = p_class), '[]'::jsonb));
end $$;

-- First attempts only: later ones are made after seeing the questions. The app does the arithmetic.
create function public.assignment_results(p_id uuid) returns jsonb
language plpgsql security definer set search_path = '' as $$
declare a public.assignments := private.require_assignment(p_id);
begin
  perform private.close_expired(a.id, null);
  return jsonb_build_object('title', a.title, 'kind', a.kind, 'items', a.snapshot -> 'items', 'key', a.snapshot -> 'key',
    'attempts', coalesce((select jsonb_agg(jsonb_build_object('student', p.full_name, 'score', s.auto_score, 'result', s.result, 'log', s.log) order by p.full_name)
      from public.submissions s join public.profiles p on p.id = s.student_id
      where s.assignment_id = a.id and s.attempt_no = 1 and s.submitted_at is not null), '[]'::jsonb));
end $$;

-- Right answers per PNLE area and day. p_class null: the caller's own.
create function public.mastery(p_class uuid) returns jsonb
language plpgsql stable security definer set search_path = '' as $$
declare v uuid := private.require_user();
begin
  if p_class is not null then perform private.require_class(p_class); end if;
  return coalesce((select jsonb_agg(to_jsonb(m) order by m."student", m."area", m."day") from (
    select p.full_name as "student", s.student_id as "studentId", q ->> 'npArea' as "area", to_char(s.submitted_at, 'YYYY-MM-DD') as "day",
      count(*) filter (where (r ->> 'right')::boolean) as "right", count(*) as "total"
    from public.submissions s join public.assignments a on a.id = s.assignment_id join public.profiles p on p.id = s.student_id,
      jsonb_array_elements(s.result -> 'items') r, jsonb_array_elements(a.snapshot -> 'items') q
    where a.kind = 'quiz' and s.submitted_at is not null and q ->> 'id' = r ->> 'id' and coalesce(q ->> 'npArea', '') <> ''
      and case when p_class is null then s.student_id = v
          else a.class_id = p_class and exists (select 1 from public.enrolments e where e.class_id = p_class and e.student_id = s.student_id) end
    group by 1, 2, 3, 4) m), '[]'::jsonb);
end $$;

-- ---------- student ----------

create function public.my_assignments() returns jsonb
language plpgsql security definer set search_path = '' as $$
declare v uuid := private.require_user();
begin
  perform private.close_expired(null, v);
  return coalesce((select jsonb_agg(jsonb_build_object('id', a.id, 'title', a.title, 'kind', a.kind, 'className', c.name, 'instructions', a.instructions,
      'reviewed', a.reviewed, 'opensAt', a.opens_at, 'closesAt', a.closes_at, 'timeLimitMinutes', a.time_limit_minutes, 'maxAttempts', a.max_attempts,
      'points', a.points, 'writtenPoints', private.rubric_points(a.rubric), 'caseId', a.snapshot ->> 'caseId',
      'open', exists (select 1 from public.submissions s where s.assignment_id = a.id and s.student_id = v and s.submitted_at is null),
      'attempts', coalesce((select jsonb_agg(jsonb_build_object('id', s.id, 'attemptNo', s.attempt_no, 'submittedAt', s.submitted_at, 'late', s.late,
          'autoPoints', round(s.auto_score * a.points, 2), 'writtenScore', s.written_score, 'pending', jsonb_array_length(a.rubric) > 0 and s.graded_at is null)
          order by s.attempt_no) from public.submissions s where s.assignment_id = a.id and s.student_id = v and s.submitted_at is not null), '[]'::jsonb))
      order by a.closes_at nulls last, a.created_at)
    from public.assignments a join public.classes c on c.id = a.class_id join public.enrolments e on e.class_id = c.id and e.student_id = v
    where c.archived_at is null and a.opens_at <= now()), '[]'::jsonb);
end $$;

-- Starts an attempt, or continues the one that is open.
create function public.start_assignment(p_id uuid) returns jsonb
language plpgsql security definer set search_path = '' as $$
declare v uuid := private.require_user(); a public.assignments; s public.submissions; v_used int; v_order jsonb;
begin
  select x.* into a from public.assignments x join public.enrolments e on e.class_id = x.class_id and e.student_id = v where x.id = p_id;
  if a.id is null then raise exception 'This assignment was not found.'; end if;
  if a.opens_at > now() then raise exception 'This assignment is not open yet.'; end if;
  perform private.close_expired(a.id, v);
  select * into s from public.submissions where assignment_id = a.id and student_id = v and submitted_at is null;
  if s.id is null then
    if a.closes_at < now() then raise exception 'This assignment is closed.'; end if;
    select count(*) into v_used from public.submissions where assignment_id = a.id and student_id = v;
    if v_used >= a.max_attempts then raise exception 'You have used all your attempts.'; end if;
    if a.kind = 'quiz' then
      select jsonb_agg(jsonb_build_object('i', k - 1, 'o', (
          select jsonb_agg(o order by case when a.shuffle and q ->> 'kind' <> 'truefalse' then random() else o end)
          from generate_series(0, jsonb_array_length(q -> 'options') - 1) o)) order by case when a.shuffle then random() else k end)
      into v_order from jsonb_array_elements(a.snapshot -> 'items') with ordinality t(q, k);
    end if;
    insert into public.submissions (assignment_id, student_id, attempt_no, due_at, item_order)
    values (a.id, v, v_used + 1, case when a.kind = 'quiz' then least(a.closes_at, now() + make_interval(mins => a.time_limit_minutes)) end, v_order)
    returning * into s;
  end if;
  return jsonb_build_object('id', s.id, 'attemptNo', s.attempt_no, 'kind', a.kind, 'title', a.title, 'instructions', a.instructions,
    'secondsLeft', case when s.due_at is not null then greatest(0, floor(extract(epoch from s.due_at - now())))::int end,
    'answers', s.answers, 'rubric', a.rubric,
    'caseId', a.snapshot ->> 'caseId', 'caseBody', a.snapshot -> 'body',
    'items', case when a.kind = 'quiz' then (select jsonb_agg(jsonb_build_object('id', q ->> 'id', 'kind', q ->> 'kind', 'stem', q ->> 'stem',
        'options', (select jsonb_agg(q -> 'options' -> x::int order by n) from jsonb_array_elements_text(e -> 'o') with ordinality z(x, n))) order by k)
      from (select e, k, a.snapshot -> 'items' -> (e ->> 'i')::int as q from jsonb_array_elements(s.item_order) with ordinality t(e, k)) y) end);
end $$;

create function private.open_submission(p_id uuid) returns public.submissions
language plpgsql security definer set search_path = '' as $$
declare v uuid := private.require_user(); s public.submissions;
begin
  select * into s from public.submissions where id = p_id and student_id = v for update;
  if s.id is null then raise exception 'This attempt was not found.'; end if;
  return s;
end $$;

-- Saved while the student works, so a closed browser or a lost connection costs nothing.
create function public.save_answers(p_id uuid, p_answers jsonb) returns void
language plpgsql security definer set search_path = '' as $$
declare s public.submissions := private.open_submission(p_id);
begin
  if s.submitted_at is not null then raise exception 'This attempt is already finished.'; end if;
  if jsonb_typeof(p_answers) <> 'object' or octet_length(p_answers::text) > 100000 then raise exception 'The answers could not be read.'; end if;
  if s.due_at < now() - interval '1 minute' then raise exception 'The time is over. Your saved answers were handed in.'; end if;
  update public.submissions set answers = p_answers where id = p_id;
end $$;

create function public.submit_quiz(p_id uuid, p_answers jsonb) returns void
language plpgsql security definer set search_path = '' as $$
declare s public.submissions := private.open_submission(p_id);
begin
  if s.item_order is null then raise exception 'This is not a quiz.'; end if;
  if s.submitted_at is not null then return; end if; -- a repeated click, or the time ran out
  if s.due_at is null or s.due_at >= now() - interval '1 minute' then perform public.save_answers(p_id, p_answers); end if;
  perform private.finish_quiz(p_id, false);
end $$;

-- A finished case. Sent again, it only updates the written part, until that is graded.
create function public.submit_case(p_id uuid, p_log jsonb, p_elapsed int, p_written jsonb) returns void
language plpgsql security definer set search_path = '' as $$
declare s public.submissions := private.open_submission(p_id); a public.assignments; r jsonb;
begin
  select * into a from public.assignments where id = s.assignment_id;
  if a.kind <> 'case' then raise exception 'This is not a case.'; end if;
  if jsonb_typeof(p_written) <> 'object' or octet_length(p_written::text) > 100000 or octet_length(p_log::text) > 300000 then raise exception 'This attempt is too large.'; end if;
  if s.submitted_at is not null then
    if s.graded_at is null then update public.submissions set written = p_written where id = p_id; end if;
    return;
  end if;
  if jsonb_typeof(p_log) <> 'array' then raise exception 'The attempt could not be read.'; end if;
  r := private.grade_case(a.snapshot -> 'key', p_log, p_elapsed);
  update public.submissions set submitted_at = now(), late = coalesce(a.closes_at < now() - interval '1 minute', false), log = p_log, written = p_written, result = r,
    auto_score = round((r ->> 'right')::numeric / greatest((r ->> 'total')::numeric, 1), 6) where id = p_id;
end $$;

-- A finished attempt for the student who made it: the grade, and the answers when the instructor allows.
create function public.my_submission(p_id uuid) returns jsonb
language plpgsql security definer set search_path = '' as $$
declare s public.submissions := private.open_submission(p_id); a public.assignments; v_show boolean;
begin
  select * into a from public.assignments where id = s.assignment_id;
  if s.submitted_at is null then raise exception 'This attempt is not finished.'; end if;
  v_show := private.shows_answers(a, s);
  return jsonb_build_object('assignmentId', a.id, 'title', a.title, 'kind', a.kind, 'attemptNo', s.attempt_no, 'submittedAt', s.submitted_at, 'late', s.late,
    'points', a.points, 'autoPoints', round(s.auto_score * a.points, 2), 'right', s.result -> 'right', 'total', s.result -> 'total', 'rubric', a.rubric,
    'scores', s.written_scores, 'writtenScore', s.written_score, 'comment', s.comment, 'graded', s.graded_at is not null, 'written', s.written,
    'answersShown', v_show, 'answersFrom', case when not v_show then a.closes_at end,
    'items', case when v_show and a.kind = 'quiz' then (select jsonb_agg(q || jsonb_build_object('chosen', r -> 'chosen', 'right', r -> 'right') order by k)
      from jsonb_array_elements(s.result -> 'items') with ordinality t(r, k) join jsonb_array_elements(a.snapshot -> 'items') q on q ->> 'id' = r ->> 'id') end);
end $$;

-- Data rights: the export now holds assigned work too (see 0001 for the rest).
alter function public.export_my_data() rename to export_account_data;
alter function public.export_account_data() set schema private;
create function public.export_my_data() returns jsonb
language plpgsql stable security definer set search_path = '' as $$
begin
  return private.export_account_data() || jsonb_build_object('assignedWork', coalesce((
    select jsonb_agg(jsonb_build_object('assignment', a.title, 'attempt', s.attempt_no, 'startedAt', s.started_at, 'submittedAt', s.submitted_at,
      'answers', s.answers, 'log', s.log, 'written', s.written, 'autoScore', s.auto_score, 'writtenScore', s.written_score, 'comment', s.comment))
    from public.submissions s join public.assignments a on a.id = s.assignment_id where s.student_id = auth.uid()), '[]'::jsonb));
end $$;

-- ---------- grants ----------
revoke execute on all functions in schema private from public, anon;
revoke execute on function private.require_assignment(uuid), private.rubric_points(jsonb), private.sorted_ints(jsonb), private.finish_quiz(uuid, boolean),
  private.close_expired(uuid, uuid), private.grade_case(jsonb, jsonb, int), private.shows_answers(public.assignments, public.submissions),
  private.open_submission(uuid), private.export_account_data() from authenticated;
do $$
declare f text;
begin
  foreach f in array array['assignable()', 'assign_content(jsonb)', 'class_assignments(uuid)', 'change_assignment(uuid, timestamptz, timestamptz, int)', 'delete_assignment(uuid)',
    'grading_queue(uuid, boolean)', 'grade_submission(uuid, jsonb, text)', 'gradebook(uuid)', 'assignment_results(uuid)', 'mastery(uuid)', 'my_assignments()',
    'start_assignment(uuid)', 'save_answers(uuid, jsonb)', 'submit_quiz(uuid, jsonb)', 'submit_case(uuid, jsonb, int, jsonb)', 'my_submission(uuid)', 'export_my_data()']
  loop
    execute format('revoke execute on function public.%s from public, anon', f);
    execute format('grant execute on function public.%s to authenticated', f);
  end loop;
end $$;
