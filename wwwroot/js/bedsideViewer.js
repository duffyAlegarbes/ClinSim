// ClinSim bedside 3D view (ES module): the patient in bed, devices on the patient, and live
// signs driven by the physiology engine. Loaded with dynamic import() by
// Components/BedsideViewport.razor.
//
//   const mod = await import('./js/bedsideViewer.js');
//   const v = mod.createBedsideViewer(container, { quality: 'auto' }, dotNetRef);
//   await v.load('data/bedside/scene.json', 'boy');  // patient id from scene.json "patients"; null = the default one
//   v.setPresentation({ cyanosis, skinCyanosis, cyanoticColor, accessoryMuscles, distress, diaphoresis, breathSeconds });
//   v.setSkinTone('medium'); await v.setDevices(['nrb-mask']); v.setActiveRegions(['face']);
//   v.dispose();
//
// Everything shown comes from .glb files listed in data/bedside/scene.json. A missing file is
// reported as "Model not installed: <path>"; nothing is drawn in its place.
//
// Live signs (values come from PatientPresentation, i.e. from the engine's vitals):
//   breathing      chest and abdomen vertices move along their normals at the RR (vertex shader)
//   accessory use  clavicles lift with each breath
//   distress       inner brows up, eyes narrowed, pursed lips on expiration (morph targets)
//   cyanosis       lips and nail beds (vertex-colour mask from the build) shift to grey-blue;
//                  the whole skin shifts slightly, by an amount that depends on the skin tone
//   diaphoresis    clearcoat sheen on the skin
//
// Picking: a raycast hit is mapped to the dominant bone of the hit vertex and from there to a
// body region (patterns in scene.json). Clicks and HTML drag-and-drop drops call
// OnRegionPicked(region, isDrop) on .NET.
//
// Callbacks to .NET (all optional):
//   OnViewerStatus(state, message)   loading | ready | missing | error | contextlost
//   OnModelsMissing(paths[])         optional models (bed, props, devices) that are not installed
//   OnRegionPicked(region, isDrop)

import * as THREE from 'three';
import { OrbitControls } from 'three/addons/controls/OrbitControls.js';
import { getLoader, fetchGlb, ModelMissingError, disposeObject } from './viewer/loading.js';
import { createEnvironment, createLights, createStage } from './viewer/look.js';

const REGIONS = ['face', 'chest', 'upper-arm', 'finger', 'forearm', 'groin']; // shader index = position + 1
const GLOW = new THREE.Color(0x38bdf8);
const CLICK_SLOP_PX = 4;
const TOUCH_SLOP_PX = 12; // a fingertip rolls a little during a tap
const BREATH_DEPTH_M = 0.007; // chest wall travel at peak inspiration (display only)
const CLAVICLE_LIFT_M = 0.012;
const QUALITY = {
    low: { pixelRatio: 1, antialias: false },
    medium: { pixelRatio: 1.5, antialias: true },
    high: { pixelRatio: 2, antialias: true },
};
const CHEST_BONES = /^(spine0[1-3]|breast[LR])$/;
const ABDOMEN_BONES = /^spine04$/;
const ANCHOR_BONES = {
    nose: 'head',
    mouth: 'head',
    rightIndexTip: 'finger2-3R',
    leftUpperArm: 'upperarm01L',
    rightForearm: 'lowerarm02R',
};

function detectQuality() {
    const mem = navigator.deviceMemory ?? 8;
    const cores = navigator.hardwareConcurrency ?? 8;
    if (mem <= 4 || cores <= 4) return 'low';
    if ((window.matchMedia?.('(pointer: coarse)').matches ?? false) || mem < 8) return 'medium';
    return 'high';
}

const ease = (x) => 0.5 - 0.5 * Math.cos(Math.PI * Math.min(1, Math.max(0, x)));
const approach = (cur, target, rate, dt) => cur + (target - cur) * Math.min(1, rate * dt);

// ---------- patient materials ----------

/** Uniforms shared by the body and gown materials. */
function createPatientUniforms() {
    return {
        uBreath: { value: 0 },
        uActive: { value: new Array(REGIONS.length + 1).fill(0) },
        uHover: { value: 0 },
        uGlow: { value: 0 },
        uGlowColor: { value: GLOW.clone() },
        uCyanColor: { value: new THREE.Color('#5F6690') },
        uCyanosis: { value: 0 },
        uSkinCyanosis: { value: 0 },
    };
}

function patchPatientMaterial(material, uniforms, { cyan }) {
    material.onBeforeCompile = (shader) => {
        Object.assign(shader.uniforms, uniforms);
        shader.vertexShader = shader.vertexShader
            .replace('#include <common>', `#include <common>
attribute float aRegion;
attribute float aBreath;
flat varying float vRegion;
uniform float uBreath;
${cyan ? 'attribute float aCyan;\nvarying float vCyan;' : ''}`)
            .replace('#include <begin_vertex>', `#include <begin_vertex>
transformed += normal * aBreath * ${cyan ? 'uBreath' : '(uBreath * 1.2 + 0.004)'}; // clothes stay outside the skin
vRegion = aRegion;
${cyan ? 'vCyan = aCyan;' : ''}`);
        shader.fragmentShader = shader.fragmentShader
            .replace('#include <common>', `#include <common>
flat varying float vRegion;
uniform float uActive[${REGIONS.length + 1}];
uniform float uHover;
uniform float uGlow;
uniform vec3 uGlowColor;
${cyan ? 'varying float vCyan;\nuniform vec3 uCyanColor;\nuniform float uCyanosis;\nuniform float uSkinCyanosis;' : ''}`)
            .replace('#include <map_fragment>', `#include <map_fragment>
${cyan ? 'diffuseColor.rgb = mix(diffuseColor.rgb, uCyanColor, clamp(vCyan * uCyanosis + uSkinCyanosis, 0.0, 1.0));' : ''}`)
            .replace('#include <emissivemap_fragment>', `#include <emissivemap_fragment>
{
    int ri = int(vRegion + 0.5);
    float act = 0.0;
    for (int i = 1; i < ${REGIONS.length + 1}; i++) { if (i == ri) act = uActive[i]; }
    float hov = (ri > 0 && abs(float(ri) - uHover) < 0.5) ? 1.0 : 0.0;
    totalEmissiveRadiance += uGlowColor * (act * uGlow + hov * act * 0.3);
}`);
    };
    material.customProgramCacheKey = () => `clinsim-patient-${cyan ? 1 : 0}`;
    material.needsUpdate = true;
}

/** Physical skin with a soft sheen; clearcoat is turned on for diaphoresis. */
function makeSkinMaterial(source) {
    const m = new THREE.MeshPhysicalMaterial({
        name: 'skin',
        map: source.map,
        roughness: 0.55,
        metalness: 0,
        sheen: 0.3,
        sheenRoughness: 0.6,
        sheenColor: new THREE.Color(0xffd5c2),
        clearcoat: 0,
        clearcoatRoughness: 0.25,
    });
    source.dispose();
    return m;
}

/** Dominant joint of a vertex (by skin weight). */
function dominantJoint(geometry, i) {
    const si = geometry.attributes.skinIndex;
    const sw = geometry.attributes.skinWeight;
    let best = 0;
    for (let k = 1; k < 4; k++) if (sw.getComponent(i, k) > sw.getComponent(i, best)) best = k;
    return si.getComponent(i, best);
}

/** Add aRegion, aBreath (and aCyan on the body) attributes from skin weights and COLOR_0. */
function addPatientAttributes(mesh, regionPatterns) {
    const g = mesh.geometry;
    const n = g.attributes.position.count;
    const bones = mesh.skeleton.bones;
    const jointRegion = bones.map((b) => {
        const idx = regionPatterns.findIndex((re) => re.test(b.name));
        return idx >= 0 ? idx + 1 : 0;
    });
    const chest = bones.map((b) => (CHEST_BONES.test(b.name) ? 1 : ABDOMEN_BONES.test(b.name) ? 0.6 : 0));
    const region = new Float32Array(n);
    const breath = new Float32Array(n);
    const si = g.attributes.skinIndex;
    const sw = g.attributes.skinWeight;
    for (let i = 0; i < n; i++) {
        region[i] = jointRegion[dominantJoint(g, i)];
        let b = 0;
        for (let k = 0; k < 4; k++) b += chest[si.getComponent(i, k)] * sw.getComponent(i, k);
        breath[i] = b;
    }
    g.setAttribute('aRegion', new THREE.BufferAttribute(region, 1));
    g.setAttribute('aBreath', new THREE.BufferAttribute(breath, 1));
    const color = g.attributes.color;
    if (color) {
        const cyan = new Float32Array(n);
        for (let i = 0; i < n; i++) cyan[i] = color.getX(i);
        g.setAttribute('aCyan', new THREE.BufferAttribute(cyan, 1));
        g.deleteAttribute('color');
    }
}

// ---------- device model filters (scene.json keepNodes / keepParts) ----------

/** Remove meshes whose name doesn't match (e.g. one catheter out of a supplies kit). */
function keepNodes(root, re) {
    const drop = [];
    root.traverse((o) => o.isMesh && !re.test(o.name) && drop.push(o));
    for (const o of drop) {
        o.removeFromParent();
        o.geometry.dispose();
    }
}

/**
 * Keep only the connected pieces of each mesh whose bounding-box centre (model space) is within
 * `tolerance` of one of the seed points; used when one mesh holds several separate items.
 */
function keepParts(root, seeds, tolerance) {
    root.updateMatrixWorld(true);
    const seedVecs = seeds.map((s) => new THREE.Vector3(...s));
    const v = new THREE.Vector3();
    root.traverse((o) => {
        if (!o.isMesh || !o.geometry.index) return;
        const g = o.geometry;
        const pos = g.attributes.position;
        const idx = g.index;
        const n = pos.count;
        // Weld by position, then union triangles into connected pieces.
        const rep = new Int32Array(n);
        const seen = new Map();
        for (let i = 0; i < n; i++) {
            const k = `${Math.round(pos.getX(i) * 1e4)},${Math.round(pos.getY(i) * 1e4)},${Math.round(pos.getZ(i) * 1e4)}`;
            if (!seen.has(k)) seen.set(k, i);
            rep[i] = seen.get(k);
        }
        const parent = new Int32Array(n).map((_, i) => i);
        const find = (a) => {
            while (parent[a] !== a) a = parent[a] = parent[parent[a]];
            return a;
        };
        const tris = idx.count / 3;
        for (let t = 0; t < tris; t++) {
            const a = find(rep[idx.getX(3 * t)]);
            parent[find(rep[idx.getX(3 * t + 1)])] = a;
            parent[find(rep[idx.getX(3 * t + 2)])] = a;
        }
        const boxes = new Map();
        for (let i = 0; i < n; i++) {
            const r = find(rep[i]);
            if (!boxes.has(r)) boxes.set(r, new THREE.Box3());
            boxes.get(r).expandByPoint(v.fromBufferAttribute(pos, i).applyMatrix4(o.matrixWorld));
        }
        const keep = new Set();
        for (const [r, b] of boxes) {
            const c = b.getCenter(new THREE.Vector3());
            if (seedVecs.some((s) => s.distanceTo(c) <= tolerance)) keep.add(r);
        }
        const out = [];
        for (let t = 0; t < tris; t++) {
            if (keep.has(find(rep[idx.getX(3 * t)]))) out.push(idx.getX(3 * t), idx.getX(3 * t + 1), idx.getX(3 * t + 2));
        }
        g.setIndex(out);
        // Bounds of the kept pieces only: computeBoundingBox would count the vertices no triangle uses any more.
        g.boundingBox = new THREE.Box3();
        for (const i of out) g.boundingBox.expandByPoint(v.fromBufferAttribute(pos, i));
        g.computeBoundingSphere();
    });
}

// ---------- viewer ----------

export class BedsideViewer {
    constructor() {
        this.disposed = false;
        this.abort = new AbortController(); // stops downloads when the learner leaves the bedside
        this.running = false;
        this.visible = true;
        this.contextLost = false;
        this.timer = new THREE.Timer();
        this.reducedMotion = window.matchMedia?.('(prefers-reduced-motion: reduce)').matches ?? false;
        this.scene = new THREE.Scene();
        this.world = new THREE.Group();
        this.patientRoot = new THREE.Group();
        this.world.add(this.patientRoot);
        this.scene.add(this.world);
        this.uniforms = createPatientUniforms();
        this.config = null;
        this.patientConfig = null;
        this.patient = null;
        this.pickables = [];
        this.morphMeshes = [];
        this.skinMaterial = null;
        this.skinTextures = new Map();
        this.toneId = null;
        this.anchors = {};
        this.bones = new Map();
        this.clavicles = [];
        this.devices = new Map(); // id -> { status, path, pivot }
        this.deviceLoads = new Map(); // id -> Promise
        this.shownDevices = new Set();
        this.withDevice = []; // scenery shown only with a device, such as the IV bag
        this.missing = new Set();
        this.activeRegions = new Set();
        this.hoverRegion = null;
        this.presentation = { cyanosis: 0, skinCyanosis: 0, accessoryMuscles: false, distress: false, diaphoresis: false, breathSeconds: 0 };
        this.face = { browInnerUp: 0, eyeSquint: 0, noseSneer: 0, pucker: 0, funnel: 0 };
        this.breathTime = 0;
        this.blinkIn = 3;
        this.blink = 0;
        this.pointerDown = null;
        this.pointerMove = null;

        this.onFrame = this.onFrame.bind(this);
        this.onVisibility = this.updateRunning.bind(this);
        this.onPointerDown = this.onPointerDown.bind(this);
        this.onPointerUp = this.onPointerUp.bind(this);
        this.onPointerMove = this.onPointerMove.bind(this);
        this.onPointerLeave = this.onPointerLeave.bind(this);
        this.onDragOver = this.onDragOver.bind(this);
        this.onDragLeave = this.onPointerLeave.bind(this);
        this.onDrop = this.onDrop.bind(this);
        this.onContextLost = this.onContextLost.bind(this);
        this.onContextRestored = this.onContextRestored.bind(this);
    }

    init(container, options = {}, dotNetRef = null) {
        this.container = container;
        this.dotNet = dotNetRef;
        const requested = options.quality ?? 'auto';
        this.quality = QUALITY[requested] ? requested : detectQuality();
        const tier = QUALITY[this.quality];
        const width = Math.max(1, container.clientWidth);
        const height = Math.max(1, container.clientHeight);

        this.camera = new THREE.PerspectiveCamera(32, width / height, 0.02, 50);
        this.renderer = new THREE.WebGLRenderer({ antialias: tier.antialias, alpha: true, powerPreference: 'high-performance' });
        this.renderer.outputColorSpace = THREE.SRGBColorSpace;
        this.renderer.toneMapping = THREE.ACESFilmicToneMapping;
        this.renderer.toneMappingExposure = 1.05;
        this.renderer.setPixelRatio(Math.min(window.devicePixelRatio || 1, tier.pixelRatio));
        this.renderer.setSize(width, height, false);
        const canvas = this.renderer.domElement;
        Object.assign(canvas.style, { width: '100%', height: '100%', display: 'block', touchAction: 'none' });
        container.replaceChildren(canvas);

        this.environment = createEnvironment(this.renderer, this.scene, options.hdri);
        this.scene.environmentIntensity = 0.85;
        createLights(this.scene);

        this.controls = new OrbitControls(this.camera, canvas);
        this.controls.enableDamping = true;
        this.controls.dampingFactor = 0.08;
        this.controls.minDistance = 0.5;
        this.controls.maxDistance = 4.5;
        this.controls.maxPolarAngle = Math.PI * 0.62;
        this.raycaster = new THREE.Raycaster();

        canvas.addEventListener('pointerdown', this.onPointerDown);
        canvas.addEventListener('pointerup', this.onPointerUp);
        canvas.addEventListener('pointermove', this.onPointerMove);
        canvas.addEventListener('pointerleave', this.onPointerLeave);
        canvas.addEventListener('webglcontextlost', this.onContextLost);
        canvas.addEventListener('webglcontextrestored', this.onContextRestored);
        container.addEventListener('dragover', this.onDragOver);
        container.addEventListener('dragleave', this.onDragLeave);
        container.addEventListener('drop', this.onDrop);
        document.addEventListener('visibilitychange', this.onVisibility);

        this.resizeObserver = new ResizeObserver(() => this.resize());
        this.resizeObserver.observe(container);
        this.intersectionObserver = new IntersectionObserver((entries) => {
            this.visible = entries.some((e) => e.isIntersecting);
            this.updateRunning();
        });
        this.intersectionObserver.observe(container);
        container.bedsideViewer = this; // for smoke tests
        this.updateRunning();
        return this;
    }

    // ---------- loading ----------

    /** Load scene.json, the patient (an id from "patients", or the default one) and the optional bed and props. */
    async load(sceneUrl, patientId = null) {
        if (this.disposed) return { status: 'cancelled', missing: [] };
        this.status('loading', '');
        try {
            const res = await fetch(sceneUrl);
            if (!res.ok) throw new ModelMissingError(sceneUrl);
            this.config = await res.json();
        } catch {
            this.status('missing', `Model not installed: ${sceneUrl}`);
            return { status: 'missing', missing: [sceneUrl] };
        }
        const cfg = this.config;
        if (patientId && !cfg.patients?.[patientId]) {
            // Never show another patient in place of the one the case asks for.
            this.status('missing', `Model not installed: patient "${patientId}" in ${sceneUrl}`);
            return { status: 'missing', missing: [patientId] };
        }
        this.patientConfig = patientId ? cfg.patients[patientId] : cfg.patient;
        // Which optional models are installed (written by tools/bedside-manifest.mjs).
        this.installed = await fetch(new URL(cfg.installed ?? 'data/bedside/installed-models.json', document.baseURI).href)
            .then((r) => (r.ok && !(r.headers.get('content-type') ?? '').includes('text/html') ? r.json() : null))
            .then((m) => (Array.isArray(m?.files) ? new Set(m.files) : null))
            .catch(() => null);
        const regionPatterns = REGIONS.map((r) => new RegExp(cfg.regions?.[r] ?? '^$'));

        let patientGltf;
        try {
            patientGltf = await this.loadGltf(this.patientConfig.model);
        } catch (err) {
            if (this.disposed) return { status: 'cancelled', missing: [] };
            if (err instanceof ModelMissingError) {
                this.status('missing', err.message);
                return { status: 'missing', missing: [err.path] };
            }
            this.status('error', String(err?.message ?? err));
            return { status: 'error', missing: [] };
        }
        if (this.disposed) {
            disposeObject(patientGltf.scene);
            return { status: 'cancelled', missing: [] };
        }
        this.setupPatient(patientGltf.scene, regionPatterns);

        // Optional scenery; reported but never replaced by a stand-in.
        const bed = cfg.bed ? await this.loadOptional(cfg.bed.model) : null;
        if (this.disposed) return { status: 'cancelled', missing: [] };
        this.placeBed(bed);
        for (const prop of cfg.props ?? []) {
            const obj = await this.loadOptional(prop.model);
            if (this.disposed) return { status: 'cancelled', missing: [] };
            if (!obj) continue;
            const placed = prop.placed ? this.placeAsBuilt(obj) : this.placeScenery(obj, prop.size, prop.position, prop.rotationY);
            if (prop.with) {
                placed.visible = this.shownDevices.has(prop.with);
                this.withDevice.push({ id: prop.with, object: placed });
            }
        }
        // The room has its own floor.
        if (!cfg.props?.some((p) => p.id === 'room') || this.missing.has(cfg.props.find((p) => p.id === 'room').model)) {
            this.stage = createStage(1.15, 0, { reducedMotion: true });
            this.world.add(this.stage.group);
        }

        if (this.toneId) await this.setSkinTone(this.toneId);
        this.frame();
        this.reportMissing();
        this.status('ready', '');
        return { status: 'ready', missing: [...this.missing] };
    }

    async loadGltf(path) {
        const url = new URL(path, document.baseURI).href;
        const buffer = await fetchGlb(url, this.abort.signal);
        return getLoader().parseAsync(buffer, url.substring(0, url.lastIndexOf('/') + 1));
    }

    /** False only when the manifest exists and doesn't list the file. */
    isInstalled(path) {
        return !this.installed || this.installed.has(path);
    }

    async loadOptional(path) {
        if (this.disposed) return null;
        if (!this.isInstalled(path)) {
            this.missing.add(path);
            return null;
        }
        try {
            const gltf = await this.loadGltf(path);
            if (this.disposed) {
                disposeObject(gltf.scene);
                return null;
            }
            return gltf.scene;
        } catch (err) {
            if (this.disposed) return null;
            this.missing.add(path);
            if (!(err instanceof ModelMissingError)) console.warn(`[bedsideViewer] ${path}:`, err);
            return null;
        }
    }

    setupPatient(root, regionPatterns) {
        this.patient = root;
        this.patientRoot.add(root);
        root.traverse((o) => {
            if (o.isBone) this.bones.set(o.name, o);
            if (!o.isMesh) return;
            o.frustumCulled = false; // skinned bounds don't follow the breathing offset
            const name = o.material?.name ?? '';
            if (o.isSkinnedMesh) addPatientAttributes(o, regionPatterns);
            if (name === 'skin') {
                o.material = makeSkinMaterial(o.material);
                this.skinMaterial = o.material;
                patchPatientMaterial(o.material, this.uniforms, { cyan: true });
            } else if (name.startsWith('gown')) { // a patient in shirt and trousers has two
                o.material.roughness = 0.85;
                o.material.sheen = 0;
                patchPatientMaterial(o.material, this.uniforms, { cyan: false });
            } else if (/hair|eyebrows|eyelashes/.test(name)) {
                // Fine strands are mostly half transparent: a high cut-off leaves the patient bald, or with patchy brows.
                // Brows lie flat on the skin, so they can simply blend; alpha to coverage would make them solid black.
                const brows = name === 'eyebrows';
                o.material.alphaTest = name === 'eyelashes' ? 0.5 : brows ? 0.02 : 0.08;
                o.material.transparent = name !== 'eyelashes';
                o.material.depthWrite = !brows;
                o.material.side = THREE.DoubleSide;
                o.material.alphaToCoverage = !brows && this.quality !== 'low';
            }
            if (o.morphTargetDictionary && Object.keys(o.morphTargetDictionary).length) this.morphMeshes.push(o);
            this.pickables.push(o);
        });

        for (const side of ['L', 'R']) {
            const bone = this.bones.get(`clavicle${side}`);
            if (!bone) continue;
            root.updateMatrixWorld(true);
            const parentQ = bone.parent.getWorldQuaternion(new THREE.Quaternion()).invert();
            const up = new THREE.Vector3(0, 1, 0).applyQuaternion(parentQ).normalize();
            this.clavicles.push({ bone, rest: bone.position.clone(), up });
        }
        this.patientRoot.updateMatrixWorld(true);
        this.anchors = this.measureAnchors();
    }

    /** Anchor points (patient space) measured from the posed, skinned mesh. */
    measureAnchors() {
        const body = this.pickables.find((o) => o.material === this.skinMaterial);
        if (!body) return {};
        const toLocal = this.patientRoot.matrixWorld.clone().invert();
        const g = body.geometry;
        const n = g.attributes.position.count;
        const regionAttr = g.attributes.aRegion;
        const cyan = g.attributes.aCyan;
        const v = new THREE.Vector3();
        const boneName = (i) => body.skeleton.bones[dominantJoint(g, i)].name;
        const acc = () => ({ sum: new THREE.Vector3(), n: 0 });
        const mouth = acc(), finger = acc(), upperArm = acc(), forearm = acc();
        const midline = []; // face points on the midline, candidates for the tip of the nose
        for (let i = 0; i < n; i++) {
            body.getVertexPosition(i, v);
            v.applyMatrix4(body.matrixWorld).applyMatrix4(toLocal);
            const region = REGIONS[regionAttr.getX(i) - 1];
            const bone = boneName(i);
            if (region === 'face') {
                if (Math.abs(v.x) < 0.012) midline.push(v.clone());
                if (cyan && cyan.getX(i) > 0.5) (mouth.sum.add(v), mouth.n++);
            }
            if (bone === 'finger2-3R') (finger.sum.add(v), finger.n++);
            if (bone === 'upperarm01L' || bone === 'upperarm02L') (upperArm.sum.add(v), upperArm.n++);
            if (bone === 'lowerarm02R') (forearm.sum.add(v), forearm.n++);
        }
        const mean = (a) => (a.n ? a.sum.divideScalar(a.n) : null);
        const boneAxis = (from, to) => {
            const a = this.bones.get(from), b = this.bones.get(to);
            if (!a || !b) return new THREE.Vector3(0, 1, 0);
            const pa = this.patientRoot.worldToLocal(a.getWorldPosition(new THREE.Vector3()));
            const pb = this.patientRoot.worldToLocal(b.getWorldPosition(new THREE.Vector3()));
            return pb.sub(pa).normalize();
        };
        const frame = (axis) => new THREE.Quaternion().setFromUnitVectors(new THREE.Vector3(0, 1, 0), axis);
        const identity = new THREE.Quaternion();
        const anchors = {};
        const lips = mean(mouth);
        // On a child the lips reach further forward than the nose, so only look above them.
        const nose = midline.filter((p) => !lips || p.y > lips.y + 0.015).reduce((a, p) => (!a || p.z > a.z ? p : a), null);
        if (nose) anchors.nose = { position: nose, quaternion: identity };
        if (lips) anchors.mouth = { position: lips, quaternion: identity };
        if (finger.n) anchors.rightIndexTip = { position: mean(finger), quaternion: frame(boneAxis('finger2-1R', 'finger2-3R')) };
        if (upperArm.n) anchors.leftUpperArm = { position: mean(upperArm), quaternion: frame(boneAxis('upperarm01L', 'lowerarm01L')) };
        if (forearm.n) anchors.rightForearm = { position: mean(forearm), quaternion: frame(boneAxis('lowerarm01R', 'wristR')) };
        // Each anchor in its bone's space, so projectRegion can follow the bone when the clavicles lift.
        for (const [key, a] of Object.entries(anchors)) {
            const bone = this.bones.get(ANCHOR_BONES[key]);
            if (bone) a.boneLocal = bone.worldToLocal(this.patientRoot.localToWorld(a.position.clone()));
        }
        return anchors;
    }

    /** Scale an object so its longest edge is `size` metres, standing on y = 0 at `position`. */
    placeScenery(object, size, position = [0, 0, 0], rotationY = 0) {
        const box = new THREE.Box3().setFromObject(object);
        const dims = box.getSize(new THREE.Vector3());
        const s = size / Math.max(dims.x, dims.y, dims.z, 1e-6);
        const pivot = new THREE.Group();
        const center = box.getCenter(new THREE.Vector3());
        object.position.sub(new THREE.Vector3(center.x, box.min.y, center.z));
        pivot.add(object);
        pivot.scale.setScalar(s);
        pivot.rotation.y = THREE.MathUtils.degToRad(rotationY ?? 0);
        pivot.position.fromArray(position);
        this.world.add(pivot);
        return pivot;
    }

    /** Models from tools/build-equipment.mjs are made in metres at their place in the scene. */
    /** A device built in the scene's own coordinates, such as the urine bag on the bed frame: no body anchor. */
    async placeDevice(id, cfg) {
        const object = await this.loadOptional(cfg.model);
        if (!object) {
            this.reportMissing();
            return this.rememberDevice(id, { status: 'missing', path: cfg.model, pivot: null });
        }
        const pivot = this.placeAsBuilt(object);
        pivot.name = `device:${id}`;
        pivot.visible = this.shownDevices.has(id);
        return this.rememberDevice(id, { status: 'ready', path: cfg.model, pivot });
    }

    placeAsBuilt(object) {
        this.world.add(object);
        return object;
    }

    placeBed(bed) {
        const box = new THREE.Box3().setFromObject(this.patient);
        if (bed) {
            const b = this.config.bed;
            if (b.placed) this.placeAsBuilt(bed);
            else this.placeScenery(bed, b.length, b.position, b.rotationY);
            this.patientRoot.position.y = (b.mattressTop ?? 0.6) - box.min.y;
        } else {
            this.patientRoot.position.y = -box.min.y; // on the stage floor
        }
        this.patientRoot.updateMatrixWorld(true);
    }

    reportMissing() {
        this.dotNet?.invokeMethodAsync('OnModelsMissing', [...this.missing]).catch(() => {});
    }

    // ---------- devices ----------

    /** Show exactly these device ids on the patient. Resolves to [{ id, status, path }]. */
    async setDevices(ids) {
        const wanted = new Set(ids ?? []);
        for (const id of this.shownDevices) {
            if (!wanted.has(id)) this.devices.get(id)?.pivot && (this.devices.get(id).pivot.visible = false);
        }
        this.shownDevices = wanted;
        for (const w of this.withDevice) w.object.visible = wanted.has(w.id);
        const out = [];
        for (const id of wanted) {
            const d = await this.ensureDevice(id);
            if (d.pivot && this.shownDevices.has(id)) d.pivot.visible = true;
            out.push({ id, status: d.status, path: d.path });
        }
        return out;
    }

    ensureDevice(id) {
        const known = this.devices.get(id);
        const failed = known?.status === 'missing' || known?.status === 'error';
        if (known && !failed) return Promise.resolve(known);
        if (failed) this.missing.delete(known.path); // try the download again
        if (this.deviceLoads.has(id)) return this.deviceLoads.get(id);
        const p = (async () => {
            const base = this.config?.devices?.[id];
            const cfg = base && { ...base, ...this.patientConfig?.devices?.[id] };
            if (!cfg) return this.rememberDevice(id, { status: 'none', path: '', pivot: null });
            if (cfg.placed) return this.placeDevice(id, cfg);
            const anchor = this.anchors[cfg.anchor];
            const bone = this.bones.get(ANCHOR_BONES[cfg.anchor]);
            let gltf;
            try {
                if (!this.isInstalled(cfg.model)) throw new ModelMissingError(cfg.model);
                gltf = await this.loadGltf(cfg.model);
            } catch (err) {
                this.missing.add(cfg.model);
                this.reportMissing();
                const status = err instanceof ModelMissingError ? 'missing' : 'error';
                return this.rememberDevice(id, { status, path: cfg.model, pivot: null });
            }
            if (this.disposed || !anchor || !bone) {
                disposeObject(gltf.scene);
                return this.rememberDevice(id, { status: anchor ? 'cancelled' : 'error', path: cfg.model, pivot: null });
            }
            const model = gltf.scene;
            if (cfg.keepNodes) keepNodes(model, new RegExp(cfg.keepNodes));
            if (cfg.keepParts) keepParts(model, cfg.keepParts, cfg.keepTolerance ?? 0.05);
            const box = new THREE.Box3().setFromObject(model);
            const dims = box.getSize(new THREE.Vector3());
            model.position.sub(box.getCenter(new THREE.Vector3()));
            const holder = new THREE.Group();
            holder.add(model);
            holder.scale.setScalar(cfg.size / Math.max(dims.x, dims.y, dims.z, 1e-6));
            if (cfg.stretch) holder.scale.multiply(new THREE.Vector3(...cfg.stretch)); // model axes
            const pivot = new THREE.Group();
            pivot.name = `device:${id}`;
            pivot.add(holder);
            const rot = new THREE.Euler(...(cfg.rotation ?? [0, 0, 0]).map((d) => THREE.MathUtils.degToRad(d)));
            pivot.quaternion.copy(anchor.quaternion).multiply(new THREE.Quaternion().setFromEuler(rot));
            pivot.position.copy(anchor.position).add(new THREE.Vector3(...(cfg.offset ?? [0, 0, 0])));
            this.patientRoot.add(pivot);
            this.patientRoot.updateMatrixWorld(true);
            bone.attach(pivot); // follows the bone from now on
            pivot.visible = this.shownDevices.has(id);
            return this.rememberDevice(id, { status: 'ready', path: cfg.model, pivot });
        })();
        this.deviceLoads.set(id, p);
        return p;
    }

    rememberDevice(id, d) {
        this.devices.set(id, d);
        this.deviceLoads.delete(id);
        return d;
    }

    // ---------- state from the engine ----------

    setPresentation(p) {
        if (!p) return;
        this.presentation = { ...this.presentation, ...p };
        this.uniforms.uCyanosis.value = p.cyanosis ?? 0;
        this.uniforms.uSkinCyanosis.value = p.skinCyanosis ?? 0;
        if (p.cyanoticColor) this.uniforms.uCyanColor.value.setStyle(p.cyanoticColor);
        if (this.skinMaterial) {
            const coat = p.diaphoresis ? 0.45 : 0;
            if (this.skinMaterial.clearcoat !== coat) this.skinMaterial.clearcoat = coat;
            this.skinMaterial.roughness = p.diaphoresis ? 0.42 : 0.55;
        }
        if (!this.running) this.render();
    }

    async setSkinTone(toneId) {
        this.toneId = toneId;
        if (!this.skinMaterial || !this.patientConfig) return;
        let tex = this.skinTextures.get(toneId);
        if (!tex) {
            const path = this.patientConfig?.skins?.[toneId];
            if (!path) return;
            if (!this.isInstalled(path)) {
                this.missing.add(path);
                this.reportMissing();
                return;
            }
            try {
                tex = await new THREE.TextureLoader().loadAsync(new URL(path, document.baseURI).href);
            } catch {
                this.missing.add(path);
                this.reportMissing();
                return;
            }
            tex.flipY = false;
            tex.colorSpace = THREE.SRGBColorSpace;
            tex.anisotropy = 4;
            this.skinTextures.set(toneId, tex);
        }
        if (this.disposed || this.toneId !== toneId) return;
        this.skinMaterial.map = tex;
        this.skinMaterial.needsUpdate = true;
        if (!this.running) this.render();
    }

    setActiveRegions(ids) {
        this.activeRegions = new Set(ids ?? []);
        const flags = this.uniforms.uActive.value;
        REGIONS.forEach((r, i) => (flags[i + 1] = this.activeRegions.has(r) ? 1 : 0));
        if (!this.activeRegions.size) this.setHover(null);
    }

    resetView() {
        this.frame();
    }

    /** Camera at the foot of the bed on the patient's right, looking at the chest. */
    frame() {
        const box = new THREE.Box3().setFromObject(this.patient ?? this.patientRoot);
        const target = new THREE.Vector3(0, box.min.y + (box.max.y - box.min.y) * 0.62, 0.05);
        this.controls.target.copy(target);
        this.camera.position.copy(target).add(new THREE.Vector3(-0.95, 0.32, 1.55));
        this.camera.updateProjectionMatrix();
        this.controls.update();
    }

    // ---------- animation ----------

    updateRunning() {
        const shouldRun = !this.disposed && !this.contextLost && this.visible && !document.hidden;
        if (shouldRun === this.running) return;
        this.running = shouldRun;
        if (shouldRun) this.timer.reset(); // no jump after a pause
        this.renderer.setAnimationLoop(shouldRun ? this.onFrame : null);
    }

    onFrame() {
        this.timer.update();
        // Breathing keeps real time on slow devices (up to 0.5 s per frame); pauses still clamp.
        const dt = Math.min(this.timer.getDelta(), 0.5);
        if (this.pointerMove) {
            const { x, y } = this.pointerMove;
            this.pointerMove = null;
            this.setHover(this.activeRegions.size ? this.regionAt(x, y) : null);
        }
        this.animate(dt);
        this.controls.update(dt);
        this.render();
    }

    animate(dt) {
        const p = this.presentation;
        const period = p.breathSeconds > 0 ? p.breathSeconds : 0;
        // Inspiration takes the first third of the cycle; expiration is longer.
        let inspire = 0;
        let expire = 0;
        if (period > 0 && !this.reducedMotion) {
            this.breathTime = (this.breathTime + dt) % period;
            const phase = this.breathTime / period;
            const ti = 0.36;
            inspire = phase < ti ? ease(phase / ti) : 1 - ease((phase - ti) / (1 - ti));
            expire = phase >= ti ? Math.sin(Math.PI * (phase - ti) / (1 - ti)) : 0;
        } else if (period > 0) {
            inspire = 0.4;
            expire = 0.5;
        }
        this.uniforms.uBreath.value = BREATH_DEPTH_M * inspire * (p.accessoryMuscles ? 1.3 : 1);

        const lift = p.accessoryMuscles ? CLAVICLE_LIFT_M * (0.35 + 0.65 * inspire) : 0;
        for (const c of this.clavicles) c.bone.position.copy(c.rest).addScaledVector(c.up, lift);

        const f = this.face;
        f.browInnerUp = approach(f.browInnerUp, p.distress ? 0.65 : 0, 3, dt);
        f.eyeSquint = approach(f.eyeSquint, p.distress ? 0.3 : 0, 3, dt);
        f.noseSneer = approach(f.noseSneer, p.distress ? 0.12 : 0, 3, dt);
        // Pursed-lip breathing: lips purse on expiration.
        f.pucker = approach(f.pucker, p.distress ? 0.2 + 0.5 * expire : 0, 8, dt);
        f.funnel = approach(f.funnel, p.distress ? 0.25 * expire : 0, 8, dt);

        if (!this.reducedMotion) {
            this.blinkIn -= dt;
            if (this.blinkIn <= 0) {
                this.blink += dt / 0.16;
                if (this.blink >= 1) {
                    this.blink = 0;
                    this.blinkIn = 3 + Math.random() * 3;
                }
            }
        }
        const blink = this.blink > 0 ? Math.sin(Math.PI * this.blink) : 0;
        const weights = {
            browInnerUp: f.browInnerUp,
            eyeSquintLeft: f.eyeSquint, eyeSquintRight: f.eyeSquint,
            noseSneerLeft: f.noseSneer, noseSneerRight: f.noseSneer,
            mouthPucker: f.pucker, mouthFunnel: f.funnel,
            eyeBlinkLeft: blink, eyeBlinkRight: blink,
        };
        for (const m of this.morphMeshes) {
            for (const [name, w] of Object.entries(weights)) {
                const i = m.morphTargetDictionary[name];
                if (i !== undefined) m.morphTargetInfluences[i] = w;
            }
        }

        this.pulse = ((this.pulse ?? 0) + dt) % 1.6;
        this.uniforms.uGlow.value = this.activeRegions.size ? 0.16 + 0.1 * Math.sin((this.pulse / 1.6) * Math.PI * 2) : 0;
    }

    render() {
        if (!this.disposed) this.renderer.render(this.scene, this.camera);
    }

    // ---------- picking ----------

    /** Body region under a client point, or null. */
    regionAt(clientX, clientY) {
        if (!this.pickables.length) return null;
        const rect = this.renderer.domElement.getBoundingClientRect();
        const ndc = new THREE.Vector2(((clientX - rect.left) / rect.width) * 2 - 1, -((clientY - rect.top) / rect.height) * 2 + 1);
        this.raycaster.setFromCamera(ndc, this.camera);
        const hit = this.raycaster.intersectObjects(this.pickables, false)[0];
        const attr = hit?.object.geometry.attributes.aRegion;
        if (!hit || !attr || !hit.face) return null;
        const idx = Math.round(attr.getX(hit.face.a));
        return REGIONS[idx - 1] ?? null;
    }

    setHover(region) {
        if (region === this.hoverRegion) return;
        this.hoverRegion = region;
        const active = region && this.activeRegions.has(region);
        this.uniforms.uHover.value = active ? REGIONS.indexOf(region) + 1 : 0;
        this.renderer.domElement.style.cursor = active ? 'pointer' : '';
    }

    onPointerDown(e) {
        if (e.isPrimary === false) { // a second finger: pinch or pan, not a tap
            this.pointerDown = null;
            return;
        }
        this.pointerDown = { x: e.clientX, y: e.clientY };
    }

    onPointerUp(e) {
        const d = this.pointerDown;
        this.pointerDown = null;
        const slop = e.pointerType === 'touch' ? TOUCH_SLOP_PX : CLICK_SLOP_PX;
        if (!d || Math.hypot(e.clientX - d.x, e.clientY - d.y) > slop) return;
        const region = this.regionAt(e.clientX, e.clientY);
        if (region) this.dotNet?.invokeMethodAsync('OnRegionPicked', region, false).catch(() => {});
    }

    onPointerMove(e) {
        if (!this.pointerDown) this.pointerMove = { x: e.clientX, y: e.clientY };
    }

    onPointerLeave() {
        this.pointerMove = null;
        this.setHover(null);
    }

    onDragOver(e) {
        e.preventDefault();
        if (e.dataTransfer) e.dataTransfer.dropEffect = 'copy';
        this.pointerMove = { x: e.clientX, y: e.clientY };
    }

    onDrop(e) {
        e.preventDefault();
        const region = this.regionAt(e.clientX, e.clientY);
        this.setHover(null);
        this.dotNet?.invokeMethodAsync('OnRegionPicked', region ?? '', true).catch(() => {});
    }

    // ---------- lifecycle ----------

    resize() {
        if (this.disposed) return;
        const w = Math.max(1, this.container.clientWidth);
        const h = Math.max(1, this.container.clientHeight);
        this.camera.aspect = w / h;
        this.camera.updateProjectionMatrix();
        this.renderer.setSize(w, h, false);
        if (!this.running) this.render();
    }

    onContextLost(e) {
        e.preventDefault();
        this.contextLost = true;
        this.updateRunning();
        this.status('contextlost', 'Restoring 3D view');
    }

    onContextRestored() {
        this.contextLost = false;
        this.environment?.regenerate();
        this.status(...(this.lastStatus ?? ['loading', ''])); // the patient may still be loading, or have failed
        this.updateRunning();
    }

    status(state, message) {
        if (state !== 'contextlost') {
            this.lastStatus = [state, message];
            if (this.contextLost) return; // reported once the context is back
        }
        this.dotNet?.invokeMethodAsync('OnViewerStatus', state, message ?? '').catch(() => {});
    }

    /** Snapshot for tests. */
    getState() {
        const morph = {};
        const body = this.morphMeshes.find((m) => m.material === this.skinMaterial);
        if (body) for (const [k, i] of Object.entries(body.morphTargetDictionary)) morph[k] = +body.morphTargetInfluences[i].toFixed(3);
        return {
            ready: !!this.patient,
            running: this.running,
            tone: this.toneId,
            cyanosis: this.uniforms.uCyanosis.value,
            skinCyanosis: this.uniforms.uSkinCyanosis.value,
            clearcoat: this.skinMaterial?.clearcoat ?? 0,
            breath: this.uniforms.uBreath.value,
            activeRegions: [...this.activeRegions],
            anchors: Object.fromEntries(Object.entries(this.anchors).map(([k, a]) => [k, a.position.toArray().map((n) => +n.toFixed(3))])),
            devices: Object.fromEntries([...this.devices].map(([k, d]) => [k, { status: d.status, visible: !!d.pivot?.visible }])),
            missing: [...this.missing],
            morph,
        };
    }

    /** Device bounding boxes in patient space (for placement checks). */
    deviceBoxes() {
        const inv = this.patientRoot.matrixWorld.clone().invert();
        const out = {};
        for (const [id, d] of this.devices) {
            if (!d.pivot) continue;
            const b = new THREE.Box3().setFromObject(d.pivot).applyMatrix4(inv);
            out[id] = { min: b.min.toArray().map((n) => +n.toFixed(3)), max: b.max.toArray().map((n) => +n.toFixed(3)) };
        }
        return out;
    }

    /** Client point of a region's anchor in the current pose (for tests that click on the canvas). */
    projectRegion(region) {
        const key = { face: 'mouth', 'upper-arm': 'leftUpperArm', finger: 'rightIndexTip', forearm: 'rightForearm' }[region];
        const anchor = key && this.anchors[key];
        const bone = key && this.bones.get(ANCHOR_BONES[key]);
        let p = null; // world space
        if (anchor?.boneLocal && bone) p = bone.localToWorld(anchor.boneLocal.clone());
        else if (anchor) p = this.patientRoot.localToWorld(anchor.position.clone());
        if (region === 'groin' && this.bones.get('pelvisL') && this.bones.get('pelvisR')) {
            const mid = this.bones.get('pelvisL').getWorldPosition(new THREE.Vector3()).add(this.bones.get('pelvisR').getWorldPosition(new THREE.Vector3())).multiplyScalar(0.5);
            p = this.patientRoot.localToWorld(this.patientRoot.worldToLocal(mid).add(new THREE.Vector3(0, 0.05, 0.12)));
        }
        if (region === 'chest' && this.bones.get('spine02')) p = this.patientRoot.localToWorld(this.patientRoot.worldToLocal(this.bones.get('spine02').getWorldPosition(new THREE.Vector3())).add(new THREE.Vector3(0, 0, 0.12)));
        if (!p) return null;
        p.project(this.camera);
        const rect = this.renderer.domElement.getBoundingClientRect();
        return { x: rect.left + ((p.x + 1) / 2) * rect.width, y: rect.top + ((1 - p.y) / 2) * rect.height };
    }

    dispose() {
        if (this.disposed) return;
        this.disposed = true;
        this.abort.abort();
        this.renderer.setAnimationLoop(null);
        this.running = false;
        this.resizeObserver?.disconnect();
        this.intersectionObserver?.disconnect();
        document.removeEventListener('visibilitychange', this.onVisibility);
        const canvas = this.renderer.domElement;
        canvas.removeEventListener('pointerdown', this.onPointerDown);
        canvas.removeEventListener('pointerup', this.onPointerUp);
        canvas.removeEventListener('pointermove', this.onPointerMove);
        canvas.removeEventListener('pointerleave', this.onPointerLeave);
        canvas.removeEventListener('webglcontextlost', this.onContextLost);
        canvas.removeEventListener('webglcontextrestored', this.onContextRestored);
        this.container.removeEventListener('dragover', this.onDragOver);
        this.container.removeEventListener('dragleave', this.onDragLeave);
        this.container.removeEventListener('drop', this.onDrop);
        for (const tex of this.skinTextures.values()) tex.dispose();
        this.stage?.dispose();
        disposeObject(this.world);
        this.environment?.dispose();
        this.controls.dispose();
        this.renderer.dispose();
        this.renderer.forceContextLoss();
        delete this.container.bedsideViewer;
    }
}

/** Entry point for Blazor. */
export function createBedsideViewer(container, options, dotNetRef) {
    return new BedsideViewer().init(container, options ?? {}, dotNetRef ?? null);
}
