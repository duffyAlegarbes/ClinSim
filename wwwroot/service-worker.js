// Development service worker: does nothing, so `dotnet watch` always serves fresh files.
// The published app uses service-worker.published.js (see ClinSim.csproj).
self.addEventListener('fetch', () => { });
