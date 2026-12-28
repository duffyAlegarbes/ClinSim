// Interaction helpers for the anatomy viewer: part index and tree, hover outline,
// hotspots (CSS2D labels), clipping planes and camera focus.

import * as THREE from 'three';
import { CSS2DRenderer, CSS2DObject } from 'three/addons/renderers/CSS2DRenderer.js';

const OUTLINE_COLOR = 0x38bdf8;

// ---------- names and parts ----------

/** Readable label from an original glTF node name ("Ureter.l" -> "Ureter (left)"). */
// Display names for node names that are abbreviated or broken in the source model.
// Keep in step with BodyLabels.DisplayNames in Models/Body.cs (checked by BodyTests).
export const DISPLAY_NAMES = {
    '????????': 'Unlabelled blood vessel',
    '?x': 'Unlabelled blood vessel',
    'Lat_Fis-ant-Horizont': 'Lateral sulcus, anterior horizontal ramus',
    'Lat_Fis-ant-Vertical': 'Lateral sulcus, anterior ascending ramus',
    'Lat_Fis-post': 'Lateral sulcus, posterior ramus',
    'Sulcus interm_prim-Jensen': 'Intermediate sulcus of Jensen',
    'Allen_brain_Hemisphere': 'Half of the brain',
    'VH_M_optic_chiasm': 'Optic chiasm',
    'thairoid01:low_part01_Group6344:Group18522': 'Larynx, trachea, bronchi and thyroid',
    'thairoid01:low_part02_Group6344:Group24638': 'Lungs',
    'Tendon sheath - abd. pollicis longus - ext. pollicis brevis': 'Tendon sheath of abductor pollicis longus and extensor pollicis brevis',
};

// Wrapper nodes added by the export of the Sketchfab models: not parts, so they get no name.
const EXPORT_NODE = /^(Sketchfab_model|RootNode)$|\.fbx$|_(Material[.\d]*|thairoid01:lungh_part\d+)_\d+$/;
const ALLEN = /^Allen_/;

/** Name to show for a node; same rule as BodyLabels.Pretty in Models/Body.cs. */
export function prettyName(name) {
    let s = String(name ?? '').trim();
    if (EXPORT_NODE.test(s)) return '';
    let side = '';
    if (/\.l$/i.test(s)) { side = ' (left)'; s = s.slice(0, -2); }
    else if (/\.r$/i.test(s)) { side = ' (right)'; s = s.slice(0, -2); }
    else if (ALLEN.test(s) && /_[LR]$/.test(s)) { side = s.endsWith('L') ? ' (left)' : ' (right)'; s = s.slice(0, -2); }
    const known = DISPLAY_NAMES[s.trim()];
    if (known) return known + side;
    if (ALLEN.test(s)) {
        s = s.slice(6).replace(/_/g, ' ').replace('HTH', 'hypothalamus').replace('FuGt', 'fusiform gyrus').replace(/^ingulo/, 'cingulo');
        s = s[0].toUpperCase() + s.slice(1);
    }
    s = s.replace(/\s*\(\/\/[^)]*\)/g, '').replace(/[*']/g, '').replace(/_/g, ' ').replace(/\s+/g, ' ').trim();
    if (s.length > 2 && s[0] === '(' && s.endsWith(')') && s.indexOf(')') === s.length - 1) s = s.slice(1, -1).trim();
    s = s.replace(/\.+$/, '').trim();
    return s + side;
}

/**
 * GLTFLoader sanitizes node names (spaces to "_", dots removed, "_1" suffixes). Store the
 * original name from the glTF JSON on each object so labels and data mappings match
 * docs/model-inventory.md exactly.
 */
export function annotateOriginalNames(gltf) {
    const nodes = gltf.parser?.json?.nodes ?? [];
    gltf.scene.traverse((o) => {
        const assoc = gltf.parser?.associations?.get(o);
        const original = assoc && assoc.nodes !== undefined ? nodes[assoc.nodes]?.name : undefined;
        if (original) o.userData.gltfName = original;
    });
}

const hasMesh = (node) => {
    let found = false;
    node.traverse((o) => {
        if (o.isMesh) found = true;
    });
    return found;
};

// GLTFLoader splits a part with several materials (muscle and tendon) into child meshes named "<part>_1". Those have no
// glTF node of their own: they are pieces of the part, not parts.
const partLabel = (o) => prettyName(o.userData.gltfName ?? (o.isMesh ? '' : o.name));

/**
 * Index every named node that contains geometry as a selectable part.
 * Returns { parts: Map<id, Object3D>, tree: [{ id, label, structure, children }] }.
 * Unnamed wrapper nodes are skipped; their named descendants move up a level.
 */
export function buildPartIndex(models, nodeToStructure) {
    const parts = new Map();
    const visit = (node) => {
        const out = [];
        for (const child of node.children) {
            if (child.isCSS2DObject || child.userData.isOutline || !hasMesh(child)) continue;
            const label = partLabel(child);
            const kids = visit(child);
            if (!label) {
                out.push(...kids);
                continue;
            }
            const id = `p${child.id}`;
            child.userData.partId = id;
            parts.set(id, child);
            out.push({ id, label, structure: nodeToStructure.get(child) ?? null, children: kids });
        }
        return out;
    };
    const tree = models.map((m, i) => ({
        id: `m${i}`,
        label: m.label || prettyName(m.role) || `Model ${i + 1}`,
        structure: null,
        children: visit(m.object),
        isModel: true,
    }));
    // A single model needs no wrapper level in the tree.
    return { parts, tree: tree.length === 1 ? tree[0].children : tree };
}

/** Deepest part node at or above a hit mesh. */
export function partOf(object) {
    for (let o = object; o; o = o.parent) if (o.userData.partId) return o;
    return null;
}

/**
 * The pieces an exploded view moves: descend through single-child wrappers, then take
 * the children. Works for flat (Z-Anatomy) and nested (NIH) hierarchies alike.
 */
export function explodeTargets(modelRoot) {
    let node = modelRoot;
    for (;;) {
        const meshKids = node.children.filter((c) => !c.userData.isOutline && hasMesh(c));
        if (meshKids.length === 1 && !meshKids[0].isMesh) node = meshKids[0];
        else return meshKids;
    }
}

// ---------- hover outline (inverted hull, no post-processing) ----------

export function createOutlineMaterial() {
    const m = new THREE.MeshBasicMaterial({ color: OUTLINE_COLOR, side: THREE.BackSide, transparent: true, opacity: 0.95, depthWrite: false });
    m.onBeforeCompile = (shader) => {
        shader.vertexShader = shader.vertexShader.replace(
            '#include <project_vertex>',
            `vec4 mvPosition = modelViewMatrix * vec4(transformed, 1.0);
             vec3 outlineN = normalize(normalMatrix * normal);
             mvPosition.xyz += outlineN * (-mvPosition.z) * 0.0035; // constant on-screen width
             gl_Position = projectionMatrix * mvPosition;`
        );
    };
    m.customProgramCacheKey = () => 'clinsim-outline';
    return m;
}

export class HoverOutline {
    constructor() {
        this.material = createOutlineMaterial();
        this.current = null;
        this.shells = [];
    }

    set(node) {
        if (node === this.current) return;
        this.clear();
        this.current = node;
        if (!node) return;
        let count = 0;
        node.traverse((o) => {
            if (!o.isMesh || !o.visible || o.userData.isOutline || count++ > 80) return;
            if (!o.geometry.attributes.normal) return;
            const shell = new THREE.Mesh(o.geometry, this.material);
            shell.userData.isOutline = true;
            shell.raycast = () => {};
            o.add(shell);
            this.shells.push(shell);
        });
    }

    clear() {
        for (const s of this.shells) s.removeFromParent();
        this.shells = [];
        this.current = null;
    }

    dispose() {
        this.clear();
        this.material.dispose();
    }
}

// ---------- hotspots ----------

/**
 * Data-defined hotspots ({ structure, label }) pinned to the surface of their structure.
 * Each is a focusable button in a CSS2D overlay; clicking calls onSelect(structureId).
 */
export class HotspotLayer {
    constructor(container, onSelect) {
        this.renderer = new CSS2DRenderer();
        const el = this.renderer.domElement;
        el.style.position = 'absolute';
        el.style.inset = '0';
        el.style.pointerEvents = 'none';
        el.classList.add('viewer-hotspots');
        container.appendChild(el);
        this.onSelect = onSelect;
        this.items = [];
        this.enabled = true;
    }

    setSize(w, h) {
        this.renderer.setSize(w, h);
    }

    /** Place hotspots: raycast from outside the structure toward its centre to find a surface point. */
    build(hotspots, structures, contentCenter, radius) {
        this.clear();
        const ray = new THREE.Raycaster();
        for (const h of hotspots ?? []) {
            const nodes = structures.get(h.structure);
            if (!nodes?.length) continue;
            const box = new THREE.Box3();
            nodes.forEach((n) => box.expandByObject(n));
            const center = box.getCenter(new THREE.Vector3());
            let dir = center.clone().sub(contentCenter);
            if (dir.lengthSq() < 1e-10) dir.set(0, 0, 1);
            dir.normalize();
            ray.set(center.clone().addScaledVector(dir, radius * 3), dir.clone().negate());
            const hit = ray.intersectObjects(nodes, true).find((x) => !x.object.userData.isOutline);
            const point = hit ? hit.point : center;

            const button = document.createElement('button');
            button.type = 'button';
            button.className = 'viewer-hotspot';
            button.setAttribute('aria-label', h.label ?? h.structure);
            button.innerHTML = `<span class="viewer-hotspot-dot"></span><span class="viewer-hotspot-label">${escapeHtml(h.label ?? h.structure)}</span>`;
            button.addEventListener('click', (e) => {
                e.stopPropagation();
                this.onSelect(h.structure);
            });
            button.addEventListener('pointerdown', (e) => e.stopPropagation());

            const obj = new CSS2DObject(button);
            const anchor = nodes[0];
            obj.position.copy(anchor.worldToLocal(point.clone()));
            anchor.add(obj);
            this.items.push({ obj, nodes, structure: h.structure, button });
        }
    }

    /**
     * Hide hotspots whose structure is hidden or cut away, and fade ones behind other tissue
     * (e.g. heart markers behind the lungs). Call once per frame before render.
     */
    update(planes, camera, root) {
        const world = new THREE.Vector3();
        // Occlusion raycasts are throttled: every few frames is enough for a fade.
        const checkOcclusion = camera && root && (this.frame = (this.frame ?? 0) + 1) % 6 === 0;
        for (const it of this.items) {
            let visible = this.enabled;
            if (visible) {
                visible = it.nodes.some((n) => {
                    let any = false;
                    n.traverse((o) => {
                        if (o.isMesh && o.visible && !o.userData.isOutline) any = true;
                    });
                    return any;
                });
            }
            if (visible && planes.length) {
                it.obj.getWorldPosition(world);
                visible = planes.every((p) => p.distanceToPoint(world) >= 0);
            }
            it.obj.visible = visible;
            it.button.style.display = visible ? '' : 'none';
            if (visible && checkOcclusion) it.button.classList.toggle('is-occluded', this.isOccluded(it, camera, root, planes));
        }
    }

    isOccluded(it, camera, root, planes) {
        const target = it.obj.getWorldPosition(new THREE.Vector3());
        const origin = camera.position.clone();
        const dist = origin.distanceTo(target);
        this.ray ??= new THREE.Raycaster();
        this.ray.set(origin, target.clone().sub(origin).normalize());
        this.ray.far = dist * 0.98;
        const own = new Set();
        it.nodes.forEach((n) => n.traverse((o) => own.add(o)));
        for (const hit of this.ray.intersectObject(root, true)) {
            const o = hit.object;
            if (!o.isMesh || !o.visible || o.userData.isOutline || own.has(o)) continue;
            if (planes.length && !planes.every((p) => p.distanceToPoint(hit.point) >= 0)) continue;
            let shown = true;
            for (let a = o.parent; a; a = a.parent) if (!a.visible) { shown = false; break; }
            if (shown) return true;
        }
        return false;
    }

    setActive(structureId) {
        for (const it of this.items) it.button.classList.toggle('is-active', it.structure === structureId);
    }

    render(scene, camera) {
        this.renderer.render(scene, camera);
    }

    clear() {
        for (const it of this.items) {
            it.obj.removeFromParent();
            it.button.remove();
        }
        this.items = [];
    }

    dispose() {
        this.clear();
        this.renderer.domElement.remove();
    }
}

function escapeHtml(s) {
    return String(s).replace(/[&<>"']/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' })[c]);
}

// ---------- clipping ----------

const AXES = {
    sagittal: new THREE.Vector3(-1, 0, 0), // left/right halves
    coronal: new THREE.Vector3(0, 0, -1), // front/back halves
    axial: new THREE.Vector3(0, -1, 0), // top/bottom halves
};

/** Plane keeping the part of the content at or below position t (-1..1) along the chosen axis. */
export function clipPlane(axis, t, box) {
    const n = (AXES[axis] ?? AXES.sagittal).clone();
    const center = box.getCenter(new THREE.Vector3());
    const half = box.getSize(new THREE.Vector3()).multiplyScalar(0.5);
    const along = Math.abs(n.x) * half.x + Math.abs(n.y) * half.y + Math.abs(n.z) * half.z;
    const centerAlong = -n.dot(center);
    const cut = centerAlong + THREE.MathUtils.clamp(Number(t) || 0, -1, 1) * along;
    return new THREE.Plane(n, cut);
}

// ---------- camera tween ----------

export class CameraTween {
    constructor(camera, controls) {
        this.camera = camera;
        this.controls = controls;
        this.active = null;
    }

    to(position, target, duration) {
        if (duration <= 0) {
            this.camera.position.copy(position);
            this.controls.target.copy(target);
            this.active = null;
            return;
        }
        this.active = { fromP: this.camera.position.clone(), fromT: this.controls.target.clone(), toP: position.clone(), toT: target.clone(), t: 0, duration };
    }

    update(dt) {
        const a = this.active;
        if (!a) return;
        a.t = Math.min(1, a.t + dt / a.duration);
        const k = a.t < 0.5 ? 4 * a.t ** 3 : 1 - (-2 * a.t + 2) ** 3 / 2; // easeInOutCubic
        this.camera.position.lerpVectors(a.fromP, a.toP, k);
        this.controls.target.lerpVectors(a.fromT, a.toT, k);
        if (a.t >= 1) this.active = null;
    }

    cancel() {
        this.active = null;
    }
}
