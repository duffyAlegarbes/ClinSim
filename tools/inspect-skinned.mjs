#!/usr/bin/env node
// Load a skinned GLB with three.js (textures stripped) and print where body parts end up after
// skinning, so a pose can be checked without opening the model.
//   node inspect-skinned.mjs <file.glb> [bone ...]
// Bone names may be given as in Blender (wrist.L); three.js strips the dots.
// Prints: per-bone centroid of the vertices it dominates (world, metres, +Y up, +Z front),
// mesh bounds, morph target names and vertex attributes.

import { NodeIO } from '@gltf-transform/core';
import { ALL_EXTENSIONS } from '@gltf-transform/extensions';
import { MeshoptDecoder } from 'meshoptimizer';
import * as THREE from 'three';
import { GLTFLoader } from 'three/examples/jsm/loaders/GLTFLoader.js';

const file = process.argv[2];
const want = process.argv.slice(3);
const bones = want.length ? want : ['head', 'neck01', 'spine03', 'upperleg02.L', 'lowerleg02.L', 'foot.L', 'upperarm02.L', 'lowerarm02.L', 'wrist.L', 'wrist.R', 'finger2-2.R'];

await MeshoptDecoder.ready;
const io = new NodeIO().registerExtensions(ALL_EXTENSIONS).registerDependencies({ 'meshopt.decoder': MeshoptDecoder });
const doc = await io.read(file);
for (const t of doc.getRoot().listTextures()) t.dispose();
for (const ext of doc.getRoot().listExtensionsUsed()) if (ext.extensionName === 'EXT_meshopt_compression') ext.dispose();
const glb = await io.writeBinary(doc);

const gltf = await new Promise((res, rej) => new GLTFLoader().parse(glb.buffer.slice(glb.byteOffset, glb.byteOffset + glb.byteLength), '', res, rej));
const scene = gltf.scene;
scene.updateMatrixWorld(true);

const sums = new Map();
const box = new THREE.Box3();
const v = new THREE.Vector3();
scene.traverse((o) => {
  if (!o.isSkinnedMesh) return;
  const pos = o.geometry.attributes.position;
  const si = o.geometry.attributes.skinIndex;
  const sw = o.geometry.attributes.skinWeight;
  const morphs = Object.keys(o.morphTargetDictionary ?? {});
  console.log(`mesh ${o.name}: ${pos.count} verts, attrs [${Object.keys(o.geometry.attributes).join(', ')}], morphs ${morphs.length}${morphs.length ? ': ' + morphs.join(' ') : ''}`);
  for (let i = 0; i < pos.count; i++) {
    o.getVertexPosition(i, v);
    v.applyMatrix4(o.matrixWorld);
    box.expandByPoint(v);
    let best = 0;
    for (let k = 1; k < 4; k++) if (sw.getComponent(i, k) > sw.getComponent(i, best)) best = k;
    if (sw.getComponent(i, best) < 0.6) continue;
    const name = o.skeleton.bones[si.getComponent(i, best)].name;
    const s = sums.get(name) ?? { x: 0, y: 0, z: 0, n: 0 };
    s.x += v.x; s.y += v.y; s.z += v.z; s.n++;
    sums.set(name, s);
  }
});
const f = (n) => (n >= 0 ? '+' : '') + n.toFixed(3);
console.log(`bounds min (${f(box.min.x)},${f(box.min.y)},${f(box.min.z)}) max (${f(box.max.x)},${f(box.max.y)},${f(box.max.z)})`);
for (const b of bones) {
  const s = sums.get(THREE.PropertyBinding.sanitizeNodeName(b));
  console.log(s ? `${b.padEnd(14)} (${f(s.x / s.n)},${f(s.y / s.n)},${f(s.z / s.n)}) n=${s.n}` : `${b.padEnd(14)} -`);
}
