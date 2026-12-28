// GLB loading shared by the anatomy and bedside viewers: one loader with Draco and meshopt
// decoders, a fetch that reports missing files as "Model not installed: <path>", and disposal.

import { BufferAttribute } from 'three';
import { GLTFLoader } from 'three/addons/loaders/GLTFLoader.js';
import { DRACOLoader } from 'three/addons/loaders/DRACOLoader.js';
import { MeshoptDecoder } from 'three/addons/libs/meshopt_decoder.module.js';

const DRACO_PATH = new URL('../lib/three/addons/libs/draco/gltf/', import.meta.url).href;

// One shared loader set: decoders are heavy and safe to reuse across viewers.
let sharedLoader = null;
export function getLoader() {
    if (sharedLoader) return sharedLoader;
    const draco = new DRACOLoader();
    draco.setDecoderPath(DRACO_PATH);
    sharedLoader = new GLTFLoader();
    sharedLoader.setDRACOLoader(draco);
    sharedLoader.setMeshoptDecoder(MeshoptDecoder);
    return sharedLoader;
}

export class ModelMissingError extends Error {
    constructor(path) {
        super(`Model not installed: ${path}`);
        this.path = path;
    }
}

/** Fetch a GLB and fail clearly if it is absent (including hosts that answer 404s with index.html). */
export async function fetchGlb(url, signal) {
    let res;
    try {
        res = await fetch(url, { signal });
    } catch (err) {
        if (err.name === 'AbortError') throw err;
        throw new ModelMissingError(url);
    }
    const type = res.headers.get('content-type') ?? '';
    if (!res.ok || type.includes('text/html')) throw new ModelMissingError(url);
    return res.arrayBuffer();
}

/**
 * Download model files in the background, one at a time, without parsing them. The service worker (or the browser
 * HTTP cache in development) keeps the bytes, so loading the model later, or after a refresh, needs no download.
 * Skipped when the browser asks to save data or the connection is 2G. Errors are ignored: this is only a head start.
 */
export function prefetchGlbs(urls) {
    const c = navigator.connection;
    if (c?.saveData || /2g/.test(c?.effectiveType ?? '')) return;
    (async () => {
        for (const url of urls ?? []) {
            try {
                const res = await fetch(url, { priority: 'low' });
                if (res.ok) await res.arrayBuffer();
            } catch { /* offline or missing: the real load reports it */ }
        }
    })();
}

/**
 * Shrink decoded geometry in place. Draco unpacks to 32-bit indices and normals; 16 bits hold the same
 * values, and three.js keeps one copy in memory and one on the GPU, so every byte saved counts twice.
 */
export function compactGeometry(object) {
    const done = new Set();
    object.traverse((o) => {
        const g = o.geometry;
        if (!o.isMesh || !g || done.has(g)) return;
        done.add(g);
        const { index, attributes: { position, normal } } = g;
        if (index?.array instanceof Uint32Array && position.count <= 65535) g.setIndex(new BufferAttribute(new Uint16Array(index.array), 1));
        if (normal?.array instanceof Float32Array && !normal.isInterleavedBufferAttribute) {
            const packed = new Int16Array(normal.count * 4); // 4 per vertex: GPUs want 4-byte alignment
            for (let i = 0; i < normal.count; i++)
                for (let a = 0; a < 3; a++) packed[i * 4 + a] = Math.round(Math.max(-1, Math.min(1, normal.array[i * 3 + a])) * 32767);
            g.setAttribute('normal', new BufferAttribute(packed, 4, true));
        }
    });
}

/** Dispose geometries, materials and textures under an object (skips shared outline materials). */
export function disposeObject(object) {
    object.traverse((o) => {
        if (o.userData.isOutline) return; // shared outline material, owned by HoverOutline
        if (o.geometry) o.geometry.dispose();
        const mats = o.material ? (Array.isArray(o.material) ? o.material : [o.material]) : [];
        for (const m of mats) {
            for (const value of Object.values(m)) {
                if (value && value.isTexture) value.dispose();
            }
            m.dispose();
        }
    });
}
