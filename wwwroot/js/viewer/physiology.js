// Physiology-driven motion for the anatomy viewer.
// Values come from the physiology engine through setPhysiology({ hr, rr, spo2, effort });
// this file only turns them into motion and colour, it never invents vital signs.

import * as THREE from 'three';

const HYPOXEMIA_TINT = new THREE.Color('#7B8FB5');
const TINT_START_SPO2 = 94; // tint begins below this saturation (assets plan section 4)
const TINT_FULL_SPO2 = 80; // full tint at or below this
const MAX_TINT = 0.6;

const clamp01 = (x) => Math.min(1, Math.max(0, x));

/** Heart: short eased systolic bump in the first ~35% of each beat. */
function cardiacPulse(phase) {
    if (phase > 0.35) return 0;
    const s = Math.sin((Math.PI * phase) / 0.35);
    return s * s;
}

/** Breathing: inspiration over 40% of the cycle, slower expiration over 60%. */
function breathCurve(phase) {
    return phase < 0.4 ? 0.5 - 0.5 * Math.cos((Math.PI * phase) / 0.4) : 0.5 + 0.5 * Math.cos((Math.PI * (phase - 0.4)) / 0.6);
}

export class PhysiologyAnimator {
    constructor({ reducedMotion = false } = {}) {
        this.reducedMotion = reducedMotion;
        this.vitals = null; // nothing moves until the engine sends values
        this.targets = [];
        this.tintMaterials = [];
        this.tint = 0;
        this.heartPhase = 0;
        this.breathPhase = 0;
    }

    /** Remember each heart/lungs model's rest pose. Call after the camera fit recentred the content. */
    bind(models) {
        this.unbind();
        for (const m of models) {
            if (m.role !== 'heart' && m.role !== 'lungs') continue;
            const obj = m.object;
            const parent = obj.parent;
            const center = new THREE.Box3().setFromObject(obj).getCenter(new THREE.Vector3());
            parent.worldToLocal(center);
            this.targets.push({ role: m.role, obj, basePos: obj.position.clone(), baseScale: obj.scale.clone(), center });

            if (m.role === 'lungs') {
                obj.traverse((o) => {
                    if (!o.isMesh) return;
                    for (const mat of Array.isArray(o.material) ? o.material : [o.material]) {
                        if (!mat.color || this.tintMaterials.some((t) => t.mat === mat)) continue;
                        this.tintMaterials.push({ mat, base: mat.color.clone() });
                    }
                });
            }
        }
    }

    unbind() {
        for (const t of this.targets) {
            t.obj.position.copy(t.basePos);
            t.obj.scale.copy(t.baseScale);
        }
        for (const t of this.tintMaterials) t.mat.color.copy(t.base);
        this.targets = [];
        this.tintMaterials = [];
        this.tint = 0;
    }

    set(vitals) {
        if (!vitals) return;
        this.vitals = {
            hr: Math.max(0, Number(vitals.hr) || 0),
            rr: Math.max(0, Number(vitals.rr) || 0),
            spo2: Number(vitals.spo2) || 100,
            effort: clamp01(Number(vitals.effort) || 0),
        };
    }

    update(dt) {
        if (!this.vitals || this.targets.length === 0) return;
        const { hr, rr, spo2, effort } = this.vitals;

        // Advance phases by rate so a changing HR/RR never makes the motion jump.
        this.heartPhase = (this.heartPhase + (dt * hr) / 60) % 1;
        this.breathPhase = (this.breathPhase + (dt * rr) / 60) % 1;

        const beat = this.reducedMotion ? 0 : cardiacPulse(this.heartPhase);
        const breath = this.reducedMotion ? 0 : breathCurve(this.breathPhase);
        const amp = 0.015 + 0.035 * effort; // more effort, deeper breaths

        for (const t of this.targets) {
            const s = t.role === 'heart' ? new THREE.Vector3().setScalar(1 + 0.025 * beat) : new THREE.Vector3(1 + amp * 0.9 * breath, 1 + amp * 0.6 * breath, 1 + amp * 0.8 * breath);
            // Scale about the model's own centre: p' = c + (p - c) * s.
            t.obj.scale.copy(t.baseScale).multiply(s);
            t.obj.position.copy(t.basePos).sub(t.center).multiply(s).add(t.center);
        }

        // Hypoxemia tint eases toward its target so changes in SpO2 read as gradual.
        const target = clamp01((TINT_START_SPO2 - spo2) / (TINT_START_SPO2 - TINT_FULL_SPO2)) * MAX_TINT;
        this.tint += (target - this.tint) * Math.min(1, dt * 1.5);
        for (const t of this.tintMaterials) t.mat.color.copy(t.base).lerp(HYPOXEMIA_TINT, this.tint);
    }
}
