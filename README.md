# ClinSim

A clinical simulation web app for Philippine nursing students. Students read a case briefing, assess a simulated patient at the bedside, apply oxygen and monitoring equipment, watch the vital signs and 3D organs respond, and get a score against the NCSBN Clinical Judgment Model. ClinSim also has a 3D anatomy explorer, PNLE-style practice questions, a spaced-repetition review deck and clinical challenge games.

**Live site:** https://duffyalegarbes.github.io/ClinSim/

> **Educational use only.** ClinSim is a school project and a simulation, not a clinical reference. The clinical content has not been reviewed by faculty yet; every case is labelled "Draft content" until a named reviewer signs it off (see [Clinical content](#clinical-content)).

## Features

| Area | What it does |
|---|---|
| Dashboard | Leads with the active case (from the scenario data) and its organ render, plus study shortcuts and a coach panel. |
| Case library | 10 Philippine cases (COPD, dengue, PTB, PPH, leptospirosis, hypertension, hypoglycaemia, gastroenteritis, paediatric asthma, CAP) with images, search and filters. |
| Simulation | A live physiology engine (1 Hz) drives the bedside monitor (ECG, pleth, respiration and arterial waveforms), the 3D organs (heartbeat, breathing, hypoxaemia tint) and the patient. Students interview, examine, order tests, drag equipment onto a 3D patient and see the response. |
| 3D anatomy | Real anatomical models (no drawn shapes) with structure tree, isolate, explode, clipping planes, and Latin and Filipino names. |
| Practice | PNLE-style questions with rationales, a spaced-repetition review deck (SM-2), and three challenge games. |
| Progress | Session history stored locally (IndexedDB), JSON export/import, low-data mode. |
| Offline | After the first visit the app works offline. A 3D system works offline once it has been opened. |

## Setup

Requirements:
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (10.0.100 or later)
- [Node.js](https://nodejs.org/) 20 or later, only for the stylesheet build and the tools in `tools/`
- Microsoft Edge or Google Chrome, only for the browser tests

```bash
git clone https://github.com/duffyAlegarbes/ClinSim.git
cd ClinSim
dotnet watch          # runs the app at http://localhost:5086 and reloads on changes
```

The 3D models are already in the repository (optimised GLB files in `wwwroot/models/`), so nothing else needs downloading.

### Common commands

| Task | Command |
|---|---|
| Run | `dotnet watch` |
| Build | `dotnet build` |
| Unit tests | `dotnet test` |
| Rebuild the stylesheet after adding Tailwind classes | `npx --yes tailwindcss@3.4.19 -c tailwind.config.js -i Styles/tailwind.css -o wwwroot/css/tailwind.css --minify` |
| Turn on accounts and classes | Follow [docs/BACKEND_SETUP.md](docs/BACKEND_SETUP.md) |
| Test the database rules | `node tools/test-database.mjs` (after `npm install` in `tools/`) |
| Install the browser test tools (once) | `cd tools && npm install` |
| Browser smoke tests (app running) | `node tools/smoke-routes.mjs http://localhost:5086` (see `tools/README.md` for the rest) |
| Offline test (published build) | `dotnet publish -c Release -o out`, serve `out/wwwroot`, then `node tools/smoke-offline.mjs <url>` |
| Accessibility audit | `node tools/lighthouse-a11y.mjs <url>` |
| Clinical review checklist | `node tools/clinical-review.mjs` (writes `docs/CLINICAL_REVIEW.md`) |

### Deployment

Every push to `main` runs `.github/workflows/deploy-pages.yml`. It rebuilds the stylesheet, runs the unit tests, publishes the app, sets the `/ClinSim/` base path and deploys to GitHub Pages. If a test fails, nothing is deployed and the previous version stays live.

## Offline and low-data mode

- **Service worker** (`wwwroot/service-worker.published.js`, published builds only). The app shell (framework, pages, data, images) is precached in a cache named after the build version, so each deploy replaces it cleanly. 3D models, the lighting HDRI and three.js are cached the first time they are used. When a new version is deployed, open tabs show "A new version of ClinSim is ready" with a Reload button.
- **Low-data mode** (Progress page). The 3D viewers show a pre-rendered image of the organ instead of downloading the models; "Load 3D model" fetches them on request.
- During development (`dotnet watch` on localhost) the service worker is switched off, so changes always show.

## Clinical content

Every scenario, glossary entry and anatomy entry has `reviewStatus`, `reviewedBy`, `reviewedOn` and `sources`. The app shows **Faculty Verified** only when a named reviewer, a date and at least one source are recorded; everything else shows **Draft content**. Unit tests enforce this.

No faculty member has reviewed the content yet, so all of it is draft. [`docs/CLINICAL_REVIEW.md`](docs/CLINICAL_REVIEW.md) is the sign-off checklist for a clinical instructor. It starts with the values that may conflict with current guidance. These have been flagged, not changed; the first is the COPD case's oxygen target (non-rebreather to 94–98% vs the GOLD/BTS 88–92% target).

## Performance

Measured on the published build on a desktop PC (software WebGL, no GPU), with the local server gzipping files the way GitHub Pages does. Lighthouse numbers vary by about ±10 between runs on this machine.

| Measurement | Result |
|---|---|
| Lighthouse accessibility (11 routes) | 100 on every page except 3D Anatomy (97: two hotspots sit close together from the default camera) |
| Lighthouse best practices | 100 on every page |
| Lighthouse performance, desktop | about 45–75. The .NET WebAssembly runtime (about 2.8 MB gzipped) takes 1–1.5 s of main-thread time to start. The 3D pages also spend several seconds building the scene in software WebGL. |
| Cumulative layout shift | 0.00–0.05 (fonts use `display=optional`) |
| First visit to an interactive dashboard, phone emulation (4× CPU slowdown) | 7.4 s on 4G (9 Mbps), 20.5 s on Lighthouse "slow 4G" (1.6 Mbps) |
| Repeat visit from the service worker cache, same emulation | 4.6–4.9 s |

These are emulated figures. The plan asks for a test on a real mid-range Android phone over 4G; that has not been done yet (see limitations).

## Known limitations

- **Not faculty reviewed.** All clinical content is draft until signed off (see above). Several cases have flagged values.
- **One bedside scene.** All ten cases run on the case engine, but only the respiratory distress case has the 3D bedside with the equipment tray; the others use the actions panel and the Body view.
- **Compressed time.** Cases run in minutes; changes that take hours in real life (antibiotics, rehydration) happen faster.
- **Real-phone test outstanding.** Load time and frame rate have only been measured with emulation on a PC. The acceptance target (interactive in under 3 s on a mid-range phone, shell only) is not confirmed.
- **First load is heavy.** The .NET runtime is about 2.8 MB gzipped before anything is interactive; on slow mobile data the first visit can take 10–20 s. Later visits load from the cache.
- **Low-data mode covers the anatomy viewers only.** The bedside patient (about 1.4 MB) still loads its 3D scene, because the drag-and-drop practice needs it.
- **Deep links on GitHub Pages return HTTP 404 status** on a first visit (GitHub Pages serves `404.html`, which is the app). Users see the right page; some tools (Lighthouse, link checkers) report the 404.
- **Fonts come from Google Fonts.** On a first visit offline, or on a slow first load, text uses the system font.
- **Learner data stays in the browser** (IndexedDB). There are no accounts or sync; use Export on the Progress page to keep a backup.
- **Non-commercial.** Some bundled 3D models are CC BY-NC-SA 4.0, so the app must not be used commercially.
- **No real radiograph image** for the chest X-ray card yet ("Radiograph image not installed").

## Credits

ClinSim is a BSCS school project. Every bundled asset is listed with its source, author and licence in [`wwwroot/data/assets.json`](wwwroot/data/assets.json), on the in-app **Credits & Licenses** page, and in [`ATTRIBUTION.md`](ATTRIBUTION.md) (generated by `node tools/generate-attribution.mjs`).

| Asset | Author | Licence |
|---|---|---|
| Z-Anatomy body systems and organ extracts | Z-Anatomy; BodyParts3D (DBCLS); nqwrc web export | CC BY-NC-SA 4.0 |
| Heart, lungs and brain (Human Reference Atlas) | HuBMAP / HRA via NIH 3D; Allen Institute (brain) | CC BY 4.0 |
| Realistic Human Lungs | neshallads (Sketchfab) | CC BY 4.0 |
| Human Heart 3D Model | Mesh-Magnet (Sketchfab) | CC BY 4.0 |
| Bedside patient | MakeHuman / MPFB community assets | CC0 1.0 |
| Bedside equipment (NRB mask, nasal cannula, thermometer, pulse oximeter, BP cuff, stethoscope, IV stand, IV supplies, hospital bed, overbed table) | Hoshi Iryo-Sanki, Nofil.Khan, TheGiwi, zack424, Somar52, Ethan Cragun, CobbleGames, Dwayne.Barnett (Sketchfab) | CC BY 4.0 |
| Studio Small 09 HDRI | Sergej Majboroda (Poly Haven) | CC0 1.0 |
| three.js r187 | three.js authors | MIT |
| Draco decoder / meshoptimizer decoder | Google / Arseny Kapoulkine | Apache 2.0 / MIT |
| Lucide icons | Lucide contributors | ISC |
| Tailwind CSS | Tailwind Labs | MIT |
| Plus Jakarta Sans, JetBrains Mono | Tokotype, JetBrains (Google Fonts) | SIL OFL 1.1 |

Organ and equipment thumbnails are rendered from the models above (`tools/render-organ-thumbnails.mjs`, `tools/render-thumbnails.mjs`) and carry the same licences. Clinical guideline references are cited per case in the scenario files.

## Documentation

- [`DOCUMENTATION.md`](DOCUMENTATION.md): architecture, data files, design scales, and notes for each phase
- [`tools/README.md`](tools/README.md): asset tools, smoke tests and audits
- [`docs/`](docs/): improvement plan, asset and viewer plan, clinical review checklist
