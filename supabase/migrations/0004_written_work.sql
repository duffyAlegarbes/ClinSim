-- ClinSim Batch 2, Phase 26: charting, care plans and the ISBAR handoff.
-- Run after 0003_assignments.sql.
-- They travel with the attempt (practice) and in submissions.written (assigned work, which already takes any object).

alter table public.attempts add column written jsonb not null default '{}' check (jsonb_typeof(written) = 'object');

-- Same as 0001, and it keeps the written work.
create or replace function public.submit_attempt(p_attempt jsonb) returns void
language plpgsql security definer set search_path = '' as $$
declare v uuid := private.require_user(); v_id uuid := (p_attempt ->> 'id')::uuid; v_owner uuid; w jsonb := coalesce(p_attempt -> 'written', '{}');
begin
  if v_id is null then raise exception 'The attempt has no id.'; end if;
  if octet_length(p_attempt::text) > 300000 or octet_length(w::text) > 100000 then raise exception 'The attempt is too large.'; end if;
  select user_id into v_owner from public.attempts where id = v_id;
  if v_owner is null then
    insert into public.attempts (id, user_id, kind, content_id, finished_at, elapsed_seconds, log, device_result, reactions, reflection, written)
    values (v_id, v, p_attempt ->> 'kind', p_attempt ->> 'contentId',
            least((p_attempt ->> 'finishedAt')::timestamptz, now()),
            greatest(0, coalesce((p_attempt ->> 'elapsedSeconds')::int, 0)),
            coalesce(p_attempt -> 'log', '{}'), coalesce(p_attempt -> 'deviceResult', '{}'),
            left(coalesce(p_attempt ->> 'reactions', ''), 8000), left(coalesce(p_attempt ->> 'reflection', ''), 8000), w);
  elsif v_owner = v then
    update public.attempts set reactions = left(coalesce(p_attempt ->> 'reactions', ''), 8000),
      reflection = left(coalesce(p_attempt ->> 'reflection', ''), 8000), written = w where id = v_id;
  else
    raise exception 'This attempt belongs to another account.';
  end if;
end $$;

create or replace function public.my_attempts() returns jsonb
language plpgsql stable security definer set search_path = '' as $$
declare v uuid := private.require_user();
begin
  return coalesce((select jsonb_agg(jsonb_build_object('id', a.id, 'kind', a.kind, 'contentId', a.content_id,
      'finishedAt', a.finished_at, 'elapsedSeconds', a.elapsed_seconds, 'log', a.log, 'deviceResult', a.device_result,
      'reactions', a.reactions, 'reflection', a.reflection, 'written', a.written) order by a.finished_at desc)
    from (select * from public.attempts where user_id = v order by finished_at desc limit 200) a), '[]'::jsonb);
end $$;

-- The instructor also sees what the student did, to compare the charting with it.
create or replace function public.grading_queue(p_class uuid, p_graded boolean) returns jsonb
language plpgsql security definer set search_path = '' as $$
begin
  perform private.require_class(p_class);
  return coalesce((select jsonb_agg(jsonb_build_object('id', s.id, 'assignment', a.title, 'kind', a.kind, 'student', p.full_name, 'attemptNo', s.attempt_no,
      'submittedAt', s.submitted_at, 'late', s.late, 'written', s.written, 'rubric', a.rubric, 'scores', s.written_scores, 'comment', s.comment,
      'autoScore', s.auto_score, 'points', a.points, 'result', s.result, 'graded', s.graded_at is not null,
      'caseId', a.snapshot ->> 'caseId', 'log', s.log) order by s.submitted_at)
    from public.submissions s join public.assignments a on a.id = s.assignment_id join public.profiles p on p.id = s.student_id
    where a.class_id = p_class and s.submitted_at is not null and jsonb_array_length(a.rubric) > 0 and (s.graded_at is not null) = p_graded), '[]'::jsonb);
end $$;
