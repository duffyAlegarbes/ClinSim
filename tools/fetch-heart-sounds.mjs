#!/usr/bin/env node
// Batch 2, Phase 21: real heart sounds for auscultation, from the CirCor DigiScope dataset
// (PhysioNet, Open Data Commons Attribution 1.0). Run from tools/ (needs ffmpeg on PATH):
//   node fetch-heart-sounds.mjs [--dry-run]
//
// Two normal recordings (no murmur, normal outcome), one slower and one faster, so the player can pick
// the one closest to the patient's heart rate and only nudge its speed. For each, two chest areas:
//   base (aortic valve area, AV) and apex (mitral valve area, MV).
// Each file is cut on whole cardiac cycles using the dataset's own segmentation (S1 onset to S1 onset),
// so it loops without a click, and saved as 16-bit PCM WAV at the dataset's 4 kHz (no lossy re-encoding;
// MP3 padding would put a gap in the loop). Writes wwwroot/audio/heart/*.wav and
// wwwroot/audio/heart/heart-sounds.json (file, area, beats, bpm) and credits them in wwwroot/data/assets.json.

import fs from 'node:fs';
import path from 'node:path';
import { execFileSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';

const here = path.dirname(fileURLToPath(import.meta.url));
const root = path.resolve(here, '..');
const outDir = path.join(root, 'wwwroot', 'audio', 'heart');
const work = process.env.CLINSIM_WORK ?? 'C:/DUFFY/clinsim-work/circor';
const dryRun = process.argv.includes('--dry-run');
const BASE = 'https://physionet.org/files/circor-heart-sound/1.0.3/training_data';
const BEATS = 8; // cycles per loop

// Chosen from training_data.csv: Adolescent, Murmur Absent, Outcome Normal, all four areas recorded,
// regular rhythm (beat-to-beat variation under 6%), every segment labelled.
const RECORDINGS = [
  { patient: '50017', speed: 'slow' },
  { patient: '50231', speed: 'fast' },
];
const AREAS = [
  { code: 'AV', area: 'base', label: 'Aortic area (base)' },
  { code: 'MV', area: 'apex', label: 'Mitral area (apex)' },
];

async function download(url, file) {
  if (fs.existsSync(file)) return;
  const res = await fetch(url, { redirect: 'follow' });
  if (!res.ok) throw new Error(`${res.status} ${url}`);
  fs.writeFileSync(file, Buffer.from(await res.arrayBuffer()));
}

/** S1 onsets from a CirCor .tsv (start, end, label; 1 = S1, 2 = systole, 3 = S2, 4 = diastole, 0 = unlabelled). */
function s1Onsets(tsvFile) {
  return fs.readFileSync(tsvFile, 'utf8').trim().split(/\r?\n/)
    .map((l) => l.split('\t').map(Number))
    .filter((r) => r[2] === 1)
    .map((r) => r[0]);
}

/** The run of BEATS cycles with the steadiest rhythm. */
function steadiestRun(onsets) {
  let best = null;
  for (let i = 0; i + BEATS < onsets.length; i++) {
    const iv = [];
    for (let k = i; k < i + BEATS; k++) iv.push(onsets[k + 1] - onsets[k]);
    const mean = iv.reduce((a, b) => a + b, 0) / iv.length;
    const cv = Math.sqrt(iv.reduce((a, b) => a + (b - mean) ** 2, 0) / iv.length) / mean;
    if (!best || cv < best.cv) best = { start: onsets[i], end: onsets[i + BEATS], bpm: 60 / mean, cv };
  }
  if (!best) throw new Error('recording too short');
  return best;
}

fs.mkdirSync(work, { recursive: true });
if (!dryRun) fs.mkdirSync(outDir, { recursive: true });
const manifest = [];

for (const rec of RECORDINGS) {
  for (const a of AREAS) {
    const stem = `${rec.patient}_${a.code}`;
    const wav = path.join(work, `${stem}.wav`);
    const tsv = path.join(work, `${stem}.tsv`);
    await download(`${BASE}/${stem}.wav`, wav);
    await download(`${BASE}/${stem}.tsv`, tsv);
    const run = steadiestRun(s1Onsets(tsv));
    const file = `heart-${a.area}-${rec.speed}.wav`;
    console.log(`${file}: patient ${rec.patient} ${a.code}, ${run.start.toFixed(3)}-${run.end.toFixed(3)} s, ${Math.round(run.bpm)} bpm, variation ${(run.cv * 100).toFixed(1)}%`);
    manifest.push({ file: `audio/heart/${file}`, area: a.area, areaLabel: a.label, bpm: Math.round(run.bpm), beats: BEATS, source: `CirCor ${stem}` });
    if (dryRun) continue;
    // Trim on cycle boundaries; normalise loudness gently so both recordings play at a similar level.
    execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-i', wav, '-ss', run.start.toFixed(4), '-to', run.end.toFixed(4),
      '-af', 'loudnorm=I=-20:TP=-2:LRA=11', '-ar', '4000', '-ac', '1', '-c:a', 'pcm_s16le', path.join(outDir, file)]);
  }
}

if (dryRun) process.exit(0);

fs.writeFileSync(path.join(outDir, 'heart-sounds.json'), JSON.stringify({
  _comment: 'Written by tools/fetch-heart-sounds.mjs. Normal heart sounds (no murmur) from the CirCor DigiScope dataset; the player picks the recording closest to the patient heart rate.',
  sounds: manifest,
}, null, 2) + '\n');

// Credits
const assetsFile = path.join(root, 'wwwroot', 'data', 'assets.json');
const registry = JSON.parse(fs.readFileSync(assetsFile, 'utf8'));
const entry = {
  id: 'circor-heart-sounds',
  category: 'Audio',
  title: 'Normal heart sounds (aortic and mitral areas)',
  files: [...manifest.map((m) => m.file), "audio/heart/heart-sounds.json"],
  source: 'The CirCor DigiScope Phonocardiogram Dataset, version 1.0.3 (PhysioNet)',
  url: 'https://physionet.org/content/circor-heart-sound/1.0.3/',
  license: 'Open Data Commons Attribution License v1.0',
  licenseUrl: 'https://physionet.org/content/circor-heart-sound/view-license/1.0.3/',
  author: 'Oliveira J, Renna F, Costa P, Nogueira M, Oliveira AC, Elola A, Ferreira C, Jorge A, Bahrami Rad A, Reyna M, Sameni R, Clifford G, Coimbra M',
  attribution: [
    'Oliveira J, et al. The CirCor DigiScope Dataset: From Murmur Detection to Murmur Classification. IEEE Journal of Biomedical and Health Informatics. 2022;26(6):2524-2535.',
    'Goldberger A, et al. PhysioBank, PhysioToolkit, and PhysioNet. Circulation. 2000;101(23):e215-e220.',
    `Recordings ${RECORDINGS.map((r) => r.patient).join(' and ')} (aortic and mitral areas).`,
  ],
  retrievedOn: new Date().toISOString().slice(0, 10),
  modified: `Cut to ${BEATS} whole cardiac cycles on the dataset's S1 annotations so they loop; loudness normalised; kept as 4 kHz WAV.`,
  notes: 'Normal recordings only (murmur absent, normal outcome). Played at the patient heart rate by small speed changes.',
};
const i = registry.assets.findIndex((a) => a.id === entry.id);
if (i >= 0) registry.assets[i] = entry; else registry.assets.push(entry);
registry.updatedOn = entry.retrievedOn;
fs.writeFileSync(assetsFile, JSON.stringify(registry, null, 2) + '\n');
console.log(`Wrote ${manifest.length} files and credited them in assets.json. Run node generate-attribution.mjs next.`);
