// ClinSim offline service worker (Phase 18). Published builds only; see ClinSim.csproj.
//
// - Shell: everything the app needs to start and run (framework, HTML, CSS, JS, data, small images)
//   is precached on install from service-worker-assets.js, in a cache named after the build version,
//   so each deploy gets a fresh, consistent copy and old versions are deleted on activate.
// - Heavy assets (3D models, HDRI, three.js, audio) are cached lazily the first time they are used,
//   so a system works offline after it has been opened once. Each file is versioned by its own hash,
//   so it stays until that file changes.
// - Fonts from Google are cached on first use too.

self.importScripts('./service-worker-assets.js');

const manifest = self.assetsManifest;
const SHELL_CACHE = `clinsim-shell-${manifest.version}`;
const LAZY_PATTERNS = [/^models\//, /^hdri\//, /^js\/lib\//, /^audio\//, /\.(glb|gltf|hdr|ktx2|bin|mp3|ogg|wav)$/i];
const SHELL_INCLUDE = [/\.dll$/, /\.wasm$/, /\.html$/, /\.js$/, /\.mjs$/, /\.json$/, /\.css$/, /\.woff2?$/, /\.png$/, /\.jpe?g$/, /\.gif$/, /\.ico$/, /\.svg$/, /\.webp$/, /\.dat$/, /\.blat$/, /\.webmanifest$/];
const SHELL_EXCLUDE = [/^service-worker\.js$/, /\.(br|gz)$/, /\.pdb$/];
// HTML is rewritten after publish (base href, 404.html copy), so its manifest hash would not match.
const NO_INTEGRITY = [/\.html$/];

const isLazy = (url) => LAZY_PATTERNS.some(p => p.test(url));
const shellAssets = manifest.assets.filter(a =>
    !isLazy(a.url) && SHELL_INCLUDE.some(p => p.test(a.url)) && !SHELL_EXCLUDE.some(p => p.test(a.url)));

// Lazy files are kept under their address plus their hash, so a deploy that changes one model makes devices
// download that model again, and not the others.
const LAZY_CACHE = 'clinsim-lazy-files';
const lazyKeys = new Map(manifest.assets.filter(a => isLazy(a.url)).map(a => [a.url, `${a.url}?v=${encodeURIComponent(a.hash)}`]));
const FONT_CACHE = 'clinsim-fonts-v1';
const KEEP = [SHELL_CACHE, LAZY_CACHE, FONT_CACHE];

const base = new URL('./', self.location).href; // e.g. https://user.github.io/ClinSim/
const indexUrl = new URL('index.html', base).href;

self.addEventListener('install', (event) => {
    event.waitUntil((async () => {
        const cache = await caches.open(SHELL_CACHE);
        const requests = shellAssets.map(a => new Request(new URL(a.url, base).href, {
            integrity: NO_INTEGRITY.some(p => p.test(a.url)) ? undefined : a.hash,
            cache: 'no-cache',
        }));
        await cache.addAll(requests);
    })());
});

self.addEventListener('activate', (event) => {
    event.waitUntil((async () => {
        const keys = await caches.keys();
        await Promise.all(keys.filter(k => k.startsWith('clinsim-') && !KEEP.includes(k)).map(k => caches.delete(k)));
        // Lazy files that this version changed or removed.
        const current = new Set([...lazyKeys.values()].map(k => new URL(k, base).href));
        const lazy = await caches.open(LAZY_CACHE);
        await Promise.all((await lazy.keys()).filter(r => !current.has(r.url)).map(r => lazy.delete(r)));
        await self.clients.claim();
    })());
});

// Lets the page ask the waiting worker to take over ("Update available" -> reload).
self.addEventListener('message', (event) => {
    if (event.data === 'skipWaiting') self.skipWaiting();
});

self.addEventListener('fetch', (event) => {
    const req = event.request;
    if (req.method !== 'GET' || req.headers.has('range')) return;
    const url = new URL(req.url);

    if (url.origin === 'https://fonts.googleapis.com' || url.origin === 'https://fonts.gstatic.com') {
        event.respondWith(cacheFirst(FONT_CACHE, req));
        return;
    }
    if (!req.url.startsWith(base)) return;

    // App routes (/simulation, /briefing/x): serve the cached shell.
    if (req.mode === 'navigate' && !/\.[a-z0-9]+$/i.test(url.pathname)) {
        event.respondWith((async () => (await caches.match(indexUrl, { cacheName: SHELL_CACHE })) ?? fetch(req))());
        return;
    }

    const path = req.url.slice(base.length).split(/[?#]/)[0];
    if (isLazy(path)) {
        const key = lazyKeys.get(decodeURI(path));
        // Past the browser's own cache: it may still hold the file from before a deploy.
        event.respondWith(key ? cacheFirst(LAZY_CACHE, new Request(req, { cache: 'no-cache' }), new URL(key, base).href) : fetch(req));
        return;
    }
    event.respondWith((async () => (await caches.match(req, { cacheName: SHELL_CACHE })) ?? fetch(req))());
});

async function cacheFirst(cacheName, req, key = req) {
    const cache = await caches.open(cacheName);
    const hit = await cache.match(key);
    if (hit) return hit;
    const res = await fetch(req);
    if ((res.ok && (res.type === 'basic' || res.type === 'cors')) || res.type === 'opaque') {
        // No room left on the device: still show the file, only without an offline copy.
        await cache.put(key, res.clone()).catch(() => {});
    }
    return res;
}
