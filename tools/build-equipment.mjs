#!/usr/bin/env node
// Builds the ward room and bedside equipment (Batch 2, Phase 27): runs tools/blender/build-equipment.py in Blender,
// joins the parts of each file by material, compresses them and writes wwwroot/models/bedside/<name>.glb.
//   node tools/build-equipment.mjs
//     BLENDER  path to blender.exe (default: the newest one in Program Files)

import { NodeIO } from '@gltf-transform/core';
import { ALL_EXTENSIONS } from '@gltf-transform/extensions';
import { dedup, flatten, join, prune, weld, meshopt } from '@gltf-transform/functions';
import { MeshoptDecoder, MeshoptEncoder } from 'meshoptimizer';
import { execFileSync } from 'node:child_process';
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { writeBedsideManifest } from './bedside-manifest.mjs';

const here = path.dirname(fileURLToPath(import.meta.url));
const OUT = path.resolve(here, '../wwwroot/models/bedside');
const home = 'C:/Program Files/Blender Foundation';
const blender = process.env.BLENDER ?? path.join(home, fs.existsSync(home) ? fs.readdirSync(home).filter((d) => /^Blender \d/.test(d)).sort().at(-1) ?? '' : '', 'blender.exe');
if (!fs.existsSync(blender)) {
  console.error(`Blender not found (${blender}). Set BLENDER to its path.`);
  process.exit(1);
}

const raw = fs.mkdtempSync(path.join(os.tmpdir(), 'clinsim-equipment-'));
const log = execFileSync(blender, ['-b', '--factory-startup', '--python-exit-code', '1', '--python', path.join(here, 'blender/build-equipment.py'), '--', raw], { encoding: 'utf8' });
console.log(log.split('\n').filter((l) => l.includes('[build-equipment]')).join('\n'));

await Promise.all([MeshoptDecoder.ready, MeshoptEncoder.ready]);
const io = new NodeIO().registerExtensions(ALL_EXTENSIONS).registerDependencies({ 'meshopt.decoder': MeshoptDecoder, 'meshopt.encoder': MeshoptEncoder });
for (const f of fs.readdirSync(raw)) {
  const doc = await io.read(path.join(raw, f));
  await doc.transform(dedup(), flatten(), join(), weld(), prune(), meshopt({ encoder: MeshoptEncoder, level: 'medium' }));
  const to = path.join(OUT, f);
  await io.write(to, doc);
  console.log(`${f}: ${(fs.statSync(to).size / 1024).toFixed(0)} KB`);
}
fs.rmSync(raw, { recursive: true });
writeBedsideManifest();
