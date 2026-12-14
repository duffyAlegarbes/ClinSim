#!/usr/bin/env node
// Ingest the Sketchfab bedside downloads (docs/ClinSim_Bedside_3D_Plan.md, table 2b).
//
//   node tools/ingest-bedside-models.mjs [--dry-run]
//     CLINSIM_ASSETS  folder holding sketchfab-bedside/*.zip (default C:/DUFFY/ClinSim-assets)
//     CLINSIM_WORK    scratch folder for extraction (default C:/DUFFY/clinsim-work)
//
// For each zip it recognises:
//   1. extracts it (Windows tar) into CLINSIM_WORK/sketchfab-bedside/<id>/
//   2. reads Sketchfab's license.txt and refuses NonCommercial or NoDerivatives licences
//   3. optimises: dedup, prune, weld, simplify heavy meshes, WebP textures, meshopt
//   4. writes wwwroot/models/bedside/<file>.glb (the viewer sizes and places it from scene.json)
//   5. prints triangles, size, material and texture names for the brand check
//   6. adds a credit entry to wwwroot/data/assets.json, then regenerates ATTRIBUTION.md and
//      data/bedside/installed-models.json
// Zips are matched by file name; rename a zip if it isn't recognised.

import { NodeIO } from '@gltf-transform/core';
import { ALL_EXTENSIONS } from '@gltf-transform/extensions';
import { dedup, prune, weld, simplify, textureCompress, meshopt } from '@gltf-transform/functions';
import draco3d from 'draco3dgltf';
import { MeshoptDecoder, MeshoptEncoder, MeshoptSimplifier } from 'meshoptimizer';
import sharp from 'sharp';
import { execFileSync } from 'node:child_process';
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { writeBedsideManifest } from './bedside-manifest.mjs';

const here = path.dirname(fileURLToPath(import.meta.url));
const ROOT = path.resolve(here, '..');
const ASSETS = process.env.CLINSIM_ASSETS ?? 'C:/DUFFY/ClinSim-assets';
const WORK = process.env.CLINSIM_WORK ?? 'C:/DUFFY/clinsim-work';
const SRC = path.join(ASSETS, 'sketchfab-bedside');
const OUT = path.join(ROOT, 'wwwroot/models/bedside');
const DRY = process.argv.includes('--dry-run');

// match: tested against the zip file name. maxTris: simplify above this. ship: false = recognised
// but not used by the app yet (not written to wwwroot or credited).
export const MODELS = [
  { id: 'nrb-mask', match: /reserv|rebreath|nrb/i, file: 'nrb-mask.glb', title: 'RESERVER MASK', author: '星医療酸器 / Hoshi Iryo-Sanki (7634hosi)', uid: '5e5abaf999f04b47bbb493f1e2e383f1', maxTris: 12000 },
  { id: 'nasal-cannula', match: /nasal/i, file: 'nasal-cannula.glb', title: 'Nasal Cannula', author: '星医療酸器 / Hoshi Iryo-Sanki (7634hosi)', uid: 'aff737bc2ee54a10b5352f5de30a1c68', maxTris: 8000 },
  { id: 'pulse-oximeter', match: /oxim/i, file: 'pulse-oximeter.glb', title: 'Pulse Oximeter | Free Model', author: 'Nofil.Khan', uid: 'e3ad5ac95aed4546bb869fcd984a7a99', maxTris: 10000 },
  { id: 'bp-cuff', match: /sphyg|blood.?pressure/i, file: 'bp-cuff.glb', title: 'Sphygmomanometer Low Poly', author: 'TheGiwi', uid: '58f303b71fd047b0960785141485f8f0', maxTris: 8000 },
  { id: 'thermometer', match: /thermo/i, file: 'thermometer.glb', title: 'Digital thermometer', author: '星医療酸器 / Hoshi Iryo-Sanki (7634hosi)', uid: '5b8642731d324582ab75251f01cddf10', maxTris: 6000 },
  { id: 'stethoscope', match: /stetho/i, file: 'stethoscope.glb', title: 'Stethoscope low poly', author: 'zack424', uid: '1971543980c8432686c80fd41b5e7f12', maxTris: 10000 },
  { id: 'iv-stand', match: /stand|iv.?bag/i, file: 'iv-stand.glb', title: 'IV Stand and Bag', author: 'Somar52', uid: 'a93a8e70ecd2459c99e7812c6e09b88c', maxTris: 8000, ship: false },
  { id: 'iv-cannula', match: /suppl/i, file: 'iv-cannula.glb', title: 'IV Supplies', author: 'Ethan Cragun (EDIIIC)', uid: '577ee63d736a44cca98497ed60f8a3c1', maxTris: 12000 },
  { id: 'hospital-bed', match: /hospital.?bed|^bed/i, file: 'hospital-bed.glb', title: 'Hospital Bed', author: 'CobbleGames', uid: '02ab679ff3f24018a8bcaf30b3b2cd47', maxTris: 15000, ship: false },
  { id: 'hands', match: /hand/i, file: 'hands.glb', title: 'Female Hands - First Person Games', author: 'Saturniccc', uid: '31acd8d40f7f4066b1c1c167b9df7446', maxTris: 15000, ship: false },
  { id: 'flowmeter', match: /regulat|flow/i, file: 'flowmeter.glb', title: 'Oxygen Regulator Flow', author: '星医療酸器 / Hoshi Iryo-Sanki (7634hosi)', uid: '8e82a82d3fd34b6a945ae69df6cd129b', maxTris: 10000, ship: false },
  { id: 'overbed-table', match: /over.?bed|table/i, file: 'overbed-table.glb', title: 'Over Bed-table', author: 'Dwayne.Barnett', uid: 'c93acd5558564d4ab2c2c8b5a3cbc73e', maxTris: 4000 },
];

// Windows' bsdtar reads zips; Git's GNU tar (often first on PATH) does not.
const TAR = process.platform === 'win32' ? path.join(process.env.SystemRoot ?? 'C:/Windows', 'System32', 'tar.exe') : 'tar';

const mb = (b) => (b / 1024 / 1024).toFixed(2) + ' MB';

/** Licence text Sketchfab puts in every download. Returns { ok, license, reason }. */
export function checkLicense(text) {
  const t = text ?? '';
  if (/NonCommercial|\bNC\b|CC[- ]BY[- ]NC/i.test(t)) return { ok: false, reason: 'NonCommercial licence' };
  if (/NoDerivatives|\bND\b|CC[- ]BY[- ]ND/i.test(t)) return { ok: false, reason: 'NoDerivatives licence (cannot be simplified or recoloured)' };
  if (/CC0|Public Domain/i.test(t)) return { ok: true, license: 'CC0 1.0', url: 'https://creativecommons.org/publicdomain/zero/1.0/' };
  if (/CC[- ]BY[- ]SA|ShareAlike/i.test(t)) return { ok: true, license: 'CC BY-SA 4.0', url: 'https://creativecommons.org/licenses/by-sa/4.0/' };
  if (/CC[- ]BY|Attribution/i.test(t)) return { ok: true, license: 'CC BY 4.0', url: 'https://creativecommons.org/licenses/by/4.0/' };
  return { ok: false, reason: 'no recognisable licence in license.txt' };
}

function findFile(dir, re) {
  for (const e of fs.readdirSync(dir, { withFileTypes: true })) {
    const full = path.join(dir, e.name);
    if (e.isDirectory()) {
      const hit = findFile(full, re);
      if (hit) return hit;
    } else if (re.test(e.name)) return full;
  }
  return null;
}

function triangles(doc) {
  let n = 0;
  for (const mesh of doc.getRoot().listMeshes())
    for (const prim of mesh.listPrimitives()) {
      const idx = prim.getIndices();
      n += Math.floor((idx ? idx.getCount() : prim.getAttribute('POSITION').getCount()) / 3);
    }
  return n;
}

/** Insert an assets.json entry as text so the rest of the file keeps its formatting. */
function registerAsset(model, lic, retrieved) {
  const p = path.join(ROOT, 'wwwroot/data/assets.json');
  let s = fs.readFileSync(p, 'utf8');
  const id = `sketchfab-bedside-${model.id}`;
  if (s.includes(`"id": "${id}"`)) return false;
  const entry = {
    id,
    category: '3D model',
    title: `${model.title} (bedside ${model.id})`,
    files: [`models/bedside/${model.file}`], // render-thumbnails.mjs adds the tray image
    source: 'Sketchfab',
    url: `https://sketchfab.com/3d-models/${model.uid}`,
    license: lic.license,
    licenseUrl: lic.url,
    author: model.author,
    attribution: [`"${model.title}" by ${model.author} on Sketchfab - ${lic.license}`],
    retrievedOn: retrieved,
    modified: 'Optimised by tools/ingest-bedside-models.mjs (meshopt, WebP textures, simplified when heavy); scaled and placed at runtime from data/bedside/scene.json. Tray thumbnail rendered by tools/render-thumbnails.mjs.',
    notes: 'Brand check: no logos or brand text (confirm on the model page).',
  };
  const block = JSON.stringify(entry, null, 2).split('\n').map((l) => '    ' + l).join('\n') + ',\n';
  const marker = '    {\n      "id": "polyhaven-studio-small-09"';
  const at = s.replace(/\r\n/g, '\n').indexOf(marker);
  s = s.replace(/\r\n/g, '\n');
  s = at >= 0 ? s.slice(0, at) + block + s.slice(at) : s.replace(/\n  \]\n\}\s*$/, `,\n${block.replace(/,\n$/, '\n')}  ]\n}\n`);
  JSON.parse(s);
  fs.writeFileSync(p, s);
  return true;
}

async function main() {
  if (!fs.existsSync(SRC)) {
    console.log(`No downloads yet: create ${SRC} and save the Sketchfab glTF zips there (see docs/ClinSim_Bedside_3D_Plan.md, 2b).`);
    for (const m of MODELS) console.log(`  ${m.id.padEnd(15)} https://sketchfab.com/3d-models/${m.uid}`);
    return;
  }
  await Promise.all([MeshoptDecoder.ready, MeshoptEncoder.ready, MeshoptSimplifier.ready]);
  const io = new NodeIO()
    .registerExtensions(ALL_EXTENSIONS)
    .registerDependencies({ 'draco3d.decoder': await draco3d.createDecoderModule(), 'meshopt.decoder': MeshoptDecoder, 'meshopt.encoder': MeshoptEncoder });

  const zips = fs.readdirSync(SRC).filter((f) => /\.zip$/i.test(f));
  const used = new Set();
  const today = new Date().toISOString().slice(0, 10);
  let changed = 0;
  for (const model of MODELS) {
    const zip = zips.find((z) => !used.has(z) && model.match.test(z));
    if (!zip) {
      console.log(`- ${model.id}: no zip found (https://sketchfab.com/3d-models/${model.uid})`);
      continue;
    }
    used.add(zip);
    if (model.ship === false) {
      console.log(`- ${model.id}: ${zip} recognised, not used by the app yet (skipped)`);
      continue;
    }
    const dir = path.join(WORK, 'sketchfab-bedside', model.id);
    fs.rmSync(dir, { recursive: true, force: true });
    fs.mkdirSync(dir, { recursive: true });
    execFileSync(TAR, ['-xf', path.join(SRC, zip), '-C', dir]);

    const licFile = findFile(dir, /^licen[cs]e\.txt$/i);
    const lic = checkLicense(licFile ? fs.readFileSync(licFile, 'utf8') : '');
    if (!lic.ok) {
      console.log(`x ${model.id}: REFUSED (${lic.reason}) from ${zip}`);
      continue;
    }
    const src = findFile(dir, /\.gltf$/i) ?? findFile(dir, /\.glb$/i);
    if (!src) {
      console.log(`x ${model.id}: no .gltf or .glb inside ${zip}`);
      continue;
    }
    const doc = await io.read(src);
    const before = triangles(doc);
    const steps = [dedup(), prune(), weld()];
    if (before > model.maxTris) steps.push(simplify({ simplifier: MeshoptSimplifier, ratio: model.maxTris / before, error: 0.01 }));
    if (doc.getRoot().listTextures().length) steps.push(textureCompress({ encoder: sharp, targetFormat: 'webp', resize: [1024, 1024] }));
    steps.push(meshopt({ encoder: MeshoptEncoder, level: 'medium' }));
    await doc.transform(...steps);

    const out = path.join(OUT, model.file);
    const materials = doc.getRoot().listMaterials().map((m) => m.getName() || '(unnamed)');
    const textures = doc.getRoot().listTextures().map((t) => `${t.getName() || t.getURI() || '(unnamed)'}`);
    if (!DRY) {
      fs.mkdirSync(OUT, { recursive: true });
      await io.write(out, doc);
      if (registerAsset(model, lic, today)) changed++;
    }
    console.log(`+ ${model.id}: ${zip} -> models/bedside/${model.file} ${DRY ? '(dry run)' : mb(fs.statSync(out).size)}, ${before} -> ${triangles(doc)} tris, ${lic.license}`);
    console.log(`    brand check - materials: ${materials.join(', ') || 'none'}; textures: ${textures.join(', ') || 'none'}`);
  }
  for (const z of zips.filter((z) => !used.has(z))) console.log(`? ${z}: not recognised (rename it to include the item name)`);

  if (!DRY) {
    writeBedsideManifest();
    execFileSync(process.execPath, [path.join(here, 'generate-attribution.mjs')], { stdio: 'inherit' });
    console.log(`${changed} new credit entr${changed === 1 ? 'y' : 'ies'} in assets.json. Next: node tools/render-thumbnails.mjs <baseUrl>, then tune placements in data/bedside/scene.json.`);
  }
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) await main();
