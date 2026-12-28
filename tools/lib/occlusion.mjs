// Bakes ambient occlusion (how enclosed each point of the surface is) into a glTF document as
// one byte per vertex, attribute _AO (1 = open, 0 = closed in). The viewer darkens creases and
// the gaps between parts with it (wwwroot/js/viewer/look.js), so no textures are needed.
//
// Call after simplify/weld and before draco/meshopt. Deterministic: same input, same output.

import { getBounds } from '@gltf-transform/functions';

const LEAF = 6;

/** Bounding volume hierarchy over a triangle soup (Float32Array, 9 numbers per triangle). */
function buildBvh(tris) {
  const n = tris.length / 9;
  const order = new Uint32Array(n);
  const cent = new Float32Array(n * 3);
  for (let i = 0; i < n; i++) {
    order[i] = i;
    for (let a = 0; a < 3; a++) cent[i * 3 + a] = (tris[i * 9 + a] + tris[i * 9 + 3 + a] + tris[i * 9 + 6 + a]) / 3;
  }
  const box = new Float32Array(n * 2 * 6 + 6);
  const left = new Int32Array(n * 2 + 1); // child index, or -1 - start for a leaf
  const count = new Int32Array(n * 2 + 1);
  let nodes = 1;
  const stack = [[0, 0, n]];
  while (stack.length) {
    const [node, start, end] = stack.pop();
    const lo = [Infinity, Infinity, Infinity], hi = [-Infinity, -Infinity, -Infinity];
    const clo = [Infinity, Infinity, Infinity], chi = [-Infinity, -Infinity, -Infinity];
    for (let i = start; i < end; i++) {
      const t = order[i];
      for (let a = 0; a < 3; a++) {
        for (let v = 0; v < 9; v += 3) {
          const x = tris[t * 9 + v + a];
          if (x < lo[a]) lo[a] = x;
          if (x > hi[a]) hi[a] = x;
        }
        const c = cent[t * 3 + a];
        if (c < clo[a]) clo[a] = c;
        if (c > chi[a]) chi[a] = c;
      }
    }
    box.set(lo, node * 6);
    box.set(hi, node * 6 + 3);
    const ext = [0, 1, 2].map((a) => chi[a] - clo[a]);
    const axis = ext.indexOf(Math.max(...ext));
    if (end - start <= LEAF || ext[axis] <= 0) {
      left[node] = -1 - start;
      count[node] = end - start;
      continue;
    }
    const mid = (start + end) >> 1;
    order.subarray(start, end).sort((a, b) => cent[a * 3 + axis] - cent[b * 3 + axis]);
    left[node] = nodes;
    stack.push([nodes, start, mid], [nodes + 1, mid, end]);
    nodes += 2;
  }
  return { tris, order, box, left, count };
}

const stack = new Int32Array(128);

/** Distance to the nearest triangle along a ray, or max if nothing is closer. */
function nearest({ tris, order, box, left, count }, ox, oy, oz, dx, dy, dz, max) {
  const ix = 1 / dx, iy = 1 / dy, iz = 1 / dz;
  let best = max;
  let sp = 0;
  stack[sp++] = 0;
  while (sp) {
    const node = stack[--sp];
    const b = node * 6;
    let t1 = (box[b] - ox) * ix, t2 = (box[b + 3] - ox) * ix;
    let tmin = Math.min(t1, t2), tmax = Math.max(t1, t2);
    t1 = (box[b + 1] - oy) * iy; t2 = (box[b + 4] - oy) * iy;
    tmin = Math.max(tmin, Math.min(t1, t2)); tmax = Math.min(tmax, Math.max(t1, t2));
    t1 = (box[b + 2] - oz) * iz; t2 = (box[b + 5] - oz) * iz;
    tmin = Math.max(tmin, Math.min(t1, t2)); tmax = Math.min(tmax, Math.max(t1, t2));
    if (tmax < Math.max(tmin, 0) || tmin > best) continue;
    if (left[node] >= 0) {
      stack[sp++] = left[node];
      stack[sp++] = left[node] + 1;
      continue;
    }
    const start = -1 - left[node];
    for (let i = start; i < start + count[node]; i++) {
      const t = order[i] * 9;
      const ax = tris[t], ay = tris[t + 1], az = tris[t + 2];
      const e1x = tris[t + 3] - ax, e1y = tris[t + 4] - ay, e1z = tris[t + 5] - az;
      const e2x = tris[t + 6] - ax, e2y = tris[t + 7] - ay, e2z = tris[t + 8] - az;
      const px = dy * e2z - dz * e2y, py = dz * e2x - dx * e2z, pz = dx * e2y - dy * e2x;
      const det = e1x * px + e1y * py + e1z * pz;
      if (det === 0) continue;
      const inv = 1 / det;
      const sx = ox - ax, sy = oy - ay, sz = oz - az;
      const u = (sx * px + sy * py + sz * pz) * inv;
      if (u < 0 || u > 1) continue;
      const qx = sy * e1z - sz * e1y, qy = sz * e1x - sx * e1z, qz = sx * e1y - sy * e1x;
      const v = (dx * qx + dy * qy + dz * qz) * inv;
      if (v < 0 || u + v > 1) continue;
      const d = (e2x * qx + e2y * qy + e2z * qz) * inv;
      if (d > 0 && d < best) best = d;
    }
  }
  return best;
}

/** Evenly spread directions over the sphere (the same for every vertex, so the result has no noise). */
function sphere(n) {
  return Array.from({ length: n }, (_, i) => {
    const y = 1 - (2 * (i + 0.5)) / n;
    const r = Math.sqrt(1 - y * y);
    const a = i * Math.PI * (3 - Math.sqrt(5)) + 0.1;
    return [Math.cos(a) * r, y, Math.sin(a) * r];
  });
}

/**
 * Bake _AO into every mesh of the document.
 * radius: how far a surface looks for neighbours, as a fraction of the model's height.
 * coverings: material-name pattern of sheets that wrap other parts (fascia). They are hidden by
 * default in the viewer, so they never shade the parts beneath them, only each other.
 */
export function bakeOcclusion(doc, { rays = 48, radius = 0.02, coverings = /^fascia$/i } = {}) {
  const root = doc.getRoot();
  const scene = root.getDefaultScene() ?? root.listScenes()[0];
  const { min, max } = getBounds(scene);
  const height = Math.max(...[0, 1, 2].map((i) => max[i] - min[i]));
  const reach = height * radius;
  const lift = height * 0.0002; // start just off the surface
  const buffer = root.listBuffers()[0];
  const dirs = sphere(rays);

  const items = [];
  const seen = new Set();
  scene.traverse((node) => {
    const m = node.getWorldMatrix();
    for (const prim of node.getMesh()?.listPrimitives() ?? []) {
      const pos = prim.getAttribute('POSITION');
      const nor = prim.getAttribute('NORMAL');
      if (!pos || !nor || prim.getMode() !== 4) continue;
      const n = pos.getCount();
      const P = new Float32Array(n * 3), N = new Float32Array(n * 3);
      const v = [0, 0, 0];
      for (let i = 0; i < n; i++) {
        pos.getElement(i, v);
        for (let a = 0; a < 3; a++) P[i * 3 + a] = m[a] * v[0] + m[4 + a] * v[1] + m[8 + a] * v[2] + m[12 + a];
        nor.getElement(i, v);
        // Rotation and uniform scale only (true for these models), so the matrix also turns normals.
        const w = [0, 1, 2].map((a) => m[a] * v[0] + m[4 + a] * v[1] + m[8 + a] * v[2]);
        const len = Math.hypot(...w) || 1;
        for (let a = 0; a < 3; a++) N[i * 3 + a] = w[a] / len;
      }
      const index = prim.getIndices()?.getArray() ?? Uint32Array.from({ length: n }, (_, i) => i);
      items.push({ prim, P, N, index, sheet: coverings.test(prim.getMaterial()?.getName() ?? ''), first: !seen.has(prim) });
      seen.add(prim);
    }
  });

  for (const sheet of [false, true]) {
    const group = items.filter((it) => it.sheet === sheet);
    if (!group.length) continue;
    const tris = new Float32Array(group.reduce((s, it) => s + it.index.length, 0) * 3);
    let o = 0;
    for (const it of group) for (const i of it.index) for (let a = 0; a < 3; a++) tris[o++] = it.P[i * 3 + a];
    const bvh = buildBvh(tris);

    for (const { prim, P, N, index, first } of group) {
      if (!first) continue; // a mesh used twice keeps the shading of its first place
      const n = P.length / 3;
      const ao = new Float32Array(n);
      for (let i = 0; i < n; i++) {
        const nx = N[i * 3], ny = N[i * 3 + 1], nz = N[i * 3 + 2];
        const x = P[i * 3] + nx * lift, y = P[i * 3 + 1] + ny * lift, z = P[i * 3 + 2] + nz * lift;
        let open = 0, total = 0;
        for (const [dx, dy, dz] of dirs) {
          const cos = dx * nx + dy * ny + dz * nz;
          if (cos < 0.08) continue;
          total += cos;
          open += cos * (nearest(bvh, x, y, z, dx, dy, dz, reach) / reach); // close neighbours darken most
        }
        ao[i] = total ? open / total : 1;
      }
      // One smoothing pass along the triangles hides single dark vertices.
      const sum = Float32Array.from(ao), cnt = new Float32Array(n).fill(1);
      for (let t = 0; t < index.length; t += 3)
        for (let k = 0; k < 3; k++) {
          const a = index[t + k], b = index[t + ((k + 1) % 3)];
          sum[a] += ao[b]; sum[b] += ao[a];
          cnt[a]++; cnt[b]++;
        }
      const bytes = Uint8Array.from(sum, (s, i) => Math.round((s / cnt[i]) * 255));
      prim.setAttribute('_AO', doc.createAccessor('ao').setType('SCALAR').setArray(bytes).setNormalized(true).setBuffer(buffer));
    }
  }
}
