#!/usr/bin/env node
// Optimise the bedside patient built by tools/blender/build-patient.py and write the
// swappable skin textures.
//
//   node optimize-bedside.mjs
//     CLINSIM_WORK   folder holding patient.raw.glb (default C:/DUFFY/clinsim-work)
//     MPFB_DATA      MPFB user data folder (default: Blender 5.3 extension data under %APPDATA%)
//
// Output (all CC0 MakeHuman content, registered in wwwroot/data/assets.json):
//   wwwroot/models/bedside/patient.glb          meshopt + WebP, skin at 2048 px
//   wwwroot/models/bedside/skins/<tone>.webp    one diffuse per skin tone, same UV layout
//
// Tone ids match wwwroot/data/bedside/presentation.json. The GLB embeds the "medium" skin.

import { NodeIO } from '@gltf-transform/core';
import { ALL_EXTENSIONS } from '@gltf-transform/extensions';
import { dedup, prune, textureCompress, meshopt } from '@gltf-transform/functions';
import { MeshoptDecoder, MeshoptEncoder } from 'meshoptimizer';
import sharp from 'sharp';
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { writeBedsideManifest } from './bedside-manifest.mjs';

const here = path.dirname(fileURLToPath(import.meta.url));
const WORK = process.env.CLINSIM_WORK ?? 'C:/DUFFY/clinsim-work';
const MPFB = process.env.MPFB_DATA
  ?? path.join(process.env.APPDATA ?? '', 'Blender Foundation/Blender/5.3/extensions/.user/blender_org/mpfb/data');
const OUT = path.resolve(here, '../wwwroot/models/bedside');

const SKIN_SIZE = 2048;
const OTHER_SIZE = 1024;

// tone id -> MPFB skin folder / diffuse file (all CC0: MakeHuman system assets and Skins 01).
export const SKINS = {
  light: ['middleage_caucasian_female', 'middleage_lightskinned_female_diffuse.png'],
  'light-medium': ['onlytheghosts_middle_aged_eurasian_female', 'middleage_eurasian_female_diffuse.png'],
  medium: ['middleage_asian_female', 'middleage_lightskinned_female_diffuse2.png'],
  'medium-dark': ['cutoff3d_indian_female_skin', 'indian_skin2e.png'],
  dark: ['middleage_african_female', 'middleage_darkskinned_female_diffuse.png'],
};

const mb = (b) => (b / 1024 / 1024).toFixed(2) + ' MB';

await Promise.all([MeshoptDecoder.ready, MeshoptEncoder.ready]);
const io = new NodeIO()
  .registerExtensions(ALL_EXTENSIONS)
  .registerDependencies({ 'meshopt.decoder': MeshoptDecoder, 'meshopt.encoder': MeshoptEncoder });

const src = path.join(WORK, 'patient.raw.glb');
if (!fs.existsSync(src)) {
  console.error(`missing ${src}: run tools/blender/build-patient.py first`);
  process.exit(1);
}
const doc = await io.read(src);
// Name the skin texture so it can be sized separately and found by the viewer.
for (const m of doc.getRoot().listMaterials()) if (m.getName() === 'skin') m.getBaseColorTexture()?.setName('skin').setURI('skin.png');
await doc.transform(
  dedup(),
  prune({ keepAttributes: true }),
  textureCompress({ encoder: sharp, targetFormat: 'webp', resize: [SKIN_SIZE, SKIN_SIZE], quality: 88, pattern: /^skin/ }),
  textureCompress({ encoder: sharp, targetFormat: 'webp', resize: [OTHER_SIZE, OTHER_SIZE], quality: 85, pattern: /^(?!skin)/ }),
  meshopt({ encoder: MeshoptEncoder, level: 'medium' }),
);

fs.mkdirSync(path.join(OUT, 'skins'), { recursive: true });
const outGlb = path.join(OUT, 'patient.glb');
await io.write(outGlb, doc);
console.log(`patient.glb: ${mb(fs.statSync(src).size)} -> ${mb(fs.statSync(outGlb).size)}`);

let total = fs.statSync(outGlb).size;
for (const [tone, [folder, file]] of Object.entries(SKINS)) {
  const from = path.join(MPFB, 'skins', folder, file);
  if (!fs.existsSync(from)) {
    console.warn(`skip ${tone}: missing ${from}`);
    continue;
  }
  const to = path.join(OUT, 'skins', `${tone}.webp`);
  await sharp(from).resize(SKIN_SIZE, SKIN_SIZE, { fit: 'fill' }).webp({ quality: 88 }).toFile(to);
  total += fs.statSync(to).size;
  console.log(`skins/${tone}.webp: ${mb(fs.statSync(to).size)} (${folder})`);
}
console.log(`bedside patient total: ${mb(total)}`);
writeBedsideManifest();
