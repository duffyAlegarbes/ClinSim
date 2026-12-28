// Rendering look for the anatomy viewer: image-based lighting, lights, the circular
// stage, and tissue materials for untextured models (presets in data/anatomy/materials.json).
// The stage (disc, orbit rings, contact shadow) is scenery, not anatomy; organs only
// ever come from .glb files.

import * as THREE from 'three';
import { RoomEnvironment } from 'three/addons/environments/RoomEnvironment.js';
import { HDRLoader } from 'three/addons/loaders/HDRLoader.js';

export const DEFAULT_HDRI = new URL('../../hdri/studio_small_09_1k.hdr', import.meta.url).href;
const MATERIALS_URL = new URL('../../data/anatomy/materials.json', import.meta.url).href;
const ORBIT_COLOR = 0x38bdf8;

// ---------- environment ----------

/**
 * PMREM environment from an HDRI, with RoomEnvironment shown first and kept as the
 * fallback when the HDRI is missing. hdriUrl null: RoomEnvironment only (phones; saves the 1.6 MB HDRI). regenerate() rebuilds it after WebGL context loss.
 */
export function createEnvironment(renderer, scene, hdriUrl = DEFAULT_HDRI) {
    const pmrem = new THREE.PMREMGenerator(renderer);
    let target = null;
    let hdr = null;
    let disposed = false;

    const swap = (rt) => {
        target?.dispose();
        target = rt;
        scene.environment = rt.texture;
    };
    const useRoom = () => {
        const room = new RoomEnvironment();
        swap(pmrem.fromScene(room, 0.04));
        room.dispose();
    };
    const useHdr = () => swap(pmrem.fromEquirectangular(hdr));

    useRoom();
    const ready = !hdriUrl ? Promise.resolve('room') : new HDRLoader()
        .loadAsync(hdriUrl)
        .then((tex) => {
            if (disposed) {
                tex.dispose();
                return 'cancelled';
            }
            tex.mapping = THREE.EquirectangularReflectionMapping;
            hdr = tex;
            useHdr();
            return 'hdri';
        })
        .catch(() => {
            console.warn(`[anatomyViewer] HDRI not found (${hdriUrl}); using RoomEnvironment.`);
            return 'room';
        });

    return {
        ready,
        regenerate() {
            if (disposed) return;
            if (hdr) useHdr();
            else useRoom();
        },
        dispose() {
            disposed = true;
            target?.dispose();
            hdr?.dispose();
            pmrem.dispose();
            scene.environment = null;
        },
    };
}

/** Soft warm key light, cool cyan rim light and a low fill. */
export function createLights(scene) {
    const group = new THREE.Group();
    const key = new THREE.DirectionalLight(0xfff4ea, 1.6);
    key.position.set(3, 5, 4);
    const rim = new THREE.DirectionalLight(0x7fdcff, 2.2);
    rim.position.set(-4, 2, -5);
    const fill = new THREE.HemisphereLight(0xffffff, 0xe6ecf2, 0.35);
    group.add(key, rim, fill);
    scene.add(group);
    return group;
}

// ---------- stage ----------

function radialTexture(stops) {
    const size = 256;
    const canvas = document.createElement('canvas');
    canvas.width = canvas.height = size;
    const ctx = canvas.getContext('2d');
    const g = ctx.createRadialGradient(size / 2, size / 2, 0, size / 2, size / 2, size / 2);
    for (const [at, color] of stops) g.addColorStop(at, color);
    ctx.fillStyle = g;
    ctx.fillRect(0, 0, size, size);
    const tex = new THREE.CanvasTexture(canvas);
    tex.colorSpace = THREE.SRGBColorSpace;
    return tex;
}

/**
 * Circular stage under the content: soft disc, contact shadow, a solid orbit ring and a
 * dashed counter-rotating ring. radius and floorY are in scene units.
 */
export function createStage(radius, floorY, { reducedMotion = false } = {}) {
    const group = new THREE.Group();
    group.position.y = floorY;
    const disposables = [];
    const track = (...items) => (disposables.push(...items), items[0]);

    const flat = (geometry, material, y) => {
        const mesh = new THREE.Mesh(track(geometry), track(material));
        mesh.rotation.x = -Math.PI / 2;
        mesh.position.y = y;
        mesh.renderOrder = -1;
        mesh.raycast = () => {}; // never pickable
        return mesh;
    };

    const discTex = track(radialTexture([[0, 'rgba(241,245,249,0.95)'], [0.7, 'rgba(226,232,240,0.55)'], [1, 'rgba(226,232,240,0)']]));
    group.add(flat(new THREE.CircleGeometry(radius * 1.35, 96), new THREE.MeshBasicMaterial({ map: discTex, transparent: true, depthWrite: false }), 0));

    const shadowTex = track(radialTexture([[0, 'rgba(15,23,42,0.32)'], [0.55, 'rgba(15,23,42,0.12)'], [1, 'rgba(15,23,42,0)']]));
    group.add(flat(new THREE.CircleGeometry(radius * 0.75, 64), new THREE.MeshBasicMaterial({ map: shadowTex, transparent: true, depthWrite: false }), radius * 0.002));

    const ring = flat(new THREE.RingGeometry(radius * 1.2, radius * 1.212, 160), new THREE.MeshBasicMaterial({ color: ORBIT_COLOR, transparent: true, opacity: 0.6, depthWrite: false, side: THREE.DoubleSide }), radius * 0.004);
    group.add(ring);

    const dashPts = [];
    const dashR = radius * 1.06;
    for (let i = 0; i <= 192; i++) {
        const a = (i / 192) * Math.PI * 2;
        dashPts.push(new THREE.Vector3(Math.cos(a) * dashR, radius * 0.004, Math.sin(a) * dashR));
    }
    const dashGeo = track(new THREE.BufferGeometry().setFromPoints(dashPts));
    const dashed = new THREE.Line(dashGeo, track(new THREE.LineDashedMaterial({ color: ORBIT_COLOR, dashSize: radius * 0.04, gapSize: radius * 0.035, transparent: true, opacity: 0.45, depthWrite: false })));
    dashed.computeLineDistances();
    dashed.raycast = () => {};
    group.add(dashed);

    return {
        group,
        update(dt) {
            if (reducedMotion) return;
            ring.rotation.z += dt * 0.12;
            dashed.rotation.y -= dt * 0.08;
        },
        dispose() {
            group.removeFromParent();
            disposables.forEach((d) => d.dispose());
        },
    };
}

// ---------- tissue materials ----------

let configPromise = null;
/** Load (once) and compile data/anatomy/materials.json. Resolves to null if missing. */
export function loadMaterialConfig() {
    configPromise ??= fetch(MATERIALS_URL)
        .then((r) => (r.ok ? r.json() : null))
        .then((cfg) => {
            if (!cfg) return null;
            return {
                presets: cfg.presets ?? {},
                rules: (cfg.rules ?? []).map((r) => ({
                    role: r.role ? new RegExp(r.role, 'i') : null,
                    node: r.node ? new RegExp(r.node, 'i') : null,
                    material: r.material ? new RegExp(r.material, 'i') : null,
                    preset: r.preset,
                })),
            };
        })
        .catch(() => null)
        .then((cfg) => {
            if (!cfg) configPromise = null; // failed download: the next model tries again
            return cfg;
        });
    return configPromise;
}

// 3D value noise, two octaves; used as a height field for procedural bump (no UVs needed).
// Sampled in world space (metres): quantized glTF positions make object space unusable.
const NOISE_GLSL = /* glsl */ `
varying vec3 vTissuePos;
uniform float uTissueBump;
uniform float uTissueFreq;
float tsHash(vec3 p) { p = fract(p * 0.3183099 + 0.1); p *= 17.0; return fract(p.x * p.y * p.z * (p.x + p.y + p.z)); }
float tsNoise(vec3 x) {
    vec3 i = floor(x); vec3 f = fract(x); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(mix(tsHash(i), tsHash(i + vec3(1,0,0)), f.x), mix(tsHash(i + vec3(0,1,0)), tsHash(i + vec3(1,1,0)), f.x), f.y),
               mix(mix(tsHash(i + vec3(0,0,1)), tsHash(i + vec3(1,0,1)), f.x), mix(tsHash(i + vec3(0,1,1)), tsHash(i + vec3(1,1,1)), f.x), f.y), f.z);
}
float tsHeight(vec3 p) { return tsNoise(p) * 0.65 + tsNoise(p * 2.7) * 0.35; }
`;

// Baked crease shading (attribute _AO, tools/lib/occlusion.mjs). uAoStrength is shared by the viewer's
// materials: it drops when parts are taken away, because the baked neighbours are then gone.
const AO_GLSL = /* glsl */ `
{
    float ao = mix(1.0, vTissueAo, uAoStrength);
    // Light bounces between surfaces of the same colour, so creases go deeper in hue, not grey (Jimenez et al. 2016).
    vec3 a = 2.0404 * diffuseColor.rgb - 0.3324;
    vec3 b = -4.7951 * diffuseColor.rgb + 0.6417;
    vec3 c = 2.7552 * diffuseColor.rgb + 0.6903;
    vec3 bounce = max(vec3(ao), ((ao * a + b) * ao + c) * ao);
    reflectedLight.indirectDiffuse *= bounce;
    reflectedLight.directDiffuse *= mix(vec3(1.0), bounce, 0.7);
    reflectedLight.indirectSpecular *= ao * ao;
    reflectedLight.directSpecular *= ao;
    #ifdef USE_CLEARCOAT
        clearcoatSpecularIndirect *= ao * ao;
        clearcoatSpecularDirect *= ao;
    #endif
    #ifdef USE_SHEEN
        sheenSpecularIndirect *= ao;
        sheenSpecularDirect *= ao;
    #endif
}
`;

const BUMP_GLSL = /* glsl */ `
{
    // Bump from a procedural height field (same maths as three's perturbNormalArb).
    float h = tsHeight(vTissuePos * uTissueFreq) * uTissueBump * 0.25 / uTissueFreq;
    vec3 dpdx = dFdx(-vViewPosition);
    vec3 dpdy = dFdy(-vViewPosition);
    float dhdx = dFdx(h);
    float dhdy = dFdy(h);
    vec3 r1 = cross(dpdy, normal);
    vec3 r2 = cross(normal, dpdx);
    float det = dot(dpdx, r1);
    vec3 grad = sign(det) * (dhdx * r1 + dhdy * r2);
    normal = normalize(abs(det) * normal - grad);
}
`;

/** Add procedural bump ({ strength, frequency } or null) and baked crease shading (shared uniform or null). */
function addTissueShading(material, bump, aoStrength) {
    if (!bump && !aoStrength) return;
    material.onBeforeCompile = (shader) => {
        let { vertexShader: vs, fragmentShader: fs } = shader;
        if (bump) {
            shader.uniforms.uTissueBump = { value: bump.strength };
            shader.uniforms.uTissueFreq = { value: bump.frequency };
            vs = vs
                .replace('#include <common>', '#include <common>\nvarying vec3 vTissuePos;')
                .replace('#include <begin_vertex>', '#include <begin_vertex>\nvTissuePos = (modelMatrix * vec4(transformed, 1.0)).xyz;');
            fs = fs
                .replace('#include <common>', `#include <common>\n${NOISE_GLSL}`)
                .replace('#include <normal_fragment_maps>', `#include <normal_fragment_maps>\n${BUMP_GLSL}`);
        }
        if (aoStrength) {
            shader.uniforms.uAoStrength = aoStrength;
            vs = vs
                .replace('#include <common>', '#include <common>\nattribute float _ao;\nvarying float vTissueAo;')
                .replace('#include <begin_vertex>', '#include <begin_vertex>\nvTissueAo = _ao;');
            fs = fs
                .replace('#include <common>', '#include <common>\nvarying float vTissueAo;\nuniform float uAoStrength;')
                .replace('#include <aomap_fragment>', `#include <aomap_fragment>\n${AO_GLSL}`);
        }
        shader.vertexShader = vs;
        shader.fragmentShader = fs;
    };
    const key = `clinsim-tissue${bump ? '-bump' : ''}${aoStrength ? '-ao' : ''}`;
    material.customProgramCacheKey = () => key;
}

function makePresetMaterial(name, p, { bump, simple, aoStrength }) {
    const base = {
        name: `tissue:${name}`,
        color: new THREE.Color(p.color ?? '#cccccc'),
        roughness: p.roughness ?? 0.5,
        metalness: 0,
    };
    // Weak devices: one highlight layer instead of up to three.
    const m = simple ? new THREE.MeshStandardMaterial(base) : new THREE.MeshPhysicalMaterial({
        ...base,
        clearcoat: p.clearcoat ?? 0,
        clearcoatRoughness: p.clearcoatRoughness ?? 0.3,
        sheen: p.sheen ?? 0,
        sheenColor: new THREE.Color(p.sheenColor ?? '#ffffff'),
        sheenRoughness: p.sheenRoughness ?? 0.5,
    });
    if (p.opacity < 1) {
        m.userData.baseOpacity = p.opacity; // setModelOpacity scales this
        m.opacity = p.opacity;
        m.transparent = true;
        m.depthWrite = false;
    }
    addTissueShading(m, bump && (p.bump ?? 0) > 0 ? { strength: p.bump, frequency: p.bumpScale ?? 150 } : null, aoStrength);
    return m;
}

function hasTexture(material) {
    return !!(material.map || material.normalMap || material.emissiveMap);
}

/**
 * Replace materials on untextured meshes with tissue presets chosen by rule.
 * Textured meshes keep their own materials. Returns the number of meshes changed.
 * role: the model's role, for rules that apply to one body system. simple: cheaper material for weak devices.
 * aoStrength: shared { value } uniform for the baked crease shading.
 */
export function applyTissueMaterials(object, config, { bump = true, simple = false, role = '', aoStrength = null } = {}) {
    if (!config) return 0;
    const cache = new Map();
    const replaced = new Set();
    let changed = 0;

    object.traverse((o) => {
        if (!o.isMesh || Array.isArray(o.material) || hasTexture(o.material)) return;
        const names = [];
        for (let n = o; n; n = n.parent) {
            if (n.name) names.push(n.name.replace(/_/g, ' '));
            if (n.userData?.za_name) names.push(n.userData.za_name);
            if (n === object) break;
        }
        const nodeText = names.join(' | ');
        const matName = o.material.name ?? '';
        const rule = config.rules.find((r) => (!r.role || r.role.test(role)) && (!r.node || r.node.test(nodeText)) && (!r.material || r.material.test(matName)));
        const preset = rule && config.presets[rule.preset];
        if (!preset) return;
        const ao = o.geometry.attributes._ao ? aoStrength : null;
        const key = `${rule.preset}${ao ? '+ao' : ''}`;
        if (!cache.has(key)) cache.set(key, makePresetMaterial(rule.preset, preset, { bump, simple, aoStrength: ao }));
        replaced.add(o.material);
        o.material = cache.get(key);
        o.userData.tissue = rule.preset;
        changed++;
    });

    // Originals no longer referenced by any mesh in this model can go.
    const stillUsed = new Set();
    object.traverse((o) => o.isMesh && stillUsed.add(o.material));
    for (const m of replaced) if (!stillUsed.has(m)) m.dispose();
    return changed;
}
