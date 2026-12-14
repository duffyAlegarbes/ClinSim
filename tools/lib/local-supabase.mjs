// A small local stand-in for Supabase, for tests only: real Postgres (PGlite) with ClinSim's migrations,
// plus the few auth and RPC endpoints the app uses. Row-level security and grants run for real.
// NOT a server to deploy: passwords are only hashed for comparison and tokens are random strings.
import { PGlite } from '@electric-sql/pglite';
import http from 'node:http';
import fs from 'node:fs';
import path from 'node:path';
import { randomUUID, createHash } from 'node:crypto';
import { fileURLToPath } from 'node:url';

const MIGRATIONS = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..', '..', 'supabase', 'migrations');
const hash = (s) => createHash('sha256').update(String(s)).digest('hex');

export async function createDb() {
  const db = new PGlite();
  // What a Supabase project already has: the API roles, auth.users, auth.uid() and its broad default grants.
  await db.exec(`
    create role anon nologin; create role authenticated nologin;
    create schema auth;
    create table auth.users (id uuid primary key, email text unique, encrypted_password text, raw_user_meta_data jsonb);
    create function auth.uid() returns uuid language sql stable as
      $$ select (nullif(current_setting('request.jwt.claims', true), '')::jsonb ->> 'sub')::uuid $$;
    grant usage on schema auth, public to anon, authenticated;
    grant execute on function auth.uid() to anon, authenticated;
    alter default privileges in schema public grant all on tables to anon, authenticated;
    alter default privileges in schema public grant execute on functions to anon, authenticated;`);
  for (const f of fs.readdirSync(MIGRATIONS).filter((f) => f.endsWith('.sql')).sort()) {
    try { await db.exec(fs.readFileSync(path.join(MIGRATIONS, f), 'utf8')); } catch (e) { throw new Error(`${f}: ${e.message}`); }
  }

  /** Runs fn(tx) as an API caller: signed in as userId, or anonymous when null. */
  const as = (userId, fn) => db.transaction(async (tx) => {
    await tx.query(`select set_config('request.jwt.claims', $1, true)`, [userId ? JSON.stringify({ sub: userId }) : '']);
    await tx.exec(`set local role ${userId ? 'authenticated' : 'anon'}`);
    return fn(tx);
  });
  const rpc = (userId, name, args = {}) => as(userId, async (tx) => {
    const keys = Object.keys(args);
    if ([name, ...keys].some((k) => !/^[a-z_]+$/.test(k))) throw new Error('bad name');
    const r = await tx.query(`select public.${name}(${keys.map((k, i) => `${k} => $${i + 1}`).join(', ')}) as v`, Object.values(args));
    return r.rows[0].v === '' ? null : r.rows[0].v;
  });
  const addUser = async (email, password, meta = {}) => {
    const id = randomUUID();
    await db.query('insert into auth.users values ($1, $2, $3, $4)', [id, email.toLowerCase(), hash(password), meta]);
    return id;
  };
  return { db, as, rpc, addUser };
}

/** HTTP front: /auth/v1/* and /rest/v1/rpc/*. */
export async function startServer(port = 0) {
  const api = await createDb();
  const access = new Map();
  const refresh = new Map();
  const session = async (id) => {
    const { rows } = await api.db.query('select id, email from auth.users where id = $1', [id]);
    const s = { access_token: randomUUID(), refresh_token: randomUUID(), expires_in: 3600, token_type: 'bearer', user: rows[0] };
    access.set(s.access_token, id);
    refresh.set(s.refresh_token, id);
    return s;
  };
  const server = http.createServer(async (req, res) => {
    const send = (code, body) => {
      res.writeHead(code, {
        'Access-Control-Allow-Origin': '*', 'Access-Control-Allow-Headers': '*, authorization',
        'Access-Control-Allow-Methods': '*', 'Content-Type': 'application/json',
      });
      res.end(body === undefined ? '' : JSON.stringify(body));
    };
    if (req.method === 'OPTIONS') return send(204);
    let raw = '';
    for await (const c of req) raw += c;
    try {
      const body = raw ? JSON.parse(raw) : {};
      const url = new URL(req.url, 'http://x');
      const token = (req.headers.authorization ?? '').replace(/^Bearer /, '');
      const uid = access.get(token) ?? null;
      const grant = url.pathname === '/auth/v1/token' ? url.searchParams.get('grant_type') : null;
      if (!req.headers.apikey) return send(401, { message: 'No API key found in request' });
      if (token && !uid) return send(401, { code: 'PGRST301', message: 'JWT expired' });
      if (url.pathname === '/auth/v1/signup') {
        if ((body.password ?? '').length < 8) return send(422, { error_code: 'weak_password', msg: 'Password should be at least 8 characters.' });
        let id;
        try { id = await api.addUser(body.email, body.password, body.data); } catch { return send(422, { error_code: 'user_already_exists', msg: 'User already registered' }); }
        return send(200, await session(id));
      }
      if (grant === 'password') {
        const { rows } = await api.db.query('select id from auth.users where email = $1 and encrypted_password = $2', [String(body.email).toLowerCase(), hash(body.password)]);
        return rows[0] ? send(200, await session(rows[0].id)) : send(400, { error_code: 'invalid_credentials', msg: 'Invalid login credentials' });
      }
      if (grant === 'refresh_token') {
        const id = refresh.get(body.refresh_token);
        refresh.delete(body.refresh_token);
        return id ? send(200, await session(id)) : send(400, { error_code: 'refresh_token_not_found', msg: 'Invalid Refresh Token' });
      }
      if (url.pathname === '/auth/v1/recover') return send(200, {});
      if (url.pathname === '/auth/v1/logout') { access.delete(token); return send(204); }
      if (url.pathname === '/auth/v1/user' && req.method === 'PUT' && uid) {
        await api.db.query('update auth.users set encrypted_password = $2 where id = $1', [uid, hash(body.password)]);
        return send(200, { id: uid });
      }
      const fn = url.pathname.match(/^\/rest\/v1\/rpc\/([a-z_]+)$/)?.[1];
      if (fn) return send(200, await api.rpc(uid, fn, body));
      return send(404, { message: `No route ${url.pathname}` });
    } catch (e) {
      return send(400, { code: e.code ?? 'P0001', message: e.message });
    }
  });
  await new Promise((r) => server.listen(port, '127.0.0.1', r));
  return {
    ...api, access, url: `http://127.0.0.1:${server.address().port}`,
    close: () => new Promise((r) => { server.close(r); server.closeAllConnections(); }),
  };
}
