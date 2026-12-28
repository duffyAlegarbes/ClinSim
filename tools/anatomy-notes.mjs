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
// The organ close-ups (every other stage in stages.json) are checked too: Z-Anatomy parts use the body notes,
// the Allen brain and the lungs and heart overview use notes/closeups.json.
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

// Organ close-ups: read the part names from the models themselves.
const WWW = path.join(ROOT, 'wwwroot');
const EXPORT_NODE = /^(Sketchfab_model|RootNode)$|\.fbx$|_(Material[.\d]*|thairoid01:lungh_part\d+)_\d+$/; // as in viewer/interaction.js
const partNames = (url) => {
  const b = fs.readFileSync(path.join(WWW, url));
  const { nodes } = JSON.parse(b.subarray(20, 20 + b.readUInt32LE(12)));
  const hasMesh = (i) => nodes[i].mesh !== undefined || (nodes[i].children ?? []).some(hasMesh);
  return nodes.filter((n, i) => n.name && hasMesh(i) && !EXPORT_NODE.test(n.name)).map((n) => n.name);
};
const closeUpFile = JSON.parse(fs.readFileSync(path.join(DATA, 'notes', 'closeups.json'), 'utf8'));
const closeUpNotes = new Map();
for (const n of closeUpFile.notes) {
  for (const k of ['d', 'f', 'c']) if (!n[k] || n[k].trim().length < 12) problems.push(`closeups.json (${n.parts?.[0]}): "${k}" is missing or too short`);
  for (const p of n.parts) {
    if (closeUpNotes.has(p)) problems.push(`closeups.json: "${p}" has two notes`);
    closeUpNotes.set(p, n);
  }
}
const bodyNames = new Set(catalog.filter((c) => !(missing[c.s] ?? []).includes(base(c.n))).map((c) => c.n));
const closeBase = (n) => (n.startsWith('Allen_') ? n.replace(/_[LR]$/, '') : base(n));
const used = new Set();
for (const stage of (Array.isArray(stages) ? stages : stages.stages).filter((s) => s.id !== 'body')) {
  const parts = [...new Set(stage.models.flatMap((m) => partNames(m.url)))];
  const lacking = parts.filter((p) => {
    if (closeUpNotes.has(closeBase(p))) { used.add(closeBase(p)); return false; }
    return !bodyNames.has(p);
  });
  missing[`close-up: ${stage.id}`] = lacking;
  total += parts.length;
  covered += parts.length - lacking.length;
  console.log(`${stage.id.padEnd(16)}${String(parts.length - lacking.length).padStart(4)} / ${String(parts.length).padStart(4)} parts with a note (close-up)`);
}
for (const p of closeUpNotes.keys()) if (!used.has(p)) problems.push(`closeups.json: no part named "${p}" in the close-up models`);

console.log(`${'all'.padEnd(15)} ${String(covered).padStart(4)} / ${String(total).padStart(4)}`);
if (process.argv.includes('--missing')) for (const [s, list] of Object.entries(missing)) if (list.length) console.log(`\n## ${s} (${list.length})\n${list.join('\n')}`);
if (problems.length) console.error(`\n${problems.length} problem(s):\n${problems.join('\n')}`);
if (process.argv.includes('--check') && (problems.length || covered < total)) process.exit(1);
if (problems.length) process.exit(1);
