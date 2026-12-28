#!/usr/bin/env node
// Extract compact organ GLBs from the Z-Anatomy system files in wwwroot/models/zanatomy.
// Output files are derivatives under the same license (CC BY-NC-SA 4.0) and must be
// listed in wwwroot/data/assets.json.
//
// Usage: node tools/extract-zanatomy.mjs [heart|lungs|kidneys|digestive ...]
//
// Each job keeps named nodes from one source file. `subtree: false` keeps the node
// but drops its children (e.g. keep the superior vena cava, drop the azygos system).
// Node names and extras (za_name) are preserved; the viewer maps structures by name.

import { NodeIO } from '@gltf-transform/core';
import { ALL_EXTENSIONS, EXTMeshoptCompression, KHRDracoMeshCompression } from '@gltf-transform/extensions';
import { prune, dedup, weld, simplify, meshopt } from '@gltf-transform/functions';
import draco3d from 'draco3dgltf';
import { MeshoptDecoder, MeshoptEncoder, MeshoptSimplifier } from 'meshoptimizer';
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { bakeOcclusion } from './lib/occlusion.mjs';

const here = path.dirname(fileURLToPath(import.meta.url));
const DIR = path.resolve(here, '../wwwroot/models/zanatomy');

const JOBS = [
  {
    src: 'cardiovascular.glb',
    out: 'heart.glb',
    ratio: 0.35,
    keep: [
      { name: 'Left atrium' },
      { name: 'Left ventricle' },
      { name: 'Right atrium' },
      { name: 'Right ventricle' },
      { name: 'Left coronary artery' },
      { name: 'Right coronary artery' },
      { name: 'Coronary sinus' },
      { name: 'Inferior leaflet of right atrioventricular valve' },
      { name: 'Posterior leaflet of left atrioventricular valve' },
      { name: 'Septal leaflet of right atrioventricular valve' },
      { name: 'Left coronary leaflet' },
      { name: 'Non-coronary leaflet' },
      { name: 'Right coronary leaflet' },
      { name: 'Anterior semilunar leaflet of pulmonary valve' },
      { name: 'Left semilunar leaflet of pulmonary valve' },
      { name: 'Right semilunar leaflet of pulmonary valve' },
      { name: 'Pulmonary trunk' },
      { name: 'Left pulmonary artery', subtree: false },
      { name: 'Right pulmonary artery', subtree: false },
      { name: 'Ascending aorta' },
      { name: 'Aortic arch', subtree: false },
      { name: 'Superior vena cava', subtree: false },
      { name: 'Inferior vena cava (thoracic part)', subtree: false },
      { name: 'Left inferior pulmonary vein', subtree: false },
      { name: 'Left superior pulmonary vein', subtree: false },
      { name: 'Right inferior pulmonary vein', subtree: false },
      { name: 'Right superior pulmonary vein', subtree: false },
    ],
  },
  {
    src: 'visceral.glb',
    out: 'lungs.glb',
    ratio: 0.35,
    keep: [
      { name: 'Inferior lobe of left lung' },
      { name: 'Superior lobe of left lung' },
      { name: 'Inferior lobe of right lung' },
      { name: 'Middle lobe of right lung' },
      { name: 'Superior lobe of right lung' },
      { name: 'Left main bronchus' },
      { name: 'Right main bronchus' },
      { name: 'Trachea' },
    ],
  },
  {
    src: 'visceral.glb',
    out: 'kidneys.glb',
    ratio: 0.5,
    keep: [
      { name: 'Kidney.l' },
      { name: 'Kidney.r' },
      { name: 'Renal pelvis.l' },
      { name: 'Renal pelvis.r' },
      { name: 'Ureter.l' },
      { name: 'Ureter.r' },
      { name: 'Urinary bladder' },
      { name: 'Suprarenal gland.l' },
      { name: 'Suprarenal gland.r' },
    ],
  },
  {
    src: 'visceral.glb',
    out: 'digestive.glb',
    ratio: 0.35,
    keep: [
      { name: 'Oesophagus' },
      { name: 'Stomach' },
      { name: 'Duodenum' },
      { name: 'Jejunum' },
      { name: 'Ascending colon' },
      { name: 'Transverse colon' },
      { name: 'Descending colon' },
      { name: 'Sigmoid colon' },
      { name: 'Vermiform appendix' },
      { name: 'Liver' },
      { name: 'Gallbladder' },
      { name: 'Bile duct' },
      { name: 'Pancreas' },
    ],
  },
];

await Promise.all([MeshoptDecoder.ready, MeshoptEncoder.ready, MeshoptSimplifier.ready]);
const io = new NodeIO()
  .registerExtensions(ALL_EXTENSIONS)
  .registerDependencies({
    'draco3d.decoder': await draco3d.createDecoderModule(),
    'draco3d.encoder': await draco3d.createEncoderModule(),
    'meshopt.decoder': MeshoptDecoder,
    'meshopt.encoder': MeshoptEncoder,
  });

const mb = (b) => (b / 1024 / 1024).toFixed(2) + ' MB';

const only = process.argv.slice(2);
for (const job of JOBS.filter((j) => !only.length || only.includes(path.basename(j.out, '.glb')))) {
  const srcPath = path.join(DIR, job.src);
  const doc = await io.read(srcPath);
  const root = doc.getRoot();
  const scene = root.getDefaultScene() ?? root.listScenes()[0];

  const byName = new Map(root.listNodes().map((n) => [n.getName(), n]));
  const keepNodes = new Set();
  const missing = [];
  for (const k of job.keep) {
    const node = byName.get(k.name);
    if (!node) {
      missing.push(k.name);
      continue;
    }
    if (k.subtree === false) {
      for (const child of node.listChildren()) node.removeChild(child);
    }
    keepNodes.add(node);
  }
  if (missing.length) console.warn(`${job.out}: missing nodes: ${missing.join(', ')}`);

  // Kept nodes must be scene roots (true for the names above); everything else is detached.
  for (const n of scene.listChildren()) if (!keepNodes.has(n)) scene.removeChild(n);
  for (const n of keepNodes) {
    if (!scene.listChildren().includes(n)) {
      const parent = n.getParentNode();
      if (parent) {
        n.setMatrix(n.getWorldMatrix());
        parent.removeChild(n);
      }
      scene.addChild(n);
    }
  }

  // Dispose every node not reachable from the kept roots (prune keeps orphaned nodes).
  const reachable = new Set();
  const visit = (n) => {
    reachable.add(n);
    n.listChildren().forEach(visit);
  };
  scene.listChildren().forEach(visit);
  for (const n of root.listNodes()) if (!reachable.has(n)) n.dispose();

  // Drop the Draco extension; output uses meshopt like the other optimized models.
  root.listExtensionsUsed()
    .filter((e) => e.extensionName === KHRDracoMeshCompression.EXTENSION_NAME)
    .forEach((e) => e.dispose());

  await doc.transform(
    prune(),
    dedup(),
    weld(),
    simplify({ simplifier: MeshoptSimplifier, ratio: job.ratio, error: 0.002 }),
  );
  bakeOcclusion(doc, { radius: 0.1 });
  await doc.transform(meshopt({ encoder: MeshoptEncoder, level: 'medium' }));

  const outPath = path.join(DIR, job.out);
  await io.write(outPath, doc);
  console.log(`${job.out}: from ${job.src}, ${keepNodes.size} root structures -> ${mb(fs.statSync(outPath).size)}`);
}
