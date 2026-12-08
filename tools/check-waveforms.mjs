#!/usr/bin/env node
// Checks the waveform synthesis in wwwroot/js/waveforms.js without a browser:
//   node tools/check-waveforms.mjs
// - one R wave per beat at the given HR, one breath per RR cycle
// - arterial trace spans exactly DBP..SBP
// - the sweep depends on elapsed time, not on the screen refresh rate
// - no rate means a flat line

import { pathToFileURL, fileURLToPath } from 'node:url';
import path from 'node:path';

const here = path.dirname(fileURLToPath(import.meta.url));
const wf = await import(pathToFileURL(path.join(here, '..', 'wwwroot', 'js', 'waveforms.js')).href);

let failed = 0;
const check = (name, ok, detail = '') => {
    if (!ok) failed++;
    console.log(`${ok ? 'PASS' : 'FAIL'} ${name}${detail ? ` (${detail})` : ''}`);
};

/** Count local maxima above a threshold over 60 s of a signal sampled every 1 ms. */
function peaksPerMinute(fn, threshold) {
    let count = 0, prev2 = fn(0), prev1 = fn(0.001);
    for (let ms = 2; ms <= 60000; ms++) {
        const cur = fn(ms / 1000);
        if (prev1 > prev2 && prev1 >= cur && prev1 > threshold) count++;
        prev2 = prev1;
        prev1 = cur;
    }
    return count;
}

for (const hr of [40, 75, 112, 150, 190]) {
    const n = peaksPerMinute((t) => wf.ecgSample((t * hr) / 60 + 0.5, hr), 0.6);
    check(`ECG: ${hr} R waves per minute at HR ${hr}`, Math.abs(n - hr) <= 1, `${n}`);
    const p = peaksPerMinute((t) => wf.plethSample((t * hr) / 60 + 0.5, hr), 0.9);
    check(`Pleth: ${hr} pulses per minute at HR ${hr}`, Math.abs(p - hr) <= 1, `${p}`);
}

for (const rr of [8, 16, 28, 40]) {
    const n = peaksPerMinute((t) => wf.respSample((t * rr) / 60 + 0.3, rr), 0.9);
    check(`Resp: ${rr} breaths per minute at RR ${rr}`, Math.abs(n - rr) <= 1, `${n}`);
}

for (const [hr, sbp, dbp] of [[112, 150, 95], [75, 120, 80], [160, 85, 50]]) {
    let lo = Infinity, hi = -Infinity;
    for (let i = 0; i < 4000; i++) {
        const v = wf.artSample(i / 1000, hr, sbp, dbp); // 4 beats
        lo = Math.min(lo, v);
        hi = Math.max(hi, v);
    }
    check(`ART: spans ${dbp}..${sbp} mmHg at HR ${hr}`, Math.abs(lo - dbp) < 1 && Math.abs(hi - sbp) < 1, `${lo.toFixed(1)}..${hi.toFixed(1)}`);
}

{
    const [lo, hi] = wf.artScale(150, 95);
    check('ART scale holds the pulse with margin', lo <= 70 && hi >= 170 && (150 - 95) / (hi - lo) > 0.4, `${lo}..${hi}`);
    check('ART scale is stable for small drifts', String(wf.artScale(150, 95)) === String(wf.artScale(146, 93)));
}
check('Flat line with no heart rate', [0, 0.3, 0.7].every((p) => wf.ecgSample(p, 0) === 0 && wf.plethSample(p, 0) === 0));
check('Flat line with no respiratory rate', wf.respSample(0.4, 0) === 0);

// Frame-rate independence: run the monitor for 2 s at 60 Hz and at 144 Hz.
globalThis.window = { devicePixelRatio: 1 };
globalThis.document = { addEventListener() {}, removeEventListener() {} };
globalThis.requestAnimationFrame = () => 0;
globalThis.cancelAnimationFrame = () => {};
const noop = () => {};
const fakeCanvas = () => ({
    clientWidth: 2000,
    clientHeight: 60,
    getContext: () => ({ setTransform: noop, clearRect: noop, beginPath: noop, moveTo: noop, lineTo: noop, stroke: noop }),
});

function run(hz) {
    const m = wf.createMonitor();
    m.addTrace(fakeCanvas(), 'ecg', '#000');
    m.addTrace(fakeCanvas(), 'resp', '#000');
    m.setVitals({ hr: 112, rr: 28, spo2: 89, sbp: 150, dbp: 95 });
    for (let i = 0; i <= 2 * hz; i++) m.frame((i * 1000) / hz);
    const s = m.getState();
    m.dispose();
    return { ecgX: s.traces[0].x, respX: s.traces[1].x, beats: m.cardiac };
}
const a = run(60), b = run(144);
const mmPerS = (px) => px / 2 / (96 / 25.4);
check('Sweep is time-based (60 Hz vs 144 Hz)', Math.abs(a.ecgX - b.ecgX) < 0.5 && Math.abs(a.beats - b.beats) < 1e-6, `${a.ecgX.toFixed(1)} px vs ${b.ecgX.toFixed(1)} px`);
check('ECG sweeps at 25 mm/s', Math.abs(mmPerS(a.ecgX) - 25) < 0.1, `${mmPerS(a.ecgX).toFixed(2)} mm/s`);
check('Resp sweeps at 6.25 mm/s', Math.abs(mmPerS(a.respX) - 6.25) < 0.05, `${mmPerS(a.respX).toFixed(2)} mm/s`);

process.exit(failed ? 1 : 0);
