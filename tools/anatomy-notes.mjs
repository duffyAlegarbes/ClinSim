#!/usr/bin/env node
// Checks the study notes for the whole-body model (wwwroot/data/anatomy/notes/<system>.json) against the
// parts in wwwroot/data/anatomy/body-catalog.json, and reports coverage per system.
//
//   node tools/anatomy-notes.mjs            coverage per system and problems
//   node tools/anatomy-notes.mjs --missing  also list the parts without a note
//   node tools/anatomy-notes.mjs --check    exit 1 on any problem or any part without a note
//
// A note lists parts by node name without the side (".l"/".r"). A pattern ("re") covers a numbered series and
// may use $1, $2 from its expression in title and text. Notes come before patterns; a part may match one note only.
// Parts linked to an organ note in manifest.json (data/anatomy/stages.json, body stage) also count as covered.
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const ROOT = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const DATA = path.join(ROOT, 'wwwroot', 'data', 'anatomy');
const base = (n) => n.replace(/\.(l|r)$/i, '');

const catalog = JSON.parse(fs.readFileSync(path.join(DATA, 'body-catalog.json'), 'utf8')).structures;
// Parts already linked to one of the organ notes in manifest.json (tools/map-body-structures.mjs) count as covered;
// a part's own note, when written, is shown instead.
const stages = JSON.parse(fs.readFileSync(path.join(DATA, 'stages.json'), 'utf8'));
const bodyStage = (Array.isArray(stages) ? stages : stages.stages).find((s) => s.id === 'body');
const organNote = new Set(Object.values(bodyStage.structures).flat().map(base));
const systems = [...new Set(catalog.map((c) => c.s))].sort();
const problems = [];
const missing = {};
let total = 0;
let covered = 0;

for (const system of systems) {
  const parts = [...new Set(catalog.filter((c) => c.s === system).map((c) => base(c.n)))];
  const file = path.join(DATA, 'notes', `${system}.json`);
  let notes = [];
  let patterns = [];
  if (fs.existsSync(file)) {
    let data;
    try {
      data = JSON.parse(fs.readFileSync(file, 'utf8'));
    } catch (e) {
      problems.push(`${system}.json: ${e.message}`);
      data = {};
    }
    if (data.system !== system) problems.push(`${system}.json: "system" must be "${system}"`);
    if (data.reviewStatus !== 'draft' && data.reviewStatus !== 'reviewed') problems.push(`${system}.json: reviewStatus must be draft or reviewed`);
    notes = data.notes ?? [];
    patterns = (data.patterns ?? []).map((p) => {
      try {
        return { ...p, rx: new RegExp(p.re) };
      } catch (e) {
        problems.push(`${system}.json pattern ${p.re}: ${e.message}`);
        return { ...p, rx: /$^/ };
      }
    });
    const known = new Set(parts);
    const seen = new Map();
    for (const [i, n] of [...notes, ...patterns].entries()) {
      const where = `${system}.json ${n.re ? `pattern ${n.re}` : `note ${i + 1} (${n.parts?.[0] ?? '?'})`}`;
      for (const k of ['d', 'f', 'c']) if (!n[k] || n[k].trim().length < 12) problems.push(`${where}: "${k}" is missing or too short`);
      if (!n.re && !n.parts?.length) problems.push(`${where}: no parts`);
      for (const p of n.parts ?? []) {
        if (!known.has(p)) problems.push(`${where}: no part named "${p}" in ${system}`);
        if (seen.has(p)) problems.push(`${where}: "${p}" already has a note (${seen.get(p)})`);
        seen.set(p, where);
      }
    }
    for (const p of patterns) if (!parts.some((x) => !seen.has(x) && p.rx.test(x))) problems.push(`${system}.json pattern ${p.re}: matches no part without a note`);
  }
  const byNote = new Set(notes.flatMap((n) => n.parts ?? []));
  const lacking = parts.filter((p) => !byNote.has(p) && !organNote.has(p) && !patterns.some((r) => r.rx.test(p)));
  missing[system] = lacking;
  total += parts.length;
  covered += parts.length - lacking.length;
  console.log(`${system.padEnd(15)} ${String(parts.length - lacking.length).padStart(4)} / ${String(parts.length).padStart(4)} parts with a note`);
}
console.log(`${'all'.padEnd(15)} ${String(covered).padStart(4)} / ${String(total).padStart(4)}`);
if (process.argv.includes('--missing')) for (const [s, list] of Object.entries(missing)) if (list.length) console.log(`\n## ${s} (${list.length})\n${list.join('\n')}`);
if (problems.length) console.error(`\n${problems.length} problem(s):\n${problems.join('\n')}`);
if (process.argv.includes('--check') && (problems.length || covered < total)) process.exit(1);
if (problems.length) process.exit(1);
