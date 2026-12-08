#!/usr/bin/env node
// Inspect GLB files without opening them by hand.
// Prints file size, node/mesh/triangle counts, materials, textures and node names.
//
// Usage:
//   node inspect-glb.mjs <file-or-folder> [...more] [--md out.md] [--max-names N]
//
// --md writes a Markdown inventory (used for docs/model-inventory.md).
// --max-names caps the node-name list per file (default: all).

import { NodeIO } from '@gltf-transform/core';
import { ALL_EXTENSIONS } from '@gltf-transform/extensions';
import draco3d from 'draco3dgltf';
import { MeshoptDecoder } from 'meshoptimizer';
import { getBounds } from '@gltf-transform/functions';
import fs from 'node:fs';
import path from 'node:path';

const args = process.argv.slice(2);
let mdOut = null;
let maxNames = Infinity;
const inputs = [];
for (let i = 0; i < args.length; i++) {
  if (args[i] === '--md') mdOut = args[++i];
  else if (args[i] === '--max-names') maxNames = Number(args[++i]);
  else inputs.push(args[i]);
}
if (inputs.length === 0) {
  console.error('Usage: node inspect-glb.mjs <file-or-folder> [...] [--md out.md] [--max-names N]');
  process.exit(1);
}

function collect(p) {
  const stat = fs.statSync(p);
  if (stat.isFile()) return p.toLowerCase().endsWith('.glb') ? [p] : [];
  return fs.readdirSync(p).sort().flatMap((f) => collect(path.join(p, f)));
}

const files = inputs.flatMap(collect);
await MeshoptDecoder.ready;
const io = new NodeIO()
  .registerExtensions(ALL_EXTENSIONS)
  .registerDependencies({
    'draco3d.decoder': await draco3d.createDecoderModule(),
    'meshopt.decoder': MeshoptDecoder,
  });

const mb = (bytes) => (bytes / 1024 / 1024).toFixed(2) + ' MB';

function primitiveTriangles(prim) {
  const mode = prim.getMode();
  const idx = prim.getIndices();
  const pos = prim.getAttribute('POSITION');
  const count = idx ? idx.getCount() : pos ? pos.getCount() : 0;
  if (mode === 4) return Math.floor(count / 3); // TRIANGLES
  if (mode === 5 || mode === 6) return Math.max(0, count - 2); // STRIP / FAN
  return 0; // points / lines
}

async function inspect(file) {
  const doc = await io.read(file);
  const root = doc.getRoot();
  const size = fs.statSync(file).size;

  const meshTris = new Map();
  for (const mesh of root.listMeshes()) {
    meshTris.set(mesh, mesh.listPrimitives().reduce((s, p) => s + primitiveTriangles(p), 0));
  }

  // Walk scene graph so instanced meshes count once per node.
  const names = [];
  let triangles = 0;
  let meshNodes = 0;
  const walk = (node, depth) => {
    const mesh = node.getMesh();
    if (mesh) {
      meshNodes++;
      triangles += meshTris.get(mesh) ?? 0;
    }
    const extras = node.getExtras() ?? {};
    names.push({ depth, name: node.getName() || '(unnamed)', mesh: !!mesh, za: extras.za_name });
    for (const child of node.listChildren()) walk(child, depth + 1);
  };
  for (const scene of root.listScenes()) for (const n of scene.listChildren()) walk(n, 0);

  const textures = root.listTextures();
  const scene = root.getDefaultScene() ?? root.listScenes()[0];
  const fmt = (v) => v.map((x) => +x.toFixed(3));
  let bounds = null;
  if (scene) {
    const b = getBounds(scene);
    bounds = { min: fmt(b.min), max: fmt(b.max), size: fmt(b.max.map((m, i) => m - b.min[i])) };
  }
  return {
    bounds,
    file: path.basename(file),
    rel: file,
    size,
    nodes: root.listNodes().length,
    meshes: root.listMeshes().length,
    meshNodes,
    triangles,
    materials: root.listMaterials().map((m) => m.getName() || '(unnamed)'),
    textures: textures.map((t) => {
      const s = t.getSize();
      return `${t.getName() || t.getURI() || '(embedded)'} ${t.getMimeType()} ${s ? s.join('x') : '?'}`;
    }),
    extensions: root.listExtensionsUsed().map((e) => e.extensionName),
    names,
  };
}

const results = [];
for (const f of files) {
  try {
    results.push(await inspect(f));
  } catch (err) {
    results.push({ file: path.basename(f), rel: f, error: String(err?.message ?? err) });
  }
}

for (const r of results) {
  if (r.error) {
    console.log(`${r.rel}: ERROR ${r.error}`);
    continue;
  }
  console.log(
    `${r.rel}\n  size ${mb(r.size)} | nodes ${r.nodes} | meshes ${r.meshes} | mesh nodes ${r.meshNodes} | triangles ${r.triangles.toLocaleString('en-US')}`
  );
  console.log(`  extensions: ${r.extensions.join(', ') || 'none'}`);
  if (r.bounds) console.log(`  bounds: min [${r.bounds.min}] max [${r.bounds.max}] size [${r.bounds.size}]`);
  console.log(`  materials (${r.materials.length}): ${r.materials.slice(0, 12).join(', ')}${r.materials.length > 12 ? ', ...' : ''}`);
  if (r.textures.length) console.log(`  textures: ${r.textures.join('; ')}`);
  const shown = r.names.slice(0, maxNames);
  for (const n of shown) console.log(`  ${'  '.repeat(n.depth)}${n.name}${n.za && n.za !== n.name ? `  [za_name: ${n.za}]` : ''}`);
  if (r.names.length > shown.length) console.log(`  ... ${r.names.length - shown.length} more`);
}

if (mdOut) {
  const lines = [];
  lines.push('# Model inventory', '');
  lines.push(`Generated by \`tools/inspect-glb.mjs\` on ${new Date().toISOString().slice(0, 10)}. Do not edit by hand; re-run the script.`, '');
  lines.push('| File | Size | Nodes | Meshes | Triangles | Extensions |', '|---|---:|---:|---:|---:|---|');
  for (const r of results) {
    if (r.error) lines.push(`| ${r.rel.replace(/\\/g, '/')} | ERROR | | | | ${r.error} |`);
    else lines.push(`| ${r.rel.replace(/\\/g, '/')} | ${mb(r.size)} | ${r.nodes} | ${r.meshes} | ${r.triangles.toLocaleString('en-US')} | ${r.extensions.join(', ')} |`);
  }
  lines.push('');
  for (const r of results) {
    if (r.error) continue;
    lines.push(`## ${r.rel.replace(/\\/g, '/')}`, '');
    lines.push(`- Size: ${mb(r.size)}; nodes ${r.nodes}; meshes ${r.meshes}; mesh nodes ${r.meshNodes}; triangles ${r.triangles.toLocaleString('en-US')}`);
    lines.push(`- Extensions: ${r.extensions.join(', ') || 'none'}`);
    if (r.bounds) lines.push(`- World bounds (glTF units, Y up): min [${r.bounds.min.join(', ')}], max [${r.bounds.max.join(', ')}], size [${r.bounds.size.join(', ')}]`);
    lines.push(`- Materials (${r.materials.length}): ${r.materials.join(', ')}`);
    if (r.textures.length) lines.push(`- Textures: ${r.textures.join('; ')}`);
    lines.push('', `<details><summary>Node tree (${r.names.length} nodes)</summary>`, '', '```');
    const shown = r.names.slice(0, maxNames);
    for (const n of shown) lines.push(`${'  '.repeat(n.depth)}${n.name}${n.za && n.za !== n.name ? `  [za_name: ${n.za}]` : ''}`);
    if (r.names.length > shown.length) lines.push(`... ${r.names.length - shown.length} more`);
    lines.push('```', '', '</details>', '');
  }
  fs.writeFileSync(mdOut, lines.join('\n'));
  console.log(`\nWrote ${mdOut}`);
}
