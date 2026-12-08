const CACHE_NAME = 'clinsim-v2-cache-v2';
const PRECACHE_ASSETS = [
    './',
    './index.html',
    './manifest.json',
    './css/app.css',
    './js/storageInterop.js',
    './js/anatomyViewer.js',
    './data/anatomy/manifest.json',
    './data/scenarios/respiratory-distress.json',
    './data/scenarios/dengue-warning-signs.json',
    './data/scenarios/pulmonary-tuberculosis.json',
    './data/scenarios/postpartum-hemorrhage.json',
    './data/scenarios/leptospirosis-flood.json',
    './data/scenarios/hypertensive-urgency.json',
    './data/scenarios/hypoglycemia-t2dm.json',
    './data/scenarios/acute-gastroenteritis.json',
    './data/scenarios/pediatric-asthma.json',
    './data/scenarios/community-acquired-pneumonia.json'
];

self.addEventListener('install', (event) => {
    event.waitUntil(
        caches.open(CACHE_NAME).then((cache) => {
            console.log('[ClinSim Service Worker] Pre-caching offline curriculum assets');
            return cache.addAll(PRECACHE_ASSETS).catch(err => console.warn('Pre-cache partial item note:', err));
        }).then(() => self.skipWaiting())
    );
});

self.addEventListener('activate', (event) => {
    event.waitUntil(
        caches.keys().then((keys) => {
            return Promise.all(
                keys.map((key) => {
                    if (key !== CACHE_NAME) {
                        console.log('[ClinSim Service Worker] Clearing stale cache', key);
                        return caches.delete(key);
                    }
                })
            );
        }).then(() => self.clients.claim())
    );
});

self.addEventListener('fetch', (event) => {
    // Stale-while-revalidate for data & cache-first for static framework
    if (event.request.method !== 'GET') return;

    event.respondWith(
        caches.match(event.request).then((cachedResponse) => {
            if (cachedResponse) {
                return cachedResponse;
            }
            return fetch(event.request).then((networkResponse) => {
                if (!networkResponse || networkResponse.status !== 200 || networkResponse.type !== 'basic') {
                    return networkResponse;
                }
                const responseToCache = networkResponse.clone();
                caches.open(CACHE_NAME).then((cache) => {
                    cache.put(event.request, responseToCache);
                });
                return networkResponse;
            }).catch(() => {
                // If offline and requesting navigation, return index.html
                if (event.request.mode === 'navigate') {
                    return caches.match('./index.html');
                }
            });
        })
    );
});