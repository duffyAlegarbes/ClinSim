// ClinSim 3D viewer (ES module). Loaded with dynamic import() only on pages that show it.
//
// Blazor usage (see Components/AnatomyViewport.razor):
//   const mod = await import('./js/anatomyViewer.js');
//   const viewer = mod.createViewer(container, { quality: 'auto' }, dotNetRef);
//   await viewer.loadStage(stage);   // or viewer.loadModel(url)
//   viewer.dispose();
//
// Organs are always loaded from .glb files. Nothing here builds anatomy from
// primitives; a missing file is reported as "Model not installed: <path>".
//
// Look (IBL, tone mapping, stage, tissue materials) lives in viewer/look.js and
// physiology motion (heartbeat, breathing, hypoxemia tint) in viewer/physiology.js.
// Interaction polish (outline, clip axis, hotspots, tree) is Phase 13c.

import * as THREE from 'three';
import { OrbitControls } from 'three/addons/controls/OrbitControls.js';
import { GLTFLoader } from 'three/addons/loaders/GLTFLoader.js';
import { DRACOLoader } from 'three/addons/loaders/DRACOLoader.js';
import { MeshoptDecoder } from 'three/addons/libs/meshopt_decoder.module.js';
import { createEnvironment, createLights, createStage, loadMaterialConfig, applyTissueMaterials } from './viewer/look.js';
import { PhysiologyAnimator } from './viewer/physiology.js';

const DRACO_PATH = new URL('./lib/three/addons/libs/draco/gltf/', import.meta.url).href;
const HIGHLIGHT = new THREE.Color(0x38bdf8);
const CLICK_SLOP_PX = 4;

const QUALITY = {
    low: { pixelRatio: 1, antialias: false },
    medium: { pixelRatio: 1.5, antialias: true },
    high: { pixelRatio: 2, antialias: true },
};

/** Pick a quality tier from device hints. */
export function detectQuality() {
    const mem = navigator.deviceMemory ?? 8;
    const cores = navigator.hardwareConcurrency ?? 8;
    const coarse = window.matchMedia?.('(pointer: coarse)').matches ?? false;
    if (mem <= 4 || cores <= 4) return 'low';
    if (coarse || mem < 8) return 'medium';
    return 'high';
}

// One shared loader set: decoders are heavy and safe to reuse across viewers.
let sharedLoader = null;
function getLoader() {
    if (sharedLoader) return sharedLoader;
    const draco = new DRACOLoader();
    draco.setDecoderPath(DRACO_PATH);
    sharedLoader = new GLTFLoader();
    sharedLoader.setDRACOLoader(draco);
    sharedLoader.setMeshoptDecoder(MeshoptDecoder);
    return sharedLoader;
}

class ModelMissingError extends Error {
    constructor(path) {
        super(`Model not installed: ${path}`);
        this.path = path;
    }
}

/** Fetch a GLB and fail clearly if it is absent (including hosts that answer 404s with index.html). */
async function fetchGlb(url, signal) {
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

export class ViewerInstance {
    constructor() {
        this.container = null;
        this.dotNet = null;
        this.disposed = false;
        this.quality = 'medium';
        this.running = false;
        this.visible = true;
        this.contextLost = false;

        this.root = new THREE.Group(); // everything loaded
        this.models = []; // { url, role, object }
        this.structures = new Map(); // structure id -> Object3D[]
        this.nodeToStructure = new Map(); // Object3D -> structure id
        this.basePositions = new Map(); // Object3D -> Vector3 (for explode)
        this.highlighted = new Set(); // meshes with a cloned highlight material
        this.loadToken = 0;
        this.abort = null;

        this.pointerDown = null;
        this.clock = new THREE.Clock(false);
        this.stage = null;
        this.environment = null;
        this.reducedMotion = window.matchMedia?.('(prefers-reduced-motion: reduce)').matches ?? false;
        this.animator = new PhysiologyAnimator({ reducedMotion: this.reducedMotion });

        // Bound handlers so they can be removed in dispose().
        this.onFrame = this.onFrame.bind(this);
        this.onVisibility = this.updateRunning.bind(this);
        this.onPointerDown = this.onPointerDown.bind(this);
        this.onPointerUp = this.onPointerUp.bind(this);
        this.onContextLost = this.onContextLost.bind(this);
        this.onContextRestored = this.onContextRestored.bind(this);
    }

    /**
     * @param {HTMLElement} container
     * @param {{quality?: string, hdri?: string, autoRotate?: boolean}} options
     * @param {any} dotNetRef
     */
    init(container, options = {}, dotNetRef = null) {
        this.container = container;
        this.dotNet = dotNetRef;
        const requested = options.quality ?? 'auto';
        this.quality = QUALITY[requested] ? requested : detectQuality();
        const tier = QUALITY[this.quality];

        const width = Math.max(1, container.clientWidth);
        const height = Math.max(1, container.clientHeight);

        this.scene = new THREE.Scene();
        this.scene.add(this.root);

        this.camera = new THREE.PerspectiveCamera(35, width / height, 0.01, 100);
        this.camera.position.set(0, 0, 1);

        this.renderer = new THREE.WebGLRenderer({ antialias: tier.antialias, alpha: true, powerPreference: 'high-performance' });
        this.renderer.outputColorSpace = THREE.SRGBColorSpace;
        this.renderer.toneMapping = THREE.ACESFilmicToneMapping;
        this.renderer.toneMappingExposure = 1.1;
        this.renderer.setPixelRatio(Math.min(window.devicePixelRatio || 1, tier.pixelRatio));
        this.renderer.setSize(width, height, false);
        this.renderer.localClippingEnabled = true;
        const canvas = this.renderer.domElement;
        canvas.style.width = '100%';
        canvas.style.height = '100%';
        canvas.style.display = 'block';
        canvas.style.touchAction = 'none';
        container.replaceChildren(canvas);

        // Image-based lighting (HDRI, RoomEnvironment until it loads) plus key and cyan rim lights.
        this.environment = createEnvironment(this.renderer, this.scene, options.hdri);
        this.scene.environmentIntensity = 0.9;
        createLights(this.scene);

        this.controls = new OrbitControls(this.camera, canvas);
        this.controls.enableDamping = true;
        this.controls.dampingFactor = 0.08;
        // Gentle idle turn that stops for good once the user takes control.
        this.controls.autoRotate = (options.autoRotate ?? true) && !this.reducedMotion;
        this.controls.autoRotateSpeed = 0.6;
        this.controls.addEventListener('start', () => {
            this.controls.autoRotate = false;
        });

        this.raycaster = new THREE.Raycaster();

        canvas.addEventListener('pointerdown', this.onPointerDown);
        canvas.addEventListener('pointerup', this.onPointerUp);
        canvas.addEventListener('webglcontextlost', this.onContextLost);
        canvas.addEventListener('webglcontextrestored', this.onContextRestored);
        document.addEventListener('visibilitychange', this.onVisibility);

        this.resizeObserver = new ResizeObserver(() => this.resize());
        this.resizeObserver.observe(container);

        this.intersectionObserver = new IntersectionObserver((entries) => {
            this.visible = entries.some((e) => e.isIntersecting);
            this.updateRunning();
        });
        this.intersectionObserver.observe(container);

        this.updateRunning();
        return this;
    }

    // ---------- loading ----------

    /** Load a single model (replaces whatever is shown). */
    async loadModel(url) {
        return this.loadStage({ id: url, models: [{ url, role: '' }], structures: {} });
    }

    /**
     * Load a stage: { id, models: [{ url, role, placement? }], structures: { id: [nodeNames] } }.
     * Returns { status: 'ready' | 'missing' | 'error' | 'cancelled', missing: [paths] }.
     */
    async loadStage(stage) {
        if (this.disposed) return { status: 'cancelled', missing: [] };
        const token = ++this.loadToken;
        this.abort?.abort();
        this.abort = new AbortController();
        const signal = this.abort.signal;

        this.clearModels();
        this.status('loading', stage?.label ?? '');

        const models = stage?.models ?? [];
        if (models.length === 0) {
            this.status('missing', `Model not installed: no models configured for stage "${stage?.id ?? ''}"`);
            return { status: 'missing', missing: [] };
        }

        const loader = getLoader();
        const materialConfig = loadMaterialConfig();
        const missing = [];
        let failure = null;
        const loaded = await Promise.all(
            models.map(async (m) => {
                try {
                    const buffer = await fetchGlb(m.url, signal);
                    const base = new URL(m.url, document.baseURI).href;
                    const gltf = await loader.parseAsync(buffer, base.substring(0, base.lastIndexOf('/') + 1));
                    return { ...m, object: gltf.scene };
                } catch (err) {
                    if (err.name === 'AbortError') return null;
                    if (err instanceof ModelMissingError) missing.push(err.path);
                    else failure = err;
                    return null;
                }
            })
        );

        if (token !== this.loadToken || this.disposed) {
            loaded.forEach((m) => m && disposeObject(m.object));
            return { status: 'cancelled', missing: [] };
        }

        if (missing.length || failure) {
            loaded.forEach((m) => m && disposeObject(m.object));
            if (missing.length) {
                this.status('missing', `Model not installed: ${missing.join(', ')}`);
                return { status: 'missing', missing };
            }
            console.error('[anatomyViewer] load failed', failure);
            this.status('error', `Could not load 3D model: ${failure.message ?? failure}`);
            return { status: 'error', missing: [] };
        }

        const config = await materialConfig;
        if (token !== this.loadToken || this.disposed) {
            loaded.forEach((m) => disposeObject(m.object));
            return { status: 'cancelled', missing: [] };
        }

        for (const m of loaded) {
            applyTissueMaterials(m.object, config, { bump: this.quality !== 'low' });
            applyPlacement(m.object, m.placement);
            m.object.userData.role = m.role;
            this.root.add(m.object);
            this.models.push(m);
        }
        this.indexStructures(stage.structures ?? {});
        this.fitCamera();
        this.animator.bind(this.models);
        this.status('ready', '');
        return { status: 'ready', missing: [] };
    }

    clearModels() {
        this.animator.unbind();
        this.stage?.dispose();
        this.stage = null;
        this.resetHighlight();
        for (const m of this.models) {
            this.root.remove(m.object);
            disposeObject(m.object);
        }
        this.models = [];
        this.structures.clear();
        this.nodeToStructure.clear();
        this.basePositions.clear();
        this.highlighted.clear();
        this.renderer.clippingPlanes = [];
    }

    indexStructures(map) {
        const byName = new Map();
        this.root.traverse((o) => {
            if (o.name && !byName.has(o.name)) byName.set(o.name, o);
            // GLTFLoader sanitizes names; Z-Anatomy keeps the original in extras.za_name.
            const za = o.userData?.za_name;
            if (za && !byName.has(za)) byName.set(za, o);
        });
        for (const [id, names] of Object.entries(map)) {
            const nodes = names.map((n) => byName.get(n) ?? byName.get(THREE.PropertyBinding.sanitizeNodeName(n))).filter(Boolean);
            if (nodes.length === 0) continue;
            this.structures.set(id, nodes);
            for (const n of nodes) this.nodeToStructure.set(n, id);
        }
        // Explode targets: mapped structures, else each model's top-level children.
        const parts = this.structures.size ? [...this.structures.values()].flat() : this.models.flatMap((m) => m.object.children);
        for (const p of parts) this.basePositions.set(p, p.position.clone());
    }

    fitCamera() {
        const box = new THREE.Box3().setFromObject(this.root);
        if (box.isEmpty()) return;
        const center = box.getCenter(new THREE.Vector3());
        const sphere = box.getBoundingSphere(new THREE.Sphere());
        // Recentre the content on the origin so orbiting feels natural.
        this.root.position.sub(center);
        this.root.updateMatrixWorld(true);

        const r = sphere.radius;
        const size = box.getSize(new THREE.Vector3());
        const fov = THREE.MathUtils.degToRad(this.camera.fov);
        const dist = (r / Math.sin(fov / 2)) * 1.1;
        // Slightly raised camera so the stage disc reads as a floor.
        this.home = { position: new THREE.Vector3(0, r * 0.3, dist), target: new THREE.Vector3(0, -r * 0.05, 0) };

        this.stage?.dispose();
        const footprint = Math.max(size.x, size.z) * 0.5;
        this.stage = createStage(Math.max(footprint * 1.1, r * 0.55), -size.y / 2 - r * 0.02, { reducedMotion: this.reducedMotion });
        this.scene.add(this.stage.group);
        this.scene.fog = new THREE.Fog(0xf1f5f9, dist * 1.3, dist * 4);
        this.camera.near = Math.max(dist / 100, 0.001);
        this.camera.far = dist * 20;
        this.camera.updateProjectionMatrix();
        this.controls.minDistance = r * 0.6;
        this.controls.maxDistance = dist * 3;
        this.radius = r;
        this.resetCamera();
    }

    resetCamera() {
        if (!this.home) return;
        this.camera.position.copy(this.home.position);
        this.controls.target.copy(this.home.target);
        this.controls.update();
    }

    // ---------- structure operations (basic; refined in Phase 13c) ----------

    highlight(id) {
        this.resetHighlight();
        const nodes = this.structures.get(id);
        if (!nodes) return false;
        for (const node of nodes) {
            node.traverse((o) => {
                if (!o.isMesh) return;
                // Clone per mesh: glTF meshes share materials, so editing in place
                // would light up every mesh using the same material.
                if (!o.userData.originalMaterial) o.userData.originalMaterial = o.material;
                const src = o.userData.originalMaterial;
                o.material = Array.isArray(src) ? src.map(tint) : tint(src);
                this.highlighted.add(o);
            });
        }
        return true;
    }

    resetHighlight() {
        for (const o of this.highlighted) {
            const tinted = o.material;
            o.material = o.userData.originalMaterial;
            delete o.userData.originalMaterial;
            (Array.isArray(tinted) ? tinted : [tinted]).forEach((m) => m.dispose());
        }
        this.highlighted.clear();
    }

    isolate(id) {
        const nodes = this.structures.get(id);
        if (!nodes) return false;
        const keep = new Set();
        for (const n of nodes) {
            n.traverse((o) => keep.add(o));
            n.traverseAncestors((o) => keep.add(o));
        }
        this.root.traverse((o) => {
            if (o.isMesh) o.visible = keep.has(o);
        });
        this.highlight(id);
        return true;
    }

    /** Show or hide a set of structures (e.g. one anatomical layer). */
    setStructuresVisible(ids, visible) {
        for (const id of ids ?? []) {
            for (const n of this.structures.get(id) ?? []) {
                n.traverse((o) => {
                    if (o.isMesh) o.visible = visible;
                });
            }
        }
    }

    /** Move parts away from the content centre along their bounding-box centre direction. */
    setExplode(factor) {
        const f = Math.max(0, Math.min(1, Number(factor) || 0));
        const center = new THREE.Box3().setFromObject(this.root).getCenter(new THREE.Vector3());
        for (const [part, base] of this.basePositions) {
            part.position.copy(base);
        }
        this.root.updateMatrixWorld(true);
        if (f === 0) return;
        const spread = (this.radius ?? 1) * 0.45 * f;
        for (const [part, base] of this.basePositions) {
            const partCenter = new THREE.Box3().setFromObject(part).getCenter(new THREE.Vector3());
            const dir = partCenter.sub(center);
            if (dir.lengthSq() < 1e-12) continue;
            dir.normalize().multiplyScalar(spread);
            // Convert the world-space offset into the parent's local space.
            const parent = part.parent;
            const worldBase = parent.localToWorld(base.clone());
            const localTarget = parent.worldToLocal(worldBase.add(dir));
            part.position.copy(localTarget);
        }
    }

    /** Sagittal clipping plane through the content centre (axis and slider come in Phase 13c). */
    setClip(enabled) {
        this.renderer.clippingPlanes = enabled ? [new THREE.Plane(new THREE.Vector3(-1, 0, 0), 0)] : [];
    }

    resetView() {
        this.resetHighlight();
        this.root.traverse((o) => {
            if (o.isMesh) o.visible = true;
        });
        this.setExplode(0);
        this.setClip(false);
        this.resetCamera();
    }

    setQuality(tier) {
        const q = QUALITY[tier] ? tier : detectQuality();
        this.quality = q;
        this.renderer.setPixelRatio(Math.min(window.devicePixelRatio || 1, QUALITY[q].pixelRatio));
        this.resize();
        return q;
    }

    /** Vitals from the physiology engine: { hr, rr, spo2, effort (0-1) }. */
    setPhysiology(vitals) {
        this.animator.set(vitals);
    }

    getInfo() {
        return {
            quality: this.quality,
            models: this.models.map((m) => m.url),
            structures: [...this.structures.keys()],
            three: THREE.REVISION,
        };
    }

    // ---------- picking ----------

    onPointerDown(e) {
        this.pointerDown = { x: e.clientX, y: e.clientY };
    }

    onPointerUp(e) {
        const start = this.pointerDown;
        this.pointerDown = null;
        if (!start || Math.hypot(e.clientX - start.x, e.clientY - start.y) > CLICK_SLOP_PX) return; // orbit drag
        if (this.structures.size === 0) return;

        const rect = this.renderer.domElement.getBoundingClientRect();
        const ndc = new THREE.Vector2(((e.clientX - rect.left) / rect.width) * 2 - 1, -((e.clientY - rect.top) / rect.height) * 2 + 1);
        this.raycaster.setFromCamera(ndc, this.camera);
        const hits = this.raycaster.intersectObject(this.root, true).filter((h) => h.object.visible && isUnclipped(h.point, this.renderer.clippingPlanes));
        for (const hit of hits) {
            let o = hit.object;
            while (o && !this.nodeToStructure.has(o)) o = o.parent;
            if (!o) continue;
            const id = this.nodeToStructure.get(o);
            this.highlight(id);
            this.dotNet?.invokeMethodAsync('OnStructureSelectedFrom3D', id).catch(() => {});
            return;
        }
    }

    // ---------- loop, resize, visibility, context loss ----------

    updateRunning() {
        const shouldRun = !this.disposed && !this.contextLost && this.visible && !document.hidden;
        if (shouldRun === this.running) return;
        this.running = shouldRun;
        if (shouldRun) this.clock.start();
        else this.clock.stop();
        this.renderer.setAnimationLoop(shouldRun ? this.onFrame : null);
    }

    onFrame() {
        const dt = Math.min(this.clock.getDelta(), 0.1); // clamp after pauses
        this.animator.update(dt);
        this.stage?.update(dt);
        this.controls.update(dt);
        this.renderer.render(this.scene, this.camera);
    }

    resize() {
        if (this.disposed) return;
        const w = Math.max(1, this.container.clientWidth);
        const h = Math.max(1, this.container.clientHeight);
        this.camera.aspect = w / h;
        this.camera.updateProjectionMatrix();
        this.renderer.setSize(w, h, false);
        if (!this.running) this.renderer.render(this.scene, this.camera);
    }

    onContextLost(e) {
        e.preventDefault(); // allow the browser to restore the context
        this.contextLost = true;
        this.updateRunning();
        this.status('contextlost', 'Restoring 3D view');
    }

    onContextRestored() {
        // WebGLRenderer re-initialises its GL state; GPU resources re-upload on next render.
        this.contextLost = false;
        this.environment?.regenerate(); // PMREM render targets do not survive a lost context
        this.status('ready', '');
        this.updateRunning();
    }

    status(state, message) {
        this.dotNet?.invokeMethodAsync('OnViewerStatus', state, message ?? '').catch(() => {});
    }

    dispose() {
        if (this.disposed) return;
        this.disposed = true;
        this.loadToken++;
        this.abort?.abort();
        this.renderer.setAnimationLoop(null);
        this.running = false;
        this.resizeObserver?.disconnect();
        this.intersectionObserver?.disconnect();
        document.removeEventListener('visibilitychange', this.onVisibility);
        const canvas = this.renderer.domElement;
        canvas.removeEventListener('pointerdown', this.onPointerDown);
        canvas.removeEventListener('pointerup', this.onPointerUp);
        canvas.removeEventListener('webglcontextlost', this.onContextLost);
        canvas.removeEventListener('webglcontextrestored', this.onContextRestored);
        this.clearModels();
        this.environment?.dispose();
        this.controls.dispose();
        this.renderer.dispose();
        this.renderer.forceContextLoss();
        canvas.remove();
        this.dotNet = null;
        this.container = null;
    }
}

// ---------- helpers ----------

function tint(material) {
    const m = material.clone();
    if (m.emissive) {
        m.emissive = HIGHLIGHT.clone();
        m.emissiveIntensity = 0.45;
    } else if (m.color) {
        m.color = m.color.clone().lerp(HIGHLIGHT, 0.5);
    }
    return m;
}

function isUnclipped(point, planes) {
    return planes.every((p) => p.distanceToPoint(point) >= 0);
}

/** Apply { rotationDeg, height, center } from stages.json to a loaded scene. */
function applyPlacement(object, placement) {
    if (!placement) return;
    const r = placement.rotationDeg;
    if (r) object.rotation.set(...r.map((d) => THREE.MathUtils.degToRad(d)));
    object.updateMatrixWorld(true);
    if (placement.height) {
        const size = new THREE.Box3().setFromObject(object).getSize(new THREE.Vector3());
        if (size.y > 0) object.scale.multiplyScalar(placement.height / size.y);
        object.updateMatrixWorld(true);
    }
    if (placement.center) {
        const c = new THREE.Box3().setFromObject(object).getCenter(new THREE.Vector3());
        object.position.add(new THREE.Vector3(...placement.center).sub(c));
        object.updateMatrixWorld(true);
    }
}

function disposeObject(object) {
    object.traverse((o) => {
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

/** Entry point for Blazor: returns a viewer whose methods are called through IJSObjectReference. */
export function createViewer(container, options, dotNetRef) {
    return new ViewerInstance().init(container, options ?? {}, dotNetRef ?? null);
}
