# tools

Node scripts for asset work. They never ship with the app. Run `npm install` here once.

| Script | What it does |
|---|---|
| `node inspect-glb.mjs <file-or-folder> [--md out.md] [--max-names N]` | Prints size, node, mesh and triangle counts, materials, textures and the node tree of each GLB. `--md` writes `docs/model-inventory.md`. |
| `node optimize-models.mjs` | Rebuilds `wwwroot/models/nih` and `wwwroot/models/sketchfab` from the original downloads (dedupe, prune, simplify, WebP textures, meshopt). Originals stay outside the repo: `CLINSIM_ASSETS` (default `C:/DUFFY/ClinSim-assets`) and `CLINSIM_WORK` (default `C:/DUFFY/clinsim-work`, which holds the Sketchfab glTF converted with `npx gltf-transform copy scene.gltf out.glb`). |
| `node extract-zanatomy.mjs` | Builds `wwwroot/models/zanatomy/{heart,lungs,kidneys,digestive}.glb` from the Z-Anatomy system files (keeps node names, simplifies, meshopt). |
| `node vendor-three.mjs` | Copies the pinned three.js build and the addons the viewer needs (plus the Draco decoder) into `wwwroot/js/lib/three/`. To upgrade, change the `three` version in `package.json`, `npm install`, re-run, and update `assets.json`. |
| `node smoke-viewer.mjs [baseUrl] [screenshotDir]` | Opens `/anatomy` and `/simulation` in headless Edge (playwright-core, set `BROWSER_CHANNEL=chrome` for Chrome) and fails on console errors or a missing viewer canvas. |
| `node smoke-dissection.mjs [baseUrl] [screenshotDir]` | Drives the dissection UI: picks a part on the canvas, checks the structure tree and part card, isolate/show all, the cut plane, the organ-system selector and the Simulation Overview/Dissect switch. Fails on console errors. |
| `node check-waveforms.mjs` | Tests the waveform synthesis in `wwwroot/js/waveforms.js` in Node: one R wave per beat at the given HR, one breath per RR cycle, ART spanning DBP..SBP, and the same sweep at 60 Hz and 144 Hz. |
| `node smoke-waveforms.mjs [baseUrl] [screenshotDir]` | Opens `/simulation` and checks the four monitor traces fill their cards, draw and move, with no console errors. |
| `node smoke-simulation-layout.mjs [baseUrl] [screenshotDir]` | Phase 15 acceptance on `/simulation`. Desktop: the title names the organ, the stage column is about 60% wide with the rail beside it, organ status matches the monitor, no clipped tabs, zoom moves the camera, an ABG card order opens the finding and reaches the log. Phone (390x844): the stage comes before the monitor row, the monitor row scrolls sideways, the sheets open and close, the AI button clears the sheet bar. Fails on console errors. |
| `node smoke-polish.mjs [baseUrl]` | Phase 16 acceptance: the dashboard hero and every case card image load, the hero comes before the coach, the phone navigation works, no route shows emoji, and the keyboard focus ring is visible. Fails on console errors. |
| `node smoke-routes.mjs [baseUrl]` | Phase 18: every route renders with no console errors or failed requests, the 3D canvases on `/simulation` and `/anatomy` draw (not blank), every class on the page has a rule in the built stylesheet, and low-data mode shows the organ image with no model downloads until "Load 3D model". Allows the top-level 404 that GitHub Pages returns for deep links. |
| `node smoke-offline.mjs <baseUrl>` | Phase 18, published build only: the service worker installs and precaches the shell, `/simulation` caches its models, then offline the dashboard, case library, a deep link and the 3D system still load. Works under a sub-path (`http://host/ClinSim/`). |
| `node lighthouse-a11y.mjs [baseUrl] [--all] [--min=90] [--categories=accessibility,performance,best-practices] [--mobile] [--routes=a,b]` | Lighthouse on every route in headless Edge. Prints each failing audit with the offending element (`--all` lists every element); performance runs also print FCP, LCP, TTI, TBT and CLS. `--mobile` uses phone emulation (slow 4G, 4x CPU). Exits 1 if a page scores below `--min`. Lighthouse refuses 404 documents, so audit a server that returns `index.html` with 200 for app routes. |
| `node smoke-bedside.mjs [baseUrl] [screenshotDir]` | Phase 14/14b acceptance on `/simulation`: the 3D patient loads and shows the engine's signs, the stethoscope fills the left hand, auscultation shows a finding, clicking the face in 3D applies the NRB and SpO2 rises, dropping the pulse oximeter on the finger in 3D applies it, skin tones swap, and every action reaches the event log. Screenshots per skin tone when `screenshotDir` is given. |
| `blender -b --python blender/install-mpfb-packs.py -- <folder>` | Installs the MakeHuman asset-pack zips in `<folder>` into MPFB (Blender 4.2+ with the MPFB extension). |
| `blender -b --python blender/build-patient.py -- <out.glb>` | Builds the bedside patient headless with MPFB (CC0 assets): female about 58, High-Fowler's pose (bones aimed at directions), face morphs, cyanosis vertex mask, pale-blue gown. `PROBE=1` prints posed body-part positions; `BED_DEG`, `ELBOW_OUT`, `FOREARM` adjust the pose. Default output for the optimiser: `C:/DUFFY/clinsim-work/patient.raw.glb`. |
| `node optimize-bedside.mjs` | Compresses `patient.raw.glb` into `wwwroot/models/bedside/patient.glb` (meshopt, WebP, 2048 px skin) and writes the five skin-tone WebPs from the MPFB skins. |
| `node inspect-skinned.mjs <file.glb> [bone ...]` | Loads a skinned GLB with three.js and prints where body parts end up after skinning, the morph targets and attributes, so a pose can be checked without opening the model. |
| `node ingest-bedside-models.mjs [--dry-run]` | Ingests the Sketchfab bedside zips from `CLINSIM_ASSETS/sketchfab-bedside/`: licence check (refuses NC/ND), optimise, write `wwwroot/models/bedside/*.glb`, print material/texture names for the brand check, add credits to `assets.json`. With no folder it lists the download links. Entries marked `ship: false` (hands, flowmeter) are skipped. |
| `node render-thumbnails.mjs [baseUrl]` | Renders each installed tray model to `wwwroot/images/bedside/<id>.webp` in headless Edge and credits it. Flat models are viewed down their thinnest axis. Rebuild and restart the app first so new models are served. |
| `node render-organ-thumbnails.mjs [baseUrl] [stageId ...]` | Renders each anatomy stage in `data/anatomy/stages.json` with the real viewer (offscreen, once) to `wwwroot/images/organs/<stage>.webp` for the case cards and dashboard hero, and credits each image under its source models in `assets.json`. Serve the app (or just `wwwroot`) first. |
| `node clinical-review.mjs` | Writes `docs/CLINICAL_REVIEW.md`, the faculty sign-off checklist, from the scenario, bedside, glossary and anatomy data, `Models/CaseWorkup.cs`, and every `TODO(faculty)` note. Flagged values come first. Changes no data. |
| `node bedside-manifest.mjs` | Writes `wwwroot/data/bedside/installed-models.json` (bedside models and images present). The other bedside tools run it for you. |
| `node generate-attribution.mjs` | Regenerates `ATTRIBUTION.md` from `wwwroot/data/assets.json`. |

Regenerate the inventory from the repo root:

```
node tools/inspect-glb.mjs wwwroot/models --md docs/model-inventory.md
```
