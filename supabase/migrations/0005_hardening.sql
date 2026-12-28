-- ClinSim: fixes from the security review of 0001 to 0004.
-- Run after 0004_written_work.sql. Safe to run again. The app works with and without it.

-- An instructor whose role was taken away could still read the names, emails and numbers of their former students.
create or replace function private.teaches(p_class uuid) returns boolean
language sql stable security definer set search_path = '' as
$$ select coalesce(private.my_role() in ('instructor', 'admin'), false)
     and exists (select 1 from public.classes where id = p_class and instructor_id = auth.uid()) $$;

create or replace function private.teaches_student(p_student uuid) returns boolean
language sql stable security definer set search_path = '' as
$$ select coalesce(private.my_role() in ('instructor', 'admin'), false) and exists (
     select 1 from public.enrolments e join public.classes c on c.id = e.class_id
     where e.student_id = p_student and c.instructor_id = auth.uid()) $$;

-- Closing a quiz earlier (or later) now also moves the end of the attempts in progress. Before, the answers were
-- shown to those who had finished while others could still answer.
create or replace function public.change_assignment(p_id uuid, p_opens timestamptz, p_closes timestamptz, p_attempts int) returns void
language plpgsql security definer set search_path = '' as $$
declare a public.assignments := private.require_assignment(p_id);
begin
  if p_opens is null then raise exception 'Set when the assignment opens.'; end if;
  if p_closes <= p_opens then raise exception 'The closing date must be after the opening date.'; end if;
  if p_closes is null and a.rationales = 'after_close' then raise exception 'This assignment shows the answers after it closes, so it needs a closing date.'; end if;
  if p_attempts is null or p_attempts not between 1 and 20 then raise exception 'Attempts must be 1 to 20.'; end if;
  update public.assignments set opens_at = p_opens, closes_at = p_closes, max_attempts = p_attempts where id = p_id;
  if a.kind = 'quiz' then
    update public.submissions set due_at = least(p_closes, started_at + make_interval(mins => a.time_limit_minutes))
    where assignment_id = p_id and submitted_at is null;
  end if;
end $$;

-- No new attempts in an archived class. Written work that changes after the closing date is marked late.
-- Work in a wrong form is refused.
create or replace function private.check_submission() returns trigger
language plpgsql security definer set search_path = '' as $$
begin
  if tg_op = 'INSERT' then
    if exists (select 1 from public.assignments a join public.classes c on c.id = a.class_id where a.id = new.assignment_id and c.archived_at is not null) then
      raise exception 'This class is archived.';
    end if;
  elsif old.submitted_at is not null and new.written is distinct from old.written
    and exists (select 1 from public.assignments a where a.id = new.assignment_id and a.closes_at < now() - interval '1 minute') then
    new.late := true;
  end if;
  -- One student's malformed work must not break the instructor's grading page and reports.
  if exists (select 1 from jsonb_array_elements(coalesce(new.log, '[]')) x where jsonb_typeof(x) <> 'object' or jsonb_typeof(x -> 'id') is distinct from 'string'
        or jsonb_typeof(x -> 'seconds') is distinct from 'number' or jsonb_typeof(x -> 'correct') is distinct from 'boolean'
        or coalesce(jsonb_typeof(x -> 'wrong'), 'array') <> 'array')
    or exists (select 1 from (values ('reactions', 'string'), ('reflection', 'string'), ('charts', 'array'), ('plans', 'array'), ('handoff', 'object')) t(k, kind)
        where new.written ? k and jsonb_typeof(new.written -> k) <> kind)
    or jsonb_path_exists(new.written, 'strict $.charts[*] ? (@.type() != "object")', silent => true)
    or jsonb_path_exists(new.written, 'strict $.plans[*] ? (@.type() != "object")', silent => true) then
    raise exception 'The attempt could not be read.';
  end if;
  return new;
end $$;
drop trigger if exists clinsim_check_submission on public.submissions;
create trigger clinsim_check_submission before insert or update on public.submissions
  for each row execute function private.check_submission();

-- Students who left the class no longer count in "handed in".
create or replace function public.class_assignments(p_class uuid) returns jsonb
language plpgsql security definer set search_path = '' as $$
begin
  perform private.require_class(p_class);
  return coalesce((select jsonb_agg(jsonb_build_object('id', a.id, 'title', a.title, 'kind', a.kind, 'reviewed', a.reviewed, 'opensAt', a.opens_at,
      'closesAt', a.closes_at, 'timeLimitMinutes', a.time_limit_minutes, 'maxAttempts', a.max_attempts, 'points', a.points,
      'writtenPoints', private.rubric_points(a.rubric),
      'submitted', (select count(distinct s.student_id) from public.submissions s join public.enrolments e on e.class_id = a.class_id and e.student_id = s.student_id
          where s.assignment_id = a.id and s.submitted_at is not null),
      'toGrade', (select count(*) from public.submissions s where s.assignment_id = a.id and s.submitted_at is not null and s.graded_at is null and jsonb_array_length(a.rubric) > 0))
      order by a.created_at desc) from public.assignments a where a.class_id = p_class), '[]'::jsonb);
end $$;

-- Content that was unpublished could not be approved again without a change: its version was already stored.
create or replace function public.review_content(p_id uuid, p_version int, p_approve boolean, p_comment text) returns void
language plpgsql security definer set search_path = '' as $$
declare v uuid := private.require_instructor(); c public.content; r public.profiles;
begin
  select * into c from public.content where id = p_id for update;
  if c.id is null or c.status <> 'in_review' then raise exception 'This content is not waiting for review.'; end if;
  if c.owner_id = v then raise exception 'Someone else must review your content.'; end if;
  if c.version is distinct from p_version then raise exception 'The author changed this since you opened it. Read it again first.'; end if;
  if p_approve is not true then
    if coalesce(trim(p_comment), '') = '' then raise exception 'Say what needs to change.'; end if;
    update public.content set status = 'draft', review_comment = left(trim(p_comment), 4000) where id = p_id;
    return;
  end if;
  select * into r from public.profiles where id = v;
  if trim(r.full_name) = '' then raise exception 'Add your name to your account first. It is shown on the review.'; end if;
  insert into public.content_versions (content_id, version, title, body, sources, author_name, reviewed_by, reviewer_name, reviewer_licence)
  values (c.id, c.version, c.title, c.body, c.sources, coalesce((select full_name from public.profiles where id = c.owner_id), ''),
          v, r.full_name, r.licence_no)
  -- The same version has the same text; only the review is new.
  on conflict (content_id, version) do update set reviewed_by = excluded.reviewed_by, reviewer_name = excluded.reviewer_name,
    reviewer_licence = excluded.reviewer_licence, reviewed_on = current_date;
  update public.content set status = 'published', published_version = c.version, review_comment = left(trim(coalesce(p_comment, '')), 4000)
  where id = p_id;
end $$;

revoke execute on function private.check_submission() from public, anon, authenticated;
