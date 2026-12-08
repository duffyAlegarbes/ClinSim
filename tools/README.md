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
| `node smoke-bedside.mjs [baseUrl] [screenshotDir]` | Phase 14 acceptance on `/simulation`: stethoscope fills the left hand, auscultation shows a finding, the NRB mask appears and SpO2 rises, drag-and-drop applies the pulse oximeter, and every action reaches the event log. |
| `node generate-attribution.mjs` | Regenerates `ATTRIBUTION.md` from `wwwroot/data/assets.json`. |

Regenerate the inventory from the repo root:

```
node tools/inspect-glb.mjs wwwroot/models --md docs/model-inventory.md
```
