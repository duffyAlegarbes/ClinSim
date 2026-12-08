// Bedside-monitor waveforms: ECG lead II, respiration, SpO2 pleth and arterial pressure.
// Loaded with dynamic import() by Components/VitalsMonitor.razor.
//
// - Time-based sweep (performance.now), independent of the screen refresh rate.
// - Traces are synthesized from the live vitals sent by the physiology engine through
//   setVitals({ hr, rr, spo2, sbp, dbp }); this module owns no clinical numbers.
// - One Monitor owns the animation loop, a single ResizeObserver and disposal.
//
// The shapes are teaching illustrations of normal sinus rhythm and normal waveforms,
// not diagnostic signals. Signal functions are pure and exported so tools/check-waveforms.mjs
// can test them in Node.

const PX_PER_MM = 96 / 25.4; // CSS pixels per millimetre
/** Sweep speeds in mm/s, as on a bedside monitor. */
export const SWEEP_MM_PER_S = { ecg: 25, pleth: 25, art: 25, resp: 6.25 };
const ERASE_GAP_PX = 14;
const MAX_FRAME_DT = 1; // s; keeps real speed on slow devices, longer gaps (debugger) are not replayed; hidden tabs reset on visibilitychange

// ---------- signal synthesis (pure) ----------

const gauss = (u, mu, sigma) => Math.exp(-0.5 * ((u - mu) / sigma) ** 2);

/** Gaussian with different widths before and after its peak (fast upstroke, slow run-off). */
const skewGauss = (u, mu, sigmaUp, sigmaDown) => gauss(u, mu, u < mu ? sigmaUp : sigmaDown);

/** Beat interval in seconds for a heart rate; Infinity when there is no rate (flat line). */
export function beatInterval(hr) {
    return hr > 0 ? 60 / hr : Infinity;
}

/** One PQRST complex in millivolts, u = seconds from the R wave, rr = beat interval (s). */
function ecgComplex(u, rr) {
    const k = Math.min(1, Math.max(0.6, rr / 0.8)); // PR shortens at high rates
    const tPeak = 0.27 * Math.sqrt(Math.min(rr, 1.5)); // QT shortens at high rates (Bazett-like)
    return (
        0.12 * gauss(u, -0.15 * k, 0.025) + // P
        -0.1 * gauss(u, -0.025, 0.008) + // Q
        1.0 * gauss(u, 0, 0.011) + // R
        -0.22 * gauss(u, 0.028, 0.01) + // S
        0.28 * gauss(u, tPeak, 0.05) // T
    );
}

/** Pleth pulse, 0..~1, u = seconds from the R wave (pulse transit delay included). */
function plethPulse(u, rr) {
    const s = Math.min(1.2, Math.max(0.55, rr / 0.857));
    const peak = 0.3 + 0.12 * s;
    return skewGauss(u, peak, 0.075 * s, 0.17 * s) + 0.22 * gauss(u, peak + 0.27 * s, 0.06 * s);
}

/** Arterial pressure pulse shape, u = seconds from the R wave. */
function artPulse(u, rr) {
    const s = Math.min(1.2, Math.max(0.55, rr / 0.857));
    const peak = 0.2 + 0.06 * s;
    return (
        skewGauss(u, peak, 0.045 * s, 0.13 * s) +
        0.32 * gauss(u, peak + 0.22 * s, 0.05 * s) - // dicrotic wave after the notch
        0.08 * gauss(u, peak + 0.16 * s, 0.018 * s) // dicrotic notch
    );
}

/** Sum a beat shape over neighbouring beats so overlapping tails join smoothly at high rates. */
function periodic(shape, cardiacPhase, rr) {
    if (!Number.isFinite(rr)) return shape(10, 1); // no beats: baseline
    const u = (cardiacPhase - Math.floor(cardiacPhase)) * rr;
    return shape(u + rr, rr) + shape(u, rr) + shape(u - rr, rr) + shape(u - 2 * rr, rr);
}

const rangeCache = new Map();
/** Min and max of a periodic beat shape for a beat interval (cached), used to normalize. */
function shapeRange(name, shape, rr) {
    const key = `${name}:${Number.isFinite(rr) ? rr.toFixed(3) : 'flat'}`;
    let r = rangeCache.get(key);
    if (!r) {
        let lo = Infinity, hi = -Infinity;
        for (let i = 0; i < 200; i++) {
            const v = periodic(shape, i / 200, rr);
            lo = Math.min(lo, v);
            hi = Math.max(hi, v);
        }
        r = { lo, hi };
        if (rangeCache.size > 500) rangeCache.clear();
        rangeCache.set(key, r);
    }
    return r;
}

/** ECG lead II in mV. cardiacPhase counts beats (R wave at each integer). */
export function ecgSample(cardiacPhase, hr) {
    const rr = beatInterval(hr);
    if (!Number.isFinite(rr)) return 0;
    return periodic(ecgComplex, cardiacPhase, rr);
}

/** Pleth, normalized 0..1 over a beat. */
export function plethSample(cardiacPhase, hr) {
    const rr = beatInterval(hr);
    if (!Number.isFinite(rr)) return 0;
    const { lo, hi } = shapeRange('pleth', plethPulse, rr);
    return (periodic(plethPulse, cardiacPhase, rr) - lo) / (hi - lo || 1);
}

/** Arterial pressure in mmHg: diastolic at the beat minimum, systolic at its peak. */
export function artSample(cardiacPhase, hr, sbp, dbp) {
    const rr = beatInterval(hr);
    if (!Number.isFinite(rr)) return 0;
    const { lo, hi } = shapeRange('art', artPulse, rr);
    const x = (periodic(artPulse, cardiacPhase, rr) - lo) / (hi - lo || 1);
    return dbp + (sbp - dbp) * x;
}

/** Respiration (impedance), 0..1. Inspiration takes 40% of the cycle (I:E about 1:1.5). */
export function respSample(respPhase, rr) {
    if (!(rr > 0)) return 0;
    const p = respPhase - Math.floor(respPhase);
    const insp = 0.4;
    return p < insp ? 0.5 - 0.5 * Math.cos((Math.PI * p) / insp) : 0.5 + 0.5 * Math.cos((Math.PI * (p - insp)) / (1 - insp));
}

/** Display range for the arterial trace: 20 mmHg steps around DBP-25..SBP+20. */
export function artScale(sbp, dbp) {
    const lo = Math.max(0, Math.floor(((dbp || 0) - 25) / 20) * 20);
    const hi = Math.max(lo + 40, Math.ceil(((sbp || 0) + 20) / 20) * 20);
    return [lo, hi];
}

// ---------- traces ----------

const TRACES = {
    // value → 0 (bottom) .. 1 (top) of the drawing area
    ecg: { delay: 0, sample: (s) => ecgSample(s.cardiac, s.v.hr), range: () => [-0.35, 1.05] },
    pleth: { delay: 0.25, sample: (s) => plethSample(s.cardiac, s.v.hr), range: () => [-0.05, 1.05] },
    art: {
        delay: 0.12,
        sample: (s) => artSample(s.cardiac, s.v.hr, s.v.sbp, s.v.dbp),
        // Auto-scale in 20 mmHg steps (stable while pressures drift), like a monitor's ART channel.
        range: (v) => artScale(v.sbp, v.dbp),
    },
    resp: { delay: 0, sample: (s) => respSample(s.resp, s.v.rr), range: () => [-0.1, 1.1] },
};

/**
 * Owns every trace on a page: one requestAnimationFrame loop, one ResizeObserver.
 */
export class Monitor {
    constructor() {
        this.traces = [];
        this.vitals = { hr: 0, rr: 0, spo2: 0, sbp: 0, dbp: 0 };
        this.cardiac = 0; // beats since start
        this.resp = 0; // breaths since start
        this.last = null;
        this.raf = 0;
        this.running = false;
        this.observer = typeof ResizeObserver !== 'undefined' ? new ResizeObserver((entries) => entries.forEach((e) => this.resize(e.target))) : null;
        this.onVisibility = () => {
            this.last = null; // do not replay time spent hidden
        };
        document.addEventListener('visibilitychange', this.onVisibility);
    }

    /** Draw a trace on a canvas. type: ecg | resp | pleth | art. */
    addTrace(canvas, type, color) {
        if (!canvas || !TRACES[type]) return false;
        const t = { canvas, ctx: canvas.getContext('2d'), type, color, x: 0, lastY: null, w: 0, h: 0, dpr: 1 };
        this.traces.push(t);
        this.resize(canvas);
        this.observer?.observe(canvas);
        this.start();
        return true;
    }

    /** Vitals from the physiology engine: { hr, rr, spo2, sbp, dbp }. */
    setVitals(v) {
        if (!v) return;
        this.vitals = {
            hr: Math.max(0, Number(v.hr) || 0),
            rr: Math.max(0, Number(v.rr) || 0),
            spo2: Number(v.spo2) || 0,
            sbp: Number(v.sbp) || 0,
            dbp: Number(v.dbp) || 0,
        };
    }

    resize(canvas) {
        const t = this.traces.find((x) => x.canvas === canvas);
        if (!t) return;
        const dpr = Math.min(window.devicePixelRatio || 1, 2);
        const w = Math.max(1, Math.round(canvas.clientWidth));
        const h = Math.max(1, Math.round(canvas.clientHeight));
        if (w === t.w && h === t.h && dpr === t.dpr) return;
        Object.assign(t, { w, h, dpr, x: 0, lastY: null });
        canvas.width = Math.round(w * dpr);
        canvas.height = Math.round(h * dpr);
        t.ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
        t.ctx.clearRect(0, 0, w, h);
    }

    start() {
        if (this.running) return;
        this.running = true;
        this.last = null;
        const loop = (now) => {
            if (!this.running) return;
            this.frame(now);
            this.raf = requestAnimationFrame(loop);
        };
        this.raf = requestAnimationFrame(loop);
    }

    /** Advance by real elapsed time and draw every trace. Exposed for tests. */
    frame(now) {
        if (this.last == null) {
            this.last = now;
            return;
        }
        const dt = Math.min(MAX_FRAME_DT, Math.max(0, (now - this.last) / 1000));
        this.last = now;
        if (dt === 0) return;

        const v = this.vitals;
        const c0 = this.cardiac, r0 = this.resp;
        this.cardiac += (dt * v.hr) / 60;
        this.resp += (dt * v.rr) / 60;
        for (const t of this.traces) this.draw(t, dt, c0, r0);
    }

    draw(t, dt, c0, r0) {
        const { ctx, w, h } = t;
        if (w < 2 || h < 2) return;
        const spec = TRACES[t.type];
        const v = this.vitals;
        const speed = SWEEP_MM_PER_S[t.type] * PX_PER_MM; // px/s
        const dx = speed * dt;
        const [lo, hi] = spec.range(v);
        const pad = 3;
        const toY = (val) => pad + (1 - Math.min(1, Math.max(0, (val - lo) / (hi - lo)))) * (h - 2 * pad);
        const delayBeats = (spec.delay * v.hr) / 60;

        // Erase ahead of the cursor (wrapping at the right edge).
        const eraseFrom = t.x + 1.5;
        const eraseLen = dx + ERASE_GAP_PX;
        ctx.clearRect(eraseFrom, 0, Math.min(eraseLen, w - eraseFrom), h);
        if (eraseFrom + eraseLen > w) ctx.clearRect(0, 0, eraseFrom + eraseLen - w, h);

        ctx.strokeStyle = t.color;
        ctx.lineWidth = 2;
        ctx.lineJoin = 'round';
        ctx.lineCap = 'round';
        ctx.beginPath();
        let x = t.x;
        if (t.lastY != null) ctx.moveTo(x, t.lastY);

        const steps = Math.max(1, Math.ceil(dx / 0.5)); // sample every half pixel: narrow QRS is never skipped
        const sample = { v, cardiac: 0, resp: 0 };
        let y = t.lastY;
        for (let i = 1; i <= steps; i++) {
            const f = i / steps;
            sample.cardiac = c0 + (this.cardiac - c0) * f - delayBeats;
            sample.resp = r0 + (this.resp - r0) * f;
            y = toY(spec.sample(sample));
            x = t.x + dx * f;
            if (x >= w) {
                // Wrap: finish this stroke at the edge and continue from the left.
                ctx.lineTo(w, y);
                ctx.stroke();
                ctx.beginPath();
                t.x -= w;
                x -= w;
                ctx.moveTo(0, y);
            }
            if (t.lastY == null && i === 1) ctx.moveTo(x, y);
            else ctx.lineTo(x, y);
        }
        ctx.stroke();
        t.x = x;
        t.lastY = y;
    }

    /** Current cursor positions in CSS px (for tests and smoke checks). */
    getState() {
        return { traces: this.traces.map((t) => ({ type: t.type, x: t.x, width: t.w })), vitals: { ...this.vitals }, running: this.running };
    }

    dispose() {
        this.running = false;
        cancelAnimationFrame(this.raf);
        this.observer?.disconnect();
        document.removeEventListener('visibilitychange', this.onVisibility);
        for (const t of this.traces) t.ctx.clearRect(0, 0, t.w, t.h);
        this.traces = [];
    }
}

export function createMonitor() {
    return new Monitor();
}
