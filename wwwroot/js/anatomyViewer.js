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
// viewer/look.js        lighting, stage, tissue materials
// viewer/physiology.js  heartbeat, breathing, hypoxemia tint
// viewer/interaction.js parts, hover outline, hotspots, clipping, camera focus
//
// Callbacks to .NET (all optional):
//   OnViewerStatus(state, message)       loading | ready | missing | error | contextlost
//   OnPartSelectedFrom3D(partId, label, structureId|null)
//   OnStructureSelectedFrom3D(structureId)  when the selected part belongs to a manifest structure

import * as THREE from 'three';
import { OrbitControls } from 'three/addons/controls/OrbitControls.js';
import { getLoader, fetchGlb, ModelMissingError, disposeObject, prefetchGlbs, compactGeometry } from './viewer/loading.js';
import { createEnvironment, createLights, createStage, loadMaterialConfig, applyTissueMaterials } from './viewer/look.js';
import { PhysiologyAnimator } from './viewer/physiology.js';
import { annotateOriginalNames, buildPartIndex, partOf, explodeTargets, HoverOutline, HotspotLayer, clipPlane, CameraTween } from './viewer/interaction.js';

const HIGHLIGHT = new THREE.Color(0x38bdf8);
const CLICK_SLOP_PX = 4;
const TOUCH_SLOP_PX = 12; // a fingertip rolls a little during a tap
const COVERING = 'fascia'; // tissue preset of the sheets that wrap other parts
const AO_FULL = 1;
const AO_PARTS_REMOVED = 0.35; // the shading was baked with every neighbour in place
const SLOW_FRAME = 1 / 24; // seconds; slower than this for a while lowers the resolution
const MIN_PIXEL_RATIO = 0.75;

// low draws at 2x on phones instead of smoothing edges (cheaper than multisampling); adaptResolution() lowers it if it lags.
const QUALITY = {
    low: { pixelRatio: 2, antialias: false, hdri: false },
    medium: { pixelRatio: 1.5, antialias: true, hdri: false },
    high: { pixelRatio: 2, antialias: true, hdri: true },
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
        this.models = []; // { url, role, label, object }
        this.structures = new Map(); // structure id -> Object3D[]
        this.nodeToStructure = new Map(); // Object3D -> structure id
        this.parts = new Map(); // part id -> Object3D
        this.partTree = [];
        this.basePositions = new Map(); // Object3D -> Vector3 (for explode)
        this.highlighted = new Set(); // meshes with a cloned highlight material
        this.selectedPart = null;
        this.contentBox = new THREE.Box3();
        this.clip = { enabled: false, axis: 'sagittal', position: 0 };
        this.coveringsShown = false;
        this.aoStrength = { value: AO_FULL }; // shared by every tissue material
        this.slowTime = 0;
        this.loadToken = 0;
        this.abort = null;

        this.pointerDown = null;
        this.pointerMove = null;
        this.timer = new THREE.Timer();
        this.stage = null;
        this.environment = null;
        this.reducedMotion = window.matchMedia?.('(prefers-reduced-motion: reduce)').matches ?? false;
        this.animator = new PhysiologyAnimator({ reducedMotion: this.reducedMotion });

        // Bound handlers so they can be removed in dispose().
        this.onFrame = this.onFrame.bind(this);
        this.onVisibility = this.updateRunning.bind(this);
        this.onPointerDown = this.onPointerDown.bind(this);
        this.onPointerUp = this.onPointerUp.bind(this);
        this.onPointerMove = this.onPointerMove.bind(this);
        this.onPointerLeave = this.onPointerLeave.bind(this);
        this.onContextLost = this.onContextLost.bind(this);
        this.onContextRestored = this.onContextRestored.bind(this);
    }

    /**
     * @param {HTMLElement} container
     * @param {{quality?: string, hdri?: string, autoRotate?: boolean, hotspots?: boolean}} options
     * @param {any} dotNetRef
     */
    init(container, options = {}, dotNetRef = null) {
        this.container = container;
        container.anatomyViewer = this; // for smoke tests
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
        this.renderer.toneMapping = THREE.NeutralToneMapping; // keeps tissue hues; ACES washed reds out to orange
        this.renderer.toneMappingExposure = 1;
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
        this.environment = createEnvironment(this.renderer, this.scene, tier.hdri ? options.hdri : null);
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
            this.tween.cancel();
        });
        this.tween = new CameraTween(this.camera, this.controls);

        this.raycaster = new THREE.Raycaster();
        this.hover = new HoverOutline();
        this.hotspots = new HotspotLayer(container, (structureId) => this.selectStructureFromUser(structureId));
        this.hotspots.enabled = options.hotspots ?? true;
        this.hotspots.setSize(width, height);

        canvas.addEventListener('pointerdown', this.onPointerDown);
        canvas.addEventListener('pointerup', this.onPointerUp);
        canvas.addEventListener('pointermove', this.onPointerMove);
        canvas.addEventListener('pointerleave', this.onPointerLeave);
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
     * Load a stage: { id, models: [{ url, role, label?, placement? }], structures: { id: [nodeNames] },
     * hotspots: [{ structure, label }] }.
     * Returns { status: 'ready' | 'missing' | 'error' | 'cancelled', missing: [paths] }.
     */
    async loadStage(stage) {
        if (this.disposed) return { status: 'cancelled', missing: [] };
        const token = ++this.loadToken;
        this.abort?.abort();
        this.abort = new AbortController();
        const signal = this.abort.signal;

        this.clearModels();
        this.stageStructures = stage?.structures ?? {};
        // Whole body: a fixed frame (all systems), so adding a system never moves the camera.
        this.bounds = stage?.bounds ?? null;
        this.status('loading', stage?.label ?? '');

        const models = stage?.models ?? [];
        if (models.length === 0) {
            this.status('missing', `Model not installed: no models configured for stage "${stage?.id ?? ''}"`);
            return { status: 'missing', missing: [] };
        }

        const materialConfig = loadMaterialConfig();
        const { loaded, missing, failure } = await fetchModels(models, signal);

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

        this.attachModels(loaded, config);
        this.indexStructures(stage.structures ?? {});
        const index = buildPartIndex(this.models, this.nodeToStructure);
        this.parts = index.parts;
        this.partTree = index.tree;
        this.fitCamera(this.bounds);
        this.hotspots.build(stage.hotspots, this.structures, new THREE.Vector3(), this.radius);
        this.animator.bind(this.models);
        this.status('ready', '');
        return { status: 'ready', missing: [] };
    }

    attachModels(loaded, config) {
        for (const m of loaded) {
            const low = this.quality === 'low';
            applyTissueMaterials(m.object, config, { bump: !low, simple: low, role: m.role, aoStrength: this.aoStrength });
            m.object.traverse((o) => {
                if (!o.isMesh || o.userData.tissue !== COVERING) return;
                o.userData.isCovering = true;
                o.visible = this.coveringsShown;
            });
            applyPlacement(m.object, m.placement);
            m.object.userData.role = m.role;
            m.object.userData.opacity = 1;
            this.root.add(m.object);
            this.models.push(m);
        }
    }

    /** Rebuild structures, parts and explode targets after models were added or removed. */
    reindexModels() {
        this.structures.clear();
        this.nodeToStructure.clear();
        this.basePositions.clear();
        this.indexStructures(this.stageStructures ?? {});
        const index = buildPartIndex(this.models, this.nodeToStructure);
        this.parts = index.parts;
        this.partTree = index.tree;
        if (!this.bounds) this.contentBox.setFromObject(this.root);
        this.animator.bind(this.models);
    }

    // ---------- whole body: systems added and removed on demand ----------

    /**
     * Add models to the current scene without clearing it (whole-body systems). Models whose role
     * is already loaded are skipped. Returns { status: 'ready' | 'missing' | 'error' | 'cancelled', missing }.
     */
    async addModels(models) {
        if (this.disposed) return { status: 'cancelled', missing: [] };
        const token = this.loadToken; // a new loadStage() cancels this add
        const wanted = (models ?? []).filter((m) => !this.models.some((x) => x.role === m.role));
        if (wanted.length === 0) return { status: 'ready', missing: [] };
        const materialConfig = loadMaterialConfig();
        const { loaded, missing, failure } = await fetchModels(wanted, this.abort?.signal);
        const config = await materialConfig;
        if (token !== this.loadToken || this.disposed) {
            loaded.forEach((m) => m && disposeObject(m.object));
            return { status: 'cancelled', missing: [] };
        }
        // Another call may have added the same role while this one was downloading.
        for (const m of loaded.filter((x) => this.modelByRole(x.role))) {
            disposeObject(m.object);
            loaded.splice(loaded.indexOf(m), 1);
        }
        if (missing.length || failure) {
            loaded.forEach((m) => m && disposeObject(m.object));
            if (failure) console.error('[anatomyViewer] add failed', failure);
            return missing.length ? { status: 'missing', missing } : { status: 'error', missing: [] };
        }
        const explode = this.explodeFactor ?? 0;
        this.setExplode(0);
        this.attachModels(loaded, config);
        this.root.updateMatrixWorld(true);
        this.reindexModels();
        if (this.clip.enabled) this.setClip(true, this.clip.axis, this.clip.position);
        if (explode) this.setExplode(explode);
        return { status: 'ready', missing: [] };
    }

    /** Show or hide fascia and membranes: sheets that wrap, and would otherwise hide, the parts beneath. */
    setCoverings(shown) {
        this.coveringsShown = !!shown;
        this.root.traverse((o) => {
            if (o.userData.isCovering) o.visible = this.coveringsShown && !o.userData.dissected;
        });
        this.hover.clear();
        return this.coveringsShown;
    }

    modelByRole(role) {
        return this.models.find((m) => m.role === role) ?? null;
    }

    removeModel(role) {
        const m = this.modelByRole(role);
        if (!m) return false;
        this.hover.clear();
        const selected = this.selectedPart ? this.parts.get(this.selectedPart) : null;
        let inside = false;
        selected?.traverseAncestors((a) => (inside ||= a === m.object));
        if (inside) this.clearSelection();
        this.root.remove(m.object);
        disposeObject(m.object);
        this.models.splice(this.models.indexOf(m), 1);
        this.reindexModels();
        return true;
    }

    /** Show or hide a whole loaded model (a body system). */
    setModelVisible(role, visible) {
        const m = this.modelByRole(role);
        if (!m) return false;
        m.object.visible = !!visible;
        this.hover.clear();
        if (!visible && this.selectedPart) {
            let inside = false;
            this.parts.get(this.selectedPart)?.traverseAncestors((a) => (inside ||= a === m.object));
            if (inside) this.clearSelection();
        }
        return true;
    }

    /** 0.1-1. Below 1 the system is drawn see-through; below 0.5 clicks pass through it. */
    setModelOpacity(role, opacity) {
        const m = this.modelByRole(role);
        if (!m) return false;
        const o = THREE.MathUtils.clamp(Number(opacity) || 1, 0.1, 1);
        m.object.userData.opacity = o;
        const seen = new Set();
        m.object.traverse((n) => {
            if (!n.isMesh || n.userData.isOutline) return;
            const mats = [n.userData.originalMaterial ?? n.material, n.material].flat();
            for (const mat of mats) {
                if (!mat || seen.has(mat)) continue;
                seen.add(mat);
                const shown = o * (mat.userData.baseOpacity ?? 1);
                mat.transparent = shown < 1;
                mat.opacity = shown;
                mat.depthWrite = shown >= 1;
                mat.needsUpdate = true;
            }
        });
        return true;
    }

    /** Part id of the node with this original name, optionally inside one model (role). */
    findPart(name, role = null) {
        const scope = role ? this.modelByRole(role)?.object : null;
        for (const [id, node] of this.parts) {
            if (node.userData.gltfName !== name && node.name !== name) continue;
            if (!scope) return id;
            let inside = false;
            node.traverseAncestors((a) => (inside ||= a === scope));
            if (inside) return id;
        }
        return null;
    }

    /** Select a part by original name, bring it into view and tell the page. Returns the part id or null. */
    selectByName(name, role = null) {
        const id = this.findPart(name, role);
        if (!id) return null;
        const node = this.parts.get(id);
        let hidden = false;
        node.traverseAncestors((a) => (hidden ||= a.visible === false));
        if (hidden) return null;
        this.revealMeshes(node);
        this.selectPart(id);
        this.focusPart(id);
        this.notifySelection(node, structureOf(node, this.nodeToStructure));
        return id;
    }

    /** Highlight several parts by original name (an organ made of several structures). Returns how many were found. */
    highlightNames(names, role = null) {
        const nodes = (names ?? []).map((n) => this.parts.get(this.findPart(n, role))).filter(Boolean);
        if (nodes.length) this.highlightNodes(nodes);
        return nodes.length;
    }

    /** Frame a box given in model coordinates ({ min, max }), e.g. a body region. */
    focusBox(min, max) {
        const box = new THREE.Box3(new THREE.Vector3().fromArray(min), new THREE.Vector3().fromArray(max)).translate(this.root.position);
        if (box.isEmpty()) return false;
        const sphere = box.getBoundingSphere(new THREE.Sphere());
        const fov = THREE.MathUtils.degToRad(this.camera.fov);
        const aspect = Math.max(this.camera.aspect, 0.3);
        const fit = sphere.radius / Math.sin(fov / 2) / Math.min(1, aspect);
        const dist = THREE.MathUtils.clamp(fit * 1.05, this.controls.minDistance * 1.05, this.controls.maxDistance);
        const dir = this.camera.position.clone().sub(this.controls.target).normalize();
        this.tween.to(sphere.center.clone().addScaledVector(dir, dist), sphere.center, this.reducedMotion ? 0 : 0.5);
        this.controls.autoRotate = false;
        return true;
    }

    clearModels() {
        this.hover.clear();
        this.hotspots.clear();
        this.tween.cancel();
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
        this.parts = new Map();
        this.partTree = [];
        this.basePositions.clear();
        this.highlighted.clear();
        this.selectedPart = null;
        this.clip = { enabled: false, axis: 'sagittal', position: 0 };
        this.explodeFactor = 0;
        this.aoStrength.value = AO_FULL;
        this.renderer.clippingPlanes = [];
    }

    indexStructures(map) {
        const byName = new Map();
        const add = (key, o) => key && !byName.has(key) && byName.set(key, o);
        this.root.traverse((o) => {
            add(o.userData?.gltfName, o); // original glTF name (matches docs/model-inventory.md)
            add(o.userData?.za_name, o);
            add(o.name, o); // sanitized name, as a fallback
        });
        for (const [id, names] of Object.entries(map)) {
            const nodes = names.map((n) => byName.get(n) ?? byName.get(THREE.PropertyBinding.sanitizeNodeName(n))).filter(Boolean);
            if (nodes.length === 0) continue;
            this.structures.set(id, nodes);
            for (const n of nodes) this.nodeToStructure.set(n, id);
        }
        for (const m of this.models) {
            for (const p of explodeTargets(m.object)) this.basePositions.set(p, p.position.clone());
        }
    }

    /** bounds (optional): { min: [x,y,z], max: [x,y,z] } in model coordinates, instead of the loaded content. */
    fitCamera(bounds = null) {
        let box;
        if (bounds?.min && bounds?.max) {
            this.root.position.set(0, 0, 0);
            this.root.updateMatrixWorld(true);
            box = new THREE.Box3(new THREE.Vector3().fromArray(bounds.min), new THREE.Vector3().fromArray(bounds.max));
        } else {
            box = new THREE.Box3().setFromObject(this.root);
        }
        if (box.isEmpty()) return;
        const center = box.getCenter(new THREE.Vector3());
        const sphere = box.getBoundingSphere(new THREE.Sphere());
        // Recentre the content on the origin so orbiting feels natural.
        this.root.position.sub(center);
        this.root.updateMatrixWorld(true);
        if (bounds?.min && bounds?.max) this.contentBox.copy(box).translate(this.root.position);
        else this.contentBox.setFromObject(this.root);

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
        this.camera.near = Math.max(dist / 200, 0.0005);
        this.camera.far = dist * 20;
        this.camera.updateProjectionMatrix();
        this.controls.minDistance = r * 0.05; // close enough to inspect a single valve leaflet
        this.controls.maxDistance = dist * 3;
        this.radius = r;
        this.resetCamera();
    }

    resetCamera() {
        if (!this.home) return;
        this.tween.to(this.home.position, this.home.target, this.reducedMotion ? 0 : 0.5);
    }

    /** Move toward (factor < 1) or away from (factor > 1) the orbit target, within the orbit limits. */
    zoom(factor) {
        const pending = this.tween.active;
        const target = (pending?.toT ?? this.controls.target).clone();
        const offset = (pending?.toP ?? this.camera.position).clone().sub(target);
        const dist = THREE.MathUtils.clamp(offset.length() * factor, this.controls.minDistance, this.controls.maxDistance);
        this.tween.to(target.clone().add(offset.setLength(dist)), target, this.reducedMotion ? 0 : 0.25);
    }

    // ---------- selection and highlight ----------

    highlightNodes(nodes) {
        this.resetHighlight();
        for (const node of nodes) {
            node.traverse((o) => {
                if (!o.isMesh || o.userData.isOutline) return;
                // Clone per mesh: glTF meshes share materials, so editing in place
                // would light up every mesh using the same material.
                if (!o.userData.originalMaterial) o.userData.originalMaterial = o.material;
                const src = o.userData.originalMaterial;
                o.material = Array.isArray(src) ? src.map(tint) : tint(src);
                this.highlighted.add(o);
            });
        }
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

    /** Highlight a manifest structure (all its nodes). */
    highlight(id) {
        const nodes = this.structures.get(id);
        if (!nodes) return false;
        this.highlightNodes(nodes);
        this.selectedPart = nodes[0].userData.partId ?? null;
        this.hotspots.setActive(id);
        return true;
    }

    /** Select one part (from the structure tree). Returns false if unknown. */
    selectPart(partId) {
        const node = this.parts.get(partId);
        if (!node) return false;
        this.highlightNodes([node]);
        this.selectedPart = partId;
        this.hotspots.setActive(structureOf(node, this.nodeToStructure));
        return true;
    }

    clearSelection() {
        this.resetHighlight();
        this.selectedPart = null;
        this.hotspots.setActive(null);
    }

    selectStructureFromUser(structureId) {
        if (!this.highlight(structureId)) return;
        const node = this.structures.get(structureId)[0];
        this.notifySelection(node, structureId);
    }

    notifySelection(node, structureId) {
        const label = this.labelOf(node);
        this.dotNet?.invokeMethodAsync('OnPartSelectedFrom3D', node.userData.partId ?? '', label, structureId ?? null).catch(() => {});
        if (structureId) this.dotNet?.invokeMethodAsync('OnStructureSelectedFrom3D', structureId).catch(() => {});
    }

    labelOf(node) {
        return this.flatTree().find((n) => n.id === node.userData.partId)?.label ?? node.name;
    }

    flatTree() {
        const out = [];
        const walk = (list) => list.forEach((n) => (out.push(n), walk(n.children)));
        walk(this.partTree);
        return out;
    }

    /** Nested part list for the structure tree: [{ id, label, structure, children }]. */
    getPartTree() {
        return this.partTree;
    }

    // ---------- visibility: isolate, hide, show ----------

    setMeshesVisible(node, visible) {
        node.traverse((o) => {
            if (!o.isMesh || o.userData.isOutline) return;
            o.userData.dissected = !visible;
            o.visible = visible && (this.coveringsShown || !o.userData.isCovering);
        });
        this.updateShading();
    }

    /** The crease shading is only right while every part is in its place. */
    updateShading() {
        let removed = this.explodeFactor > 0;
        if (!removed) this.root.traverse((o) => (removed ||= !!o.userData.dissected));
        this.aoStrength.value = removed ? AO_PARTS_REMOVED : AO_FULL;
    }

    /** Show a part without bringing up fascia that belongs to it, unless the part is itself a covering. */
    revealMeshes(node) {
        const meshes = [];
        node.traverse((o) => o.isMesh && !o.userData.isOutline && meshes.push(o));
        const all = this.coveringsShown || meshes.every((o) => o.userData.isCovering);
        for (const o of meshes) {
            o.userData.dissected = false;
            if (all || !o.userData.isCovering) o.visible = true;
        }
        this.updateShading();
    }

    isolateNodes(nodes) {
        const keep = new Set();
        for (const n of nodes) n.traverse((o) => keep.add(o));
        this.root.traverse((o) => {
            if (!o.isMesh || o.userData.isOutline) return;
            o.userData.dissected = !keep.has(o); // the fascia switch must not bring these back
            if (!keep.has(o)) o.visible = false;
        });
        for (const n of nodes) this.revealMeshes(n);
    }

    /** Show only a manifest structure. */
    isolate(id) {
        const nodes = this.structures.get(id);
        if (!nodes) return false;
        this.isolateNodes(nodes);
        this.highlight(id);
        return true;
    }

    isolatePart(partId) {
        const node = this.parts.get(partId);
        if (!node) return false;
        this.isolateNodes([node]);
        this.selectPart(partId);
        this.focusPart(partId);
        return true;
    }

    hidePart(partId) {
        const node = this.parts.get(partId);
        if (!node) return false;
        this.setMeshesVisible(node, false);
        if (this.selectedPart === partId) this.clearSelection();
        this.hover.clear();
        return true;
    }

    showPart(partId) {
        const node = this.parts.get(partId);
        if (!node) return false;
        this.revealMeshes(node);
        return true;
    }

    showAll() {
        this.root.traverse((o) => {
            if (!o.isMesh || o.userData.isOutline) return;
            o.userData.dissected = false;
            o.visible = this.coveringsShown || !o.userData.isCovering;
        });
        this.updateShading();
    }

    /** Show or hide a set of structures (e.g. one anatomical layer). */
    setStructuresVisible(ids, visible) {
        for (const id of ids ?? []) for (const n of this.structures.get(id) ?? []) this.setMeshesVisible(n, visible);
    }

    /** Hidden part ids, so the structure tree can show their state. */
    getHiddenParts() {
        const hidden = [];
        for (const [id, node] of this.parts) {
            let anyVisible = false;
            let onlyCoverings = true;
            node.traverse((o) => {
                if (!o.isMesh || o.userData.isOutline) return;
                if (o.visible) anyVisible = true;
                if (!o.userData.isCovering) onlyCoverings = false;
            });
            if (!anyVisible && !onlyCoverings) hidden.push(id);
        }
        return hidden;
    }

    // ---------- focus ----------

    /** Move the camera so the part fills the view, keeping the current viewing direction. */
    focusPart(partId) {
        const node = this.parts.get(partId);
        if (!node) return false;
        const box = new THREE.Box3().setFromObject(node);
        if (box.isEmpty()) return false;
        const sphere = box.getBoundingSphere(new THREE.Sphere());
        const fov = THREE.MathUtils.degToRad(this.camera.fov);
        const dist = Math.max((sphere.radius / Math.sin(fov / 2)) * 1.35, this.controls.minDistance * 1.05);
        const dir = this.camera.position.clone().sub(this.controls.target).normalize();
        this.tween.to(sphere.center.clone().addScaledVector(dir, dist), sphere.center, this.reducedMotion ? 0 : 0.45);
        this.controls.autoRotate = false;
        return true;
    }

    focusStructure(id) {
        const nodes = this.structures.get(id);
        return nodes ? this.focusPart(nodes[0].userData.partId) : false;
    }

    // ---------- explode and clip ----------

    /** Move each part away from its parent's centre, along the line between the two bounding-box centres. */
    setExplode(factor) {
        const f = Math.max(0, Math.min(1, Number(factor) || 0));
        this.explodeFactor = f;
        this.updateShading();
        for (const [part, base] of this.basePositions) part.position.copy(base);
        this.root.updateMatrixWorld(true);
        if (f === 0) return;

        const parentCenters = new Map();
        const centerOf = (parent) => {
            if (!parentCenters.has(parent)) parentCenters.set(parent, new THREE.Box3().setFromObject(parent).getCenter(new THREE.Vector3()));
            return parentCenters.get(parent);
        };
        const spread = (this.radius ?? 1) * 0.45 * f;
        const moves = [];
        for (const [part, base] of this.basePositions) {
            const parent = part.parent;
            const dir = new THREE.Box3().setFromObject(part).getCenter(new THREE.Vector3()).sub(centerOf(parent));
            if (dir.lengthSq() < 1e-12) continue;
            dir.normalize().multiplyScalar(spread);
            const worldBase = parent.localToWorld(base.clone());
            moves.push([part, parent.worldToLocal(worldBase.add(dir))]);
        }
        for (const [part, pos] of moves) part.position.copy(pos);
    }

    /**
     * Clipping plane. axis: 'sagittal' | 'coronal' | 'axial'; position: -1..1 across the content.
     * setClip(true) / setClip(false) keep working for older callers.
     */
    setClip(enabled, axis, position) {
        this.clip = {
            enabled: !!enabled,
            axis: axis ?? this.clip.axis ?? 'sagittal',
            position: position ?? this.clip.position ?? 0,
        };
        this.renderer.clippingPlanes = this.clip.enabled ? [clipPlane(this.clip.axis, this.clip.position, this.contentBox)] : [];
        // Cut surfaces show the inside of each mesh, so draw back faces while clipping.
        this.root.traverse((o) => {
            if (!o.isMesh || o.userData.isOutline) return;
            // A highlighted mesh shows a tinted copy: its own material needs the same change for later.
            for (const m of [o.material, o.userData.originalMaterial ?? []].flat()) {
                if (m.userData.originalSide === undefined) m.userData.originalSide = m.side;
                const side = this.clip.enabled ? THREE.DoubleSide : m.userData.originalSide;
                if (m.side !== side) {
                    m.side = side;
                    m.needsUpdate = true;
                }
            }
        });
    }

    setHotspotsVisible(visible) {
        this.hotspots.enabled = !!visible;
    }

    resetView() {
        this.clearSelection();
        this.showAll();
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
            parts: this.parts.size,
            selectedPart: this.selectedPart,
            clip: this.clip,
            three: THREE.REVISION,
        };
    }

    // ---------- picking ----------

    pick(clientX, clientY) {
        const rect = this.renderer.domElement.getBoundingClientRect();
        const ndc = new THREE.Vector2(((clientX - rect.left) / rect.width) * 2 - 1, -((clientY - rect.top) / rect.height) * 2 + 1);
        this.raycaster.setFromCamera(ndc, this.camera);
        const planes = this.renderer.clippingPlanes;
        const hit = this.raycaster
            .intersectObject(this.root, true)
            .find((h) => !h.object.userData.isOutline && pickable(h.object) && planes.every((p) => p.distanceToPoint(h.point) >= 0));
        return hit ? partOf(hit.object) : null;
    }

    onPointerDown(e) {
        if (e.isPrimary === false) { // a second finger: pinch or pan, not a tap
            this.pointerDown = null;
            return;
        }
        this.pointerDown = { x: e.clientX, y: e.clientY };
    }

    onPointerUp(e) {
        const start = this.pointerDown;
        this.pointerDown = null;
        const slop = e.pointerType === 'touch' ? TOUCH_SLOP_PX : CLICK_SLOP_PX;
        if (!start || Math.hypot(e.clientX - start.x, e.clientY - start.y) > slop) return; // orbit drag
        if (e.button !== 0 || this.parts.size === 0) return;
        const node = this.pick(e.clientX, e.clientY);
        if (!node) return;
        const structureId = structureOf(node, this.nodeToStructure);
        this.selectPart(node.userData.partId);
        this.notifySelection(node, structureId);
    }

    onPointerMove(e) {
        if (e.pointerType === 'touch' || e.buttons !== 0) return;
        this.pointerMove = { x: e.clientX, y: e.clientY }; // picked once per frame in onFrame
    }

    onPointerLeave() {
        this.pointerMove = null;
        this.hover.set(null);
        this.renderer.domElement.style.cursor = '';
    }

    // ---------- loop, resize, visibility, context loss ----------

    updateRunning() {
        const shouldRun = !this.disposed && !this.contextLost && this.visible && !document.hidden;
        if (shouldRun === this.running) return;
        this.running = shouldRun;
        if (shouldRun) this.timer.reset(); // no jump after a pause
        this.renderer.setAnimationLoop(shouldRun ? this.onFrame : null);
    }

    onFrame() {
        this.timer.update();
        const dt = Math.min(this.timer.getDelta(), 0.1); // clamp after pauses
        this.adaptResolution(dt);
        if (this.pointerMove && this.parts.size) {
            const node = this.pick(this.pointerMove.x, this.pointerMove.y);
            this.hover.set(node);
            this.renderer.domElement.style.cursor = node ? 'pointer' : '';
            this.pointerMove = null;
        }
        this.animator.update(dt);
        this.stage?.update(dt);
        this.tween.update(dt);
        this.controls.update(dt);
        this.hotspots.update(this.renderer.clippingPlanes, this.camera, this.root);
        this.renderer.render(this.scene, this.camera);
        this.hotspots.render(this.scene, this.camera);
    }

    /** Two seconds of slow frames in a row: draw fewer pixels. Keeps weak phones smooth; never goes back up by itself. */
    adaptResolution(dt) {
        this.slowTime = dt > SLOW_FRAME ? this.slowTime + dt : 0;
        if (this.slowTime < 2) return;
        this.slowTime = 0;
        const ratio = this.renderer.getPixelRatio();
        if (ratio <= MIN_PIXEL_RATIO) return;
        this.renderer.setPixelRatio(Math.max(MIN_PIXEL_RATIO, ratio * 0.8));
        this.resize();
    }

    resize() {
        if (this.disposed) return;
        const w = Math.max(1, this.container.clientWidth);
        const h = Math.max(1, this.container.clientHeight);
        this.camera.aspect = w / h;
        this.camera.updateProjectionMatrix();
        this.renderer.setSize(w, h, false);
        this.hotspots.setSize(w, h);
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
        this.status(...(this.lastStatus ?? ['loading', ''])); // the model may still be loading, or have failed
        this.updateRunning();
    }

    status(state, message) {
        if (state !== 'contextlost') {
            this.lastStatus = [state, message];
            if (this.contextLost) return; // reported once the context is back
        }
        this.dotNet?.invokeMethodAsync('OnViewerStatus', state, message ?? '').catch(() => {});
    }

    dispose() {
        if (this.disposed) return;
        this.disposed = true;
        if (this.container?.anatomyViewer === this) delete this.container.anatomyViewer;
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
        canvas.removeEventListener('pointermove', this.onPointerMove);
        canvas.removeEventListener('pointerleave', this.onPointerLeave);
        canvas.removeEventListener('webglcontextlost', this.onContextLost);
        canvas.removeEventListener('webglcontextrestored', this.onContextRestored);
        this.clearModels();
        this.hover.dispose();
        this.hotspots.dispose();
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

/** Load and parse glTF models in parallel. Returns { loaded: [{...m, object}], missing: [paths], failure }. */
async function fetchModels(models, signal) {
    const loader = getLoader();
    const missing = [];
    let failure = null;
    const loaded = await Promise.all(
        models.map(async (m) => {
            try {
                const buffer = await fetchGlb(m.url, signal);
                const base = new URL(m.url, document.baseURI).href;
                const gltf = await loader.parseAsync(buffer, base.substring(0, base.lastIndexOf('/') + 1));
                annotateOriginalNames(gltf);
                compactGeometry(gltf.scene);
                return { ...m, object: gltf.scene };
            } catch (err) {
                if (err.name === 'AbortError') return null;
                if (err instanceof ModelMissingError) missing.push(err.path);
                else failure = err;
                return null;
            }
        })
    );
    return { loaded: loaded.filter(Boolean), missing, failure };
}

/** A hit counts if the mesh and all its ancestors are visible and its system is not see-through (below 0.5). */
function pickable(object) {
    for (let o = object; o; o = o.parent) {
        if (!o.visible) return false;
        if ((o.userData.opacity ?? 1) < 0.5) return false;
    }
    return true;
}

function structureOf(node, nodeToStructure) {
    for (let o = node; o; o = o.parent) if (nodeToStructure.has(o)) return nodeToStructure.get(o);
    return null;
}

function tint(material) {
    const m = material.clone();
    m.onBeforeCompile = material.onBeforeCompile; // clone() leaves out the tissue shading
    m.customProgramCacheKey = material.customProgramCacheKey;
    if (m.emissive) {
        m.emissive = HIGHLIGHT.clone();
        m.emissiveIntensity = 0.45;
    } else if (m.color) {
        m.color = m.color.clone().lerp(HIGHLIGHT, 0.5);
    }
    return m;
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

/** Entry point for Blazor: returns a viewer whose methods are called through IJSObjectReference. */
/** Background download of system models (whole body); see prefetchGlbs. */
export function prefetchModels(urls) {
    prefetchGlbs(urls);
}

export function createViewer(container, options, dotNetRef) {
    return new ViewerInstance().init(container, options ?? {}, dotNetRef ?? null);
}
