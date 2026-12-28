// Auscultation sounds (Batch 2, Phase 21).
// Lung sounds: vesicular, wheeze, crackles and bronchial are real recordings (audio/lung, Fraiwan et al., CC BY 4.0),
// played at the recorded breathing rate. Diminished and absent sounds, or any pattern whose recording is not
// installed, are synthesised: a breath cycle is built sample by sample from filtered noise, shaped by the engine's
// respiratory rate, with wheeze tones in expiration or crackles in late inspiration, then looped. Heart sounds are CirCor DigiScope recordings
// (audio/heart, ODC-BY 1.0); the one nearest the patient's heart rate is played, sped up or slowed slightly.
// Teaching approximations, labelled as such on screen.

const RATE = 22050;
let ctx = null;
let current = null; // { source, gain, kind }
let request = 0; // counts plays and stops: a sound that finishes loading after a newer one, or after stop, stays silent
let heartManifest = null;
let lungManifest; // undefined: not loaded yet; null: not installed
const heartBuffers = new Map();

function audio() {
    if (!ctx) ctx = new (window.AudioContext || window.webkitAudioContext)();
    if (ctx.state === 'suspended') ctx.resume();
    return ctx;
}

/** Deterministic noise so the same pattern sounds the same each time. */
function rng(seed) {
    let s = seed >>> 0;
    return () => {
        s = (s * 1664525 + 1013904223) >>> 0;
        return s / 4294967296 * 2 - 1;
    };
}

/** Two-pole band-pass (RBJ cookbook), applied in place. */
function bandpass(data, f0, q) {
    const w = 2 * Math.PI * f0 / RATE, alpha = Math.sin(w) / (2 * q), cos = Math.cos(w);
    const a0 = 1 + alpha, b0 = alpha / a0, b2 = -alpha / a0, a1 = -2 * cos / a0, a2 = (1 - alpha) / a0;
    let x1 = 0, x2 = 0, y1 = 0, y2 = 0;
    for (let i = 0; i < data.length; i++) {
        const x = data[i];
        const y = b0 * x + b2 * x2 - a1 * y1 - a2 * y2;
        x2 = x1; x1 = x; y2 = y1; y1 = y;
        data[i] = y;
    }
}

const smooth = (t) => t <= 0 ? 0 : t >= 1 ? 1 : t * t * (3 - 2 * t);
/** Rise, hold, fall inside [start, end] of the cycle (fractions). */
function envelope(phase, start, end) {
    if (phase < start || phase > end) return 0;
    const p = (phase - start) / (end - start);
    return smooth(Math.min(p / 0.2, 1)) * smooth(Math.min((1 - p) / 0.3, 1));
}

/**
 * One breath cycle for a pattern at a respiratory rate.
 *   vesicular: soft low noise, inspiration louder and longer than expiration.
 *   bronchial: harsher, higher noise; expiration as loud and long as inspiration, with a gap.
 *   diminished: vesicular, much quieter.  absent: near silence.
 *   wheeze: vesicular plus musical tones through a prolonged expiration.
 *   crackles: vesicular plus brief pops in late inspiration.
 */
function breathCycle(pattern, rr) {
    const seconds = Math.min(Math.max(60 / Math.max(rr, 6), 1.2), 8);
    const n = Math.round(seconds * RATE);
    const noise = new Float32Array(n);
    const rand = rng(pattern.length * 7919 + Math.round(rr));
    for (let i = 0; i < n; i++) noise[i] = rand();
    const bronchial = pattern === 'bronchial';
    bandpass(noise, bronchial ? 700 : 260, bronchial ? 0.9 : 0.7);

    const prolonged = pattern === 'wheeze';
    const inspEnd = prolonged ? 0.3 : 0.4;          // I:E about 1:2, longer in obstruction
    const expEnd = bronchial ? 0.82 : prolonged ? 0.95 : 0.75;
    const expStart = bronchial ? inspEnd + 0.06 : inspEnd;
    const expGain = bronchial ? 1.0 : prolonged ? 0.6 : 0.35;
    const level = pattern === 'diminished' ? 0.25 : pattern === 'absent' ? 0.02 : 1;

    const out = new Float32Array(n);
    for (let i = 0; i < n; i++) {
        const ph = i / n;
        const g = envelope(ph, 0, inspEnd) + expGain * envelope(ph, expStart, expEnd);
        out[i] = noise[i] * g * level * 2.2;
    }

    if (pattern === 'wheeze') {
        // Polyphonic expiratory wheeze: several tones with slow vibrato.
        const tones = [380, 470, 590];
        for (let i = 0; i < n; i++) {
            const ph = i / n;
            const e = envelope(ph, inspEnd + 0.03, expEnd);
            if (!e) continue;
            const t = i / RATE;
            let s = 0;
            tones.forEach((f, k) => { s += Math.sin(2 * Math.PI * f * t + 3 * Math.sin(2 * Math.PI * (4 + k) * t)) / (k + 1.5); });
            out[i] += s * e * 0.22;
        }
    }

    if (pattern === 'crackles') {
        // Fine crackles: short damped pops scattered through the second half of inspiration.
        const pops = 10;
        for (let k = 0; k < pops; k++) {
            const at = Math.floor((inspEnd * 0.45 + inspEnd * 0.5 * Math.abs(rand())) * n);
            const f = 300 + 400 * Math.abs(rand());
            const len = Math.floor(RATE * 0.012);
            for (let j = 0; j < len && at + j < n; j++) {
                out[at + j] += Math.sin(2 * Math.PI * f * j / RATE) * Math.exp(-j / (RATE * 0.0025)) * 0.6;
            }
        }
    }
    return out;
}

function stopCurrent() {
    if (!current) return;
    try {
        current.gain.gain.setTargetAtTime(0, ctx.currentTime, 0.05);
        current.source.stop(ctx.currentTime + 0.2);
    } catch { /* already stopped */ }
    current = null;
}

function playLoop(buffer, rate, kind) {
    const c = audio();
    stopCurrent();
    const source = c.createBufferSource();
    source.buffer = buffer;
    source.loop = true;
    source.playbackRate.value = rate;
    const gain = c.createGain();
    gain.gain.value = 0;
    gain.gain.setTargetAtTime(0.9, c.currentTime, 0.05);
    source.connect(gain).connect(c.destination);
    source.start();
    current = { source, gain, kind };
}

/** The installed recording for a lung pattern, or null. */
async function lungRecording(pattern) {
    if (lungManifest === undefined) {
        try {
            const res = await fetch('audio/lung/lung-sounds.json');
            lungManifest = res.ok ? await res.json() : null;
        } catch {
            lungManifest = null;
        }
    }
    return lungManifest?.sounds.find((s) => s.pattern === pattern) ?? null;
}

/**
 * Play a lung pattern, looped: its recording when one is installed, otherwise synthesised at the given
 * respiratory rate. Returns what was played, or null when a newer sound or stop() came first.
 */
export async function playLung(pattern, respiratoryRate) {
    const mine = ++request;
    const c = audio();
    const rec = await lungRecording(pattern);
    if (mine !== request) return null;
    if (rec) {
        try {
            let buffer = heartBuffers.get(rec.file);
            if (!buffer) {
                const res = await fetch(rec.file);
                if (!res.ok) throw new Error(rec.file);
                buffer = await c.decodeAudioData(await res.arrayBuffer());
                heartBuffers.set(rec.file, buffer);
            }
            if (mine !== request) return null;
            playLoop(buffer, 1, 'lung');
            return { kind: 'lung', pattern, source: 'recording', file: rec.file, diagnosis: rec.diagnosis };
        } catch {
            // fall through to the synthesised sound
            if (mine !== request) return null;
        }
    }
    const cycle = breathCycle(pattern, respiratoryRate);
    const buffer = c.createBuffer(1, cycle.length, RATE);
    buffer.copyToChannel(cycle, 0);
    playLoop(buffer, 1, 'lung');
    return { kind: 'lung', pattern, source: 'synthesised', seconds: cycle.length / RATE };
}

/** Play the CirCor recording for an area (base or apex) nearest the heart rate. Returns what was chosen. */
export async function playHeart(area, heartRate) {
    const mine = ++request;
    const c = audio();
    if (!heartManifest) {
        const res = await fetch('audio/heart/heart-sounds.json');
        if (!res.ok) throw new Error('Heart sounds not installed: audio/heart/heart-sounds.json');
        heartManifest = await res.json();
    }
    const options = heartManifest.sounds.filter((s) => s.area === area);
    const pick = (options.length ? options : heartManifest.sounds)
        .reduce((best, s) => Math.abs(s.bpm - heartRate) < Math.abs(best.bpm - heartRate) ? s : best);
    let buffer = heartBuffers.get(pick.file);
    if (!buffer) {
        const res = await fetch(pick.file);
        if (!res.ok) throw new Error(`Heart sound not installed: ${pick.file}`);
        buffer = await c.decodeAudioData(await res.arrayBuffer());
        heartBuffers.set(pick.file, buffer);
    }
    if (mine !== request) return null;
    const rate = Math.min(Math.max(heartRate / pick.bpm, 0.75), 1.35);
    playLoop(buffer, rate, 'heart');
    return { kind: 'heart', file: pick.file, recordingBpm: pick.bpm, playbackRate: rate };
}

export function stop() {
    request++;
    stopCurrent();
}

export function isPlaying() {
    return current != null;
}
