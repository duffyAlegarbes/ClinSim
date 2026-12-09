#!/usr/bin/env node
// Render the bedside tray and hands images from the installed equipment models.
// Rebuild and start the app first (new files in wwwroot are served only after a build), then:
//   node tools/render-thumbnails.mjs [baseUrl]
//
// For each "tray" entry in wwwroot/data/bedside/scene.json whose model is installed, renders a
// transparent 512 px WebP (three-quarter view, studio lighting) to wwwroot/images/bedside/<id>.webp,
// adds that file to the model's assets.json entry, and refreshes installed-models.json.
// EquipmentImage.razor then shows the render instead of the SVG drawing.

import { chromium } from 'playwright-core';
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { writeBedsideManifest } from './bedside-manifest.mjs';

const here = path.dirname(fileURLToPath(import.meta.url));
const ROOT = path.resolve(here, '..');
const WWWROOT = path.join(ROOT, 'wwwroot');
const base = process.argv[2] ?? 'http://localhost:5086';
const SIZE = 512;

const scene = JSON.parse(fs.readFileSync(path.join(WWWROOT, 'data/bedside/scene.json'), 'utf8'));
const installed = new Set(writeBedsideManifest());
const jobs = Object.entries(scene.tray ?? {}).filter(([id, model]) => {
  if (installed.has(model)) return true;
  console.log(`- ${id}: Model not installed: ${model}`);
  return false;
});
if (!jobs.length) {
  console.log('Nothing to render.');
  process.exit(0);
}

const browser = await chromium.launch({ channel: process.env.BROWSER_CHANNEL ?? 'msedge', headless: true, args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
const page = await browser.newPage();
await page.goto(base, { waitUntil: 'domcontentloaded' });

const outDir = path.join(WWWROOT, 'images/bedside');
fs.mkdirSync(outDir, { recursive: true });
const assetsPath = path.join(WWWROOT, 'data/assets.json');

for (const [id, model] of jobs) {
  const status = await page.evaluate(async (m) => (await fetch(m, { method: 'HEAD' })).status, model);
  if (status !== 200) {
    console.log(`x ${id}: the app returns ${status} for ${model}. New files are only served after a rebuild: run dotnet build, restart the app, then run this again.`);
    continue;
  }
  const dataUrl = await page.evaluate(async ([modelPath, size]) => {
    const THREE = await import('three');
    const { RoomEnvironment } = await import('three/addons/environments/RoomEnvironment.js');
    const { getLoader, fetchGlb } = await import('./js/viewer/loading.js');
    const renderer = new THREE.WebGLRenderer({ antialias: true, alpha: true, preserveDrawingBuffer: true });
    renderer.setSize(size, size, false);
    renderer.outputColorSpace = THREE.SRGBColorSpace;
    renderer.toneMapping = THREE.ACESFilmicToneMapping;
    renderer.setClearColor(0x000000, 0);
    const sceneObj = new THREE.Scene();
    const pmrem = new THREE.PMREMGenerator(renderer);
    sceneObj.environment = pmrem.fromScene(new RoomEnvironment(), 0.04).texture;
    const key = new THREE.DirectionalLight(0xfff4ea, 1.4);
    key.position.set(3, 5, 4);
    sceneObj.add(key);

    const url = new URL(modelPath, document.baseURI).href;
    const gltf = await getLoader().parseAsync(await fetchGlb(url), url.substring(0, url.lastIndexOf('/') + 1));
    const obj = gltf.scene;
    const box = new THREE.Box3().setFromObject(obj);
    obj.position.sub(box.getCenter(new THREE.Vector3()));
    sceneObj.add(obj);
    const radius = box.getSize(new THREE.Vector3()).length() / 2;
    const camera = new THREE.PerspectiveCamera(30, 1, radius / 100, radius * 100);
    const dist = radius / Math.sin(THREE.MathUtils.degToRad(15)) * 1.05;
    // Three-quarter view, unless the model is flat (laid out on a table): then look down its
    // thinnest axis with a slight tilt, so it is not seen edge-on.
    const s = box.getSize(new THREE.Vector3());
    const dims = [s.x, s.y, s.z];
    const thin = dims.indexOf(Math.min(...dims));
    const dir = new THREE.Vector3(0.8, 0.55, 1);
    if (dims[thin] < 0.2 * Math.max(...dims)) {
      dir.set(0.25, 0.25, 0.25).setComponent(thin, 1);
    }
    camera.position.copy(dir.normalize().multiplyScalar(dist));
    if (thin === 1 && dims[thin] < 0.2 * Math.max(...dims)) camera.up.set(0, 0, -1);
    camera.lookAt(0, 0, 0);
    renderer.render(sceneObj, camera);
    const out = renderer.domElement.toDataURL('image/webp', 0.9);
    renderer.dispose();
    pmrem.dispose();
    return out;
  }, [model, SIZE]);

  const file = path.join(outDir, `${id}.webp`);
  fs.writeFileSync(file, Buffer.from(dataUrl.split(',')[1], 'base64'));
  const rel = `images/bedside/${id}.webp`;

  // Credit the render under the model's entry (same author and licence).
  let s = fs.readFileSync(assetsPath, 'utf8');
  const modelLine = `"${model}"`;
  if (!s.includes(`"${rel}"`) && s.includes(modelLine)) {
    s = s.replace(new RegExp(`("${model.replace(/[.*+?^${}()|[\]\\/]/g, '\\$&')}")(\\s*\\])`), `$1,\n        "${rel}"$2`);
    JSON.parse(s);
    fs.writeFileSync(assetsPath, s);
  } else if (!s.includes(modelLine)) {
    console.warn(`! ${id}: ${model} has no assets.json entry; run tools/ingest-bedside-models.mjs first`);
  }
  console.log(`+ ${id}: ${rel} (${(fs.statSync(file).size / 1024).toFixed(0)} KB) from ${model}`);
}

await browser.close();
writeBedsideManifest();
console.log('Done. Rebuild or restart the app so the new images are served.');
