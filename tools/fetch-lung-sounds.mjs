#!/usr/bin/env node
// Real lung sounds for auscultation, from "A dataset of lung sounds recorded from the chest wall using an electronic
// stethoscope" (Fraiwan M, Fraiwan L, Khassawneh B, Ibnian A; Mendeley Data V3, CC BY 4.0). Run from the repo root:
//   node tools/fetch-lung-sounds.mjs
//     CLINSIM_WORK  where the download is kept (default C:/DUFFY/clinsim-work/lung-sounds)
//
// Downloads "Audio Files.zip", checks its published SHA-256, extracts it with tar (Windows 10 and later have it), and
// cuts one loop per breath-sound pattern the player knows (vesicular, wheeze, crackles, bronchial) from a diaphragm-mode
// recording (100-500 Hz, the lung setting of the stethoscope). Each loop is LOOP_S seconds from the stretch with the
// fewest loud artefacts, its end crossfaded into its start so it repeats without a click, set to a common loudness and
// kept as 16-bit PCM WAV at the dataset's 4 kHz. Writes wwwroot/audio/lung/*.wav and lung-sounds.json, and credits them
// in wwwroot/data/assets.json. Diminished and absent breath sounds have no recording and stay synthesised.

import fs from 'node:fs';
import path from 'node:path';
import crypto from 'node:crypto';
import { execFileSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';

const here = path.dirname(fileURLToPath(import.meta.url));
const root = path.resolve(here, '..');
const outDir = path.join(root, 'wwwroot', 'audio', 'lung');
const work = process.env.CLINSIM_WORK ?? 'C:/DUFFY/clinsim-work/lung-sounds';
const ZIP_URL = 'https://data.mendeley.com/public-files/datasets/jwyy9np4gv/files/99d7bd63-eb5d-4000-9c2a-a8dd31168cbc/file_downloaded';
const ZIP_SHA256 = '8093b608584c631b016086e1f2df38f89db5eae0234a42fe9ab5cdaac7121d7c';
const LOOP_S = 12;
const FADE_S = 0.5;
const TARGET_RMS = 0.1;

// File names code the filter (D = diaphragm), patient, diagnosis, sound (N normal, E W expiratory wheeze,
// Crep crepitations, Bronchial), chest site (A/P anterior or posterior, L/R, U/M/L zone), age and sex.
const PICKS = [
  { pattern: 'vesicular', patient: 'P99', label: 'Normal vesicular breath sounds', diagnosis: 'healthy volunteer', site: 'posterior right middle zone' },
  { pattern: 'wheeze', patient: 'P58', label: 'Expiratory wheeze', diagnosis: 'asthma', site: 'posterior left middle zone' },
  { pattern: 'crackles', patient: 'P36', label: 'Crackles (crepitations)', diagnosis: 'pneumonia', site: 'posterior right middle zone' },
  { pattern: 'bronchial', patient: 'P69', label: 'Bronchial breath sounds', diagnosis: 'pneumonia', site: 'posterior right lower zone' },
];

function readWav(file) {
  const b = fs.readFileSync(file);
  if (b.toString('ascii', 0, 4) !== 'RIFF' || b.toString('ascii', 8, 12) !== 'WAVE') throw new Error(`not a WAV file: ${file}`);
  let p = 12, fmt = null, data = null;
  while (p + 8 <= b.length) {
    const id = b.toString('ascii', p, p + 4), size = b.readUInt32LE(p + 4);
    if (id === 'fmt ') fmt = { format: b.readUInt16LE(p + 8), channels: b.readUInt16LE(p + 10), rate: b.readUInt32LE(p + 12), bits: b.readUInt16LE(p + 22) };
    if (id === 'data') data = b.subarray(p + 8, Math.min(b.length, p + 8 + size));
    p += 8 + size + (size & 1);
  }
  if (!fmt || !data || fmt.format !== 1 || fmt.channels !== 1 || fmt.bits !== 16) throw new Error(`expected 16-bit mono PCM: ${file}`);
  const samples = new Float32Array(data.length >> 1);
  for (let i = 0; i < samples.length; i++) samples[i] = data.readInt16LE(i * 2) / 32768;
  return { rate: fmt.rate, samples };
}

function writeWav(file, rate, samples) {
  const b = Buffer.alloc(44 + samples.length * 2);
  b.write('RIFF', 0); b.writeUInt32LE(36 + samples.length * 2, 4); b.write('WAVE', 8);
  b.write('fmt ', 12); b.writeUInt32LE(16, 16); b.writeUInt16LE(1, 20); b.writeUInt16LE(1, 22);
  b.writeUInt32LE(rate, 24); b.writeUInt32LE(rate * 2, 28); b.writeUInt16LE(2, 32); b.writeUInt16LE(16, 34);
  b.write('data', 36); b.writeUInt32LE(samples.length * 2, 40);
  for (let i = 0; i < samples.length; i++) b.writeInt16LE(Math.round(Math.max(-1, Math.min(1, samples[i])) * 32767), 44 + i * 2);
  fs.writeFileSync(file, b);
}

/** Start of the LOOP_S + FADE_S stretch with the fewest loud artefacts (bumps and rubs), searched in 0.25 s steps. */
function quietestStart(s, rate) {
  const len = Math.round((LOOP_S + FADE_S) * rate);
  if (s.length < len) throw new Error('recording shorter than one loop');
  let best = 0, bestCount = Infinity;
  for (let start = 0; start + len <= s.length; start += Math.round(rate / 4)) {
    let count = 0;
    for (let i = start; i < start + len; i++) if (Math.abs(s[i]) > 0.8) count++;
    if (count < bestCount) (best = start, bestCount = count);
  }
  return best;
}

/** LOOP_S seconds whose last FADE_S seconds blend into the first, so the loop has no seam. */
function loop(s, rate) {
  const start = quietestStart(s, rate);
  const n = Math.round(LOOP_S * rate), f = Math.round(FADE_S * rate);
  const out = Float32Array.from(s.subarray(start, start + n));
  for (let i = 0; i < f; i++) {
    const t = 0.5 - 0.5 * Math.cos(Math.PI * (i / f)); // 0 -> 1
    out[i] = out[i] * t + s[start + n + i] * (1 - t);
  }
  // Common loudness, with a soft limit so a rare bump doesn't clip.
  const rms = Math.sqrt(out.reduce((a, v) => a + v * v, 0) / out.length);
  for (let i = 0; i < out.length; i++) out[i] = Math.tanh((out[i] * TARGET_RMS) / rms * 1.2) / 1.2;
  return { samples: out, startSeconds: start / rate };
}

// Download and extract (kept in the work folder; nothing from it is run).
fs.mkdirSync(work, { recursive: true });
const zip = path.join(work, 'Audio Files.zip');
if (!fs.existsSync(zip)) {
  const res = await fetch(ZIP_URL, { redirect: 'follow' });
  if (!res.ok) throw new Error(`${res.status} ${ZIP_URL}`);
  fs.writeFileSync(zip, Buffer.from(await res.arrayBuffer()));
}
const hash = crypto.createHash('sha256').update(fs.readFileSync(zip)).digest('hex');
if (hash !== ZIP_SHA256) throw new Error(`Audio Files.zip: SHA-256 ${hash}, expected ${ZIP_SHA256}`);
const extracted = path.join(work, 'audio');
if (!fs.existsSync(extracted)) {
  fs.mkdirSync(extracted);
  // Windows' own bsdtar reads zip files; a GNU tar earlier on PATH (Git Bash) does not.
  const tar = process.platform === 'win32' ? path.join(process.env.SystemRoot ?? 'C:/Windows', 'System32', 'tar.exe') : 'tar';
  try {
    execFileSync(tar, ['-xf', zip, '-C', extracted]);
  } catch (err) {
    fs.rmSync(extracted, { recursive: true, force: true });
    throw err;
  }
}
const all = [];
const walk = (d) => fs.readdirSync(d, { withFileTypes: true }).forEach((e) => (e.isDirectory() ? walk(path.join(d, e.name)) : all.push(path.join(d, e.name))));
walk(extracted);

fs.mkdirSync(outDir, { recursive: true });
const manifest = [];
for (const pick of PICKS) {
  const source = all.find((f) => path.basename(f).startsWith(`D${pick.patient}_`) && f.endsWith('.wav'));
  if (!source) throw new Error(`No diaphragm recording for ${pick.patient}`);
  const { rate, samples } = readWav(source);
  const cut = loop(samples, rate);
  const file = `lung-${pick.pattern}.wav`;
  writeWav(path.join(outDir, file), rate, cut.samples);
  console.log(`${file}: ${path.basename(source)}, from ${cut.startSeconds.toFixed(2)} s`);
  manifest.push({ file: `audio/lung/${file}`, pattern: pick.pattern, label: pick.label, diagnosis: pick.diagnosis, site: pick.site, seconds: LOOP_S, source: `Fraiwan et al. ${path.basename(source)}` });
}

fs.writeFileSync(path.join(outDir, 'lung-sounds.json'), JSON.stringify({
  _comment: 'Written by tools/fetch-lung-sounds.mjs. One real recording per breath-sound pattern (Fraiwan et al., CC BY 4.0), played at the recorded breathing rate. Diminished and absent breath sounds are synthesised.',
  reviewStatus: 'draft',
  reviewNotes: 'TODO(faculty): listen to each loop and confirm it is a fair example of its pattern for students (labels are the dataset authors\' annotations).',
  sounds: manifest,
}, null, 2) + '\n');

// Credits
const assetsFile = path.join(root, 'wwwroot', 'data', 'assets.json');
const registry = JSON.parse(fs.readFileSync(assetsFile, 'utf8'));
const entry = {
  id: 'fraiwan-lung-sounds',
  category: 'Audio',
  title: 'Lung sounds (vesicular, wheeze, crackles, bronchial)',
  files: [...manifest.map((m) => m.file), 'audio/lung/lung-sounds.json'],
  source: 'A dataset of lung sounds recorded from the chest wall using an electronic stethoscope, version 3 (Mendeley Data), doi:10.17632/jwyy9np4gv.3',
  url: 'https://data.mendeley.com/datasets/jwyy9np4gv/3',
  license: 'CC BY 4.0',
  licenseUrl: 'https://creativecommons.org/licenses/by/4.0/',
  author: 'Mohammad Fraiwan, Luay Fraiwan, Basheer Khassawneh, Ali Ibnian',
  attribution: [
    'Fraiwan M, Fraiwan L, Khassawneh B, Ibnian A. A dataset of lung sounds recorded from the chest wall using an electronic stethoscope. Mendeley Data, V3, 2021. doi:10.17632/jwyy9np4gv.3',
    'Fraiwan M, Fraiwan L, Khassawneh B, Ibnian A. A dataset of lung sounds recorded from the chest wall using an electronic stethoscope. Data in Brief. 2021;35:106913.',
    `Recordings ${PICKS.map((p) => p.patient).join(', ')} (diaphragm mode).`,
  ],
  retrievedOn: new Date().toISOString().slice(0, 10),
  modified: `Cut to ${LOOP_S} s loops (end crossfaded into the start), loudness matched; kept as 4 kHz WAV.`,
  notes: 'Real recordings from patients, labelled by the dataset authors. Played at the recorded breathing rate, not the patient\'s.',
};
const i = registry.assets.findIndex((a) => a.id === entry.id);
if (i >= 0) registry.assets[i] = entry; else registry.assets.push(entry);
registry.updatedOn = entry.retrievedOn;
fs.writeFileSync(assetsFile, JSON.stringify(registry, null, 2) + '\n');
console.log(`Wrote ${manifest.length} loops and credited them in assets.json.`);
