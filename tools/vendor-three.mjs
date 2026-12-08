#!/usr/bin/env node
// Copy the pinned three.js build and the addons the viewer uses into
// wwwroot/js/lib/three/ so the app works offline (no CDN).
//
// Usage: node tools/vendor-three.mjs   (version comes from tools/package.json)
//
// Layout (matches the import map in wwwroot/index.html):
//   js/lib/three/build/three.module.js, three.core.js   -> "three"
//   js/lib/three/addons/...                             -> "three/addons/..."
// Relative imports inside each addon are followed and copied too.

import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const here = path.dirname(fileURLToPath(import.meta.url));
const PKG = path.join(here, 'node_modules/three');
const OUT = path.resolve(here, '../wwwroot/js/lib/three');

const ADDONS = [
  'controls/OrbitControls.js',
  'loaders/GLTFLoader.js',
  'loaders/DRACOLoader.js',
  'loaders/HDRLoader.js',
  'environments/RoomEnvironment.js',
  'libs/meshopt_decoder.module.js',
  'renderers/CSS2DRenderer.js',
];
const STATIC = ['libs/draco/gltf/draco_decoder.js', 'libs/draco/gltf/draco_decoder.wasm', 'libs/draco/gltf/draco_wasm_wrapper.js'];

const version = JSON.parse(fs.readFileSync(path.join(PKG, 'package.json'), 'utf8')).version;
fs.rmSync(OUT, { recursive: true, force: true });

function copy(src, dest) {
  fs.mkdirSync(path.dirname(dest), { recursive: true });
  fs.copyFileSync(src, dest);
}

// Copy a JS module and every relative import it pulls in (bare "three" stays bare).
function copyModule(srcRoot, rel, destRoot, seen = new Set()) {
  const key = path.join(srcRoot, rel);
  if (seen.has(key)) return;
  seen.add(key);
  copy(key, path.join(destRoot, rel));
  const code = fs.readFileSync(key, 'utf8');
  const re = /(?:import|export)\s[^'"]*?from\s*['"](\.{1,2}\/[^'"]+)['"]|import\s*['"](\.{1,2}\/[^'"]+)['"]/g;
  for (const m of code.matchAll(re)) {
    const spec = m[1] ?? m[2];
    copyModule(srcRoot, path.normalize(path.join(path.dirname(rel), spec)), destRoot, seen);
  }
}

const seen = new Set();
copyModule(path.join(PKG, 'build'), 'three.module.js', path.join(OUT, 'build'), seen);
for (const a of ADDONS) copyModule(path.join(PKG, 'examples/jsm'), a, path.join(OUT, 'addons'), seen);
for (const s of STATIC) copy(path.join(PKG, 'examples/jsm', s), path.join(OUT, 'addons', s));
copy(path.join(PKG, 'LICENSE'), path.join(OUT, 'LICENSE'));
fs.writeFileSync(path.join(OUT, 'VERSION'), `three@${version}\n`);

const files = [];
const walk = (d) => fs.readdirSync(d, { withFileTypes: true }).forEach((e) => (e.isDirectory() ? walk(path.join(d, e.name)) : files.push(path.join(d, e.name))));
walk(OUT);
const total = files.reduce((s, f) => s + fs.statSync(f).size, 0);
console.log(`three@${version}: ${files.length} files, ${(total / 1024 / 1024).toFixed(2)} MB`);
for (const f of files) console.log('  ' + path.relative(OUT, f).replace(/\\/g, '/'));
