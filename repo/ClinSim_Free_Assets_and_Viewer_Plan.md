# ClinSim — Free 3D Assets + Viewer Rebuild Plan

Supersedes Phases 12–13 of `ClinSim_Improvement_Plan.md`. Everything below is free. Licenses were read from the source pages where I could open them; items I could not verify are marked **(verify)**.

---

## 1. Confirmed diagnosis (from your `index.html` and `anatomyViewer.js`)

The viewer is procedural. `buildHeartModel()` assembles the "heart" from `SphereGeometry` and `TubeGeometry`. No loader exists. Beyond that, the code has fixable problems that make even a good model look flat:

| Finding | Effect | Fix |
|---|---|---|
| Three.js **r128** (2021) plus legacy `examples/js/` scripts | No modern loaders (Draco/meshopt/KTX2), no modern PBR features, old color pipeline | Move to a recent pinned release with ES modules and an import map |
| No `outputEncoding = sRGB`, no tone mapping (r128 defaults to linear output) | Washed-out or muddy color | Set sRGB output + ACES filmic tone mapping |
| Only ambient (0.7) + 2 directional lights, no environment map | Flat "plastic" look, no reflections | Image-based lighting from a free HDRI (PMREM) + soft key/rim lights |
| `MeshStandardMaterial` only, no clearcoat/sheen, white background | No wet-organ gloss | `MeshPhysicalMaterial` tissue presets (§4) |
| `init()` adds a `resize` listener and starts a new `requestAnimationFrame` loop every call; nothing is disposed | Each navigation to the page stacks loops and listeners (memory leak, doubled rendering) | Single `ViewerInstance` with `dispose()`, `ResizeObserver`, cancel RAF |
| Selection fires on `pointerdown` | Orbiting the model selects parts by accident | Select on `pointerup` only if pointer moved < ~4 px |
| `highlightStructure` assigns `mesh.material.emissive`; GLB meshes share materials | Highlighting one mesh would highlight every mesh with that material | Clone material per mesh on first highlight, restore after |
| `setExplodeFactor` uses hard-coded offsets | Cannot work for loaded models | Compute offsets from each child's bounding-box center relative to the parent center |
| Three.js and viewer scripts load on **every** page | Slower dashboard | Dynamic `import()` only on pages with a viewer |
| No hooks for HR, RR, SpO₂ | Not a simulator view | `setPhysiology({hr, rr, spo2})` (§4) |

**Waveform bug (also in `index.html`):** `initWaveformCanvas` is frame-rate dependent (a 120 Hz screen sweeps twice as fast), uses fixed shapes that ignore the patient's actual HR/RR, can skip the narrow QRS windows because `t` advances in steps of 1.8, never stops its loop, and adds a resize listener per call. That is why the traces look like stubs. It needs a rewrite (§5).

### Addendum: what the 3 PDF pages add (re-checked page by page)

- **Two separate placeholders, not one.** The Simulation page ("Analysis" tab) shows a flat 2D gradient heart (`HeartStagePlaceholder.razor`), which is not Three.js at all. The procedural Three.js heart in `anatomyViewer.js` is probably only used on the "3D Anatomy" tab, which I haven't seen. **Both must be replaced by the same new viewer.**
- **Wrong organ on the flagship case.** Acute Respiratory Distress (COPD, SpO2 89%) is shown with a heart, a ruler reading "195 cm", and a heartbeat tag. The dashboard card promises "Practice 3D heart-lung interaction", so the stage needs lungs + heart together (HRA lungs and heart, or Z-Anatomy thorax).
- **The traces are stubs.** ECG, Resp and SpO2 cards each show a short fragment that does not look like a waveform.
- **Stale number:** IBP header says 120/80 while the value below says 150/95.
- **"Differentials" tab is cut off** at the panel edge.
- **Raw labels:** filter chips read "ClinicalAssessment" / "NursingSkills", and card eyebrows read "CLINICALASSESSMENT".
- **Badge inflation:** 8 of 9 cases say "Faculty Verified" with no named reviewer; only the pediatric case says Draft. Show the badge only when `reviewedBy` and `reviewedOn` exist.
- **Dashboard:** the AI coach block is the largest element and the three feature cards below it use tiny emoji-style icons. The page has no imagery, which is a large part of the "AI slop" feel. Add a hero organ render and case thumbnails.
- **Text size:** monospace labels are roughly 8-9 px across all three pages.

---

## 2. Free model shortlist

All of these download as GLB/glTF or convert easily. Inspect any file's node list (gltf-viewer sites or Blender) **before** you commit to it.

### A. Ready-made, dissectable Z-Anatomy GLBs (no Blender needed)
Open-source viewers already exported Z-Anatomy into web GLBs. You can take their model files directly.

| Source | What it has | License notes |
|---|---|---|
| `github.com/nqwrc/3d-anatomy` (`public/models/`) | **7 Draco GLBs**, 2,827 named structures, hierarchical, each object carries its original name in `extras.za_name`. Live demo: nqwrc.github.io/3d-anatomy | Z-Anatomy CC BY-SA 4.0 + BodyParts3D; the repo states the whole set is effectively **CC BY-NC-SA 4.0** because it includes the kidney and inner ear (NC parts). Fine for a class project; keep attribution and don't sell. Remove those two structures to relax it |
| `github.com/ArianArsenal/anatomy-explorer` (`public/models/`) | One compressed GLB per layer, ~15 MB total; includes isolate/explode/slice logic worth reading | CC BY-SA 4.0 (Z-Anatomy) |
| `github.com/ryanjardine95/shandons-body-atlas` (`assets/models/`) | Six layer GLBs (skin, muscles, skeleton, organs, circulation, nerves), ~3,200 structures | CC BY-SA 4.0 |
| Z-Anatomy source: `github.com/Z-Anatomy/Models-of-human-anatomy` | Blender template (the `.blend` is ~630 MB) | CC BY-SA 4.0 |

I could not open the repos' file listings (GitHub blocks automated browsing), so **confirm the `models/` folders and file sizes in your browser**. Also read each repo's `LICENSE`/`NOTICE`.

### B. Expert-made reference organs, CC BY, GLB (NIH 3D / Human Reference Atlas)
Free download from NIH 3D, created by medical illustrators and organ experts. Clean, anatomically careful, but **untextured** (flat color), so they need the material recipe in §4.

| Organ | Entry | Notes |
|---|---|---|
| Heart (male / female) | `3d.nih.gov/entries/3DPX-021000` / `3DPX-020966` | File named `hra-reference-organ-heart-*-v1.2.glb`, CC BY |
| Lungs (male / female) | `3DPX-021008` / `3DPX-020974` | v1.3: larynx, trachea, main bronchi removed; lobes and intrapulmonary bronchi remain, CC BY |
| Brain (male / female) | `3DPX-020960` / `3DPX-020959` | **141 anatomical structures**, CC BY 4.0. Excellent for brain dissection |
| Whole body "united set" | `3DPX-021022` (male), `3DPX-021627` (female) | All organs in one file, CC BY |
| Collection page | `3d.nih.gov/collections/40` | Browse other organs (kidney, liver, etc.) |

I could not confirm whether the heart GLB has chambers as separate nodes. If it is one mesh, use Z-Anatomy for chamber/valve dissection (BodyParts3D has many separate cardiac parts) and use the HRA heart for the overview.

### C. Textured "hero" models (closest to the reference look), Sketchfab CC BY
Free Sketchfab account required to download. CC BY needs author credit.

| Model | Details |
|---|---|
| "Realistic Human Lungs" by neshallads | 64k triangles, textured, 14k+ downloads, CC BY (`sketchfab.com/3d-models/realistic-human-lungs-ce09f4099a68467880f46e61eb9a3531`) |
| "Human Heart 3D Model" by Mesh-Magnet | 20.4k triangles, CC BY, FBX/STL/GLB listed (`sketchfab.com/3d-models/human-heart-3d-model-anatomy-medical-project-5da08bb137014f0392c69f9997f777cd`). **Check the preview for textures** |
| "Human Lung 3D" by 3D EduTex | 6.1k triangles, CC BY. A light fallback for low-end phones |

I did not find a verified free textured **brain** this way. Use the HRA brain with materials, or search Sketchfab with the same filters (Downloadable + CC BY/CC0) and check the preview.

### D. Lighting
**Poly Haven HDRIs** are CC0 (`polyhaven.com`). Download one soft studio/indoor HDRI at 1K–2K resolution. For quick testing, Three.js `RoomEnvironment` needs no file.

### E. Heavy options to skip unless you need them
grab3d.com lists realistic 800k-triangle CC0 heart models (26–27 MB). Verify the license on the page and decimate heavily; they are too heavy to ship as-is. Paid anatomy packs ($100–$500) exist but are not needed.

---

## 3. Recommended kit and fallback ladder

**Recommended (free, strongest result):**
1. **Dissection and explorer:** Z-Anatomy GLBs from section 2A (heart parts, lung lobes, vessels, whole-body layers).
2. **Hero stage (overview mode):** Sketchfab textured lungs + heart (2C), HRA brain (2B).
3. **Lighting:** one Poly Haven HDRI.
4. Credit everyone on `Credits.razor`.

**Consistency tradeoff:** Z-Anatomy parts and a Sketchfab hero are different meshes. Cross-fade between "Overview" and "Dissect" modes and give both the same material recipe, or choose a single source (Z-Anatomy + HRA) if the mismatch bothers you.

**Fallback ladder if downloads or licenses fall through:**
- **No Z-Anatomy GLBs:** use HRA organs only. Brain dissection works (141 structures), heart/lung dissection becomes layer toggles + clipping plane + hotspot labels, which still reads as interactive.
- **No textured models:** apply the §4 material recipe, and optionally bake in Blender (free): open the HRA GLB, add a Principled shader with subsurface + noise bump + color ramp, bake 2K diffuse/normal/roughness/AO, re-export GLB.
- **Real-time too heavy for a device:** use **pre-rendered images** made in Blender (free): a 24–36 frame turntable per hero organ as WebP, shown as a draggable image sequence. The reference images are exactly this kind of render, so this also guarantees the dashboard hero looks right.

---

## 4. Making it look like the reference (instead of default Three.js)

**Renderer:** `WebGLRenderer({antialias:true})`, sRGB output, ACES filmic tone mapping, exposure ~1.0–1.2, `PMREMGenerator` on the HDRI as `scene.environment` (keep the page background light, not pure white), soft contact shadow under the organ, soft key light + cool cyan rim light, slight fog for depth.

**Tissue presets (starting values, tune by eye):**

| Tissue | Color | Roughness | Extras |
|---|---|---|---|
| Heart muscle | `#8E1B2E` | 0.42 | clearcoat 0.5, sheen warm red |
| Lung | `#D98C94` | 0.55 | sheen 0.6, faint bump |
| Brain | `#D9A5A0` | 0.60 | clearcoat 0.3, strong bump |
| Artery / vein | `#C0392B` / `#3B4B9B` | 0.30 | clearcoat 0.8 |
| Fat | `#E8C77A` | 0.65 | none |
| Bone | `#E9E1CF` | 0.55 | none |

Use `MeshPhysicalMaterial`. For surface detail without UVs, use a procedural noise bump via `onBeforeCompile` (triplanar), or bake textures in Blender. The `alex-chan/3d-human-body-anatomy` repo uses procedural tissue shaders and a stage, which is a useful pattern to study.

**Physiology-driven visuals (`setPhysiology({hr, rr, spo2, effort})`):**
- Heart scale/pulse follows HR (a subtle ~2–3% systolic scale, eased).
- Lungs expand and contract at RR; `effort` increases amplitude and speed.
- SpO₂ below ~94% lerps lung and lip tint toward a bluish-grey (`#7B8FB5`); recovery lerps back.

**Interaction:** hover outline, select on `pointerup`, isolate/hide/focus, explode (bounding-box offsets), clipping plane with axis choice and slider, hotspots as `CSS2DRenderer` labels, keyboard-accessible structure tree, `prefers-reduced-motion`.

**Performance:** lazy-load per system; Draco/meshopt + 1K textures for mobile; quality tiers (pixel ratio, shadows, texture size); pause rendering when the tab is hidden or the viewer is off-screen; dispose everything on navigation.

---

## 5. Waveform rewrite (small but very visible)

- Time-based sweep (`performance.now()`), ~25 mm/s equivalent, with a small erase gap ahead of the cursor.
- Synthesize from live vitals: ECG as a sum of Gaussians for P, Q, R, S, T with beat interval = 60/HR (add rhythm variants later), respiration from RR, SpO₂ pleth from HR, arterial pressure from SBP/DBP/HR.
- `setVitals({hr, rr, spo2, sbp, dbp})` called from the physiology engine tick; the canvas never owns its own numbers.
- One manager that owns the RAF loop and handles resize/dispose.

---

## 6. Anti-"AI slop" design rules (apply to every page)

1. **One hero per screen** (the 3D organ or patient), not many equal-weight cards.
2. **No emoji icons.** Use one icon set (Lucide or Heroicons).
3. **Real imagery** on cards (organ renders, X-ray/ECG thumbnails), never empty boxes.
4. **Minimum text sizes:** labels 11–12 px, body 14 px; don't use tiny mono labels as decoration.
5. **Fewer badges.** Show a badge only when it carries information (Draft, Reviewed by X on date).
6. **Numbers come from the engine.** No static or contradictory values (the IBP header bug); label demo data as "Sample".
7. **Purposeful motion only:** heartbeat, breathing, orbit ring, 150–250 ms transitions; nothing that just wiggles.
8. **Consistent spacing and radius scale,** one accent color, and a clear type hierarchy.
9. **Honest empty/loading/error states:** skeletons for models, "Model not installed" if a file is missing.

---

## 7. What you do vs. what Gemini does

**You (about 1–2 hours):**
1. In your browser, open `nqwrc/3d-anatomy` → `public/models/`, and the other repos listed; download the GLBs you want. Also download the `LICENSE`, `NOTICE`, and `public/models/License.txt`.
2. From NIH 3D, open the heart/lung/brain entries and use Download to get the `.glb`.
3. From Sketchfab (free login), download the lungs and heart as glTF (zip), then convert to GLB with `gltf-transform` (free CLI).
4. From Poly Haven, download one studio HDRI (1K or 2K, `.hdr`).
5. Put files in `wwwroot/models/`, `wwwroot/hdri/`, and list each in `Data/assets.json` with source URL, license, author, date.
6. Open each GLB in a node inspector (Blender or an online glTF viewer) and send Gemini the node/mesh names.

**Gemini:**
- Convert the viewer to a modern pinned Three.js with ES modules, loaders (Draco/meshopt/KTX2), PBR/IBL, tissue presets, physiology hooks, interaction fixes, disposal.
- Rewrite waveforms; fix IBP header; wire `setPhysiology` and `setVitals` from the engine.
- Rebuild the simulation layout per the references; patient figure, hands HUD, equipment tray.
- Write the `gltf-transform` optimization commands and an optional Blender bake script.
- Update `Credits.razor` and `ATTRIBUTION.md` from `assets.json`.

---

## 8. Paste-ready prompt for Gemini (next step)

```
Continue ClinSim. Read ClinSim_Free_Assets_and_Viewer_Plan.md and ClinSim_Improvement_Plan.md.

Context: js/anatomyViewer.js builds a procedural heart on Three.js r128 with legacy scripts. This must be replaced, not patched.

Do Phase 11 first (cleanup, tests, IBP header bug, enum labels, folder moves). Then:

1. Replace the Three.js CDN scripts with an import map to a recent pinned Three.js release (state the exact version you choose and why). Convert anatomyViewer.js to an ES module that lazy-loads only on pages with a viewer. Use GLTFLoader + DRACOLoader + MeshoptDecoder (+ KTX2Loader if needed). I will place Draco decoder files and models under wwwroot; tell me exactly which files and where.
2. Implement a ViewerInstance class: init(container, options), loadModel(url), dispose(), ResizeObserver, single RAF loop, pause when hidden, WebGL context-loss recovery, quality tiers.
3. Rendering: sRGB output, ACES tone mapping, PMREM environment from wwwroot/hdri/studio.hdr (fall back to RoomEnvironment if missing), key + rim lights, soft contact shadow, MeshPhysicalMaterial tissue presets from the plan.
4. Interaction: hover outline, select on pointerup with a movement threshold, isolate/hide/focus, explode via bounding-box offsets, clipping plane with axis + slider, CSS2D hotspots, keyboard structure tree. Clone materials per mesh before highlighting.
5. Physiology hooks: setPhysiology({hr, rr, spo2, effort}) driving heart pulse, lung expansion, and hypoxemia tint.
6. Rewrite waveform canvases per section 5 of the plan, driven by setVitals().

Hard rules:
- Never draw organs from primitives. If a model file is missing, show "Model not installed: <path>".
- Do not edit clinical values; flag concerns with TODO and reviewStatus: draft.
- Keep the app runnable after every step; small Conventional Commits.
- Report the node names you expect from each GLB, and ask me for the actual node list before writing mapping code.

Start by listing the files you will change and the questions you need answered, then wait.
```
