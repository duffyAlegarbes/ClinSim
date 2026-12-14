-- ClinSim Phase 24: instructor-made content (cases, quizzes, decks, anatomy notes) with review and versions.
--
--  * Only approved instructors write. Nobody reviews their own work: publishing needs a second instructor or admin.
--  * Publishing stores the reviewer's name, licence number, the date and the sources (the Phase 17 rule).
--  * Editing published work starts a new draft; students keep the last published version until the next review.
--  * Students never receive a quiz with its answers from here.

create table public.content (
  id uuid primary key,
  owner_id uuid references public.profiles (id) on delete set null,
  kind text not null check (kind in ('case', 'quiz', 'deck', 'note')),
  title text not null check (char_length(title) between 1 and 200),
  body jsonb not null,
  sources jsonb not null default '[]' check (jsonb_typeof(sources) = 'array'),
  status text not null default 'draft' check (status in ('draft', 'in_review', 'published')),
  version int not null default 1,
  review_comment text not null default '',
  published_version int,
  updated_at timestamptz not null default now()
);
create index content_owner on public.content (owner_id, updated_at desc);
create index content_published on public.content (kind) where published_version is not null;

-- What reviewers approved, word for word. Never changed; assignments and the app read these.
create table public.content_versions (
  content_id uuid not null references public.content (id) on delete cascade,
  version int not null,
  title text not null,
  body jsonb not null,
  sources jsonb not null,
  author_name text not null,
  reviewed_by uuid references public.profiles (id) on delete set null,
  reviewer_name text not null,
  reviewer_licence text,
  reviewed_on date not null default current_date,
  primary key (content_id, version)
);

alter table public.content enable row level security;
alter table public.content_versions enable row level security;
-- No select policies and no grants: all reading goes through the functions below.

create function private.content_row(c public.content, p_with_body boolean) returns jsonb
language sql stable security definer set search_path = '' as $$
  select jsonb_build_object('id', c.id, 'kind', c.kind, 'title', c.title, 'status', c.status, 'version', c.version,
      'sources', c.sources, 'reviewComment', c.review_comment, 'publishedVersion', c.published_version, 'updatedAt', c.updated_at,
      'author', (select full_name from public.profiles where id = c.owner_id), 'mine', c.owner_id = auth.uid())
    || case when p_with_body then jsonb_build_object('body', c.body) else '{}'::jsonb end
$$;

-- Creates or updates the caller's content. p_base is the version they started from (0 = new), so two open tabs
-- cannot overwrite each other. Returns the new version.
create function public.save_content(p_id uuid, p_kind text, p_title text, p_body jsonb, p_sources jsonb, p_base int) returns int
language plpgsql security definer set search_path = '' as $$
declare v uuid := private.require_instructor(); c public.content; v_version int;
begin
  if coalesce(trim(p_title), '') = '' then raise exception 'Give it a title.'; end if;
  if octet_length(p_body::text) > 1000000 then raise exception 'This content is too large.'; end if;
  select * into c from public.content where id = p_id for update;
  if c.id is null then
    insert into public.content (id, owner_id, kind, title, body, sources)
    values (p_id, v, p_kind, trim(p_title), p_body, coalesce(p_sources, '[]'));
    return 1;
  end if;
  if c.owner_id is distinct from v then raise exception 'Only the author can change this.'; end if;
  if c.kind <> p_kind then raise exception 'The kind of content cannot change.'; end if;
  if c.version <> p_base then raise exception 'This was changed in another window. Open it again to see the latest version.'; end if;
  update public.content set title = trim(p_title), body = p_body, sources = coalesce(p_sources, '[]'),
    status = 'draft', version = version + 1, updated_at = now()
  where id = p_id returning version into v_version;
  return v_version;
end $$;

create function public.my_content() returns jsonb
language plpgsql stable security definer set search_path = '' as $$
declare v uuid := private.require_instructor();
begin
  return coalesce((select jsonb_agg(private.content_row(c, false) order by c.updated_at desc) from public.content c where c.owner_id = v), '[]'::jsonb);
end $$;

-- Waiting for someone else's review.
create function public.review_queue() returns jsonb
language plpgsql stable security definer set search_path = '' as $$
declare v uuid := private.require_instructor();
begin
  return coalesce((select jsonb_agg(private.content_row(c, false) order by c.updated_at)
    from public.content c where c.status = 'in_review' and c.owner_id is distinct from v), '[]'::jsonb);
end $$;

create function public.get_content(p_id uuid) returns jsonb
language plpgsql stable security definer set search_path = '' as $$
declare v uuid := private.require_instructor(); c public.content;
begin
  select * into c from public.content where id = p_id;
  if c.id is null or (c.owner_id is distinct from v and c.status <> 'in_review') then raise exception 'This content was not found.'; end if;
  return private.content_row(c, true);
end $$;

create function public.submit_for_review(p_id uuid, p_version int) returns void
language plpgsql security definer set search_path = '' as $$
declare v uuid := private.require_instructor(); c public.content;
begin
  select * into c from public.content where id = p_id and owner_id = v for update;
  if c.id is null then raise exception 'This content was not found.'; end if;
  if c.version <> p_version then raise exception 'This was changed in another window. Open it again to see the latest version.'; end if;
  if not exists (select 1 from jsonb_array_elements_text(c.sources) s where trim(s) <> '') then
    raise exception 'Add at least one source before review.';
  end if;
  update public.content set status = 'in_review', review_comment = '' where id = p_id;
end $$;

create function public.withdraw_from_review(p_id uuid) returns void
language plpgsql security definer set search_path = '' as $$
declare v uuid := private.require_instructor();
begin
  update public.content set status = 'draft' where id = p_id and owner_id = v and status = 'in_review';
end $$;

-- Approves exactly the version the reviewer read, or returns it with a comment.
create function public.review_content(p_id uuid, p_version int, p_approve boolean, p_comment text) returns void
language plpgsql security definer set search_path = '' as $$
declare v uuid := private.require_instructor(); c public.content; r public.profiles;
begin
  select * into c from public.content where id = p_id for update;
  if c.id is null or c.status <> 'in_review' then raise exception 'This content is not waiting for review.'; end if;
  if c.owner_id = v then raise exception 'Someone else must review your content.'; end if;
  if c.version <> p_version then raise exception 'The author changed this since you opened it. Read it again first.'; end if;
  if not p_approve then
    if coalesce(trim(p_comment), '') = '' then raise exception 'Say what needs to change.'; end if;
    update public.content set status = 'draft', review_comment = left(trim(p_comment), 4000) where id = p_id;
    return;
  end if;
  select * into r from public.profiles where id = v;
  if trim(r.full_name) = '' then raise exception 'Add your name to your account first. It is shown on the review.'; end if;
  insert into public.content_versions (content_id, version, title, body, sources, author_name, reviewed_by, reviewer_name, reviewer_licence)
  values (c.id, c.version, c.title, c.body, c.sources, coalesce((select full_name from public.profiles where id = c.owner_id), ''),
          v, r.full_name, r.licence_no);
  update public.content set status = 'published', published_version = c.version, review_comment = left(trim(coalesce(p_comment, '')), 4000)
  where id = p_id;
end $$;

-- Takes published content away from students (the author, or an admin).
create function public.unpublish_content(p_id uuid) returns void
language plpgsql security definer set search_path = '' as $$
declare v uuid := private.require_instructor();
begin
  update public.content set published_version = null, status = case when status = 'published' then 'draft' else status end
  where id = p_id and (owner_id = v or private.is_admin());
  if not found then raise exception 'This content was not found.'; end if;
end $$;

create function public.delete_content(p_id uuid) returns void
language plpgsql security definer set search_path = '' as $$
declare v uuid := private.require_instructor();
begin
  delete from public.content where id = p_id and owner_id = v;
  if not found then raise exception 'This content was not found.'; end if;
end $$;

-- Published cases, decks and notes, for everyone signed in. Quizzes are left out: their body holds the answers.
create function public.published_content() returns jsonb
language plpgsql stable security definer set search_path = '' as $$
begin
  perform private.require_user();
  return coalesce((select jsonb_agg(jsonb_build_object('id', c.id, 'kind', c.kind, 'version', v.version, 'title', v.title, 'body', v.body,
      'sources', v.sources, 'author', v.author_name, 'reviewedBy', v.reviewer_name || coalesce(', PRC licence ' || v.reviewer_licence, ''),
      'reviewedOn', to_char(v.reviewed_on, 'YYYY-MM-DD')) order by v.title)
    from public.content c join public.content_versions v on v.content_id = c.id and v.version = c.published_version
    where c.kind <> 'quiz'), '[]'::jsonb);
end $$;

revoke all on public.content, public.content_versions from anon, authenticated;
revoke execute on function private.content_row(public.content, boolean) from public, anon, authenticated;
do $$
declare f text;
begin
  foreach f in array array['save_content(uuid, text, text, jsonb, jsonb, int)', 'my_content()', 'review_queue()', 'get_content(uuid)',
    'submit_for_review(uuid, int)', 'withdraw_from_review(uuid)', 'review_content(uuid, int, boolean, text)',
    'unpublish_content(uuid)', 'delete_content(uuid)', 'published_content()']
  loop
    execute format('revoke execute on function public.%s from public, anon', f);
    execute format('grant execute on function public.%s to authenticated', f);
  end loop;
end $$;
