// GLB loading shared by the anatomy and bedside viewers: one loader with Draco and meshopt
// decoders, a fetch that reports missing files as "Model not installed: <path>", and disposal.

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
