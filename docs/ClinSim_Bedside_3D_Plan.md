# ClinSim — Bedside 3D Upgrade Plan (Phase 14b)

The Phase 14 bedside works (every action goes through the engine and the event log), but the flat SVG patient and equipment look weak next to the 3D organs. This plan replaces the artwork with real 3D models rendered by the same three.js look as the anatomy viewer. The logic layer stays as it is: `BedsideController`, the bedside data files and their tests don't change.

All licences below were checked on 2026-12-09 through the Sketchfab API and the MakeHuman asset pages. Re-check each model page when you download it.

---

## 1. Target result

- **Patient:** a realistic 3D woman (58, Filipino) sitting in a hospital bed at about 45° (High-Fowler's), lit like the organ viewer, and rotatable.
- **Live signs, driven by the engine:**
  - the chest rises at the RR;
  - the shoulders lift when accessory muscles are working;
  - pursed lips and raised inner brows show distress;
  - the face sheen increases with diaphoresis;
  - lips and nail beds shift grey-blue with SpO₂ across five skin tones.
- **Devices:** real models appear on the patient: nasal cannula or non-rebreather on the face, pulse oximeter on the finger, BP cuff on the arm, IV on the forearm.
- **Tray and hands:**
  - the equipment tray shows rendered thumbnails of the same models;
  - the hands HUD shows rendered gloved hands holding the item.
- **Picking:** clicking or dropping on the patient works by body region. A raycast hit is mapped to its main bone (head → face, chest bones → chest, left upper arm, right index finger, right forearm).

---

## 2. Assets

### 2a. Patient (CC0, MakeHuman / MPFB)

| What | Source | Licence | Notes |
|---|---|---|---|
| Blender 4.2+ | https://www.blender.org/download/ (or `winget install BlenderFoundation.Blender`) | GPL (tool only) | Needed to build the patient |
| MPFB 2 (MakeHuman plugin for Blender) | Blender → Edit → Preferences → Get Extensions → search "MPFB" ([listing](https://extensions.blender.org/add-ons/mpfb/)) | GPL code, **CC0 assets and outputs** | |
| MakeHuman system assets | https://static.makehumancommunity.org/assets/assetpacks/makehuman_system_assets.html | CC0 | Eyes, teeth, proxies, default skins incl. African/Asian/Caucasian |
| Skins 01 (natural female) | https://files.makehumancommunity.org/asset_packs/skins01/skins01_cc0.zip | CC0 | Mid-toned, Indian, Eurasian (young/middle/old), light |
| Faceunits 01 (ARKit-style) | https://files.makehumancommunity.org/functional/faceunits01.zip | CC0 (MakeHuman functional pack) | Pursed lips, inner-brow raise, squint → morph targets |
| Poses 01 (sitting) | https://static.makehumancommunity.org/assets/assetpacks/poses01.html | CC0 | Starting point for the High-Fowler's pose |
| Hair 01, Eyebrows 01, Eyelashes 01 | MakeHuman asset packs page | CC0 | Use only CC0 packs (Hair 02/03 are CC-BY) |
| Dress 01 / Shirts 01 | MakeHuman asset packs page | CC0 | Recoloured as a pale hospital gown (no free gown model exists) |

Skin tones: use five CC0 skins with the same UV layout (light, Eurasian middle-aged, mid-toned, Indian, African middle-aged). The GLB carries one skin; the other four ship as WebP textures that are swapped at runtime.

### 2b. Equipment and bed (CC BY 4.0, Sketchfab, free account needed)

Download each as **glTF** (Sketchfab "Download 3D model" → glTF or GLB). Credit is generated from `assets.json`.

| Item | Model | Author | Tris | Link |
|---|---|---|---|---|
| Non-rebreather (reservoir) mask | RESERVER MASK | 7634hosi | 8k | https://sketchfab.com/3d-models/5e5abaf999f04b47bbb493f1e2e383f1 |
| Nasal cannula | Nasal Cannula | 7634hosi | 4k | https://sketchfab.com/3d-models/aff737bc2ee54a10b5352f5de30a1c68 |
| Pulse oximeter | Pulse Oximeter \| Free Model | Nofil.Khan | 7k | https://sketchfab.com/3d-models/e3ad5ac95aed4546bb869fcd984a7a99 |
| BP cuff | Sphygmomanometer Low Poly | TheGiwi | 3k | https://sketchfab.com/3d-models/58f303b71fd047b0960785141485f8f0 |
| Thermometer | Digital thermometer | 7634hosi | 30k (will be simplified) | https://sketchfab.com/3d-models/5b8642731d324582ab75251f01cddf10 |
| Stethoscope | Stethoscope low poly | zack424 | 6k | https://sketchfab.com/3d-models/1971543980c8432686c80fd41b5e7f12 |
| IV set | IV Stand and Bag | Somar52 | 4k | https://sketchfab.com/3d-models/a93a8e70ecd2459c99e7812c6e09b88c |
| IV cannula and tubing | IV Supplies | EDIIIC | 12k | https://sketchfab.com/3d-models/577ee63d736a44cca98497ed60f8a3c1 |
| Hospital bed | Hospital Bed (simple, with cushions) | cobblegames | 5k | https://sketchfab.com/3d-models/02ab679ff3f24018a8bcaf30b3b2cd47 |
| Gloved hands (HUD) | Female Hands - First Person Games | Saturniccc | 10k | https://sketchfab.com/3d-models/31acd8d40f7f4066b1c1c167b9df7446 |
| Optional: oxygen flowmeter on the wall | Oxygen Regulator Flow | 7634hosi | 76k (simplify) | https://sketchfab.com/3d-models/8e82a82d3fd34b6a945ae69df6cd129b |
| Optional: over-bed table | Over Bed-table | Dwayne.Barnett | 0.6k | https://sketchfab.com/3d-models/c93acd5558564d4ab2c2c8b5a3cbc73e |

Alternates if one looks wrong: stethoscope "Doctor's stethoscope" (Elvera.Viljoen, `3bef1be8…`), bed "Hospital Bed" (larry3d, `04eec268…`), hands "First Person hands rigged" (davidfischer, `547a4553…`).

**Not available free:** a Venturi mask. It stays "Not in this case" in the tray until faculty define its response. Then it can use the reservoir mask with a coloured adapter added in Blender.

**Brand check:** the plan forbids branded equipment. After downloading, I will list each model's texture and material names. You open each model on its Sketchfab page and confirm no logo or brand text is visible. Any model with a brand is either cleaned in Blender (logo texture replaced) or swapped for an alternate.

---

## 3. Your steps (about 45–60 minutes)

1. **Install Blender 4.2 or newer.** Either run `winget install BlenderFoundation.Blender` or use the installer from blender.org.
2. **Install MPFB:** in Blender, go to Edit → Preferences → Get Extensions, turn on online access, search "MPFB" and click Install. Close Blender.
3. **MakeHuman packs:** I can download these (no login needed) into `C:\DUFFY\ClinSim-assets\makehuman\`. Just say so. In MPFB, use Apply Assets → "Load pack from zip" for each zip, or I'll run that headless.
4. **Sketchfab:** sign in (free account). For each link in table 2b, click Download 3D model → glTF, and save the zips unchanged to `C:\DUFFY\ClinSim-assets\sketchfab-bedside\`.
5. **Check for brands:** open each model's page and confirm no logos or brand text. Tell me any that have them.
6. **Tell me "assets ready".** I'll do everything from there.

---

## 4. My steps (one session each, in order)

| # | Session | Output |
|---|---|---|
| B1 | **Patient build (headless Blender + MPFB script).** `tools/blender/build-patient.py` creates the character: female, 58, Asian macro, average weight, CC0 hair/brows/lashes, gown recoloured pale blue, default rig, High-Fowler's pose from Poses 01 adjusted to 45°, faceunits baked as morph targets (`mouthPucker`, `browInnerUp`, `eyeSquint`, `jawOpen`). Exports `wwwroot/models/bedside/patient.glb` plus five skin WebPs. `tools/make-cyanosis-mask.mjs` builds a lips/nail-bed mask in the MakeHuman UV layout. | patient.glb ≤ 6 MB, mask, inventory |
| B2 | **Equipment pipeline.** Unzip, normalise scale and orientation (metres, +Y up), simplify the heavy models, meshopt plus WebP via `tools/optimize-models.mjs`, and write the inventory to `docs/model-inventory.md`. Register every file in `assets.json` (CC BY credits on the Credits page). | `wwwroot/models/bedside/*.glb`, total ≤ 10 MB |
| B3 | **Bedside 3D viewer** (`wwwroot/js/bedsideViewer.js`, reuses `viewer/look.js`): bed + patient + devices; devices parented to bones (head, right index finger, left upper arm, right forearm). The state driver turns `PatientPresentation` values into chest/spine scale at the RR, clavicle lift, morph weights, cyanosis shader mix through the mask, and face clearcoat for sweat. | `BedsideViewport.razor` replaces `PatientFigure` |
| B4 | **Picking and drag-drop.** Raycast → dominant bone of the hit triangle → body region; highlight valid regions with a soft rim glow; HTML drag-drop onto the canvas raycasts at the drop point. Keyboard: the region buttons stay as an accessible list under the canvas. | Same `BedsideController` calls as today |
| B5 | **Tray and hands renders.** `tools/render-thumbnails.mjs` renders each equipment GLB, and the gloved hands holding each item, to transparent WebP in headless Edge. The tray and hands HUD use these images; the SVG drawings are removed. | `wwwroot/images/bedside/*.webp` |
| B6 | **Verify.** bUnit tests (viewport wiring), `tools/smoke-bedside.mjs` extended to the 3D canvas, screenshots for each skin tone at SpO₂ 89% vs 97%, size budget, docs and credits. | Merge and push |

Fallbacks follow the hard rules: a missing GLB shows "Model not installed: <path>", never a drawn stand-in. The Phase 14 SVG figure is deleted once B3 passes.

---

## 4b. Status (2026-12-09)

| # | State | Notes |
|---|---|---|
| B1 | Done | `patient.glb` 1.42 MB + five skins 0.98 MB. Deviations: the cyanosis mask is a vertex colour baked from MakeHuman's own `lips` and `fingernails` vertex groups (exact, no UV painting), so `make-cyanosis-mask.mjs` isn't needed. The bed is raised to 60° (High-Fowler's range 60-90°) instead of 45°, so the face is visible; this is a display pose (`BED_DEG` in `build-patient.py`). Hair is the CC0 `ponytail01` so masks and cannula sit clear. |
| B2 | Done (Phase 14c) | All 12 zips ingested, CC BY 4.0 confirmed. Ten ship: bed, IV stand, overbed table, NRB mask, nasal cannula, pulse oximeter, BP cuff, IV supplies, stethoscope, thermometer. Not shipped: the gloved hands (no hand placement pass yet) and the optional flowmeter (`ship: false` in the ingest tool). |
| B3 | Done | `bedsideViewer.js` + `BedsideViewport.razor`; `PatientFigure.razor` deleted. Placements tuned in Phase 14c from measured geometry: each device's box in patient space was checked against its anchor and the limb radius (`deviceBoxes()`). `keepNodes` and `keepParts` cut one item out of a multi-item model (the cannula from the IV supplies kit, the wrapped cuff from the BP set). |
| B4 | Done | Bone-based picking for clicks and drops, region glow, accessible region buttons. |
| B5 | Done, without hands | Seven tray renders in `wwwroot/images/bedside/` (3-16 KB each); flat models are viewed down their thinnest axis. The hands HUD shows the item render without gloved hands. |
| B6 | Done | bUnit tests, `smoke-bedside.mjs` drives the 3D view (20 checks), docs and credits. |

Open items for review: the bed model is flat (no raised backrest), so the 60° patient sits on a flat mattress; the thermometer is textured by its maker (7634hosi, Hoshi Iryo-Sanki) and needs a brand check on its Sketchfab page.

---

## 5. Risks and decisions

- **Two WebGL canvases on /simulation** (organ stage + bedside). Each pauses when off-screen, and the bedside starts only when scrolled into view. Phase 15 (layout) may merge them into one stage with a mode switch.
- **Cyanosis mask accuracy:** it's derived from the MakeHuman UV layout. Faculty should confirm it looks right on all five skin tones, and the thresholds stay `reviewStatus: draft`.
- **Faceunit names:** these are confirmed from the pack once it's downloaded. If pursed lips aren't available, `mouthFunnel` plus `mouthClose` approximate them.
- **Gown:** no free hospital gown model exists. A recoloured CC0 dress or shirt with a blanket over the legs is used.
- **Download size:** target ≤ 16 MB for the whole bedside, cached by the service worker in production.
- **Sound:** auscultation recordings are still pending a licensed source (unchanged from Phase 14).
