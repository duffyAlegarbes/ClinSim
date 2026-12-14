-- ClinSim Phase 23: accounts, classes, attempts and sync.
-- Run in a new, empty Supabase project (SQL Editor), in file order. See docs/BACKEND_SETUP.md.
--
-- Rules enforced here, not in the browser:
--  * Clients can only SELECT rows that row-level security lets them see. Every write goes through a
--    function below, which checks who is calling.
--  * Roles are never taken from sign-up data. Only an admin can change a role.
--  * An attempt's log cannot be changed after it is sent, and scores are written only by the server.

create schema if not exists private;

-- ---------- tables ----------

create table public.profiles (
  id uuid primary key references auth.users (id) on delete cascade,
  email text not null default '',
  full_name text not null default '',
  student_number text not null default '',
  role text not null default 'student' check (role in ('student', 'instructor', 'admin')),
  instructor_requested boolean not null default false,
  licence_no text,
  consent_version text,
  consent_at timestamptz,
  created_at timestamptz not null default now()
);

create table public.classes (
  id uuid primary key default gen_random_uuid(),
  name text not null check (char_length(name) between 1 and 120),
  section text not null default '' check (char_length(section) <= 60),
  term text not null default '' check (char_length(term) <= 60),
  join_code text not null unique,
  instructor_id uuid not null references public.profiles (id) on delete restrict,
  archived_at timestamptz,
  created_at timestamptz not null default now()
);
create index classes_instructor on public.classes (instructor_id);

create table public.enrolments (
  class_id uuid not null references public.classes (id) on delete cascade,
  student_id uuid not null references public.profiles (id) on delete cascade,
  joined_at timestamptz not null default now(),
  primary key (class_id, student_id)
);
create index enrolments_student on public.enrolments (student_id);

-- One finished case or quiz. The id is made on the device, so an offline upload can be retried safely.
create table public.attempts (
  id uuid primary key,
  user_id uuid not null references public.profiles (id) on delete cascade,
  kind text not null check (kind in ('case', 'quiz')),
  content_id text not null check (char_length(content_id) between 1 and 120),
  finished_at timestamptz not null,
  elapsed_seconds int not null default 0 check (elapsed_seconds >= 0),
  -- What the student did (actions, answers, times). Never changed after the first upload.
  log jsonb not null,
  -- The device's own result, for the student's practice history. Not a grade.
  device_result jsonb not null default '{}',
  reactions text not null default '',
  reflection text not null default '',
  received_at timestamptz not null default now()
);
create index attempts_user on public.attempts (user_id, finished_at desc);

-- Personal data that follows the student between devices. The revision detects conflicts.
create table public.user_data (
  user_id uuid not null references public.profiles (id) on delete cascade,
  key text not null check (key in ('flashcards')),
  value jsonb not null,
  revision int not null default 1,
  updated_at timestamptz not null default now(),
  primary key (user_id, key)
);

-- ---------- helpers (not reachable from the API) ----------

create function private.my_role() returns text
language sql stable security definer set search_path = '' as
$$ select role from public.profiles where id = auth.uid() $$;

create function private.is_admin() returns boolean
language sql stable security definer set search_path = '' as
$$ select coalesce(private.my_role() = 'admin', false) $$;

create function private.teaches(p_class uuid) returns boolean
language sql stable security definer set search_path = '' as
$$ select exists (select 1 from public.classes where id = p_class and instructor_id = auth.uid()) $$;

create function private.teaches_student(p_student uuid) returns boolean
language sql stable security definer set search_path = '' as
$$ select exists (
     select 1 from public.enrolments e join public.classes c on c.id = e.class_id
     where e.student_id = p_student and c.instructor_id = auth.uid()) $$;

-- Every function that stores or shows data starts with this.
create function private.require_user() returns uuid
language plpgsql stable security definer set search_path = '' as $$
declare v uuid := auth.uid(); v_consent text;
begin
  if v is null then raise exception 'Please sign in first.'; end if;
  select consent_version into v_consent from public.profiles where id = v;
  if v_consent is null then raise exception 'Please accept the privacy notice first.'; end if;
  return v;
end $$;

create function private.require_instructor() returns uuid
language plpgsql stable security definer set search_path = '' as $$
declare v uuid := private.require_user();
begin
  if private.my_role() not in ('instructor', 'admin') then
    raise exception 'Only an approved instructor can do this.';
  end if;
  return v;
end $$;

create function private.require_admin() returns uuid
language plpgsql stable security definer set search_path = '' as $$
declare v uuid := private.require_user();
begin
  if not private.is_admin() then raise exception 'Only an admin can do this.'; end if;
  return v;
end $$;

create function private.require_class(p_class uuid) returns uuid
language plpgsql stable security definer set search_path = '' as $$
declare v uuid := private.require_instructor();
begin
  if not private.teaches(p_class) then raise exception 'You do not teach this class.'; end if;
  return v;
end $$;

-- 8 characters without look-alikes (no 0/O, 1/I/L), from the server's secure random source.
create function private.new_join_code() returns text
language plpgsql volatile security definer set search_path = '' as $$
declare
  c_alphabet constant text := 'ABCDEFGHJKMNPQRSTUVWXYZ23456789';
  v_code text; v_bytes bytea;
begin
  loop
    v_bytes := decode(replace(gen_random_uuid()::text, '-', ''), 'hex');
    v_code := '';
    -- Bytes 6 and 8 of a UUID hold fixed version bits, so use 0-5 and 9-10.
    for i in 0..7 loop
      v_code := v_code || substr(c_alphabet, 1 + get_byte(v_bytes, case when i < 6 then i else i + 3 end) % 31, 1);
    end loop;
    exit when not exists (select 1 from public.classes where join_code = v_code);
  end loop;
  return v_code;
end $$;

-- New account: the profile. The role always starts as student; asking to teach only sets a flag.
create function private.handle_new_user() returns trigger
language plpgsql security definer set search_path = '' as $$
declare
  m jsonb := coalesce(new.raw_user_meta_data, '{}'::jsonb);
  v_consent text := left(nullif(trim(coalesce(m ->> 'consent_version', '')), ''), 20);
begin
  insert into public.profiles (id, email, full_name, student_number, instructor_requested, consent_version, consent_at)
  values (new.id, coalesce(new.email, ''), left(trim(coalesce(m ->> 'full_name', '')), 120),
          left(trim(coalesce(m ->> 'student_number', '')), 40),
          coalesce(m ->> 'wants_instructor', '') = 'true',
          v_consent, case when v_consent is not null then now() end);
  return new;
end $$;

create trigger clinsim_new_user after insert on auth.users
  for each row execute function private.handle_new_user();

-- ---------- row-level security: who can read what ----------

alter table public.profiles enable row level security;
alter table public.classes enable row level security;
alter table public.enrolments enable row level security;
alter table public.attempts enable row level security;
alter table public.user_data enable row level security;

create policy profiles_read on public.profiles for select to authenticated
  using (id = auth.uid() or private.teaches_student(id) or private.is_admin());
create policy classes_read on public.classes for select to authenticated
  using (instructor_id = auth.uid() or private.is_admin());
create policy enrolments_read on public.enrolments for select to authenticated
  using (student_id = auth.uid() or private.teaches(class_id) or private.is_admin());
-- Practice attempts are private to the student. Instructors see assigned work only (Phase 25).
create policy attempts_read on public.attempts for select to authenticated using (user_id = auth.uid());
create policy user_data_read on public.user_data for select to authenticated using (user_id = auth.uid());

-- ---------- functions the app calls ----------

create function public.get_me() returns jsonb
language sql stable security definer set search_path = '' as $$
  select jsonb_build_object('id', id, 'email', email, 'fullName', full_name, 'studentNumber', student_number,
    'role', role, 'instructorRequested', instructor_requested, 'licenceNo', licence_no,
    'consentVersion', consent_version)
  from public.profiles where id = auth.uid()
$$;

create function public.accept_privacy(p_version text) returns void
language plpgsql security definer set search_path = '' as $$
begin
  if auth.uid() is null then raise exception 'Please sign in first.'; end if;
  if coalesce(trim(p_version), '') = '' then raise exception 'Missing privacy notice version.'; end if;
  update public.profiles set consent_version = left(trim(p_version), 20), consent_at = now() where id = auth.uid();
end $$;

create function public.update_profile(p_full_name text, p_student_number text, p_licence_no text) returns void
language plpgsql security definer set search_path = '' as $$
declare v uuid := private.require_user();
begin
  if coalesce(trim(p_full_name), '') = '' then raise exception 'Enter your name.'; end if;
  update public.profiles set full_name = left(trim(p_full_name), 120),
    student_number = left(trim(coalesce(p_student_number, '')), 40),
    licence_no = nullif(left(trim(coalesce(p_licence_no, '')), 40), '')
  where id = v;
end $$;

create function public.request_instructor() returns void
language plpgsql security definer set search_path = '' as $$
declare v uuid := private.require_user();
begin
  update public.profiles set instructor_requested = true where id = v and role = 'student';
end $$;

create function public.create_class(p_name text, p_section text, p_term text) returns uuid
language plpgsql security definer set search_path = '' as $$
declare v uuid := private.require_instructor(); v_id uuid;
begin
  if coalesce(trim(p_name), '') = '' then raise exception 'Enter a class name.'; end if;
  insert into public.classes (name, section, term, join_code, instructor_id)
  values (trim(p_name), trim(coalesce(p_section, '')), trim(coalesce(p_term, '')), private.new_join_code(), v)
  returning id into v_id;
  return v_id;
end $$;

-- Classes the caller teaches or joined. The join code is shown to the instructor only.
create function public.my_classes() returns jsonb
language plpgsql stable security definer set search_path = '' as $$
declare v uuid := private.require_user();
begin
  return coalesce((
    select jsonb_agg(jsonb_build_object('id', c.id, 'name', c.name, 'section', c.section, 'term', c.term,
        'teaching', c.instructor_id = v, 'instructor', p.full_name, 'archived', c.archived_at is not null,
        'joinCode', case when c.instructor_id = v then c.join_code end,
        'students', case when c.instructor_id = v then (select count(*) from public.enrolments e where e.class_id = c.id) end)
        order by c.archived_at nulls first, c.created_at desc)
    from public.classes c join public.profiles p on p.id = c.instructor_id
    where c.instructor_id = v or exists (select 1 from public.enrolments e where e.class_id = c.id and e.student_id = v)
  ), '[]'::jsonb);
end $$;

create function public.class_roster(p_class uuid) returns jsonb
language plpgsql stable security definer set search_path = '' as $$
begin
  perform private.require_class(p_class);
  return coalesce((
    select jsonb_agg(jsonb_build_object('id', p.id, 'fullName', p.full_name, 'studentNumber', p.student_number,
        'email', p.email, 'joinedAt', e.joined_at) order by p.full_name, p.id)
    from public.enrolments e join public.profiles p on p.id = e.student_id where e.class_id = p_class
  ), '[]'::jsonb);
end $$;

create function public.join_class(p_code text) returns jsonb
language plpgsql security definer set search_path = '' as $$
declare v uuid := private.require_user(); c public.classes;
begin
  select * into c from public.classes
  where join_code = upper(regexp_replace(coalesce(p_code, ''), '[^A-Za-z0-9]', '', 'g')) and archived_at is null;
  if c.id is null then raise exception 'No open class uses that code. Check it with your instructor.'; end if;
  if c.instructor_id = v then raise exception 'You teach this class.'; end if;
  insert into public.enrolments (class_id, student_id) values (c.id, v) on conflict do nothing;
  return jsonb_build_object('id', c.id, 'name', c.name);
end $$;

create function public.leave_class(p_class uuid) returns void
language plpgsql security definer set search_path = '' as $$
declare v uuid := private.require_user();
begin
  delete from public.enrolments where class_id = p_class and student_id = v;
end $$;

create function public.remove_student(p_class uuid, p_student uuid) returns void
language plpgsql security definer set search_path = '' as $$
begin
  perform private.require_class(p_class);
  delete from public.enrolments where class_id = p_class and student_id = p_student;
end $$;

create function public.new_class_code(p_class uuid) returns text
language plpgsql security definer set search_path = '' as $$
declare v_code text;
begin
  perform private.require_class(p_class);
  v_code := private.new_join_code();
  update public.classes set join_code = v_code where id = p_class;
  return v_code;
end $$;

create function public.archive_class(p_class uuid, p_archived boolean) returns void
language plpgsql security definer set search_path = '' as $$
begin
  perform private.require_class(p_class);
  update public.classes set archived_at = case when p_archived then coalesce(archived_at, now()) end where id = p_class;
end $$;

create function public.delete_class(p_class uuid) returns void
language plpgsql security definer set search_path = '' as $$
begin
  perform private.require_class(p_class);
  delete from public.classes where id = p_class;
end $$;

-- Uploads one finished attempt. Sending it again changes nothing except the written notes.
create function public.submit_attempt(p_attempt jsonb) returns void
language plpgsql security definer set search_path = '' as $$
declare v uuid := private.require_user(); v_id uuid := (p_attempt ->> 'id')::uuid; v_owner uuid;
begin
  if v_id is null then raise exception 'The attempt has no id.'; end if;
  if octet_length(p_attempt::text) > 300000 then raise exception 'The attempt is too large.'; end if;
  select user_id into v_owner from public.attempts where id = v_id;
  if v_owner is null then
    insert into public.attempts (id, user_id, kind, content_id, finished_at, elapsed_seconds, log, device_result, reactions, reflection)
    values (v_id, v, p_attempt ->> 'kind', p_attempt ->> 'contentId',
            least((p_attempt ->> 'finishedAt')::timestamptz, now()),
            greatest(0, coalesce((p_attempt ->> 'elapsedSeconds')::int, 0)),
            coalesce(p_attempt -> 'log', '{}'), coalesce(p_attempt -> 'deviceResult', '{}'),
            left(coalesce(p_attempt ->> 'reactions', ''), 8000), left(coalesce(p_attempt ->> 'reflection', ''), 8000));
  elsif v_owner = v then
    update public.attempts set reactions = left(coalesce(p_attempt ->> 'reactions', ''), 8000),
      reflection = left(coalesce(p_attempt ->> 'reflection', ''), 8000) where id = v_id;
  else
    raise exception 'This attempt belongs to another account.';
  end if;
end $$;

create function public.my_attempts() returns jsonb
language plpgsql stable security definer set search_path = '' as $$
declare v uuid := private.require_user();
begin
  return coalesce((select jsonb_agg(jsonb_build_object('id', a.id, 'kind', a.kind, 'contentId', a.content_id,
      'finishedAt', a.finished_at, 'elapsedSeconds', a.elapsed_seconds, 'log', a.log, 'deviceResult', a.device_result,
      'reactions', a.reactions, 'reflection', a.reflection) order by a.finished_at desc)
    from (select * from public.attempts where user_id = v order by finished_at desc limit 200) a), '[]'::jsonb);
end $$;

create function public.pull_user_data(p_key text) returns jsonb
language plpgsql stable security definer set search_path = '' as $$
declare v uuid := private.require_user();
begin
  return (select jsonb_build_object('revision', revision, 'value', value) from public.user_data where user_id = v and key = p_key);
end $$;

-- Saves only if the caller has seen the latest revision (0 = nothing saved yet). Otherwise returns saved:false
-- with the current copy, and the app merges and tries again.
create function public.push_user_data(p_key text, p_value jsonb, p_base int) returns jsonb
language plpgsql security definer set search_path = '' as $$
declare v uuid := private.require_user(); v_rev int;
begin
  if octet_length(p_value::text) > 3000000 then raise exception 'Too much data to sync. Delete some decks and try again.'; end if;
  if p_base = 0 then
    insert into public.user_data (user_id, key, value) values (v, p_key, p_value) on conflict do nothing returning revision into v_rev;
  else
    update public.user_data set value = p_value, revision = revision + 1, updated_at = now()
    where user_id = v and key = p_key and revision = p_base returning revision into v_rev;
  end if;
  if v_rev is not null then return jsonb_build_object('saved', true, 'revision', v_rev); end if;
  return jsonb_build_object('saved', false) || coalesce(public.pull_user_data(p_key), '{"revision": 0}'::jsonb);
end $$;

-- RA 10173: the right to access and the right to erasure.
create function public.export_my_data() returns jsonb
language plpgsql stable security definer set search_path = '' as $$
declare v uuid := auth.uid();
begin
  if v is null then raise exception 'Please sign in first.'; end if;
  return jsonb_build_object('exportedAt', now(),
    'profile', (select to_jsonb(p) from public.profiles p where id = v),
    'classesJoined', coalesce((select jsonb_agg(jsonb_build_object('class', c.name, 'section', c.section, 'term', c.term, 'joinedAt', e.joined_at))
        from public.enrolments e join public.classes c on c.id = e.class_id where e.student_id = v), '[]'::jsonb),
    'classesTaught', coalesce((select jsonb_agg(to_jsonb(c)) from public.classes c where c.instructor_id = v), '[]'::jsonb),
    'attempts', coalesce((select jsonb_agg(to_jsonb(a)) from public.attempts a where a.user_id = v), '[]'::jsonb),
    'savedData', coalesce((select jsonb_agg(to_jsonb(d)) from public.user_data d where d.user_id = v), '[]'::jsonb));
end $$;

create function public.delete_my_account() returns void
language plpgsql security definer set search_path = '' as $$
declare v uuid := auth.uid();
begin
  if v is null then raise exception 'Please sign in first.'; end if;
  if exists (select 1 from public.classes where instructor_id = v) then
    raise exception 'You still have classes. Delete them first, so students know their class is closed.';
  end if;
  if private.is_admin() and (select count(*) from public.profiles where role = 'admin') = 1 then
    raise exception 'You are the only admin. Make someone else an admin first.';
  end if;
  delete from auth.users where id = v;
end $$;

create function public.list_users(p_search text) returns jsonb
language plpgsql stable security definer set search_path = '' as $$
declare q text := lower(trim(coalesce(p_search, '')));
begin
  perform private.require_admin();
  return coalesce((select jsonb_agg(jsonb_build_object('id', u.id, 'fullName', u.full_name, 'email', u.email, 'role', u.role,
      'instructorRequested', u.instructor_requested and u.role = 'student', 'licenceNo', u.licence_no)
      order by (u.instructor_requested and u.role = 'student') desc, u.full_name)
    from (select * from public.profiles where q = '' or strpos(lower(full_name), q) > 0 or strpos(lower(email), q) > 0
          order by (instructor_requested and role = 'student') desc, full_name limit 100) u), '[]'::jsonb);
end $$;

create function public.set_user_role(p_user uuid, p_role text) returns void
language plpgsql security definer set search_path = '' as $$
declare v uuid := private.require_admin();
begin
  if p_role not in ('student', 'instructor', 'admin') then raise exception 'Unknown role.'; end if;
  if p_user = v then raise exception 'You cannot change your own role.'; end if;
  update public.profiles set role = p_role, instructor_requested = false where id = p_user;
end $$;

-- Retention (draft, for the school's data protection officer to confirm): classes archived for over a year,
-- and attempts older than two years, are removed when an admin runs this.
create function public.purge_old_data() returns jsonb
language plpgsql security definer set search_path = '' as $$
declare v_classes int; v_attempts int;
begin
  perform private.require_admin();
  delete from public.classes where archived_at < now() - interval '1 year';
  get diagnostics v_classes = row_count;
  delete from public.attempts where finished_at < now() - interval '2 years';
  get diagnostics v_attempts = row_count;
  return jsonb_build_object('classes', v_classes, 'attempts', v_attempts);
end $$;

-- ---------- grants: Supabase opens new objects to the API roles by default, so take that back ----------

revoke all on all tables in schema public from anon, authenticated;
grant select on public.profiles, public.classes, public.enrolments, public.attempts, public.user_data to authenticated;

revoke execute on all functions in schema public from public, anon, authenticated;
revoke execute on all functions in schema private from public, anon, authenticated;
grant usage on schema private to authenticated;
grant execute on function private.is_admin(), private.teaches(uuid), private.teaches_student(uuid) to authenticated;
grant execute on all functions in schema public to authenticated;

alter default privileges in schema public revoke all on tables from anon, authenticated;
alter default privileges in schema public revoke execute on functions from anon, authenticated;
alter default privileges revoke execute on functions from public;
