#!/usr/bin/env node
// Render one organ image per anatomy stage for the case cards and the dashboard hero.
// Rebuild and start the app first (or serve a publish folder), then:
//   node tools/render-organ-thumbnails.mjs [baseUrl] [stageId ...]
//
// Uses the real anatomy viewer (same models, placement, materials and lighting as the
// Simulation page), renders each stage once offscreen and saves a transparent 640x480 WebP
// to wwwroot/images/organs/<stage>.webp. Nothing is rendered at runtime. Each image is
// credited by adding it to the files list of every model's assets.json entry, so it shows
// on the Credits page with the model's author and licence.

import { chromium } from 'playwright-core';
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const here = path.dirname(fileURLToPath(import.meta.url));
const WWWROOT = path.join(path.resolve(here, '..'), 'wwwroot');
const base = (process.argv[2] ?? 'http://localhost:5086').replace(/\/?$/, '/');
const only = process.argv.slice(3);
const W = 640;
const H = 480;

const stages = JSON.parse(fs.readFileSync(path.join(WWWROOT, 'data/anatomy/stages.json'), 'utf8')).stages
  .filter(s => !only.length || only.includes(s.id));
const assetsPath = path.join(WWWROOT, 'data/assets.json');
const outDir = path.join(WWWROOT, 'images/organs');
fs.mkdirSync(outDir, { recursive: true });

const browser = await chromium.launch({ channel: process.env.BROWSER_CHANNEL ?? 'msedge', headless: true, args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
const page = await browser.newPage({ viewport: { width: W, height: H } });
await page.emulateMedia({ reducedMotion: 'reduce' }); // camera snaps home, no idle turn
// A bare page under the app's base so the import map and relative model paths resolve.
await page.route(base + '__render', r => r.fulfill({
  contentType: 'text/html',
  body: `<!DOCTYPE html><html><head><base href="${new URL(base).pathname}">` +
    `<script type="importmap">${JSON.stringify(importMap())}</script></head>` +
    `<body style="margin:0"><div id="v" style="width:${W}px;height:${H}px"></div></body></html>`,
}));
await page.goto(base + '__render');

for (const stage of stages) {
  const missing = [];
  for (const m of stage.models ?? []) {
    if (!fs.existsSync(path.join(WWWROOT, m.url))) missing.push(m.url);
  }
  if (!stage.models?.length || missing.length) {
    console.log(`- ${stage.id}: Model not installed: ${missing.join(', ') || '(none configured)'}`);
    continue;
  }
  const result = await page.evaluate(async (st) => {
    const { createViewer } = await import('./js/anatomyViewer.js');
    const el = document.getElementById('v');
    const viewer = createViewer(el, { quality: 'high', autoRotate: false, hotspots: false }, null);
    const res = await viewer.loadStage(st);
    await new Promise(r => setTimeout(r, 1500)); // HDRI and stage disc settle
    viewer.renderer.render(viewer.scene, viewer.camera);
    const url = viewer.renderer.domElement.toDataURL('image/webp', 0.88);
    viewer.dispose();
    return { status: res?.status, missing: res?.missing ?? [], url };
  }, stage);
  if (result.status !== 'ready') {
    console.log(`x ${stage.id}: ${result.status}; missing ${result.missing.join(', ')}`);
    continue;
  }
  const rel = `images/organs/${stage.id}.webp`;
  const file = path.join(WWWROOT, rel);
  fs.writeFileSync(file, Buffer.from(result.url.split(',')[1], 'base64'));
  credit(rel, stage.models.map(m => m.url));
  console.log(`+ ${stage.id}: ${rel} (${(fs.statSync(file).size / 1024).toFixed(0)} KB, ${result.status})`);
}

await browser.close();
console.log('Done. Rebuild or restart the app so the new images are served.');

function importMap() {
  const html = fs.readFileSync(path.join(WWWROOT, 'index.html'), 'utf8');
  const m = html.match(/<script type="importmap">([\s\S]*?)<\/script>/);
  return m ? JSON.parse(m[1]) : {};
}

// Add the render to the files list of each source model's entry (same author and licence).
// Edits the text in place so the rest of the hand-formatted file is untouched.
function credit(rel, models) {
  let s = fs.readFileSync(assetsPath, 'utf8');
  for (const model of models) {
    const at = s.indexOf(`"${model}"`);
    if (at < 0) {
      console.warn(`! ${model} has no assets.json entry; the render ${rel} is not credited`);
      continue;
    }
    const close = s.indexOf(']', at);
    if (s.slice(at, close).includes(`"${rel}"`)) continue;
    if (!s.slice(at, close).includes('\n') && s.lastIndexOf('[', at) > s.lastIndexOf('\n', at)) {
      s = s.slice(0, close) + `, "${rel}"` + s.slice(close); // one-line list stays on one line
      continue;
    }
    const lineStart = s.lastIndexOf('\n', at) + 1;
    const indent = s.slice(lineStart, at).match(/^\s*/)[0];
    let end = close;
    while (/\s/.test(s[end - 1])) end--;
    s = s.slice(0, end) + `,\n${indent}"${rel}"` + s.slice(end);
  }
  JSON.parse(s);
  fs.writeFileSync(assetsPath, s);
}
