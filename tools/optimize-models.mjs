#!/usr/bin/env node
// Optimize downloaded source models into wwwroot/models/.
// Originals stay outside wwwroot (CLINSIM_ASSETS and CLINSIM_WORK below).
//
// Usage: node optimize-models.mjs [part of an output name ...]
//   CLINSIM_ASSETS  folder with nih/ and sketchfab/ downloads (default C:/DUFFY/ClinSim-assets)
//   CLINSIM_WORK    scratch folder holding the Sketchfab glTF converted to GLB (default C:/DUFFY/clinsim-work)
//
// Node names are preserved (no join/flatten) because the viewer maps
// structures and materials by node name.

import { NodeIO } from '@gltf-transform/core';
import { ALL_EXTENSIONS } from '@gltf-transform/extensions';
import { dedup, prune, weld, simplify, textureCompress, meshopt } from '@gltf-transform/functions';
import draco3d from 'draco3dgltf';
import { MeshoptDecoder, MeshoptEncoder, MeshoptSimplifier } from 'meshoptimizer';
import sharp from 'sharp';
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { bakeOcclusion } from './lib/occlusion.mjs';

const here = path.dirname(fileURLToPath(import.meta.url));
const ASSETS = process.env.CLINSIM_ASSETS ?? 'C:/DUFFY/ClinSim-assets';
const WORK = process.env.CLINSIM_WORK ?? 'C:/DUFFY/clinsim-work';
const OUT = path.resolve(here, '../wwwroot/models');

// ratio: target fraction of triangles kept by simplify (omit to skip).
// error: simplify error limit as a fraction of mesh size (default 0.001).
// occlusion: bake crease shading into the vertices (lib/occlusion.mjs).
// texture: max texture edge in px; secondaryTexture: max edge for
// metallicRoughness/specular/occlusion maps (defaults to texture).
const JOBS = [
  { src: `${ASSETS}/nih/vh_m_heart-nih3d.glb`, out: 'nih/heart-male.glb', ratio: 0.9 },
  { src: `${ASSETS}/nih/3d-vh-f-lung-nih3d.glb`, out: 'nih/lungs-female.glb', ratio: 0.5, error: 0.01 },
  { src: `${ASSETS}/nih/3d-vh-m-allen-brain-nih3d.glb`, out: 'nih/brain-male.glb', ratio: 0.25, error: 0.01, occlusion: true },
  { src: `${WORK}/sf-realistic_human_lungs.glb`, out: 'sketchfab/lungs-hero.glb', texture: 2048, secondaryTexture: 1024 },
  { src: `${WORK}/sf-human_heart_3d_model__anatomy__medical_project.glb`, out: 'sketchfab/heart.glb', texture: 1024 },
];

await Promise.all([MeshoptDecoder.ready, MeshoptEncoder.ready, MeshoptSimplifier.ready]);
const io = new NodeIO()
  .registerExtensions(ALL_EXTENSIONS)
  .registerDependencies({
    'draco3d.decoder': await draco3d.createDecoderModule(),
    'meshopt.decoder': MeshoptDecoder,
    'meshopt.encoder': MeshoptEncoder,
  });

const mb = (b) => (b / 1024 / 1024).toFixed(2) + ' MB';

const only = process.argv.slice(2);
for (const job of JOBS.filter((j) => !only.length || only.some((o) => j.out.includes(o)))) {
  if (!fs.existsSync(job.src)) {
    console.warn(`skip (missing source): ${job.src}`);
    continue;
  }
  const doc = await io.read(job.src);
  const steps = [dedup(), prune()];
  if (job.ratio) {
    steps.push(weld(), simplify({ simplifier: MeshoptSimplifier, ratio: job.ratio, error: job.error ?? 0.001 }));
  }
  if (doc.getRoot().listTextures().length) {
    const size = job.texture ?? 1024;
    const secondary = job.secondaryTexture ?? size;
    if (secondary !== size) {
      steps.push(textureCompress({ encoder: sharp, targetFormat: 'webp', resize: [secondary, secondary], slots: /^(metallicRoughness|specular|specularColor|occlusion)/ }));
    }
    steps.push(textureCompress({ encoder: sharp, targetFormat: 'webp', resize: [size, size] }));
  }
  await doc.transform(...steps);
  if (job.occlusion) bakeOcclusion(doc, { radius: 0.1 });
  await doc.transform(meshopt({ encoder: MeshoptEncoder, level: 'medium' }));

  const outPath = path.join(OUT, job.out);
  fs.mkdirSync(path.dirname(outPath), { recursive: true });
  await io.write(outPath, doc);
  console.log(`${job.out}: ${mb(fs.statSync(job.src).size)} -> ${mb(fs.statSync(outPath).size)}`);
}
