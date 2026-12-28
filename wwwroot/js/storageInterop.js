// ClinSim Local-First IndexedDB Engine (RA 10173 Philippine Data Privacy Act Compliant)
window.clinsimStorage = {
    dbName: 'ClinSimDB',
    dbVersion: 1,
    db: null,

    opening: null,

    initDb: function () {
        // One open request shared by every caller, so writes keep their order on a fresh page.
        if (this.opening) return this.opening;
        return this.opening = new Promise((resolve, reject) => {
            if (this.db) return resolve(true);

            const request = indexedDB.open(this.dbName, this.dbVersion);

            request.onupgradeneeded = (event) => {
                const db = event.target.result;
                if (!db.objectStoreNames.contains('sessions')) {
                    db.createObjectStore('sessions', { keyPath: 'id' });
                }
                if (!db.objectStoreNames.contains('settings')) {
                    db.createObjectStore('settings', { keyPath: 'key' });
                }
            };

            request.onsuccess = (event) => {
                this.db = event.target.result;
                // The browser can close the database (site data cleared, storage trouble): open it again on the next call.
                this.db.onclose = () => { this.db = this.opening = null; };
                resolve(true);
            };

            request.onerror = (event) => {
                console.error('[ClinSim Storage] IndexedDB initialization error:', event);
                this.opening = null;
                reject(false);
            };
        });
    },

    // Writes that do not fit (storage full) end with "abort" and no "error": both must settle the promise,
    // or every later save would wait forever behind it.
    saveSession: async function (sessionJson) {
        await this.initDb();
        return new Promise((resolve, reject) => {
            const tx = this.db.transaction('sessions', 'readwrite');
            const store = tx.objectStore('sessions');
            const data = JSON.parse(sessionJson);
            store.put(data);
            tx.oncomplete = () => resolve(true);
            tx.onerror = tx.onabort = () => reject(false);
        });
    },

    getSessions: async function () {
        await this.initDb();
        return new Promise((resolve, reject) => {
            const tx = this.db.transaction('sessions', 'readonly');
            const store = tx.objectStore('sessions');
            const request = store.getAll();
            request.onsuccess = () => resolve(JSON.stringify(request.result || []));
            request.onerror = () => reject('[]');
        });
    },

    saveSetting: async function (key, value) {
        await this.initDb();
        return new Promise((resolve, reject) => {
            const tx = this.db.transaction('settings', 'readwrite');
            const store = tx.objectStore('settings');
            store.put({ key: key, value: value });
            tx.oncomplete = () => resolve(true);
            tx.onerror = tx.onabort = () => reject(false);
        });
    },

    getSetting: async function (key, defaultValue) {
        await this.initDb();
        return new Promise((resolve) => {
            const tx = this.db.transaction('settings', 'readonly');
            const store = tx.objectStore('settings');
            const request = store.get(key);
            request.onsuccess = () => {
                resolve(request.result ? request.result.value : defaultValue);
            };
            request.onerror = () => resolve(defaultValue);
        });
    },

    // Removes everything personal from this device; the settings named in keep stay.
    clearPersonal: async function (keep) {
        await this.initDb();
        return new Promise((resolve, reject) => {
            const tx = this.db.transaction(['sessions', 'settings'], 'readwrite');
            tx.objectStore('sessions').clear();
            const settings = tx.objectStore('settings');
            const keys = settings.getAllKeys();
            keys.onsuccess = () => keys.result.filter(k => !keep.includes(k)).forEach(k => settings.delete(k));
            tx.oncomplete = () => resolve(true);
            tx.onerror = tx.onabort = () => reject(false);
        });
    },

    // Tells the app when the connection comes back or drops.
    watchNetwork: function (dotNetRef) {
        const tell = () => dotNetRef.invokeMethodAsync('OnNetworkChanged', navigator.onLine).catch(() => {});
        window.addEventListener('online', tell);
        window.addEventListener('offline', tell);
    },

    // One-Click JSON Backup Download
    exportBackupFile: async function () {
        await this.initDb();
        const sessions = await new Promise((res) => {
            const tx = this.db.transaction('sessions', 'readonly');
            const store = tx.objectStore('sessions');
            const req = store.getAll();
            req.onsuccess = () => res(req.result || []);
        });

        const backupData = {
            app: 'ClinSim',
            version: '2.0-ED',
            exportedAt: new Date().toISOString(),
            compliance: 'RA 10173 Philippine Data Privacy Act (Local-First)',
            sessions: sessions
        };

        const jsonString = JSON.stringify(backupData, null, 2);
        const blob = new Blob([jsonString], { type: 'application/json' });
        const url = URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = `clinsim-backup-${new Date().toISOString().slice(0, 10)}.json`;
        document.body.appendChild(a);
        a.click();
        document.body.removeChild(a);
        URL.revokeObjectURL(url);
        return true;
    },

    // Restore Backup from File
    importBackupData: async function (jsonContent) {
        await this.initDb();
        try {
            const parsed = JSON.parse(jsonContent);
            if (!parsed.sessions || !Array.isArray(parsed.sessions)) return false;

            const tx = this.db.transaction('sessions', 'readwrite');
            const store = tx.objectStore('sessions');
            for (const s of parsed.sessions) {
                store.put(s);
            }
            return new Promise((res) => {
                tx.oncomplete = () => res(true);
                tx.onerror = tx.onabort = () => res(false);
            });
        } catch (e) {
            console.error('Import parse error:', e);
            return false;
        }
    },

    // Save text as a file (deck export). Works offline: the file is made in the browser.
    downloadText: function (fileName, text, mimeType) {
        const blob = new Blob([text], { type: mimeType || 'text/plain' });
        const url = URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = fileName;
        document.body.appendChild(a);
        a.click();
        document.body.removeChild(a);
        setTimeout(() => URL.revokeObjectURL(url), 1000);
        return true;
    },

    downloadBytes: function (fileName, bytes, mimeType) {
        return this.downloadText(fileName, bytes, mimeType);
    },

    isOnline: function () {
        return navigator.onLine;
    }
};