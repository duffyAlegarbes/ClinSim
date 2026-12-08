# ClinSim v2 — Critique and Improvement Plan (Phases 11–18)

Based on: your 3 screenshots (Dashboard, Case Library, Simulation), the project tree, and the two reference images. I could not see Anatomy Explorer, Results, Progress, Challenges, PNLE Practice, or Review Deck, and I have not read any source code. Items marked **(inferred)** come from file names and screenshots, so confirm them with the 2-minute check below.

---

## 1. Root cause

**The 3D object is a placeholder, and the pipeline that produces real 3D was never executed.** Evidence:

- `Components/HeartStagePlaceholder.razor` exists, and the heart in the screenshot is a flat gradient vector shape with a blue blob, not a mesh.
- `wwwroot/` has no `models/` folder, no `.glb` files, no `js/lib/` with Three.js, and no `audio/` folder.
- `js/anatomyViewer.js` exists, but nothing in the tree suggests a model is loaded.
- An AI Studio session produces text (code, JSON). It **cannot download, convert, or create binary assets** like GLB meshes or textures. Phases 3 and 5 of the original prompt required those assets, so the agent substituted procedural art.

**Quick check (2 minutes):** open `wwwroot/index.html` and `js/anatomyViewer.js` and search for `three`, `GLTFLoader`, `.glb`. If none appear, the viewer is not 3D. If `THREE.` appears but only `SphereGeometry`, `BoxGeometry` or `Shape` is used, it is procedural stand-in geometry.

**The reference images are not live renders.** Image 1 looks like a studio-rendered organ (marketing mockup), and image 2 is a layered anatomy render. Matching that fidelity in a browser needs real meshes, PBR materials, image-based lighting, and careful camera and light setup. A good procedural shape cannot get there.

---

## 2. Reference vs. current: gap analysis

| Reference element | What you have now | Verdict | Fix (phase) |
|---|---|---|---|
| Large photoreal 3D organ on a soft circular "stage" with orbit ring and glowing hotspots | Small flat vector heart (~15% of card), concentric rings, empty space | Biggest gap | 12, 13 |
| Organ matches the topic ("Lungs", "Brain", "Heart") | Case is COPD / respiratory distress, but the page shows **a heart** titled "General indicators of the Heart" **(mismatch)** | Wrong object | 13, 15 |
| Full-body layered anatomy with height ruler (ref 2) | Ruler appears on an organ view, where "195 cm" means nothing | Copied without adapting | 15 |
| Floating live-heartbeat callout on the body | Present, but overlaps the heart's top and is static-looking | Partial | 13 |
| Mini waveform cards (ECG, Resp, SpO₂, IBP) with continuous colored traces | Cards exist, but traces render as tiny stubs in the screenshot. IBP header says **120/80** while the main value says **150/95** (stale static label) | Bug | 15 |
| Dark-green patient summary card | SBAR panel with tabs; "Differentials" tab is clipped | Functional, tab overflow | 15 |
| Condition cards with imaging thumbnails (X-ray, MRI, ECG strip) | None on the simulation page. Case cards are text-only | Missing | 15, 16 |
| Body-composition / organ-status list with % per organ | Not present | Missing | 15 |
| First-person bedside HUD: hands, equipment tray (original ClinSim spec) | Text buttons ("Auscultate", "Nasal Cannula"…). No hands, no equipment art, no patient | Lost from original concept | 14 |
| Patient visible in the scene | No patient figure, so SpO₂ 89% has no visual cues | Missing | 14 |
| Consistent premium icon and imagery language | Emoji icons on dashboard cards, no case thumbnails | Looks default | 16 |

### Other UI observations
- **Raw enum labels:** filter chips read "ClinicalAssessment" and "NursingSkills" (no spaces). Add a display-name mapper.
- **Tiny text:** the mono labels look ~8–9 px. Set a floor of 11–12 px for labels and 14 px for body.
- **"Analysis" nav item opens the simulation.** Rename it "Simulation" or add a real analysis page.
- **Loading and empty states** are not visible anywhere; the 3D viewer especially needs a skeleton and a "model not installed" state.
- **Demo data is presented as real** ("J. Doe", "88.5%", "6 simulations"). Label it "Sample data" until real tracking is connected.
- **Light theme vs. original dark tokens:** the references are light, so the light theme is fine, but update `DOCUMENTATION.md` so the design tokens match what shipped.

### Clinical-content flag (needs faculty review)
The COPD case appears to prescribe a **non-rebreather at 10–15 L/min** and the original docs describe titrating SpO₂ to **96%**. The dashboard coach also discusses acute-on-chronic respiratory acidosis (PaCO₂ 52). For COPD patients at risk of CO₂ retention, widely used guidance (e.g., GOLD, BTS) targets **SpO₂ 88–92% with controlled oxygen** (nasal cannula or Venturi mask), not high-flow NRB to 96%. Please have a nursing faculty member or physician check this case before it is shown to students, and keep `reviewStatus: draft` until they do. The same review should cover every case marked "Faculty Verified," because that badge needs a named reviewer and date behind it.

### Repo hygiene issues seen in the tree
- `wwwroot/data/scenarios/anatomy/manifest.json` is nested under `scenarios/`. Move to `wwwroot/data/anatomy/manifest.json`.
- `pulmonary-tubercolosis.json` is misspelled ("tuberculosis").
- Project is on **net10.0**, but `DOCUMENTATION.md` says .NET 8. Update the docs (or retarget, if intended).
- No test project exists. The physiology engine and scoring need tests.
- No `assets.json` and no `ATTRIBUTION.md` (a `Credits.razor` page exists, so confirm what it lists).
- `models/` (lowercase) and `Components/` (capitalized) are inconsistent. Pick one convention.
- `index.html` likely loads Tailwind from the CDN; that is fine for development but not recommended for production (swap to a built stylesheet in Phase 18).

---

## 3. Plan overview

| Phase | Goal | Who | Rough effort |
|---|---|---|---|
| 11 | Verify, clean, and stabilize the repo | You + Gemini | 0.5 day |
| 12 | **Acquire and prepare real 3D assets** | **You (manual)**, Gemini scripts the pipeline | 1–3 days |
| 13 | Rebuild the 3D viewer on Three.js with physiological animation | Gemini | 2–4 days |
| 14 | Patient avatar, first-person hands, equipment tray | Gemini (+ assets) | 2–3 days |
| 15 | Redesign the Simulation page to match references | Gemini | 2 days |
| 16 | App-wide UI polish (icons, thumbnails, typography, states) | Gemini | 1–2 days |
| 17 | Clinical content verification workflow | You + faculty | ongoing |
| 18 | Tests, performance, offline, low-end device pass | Gemini | 1–2 days |

Efforts are rough guesses for one person working with an AI assistant, not measured figures.

---

## Phase 11 — Verify, clean, stabilize

**Tasks**
1. Run the 2-minute check in §1 and record the result.
2. Move `manifest.json` to `wwwroot/data/anatomy/`, fix the TB filename, update every reference.
3. Add display-name mapping for enums (`ClinicalAssessment` → "Clinical Assessment").
4. Fix the IBP header so it binds to live vitals (same source as the main BP).
5. Rename the "Analysis" nav item or route.
6. Create `ClinSim.Tests` (xUnit + bUnit) and add first tests: physiology (oxygen device + flow → SpO₂ trajectory), scoring, SM-2 intervals.
7. Add a visible "Sample data" label to demo learner statistics.
8. Update `DOCUMENTATION.md` (net10.0, light theme tokens, new folders).

**Acceptance:** build passes, tests pass, no raw enum labels, IBP header matches the BP value.

---

## Phase 12 — Acquire and prepare real 3D assets (manual work, then scripted)

**Hard rule for Gemini:** never draw an organ from primitives or SVG. If a model file is missing, render a clear "Model not installed" state with the expected filename. This stops the placeholder problem from recurring.

### Choose a sourcing route

| Route | How | Pros | Cons / checks |
|---|---|---|---|
| **A. Z-Anatomy (recommended for the layered body + dissection feature)** | Get the Z-Anatomy Blender file from its GitHub repos (`Z-Anatomy/The-blend`, `Z-Anatomy/Models-of-human-anatomy`) or its website. Open in Blender, select a system or organ, export as GLB. | Hierarchical, named structures; free; matches the "separate a part from a major part" feature | CC BY-SA 4.0 (ShareAlike on derived models and text); source file is large; default look is atlas-style, so you will improve materials yourself |
| **B. Photoreal single organs from a model marketplace** (heart, lungs, brain with textures) | Look for downloadable models under CC0 or CC BY (e.g., Sketchfab's downloadable filter) or purchase from a medical-anatomy pack | Much closer to the reference's glossy look | Quality varies. **Check the license allows redistributing the model file**, because a web app necessarily ships it. Avoid NC (non-commercial) if the app could ever be commercial. Many "royalty-free" licenses forbid redistributing raw source files |
| **C. Commission an artist** | Brief a Blender artist with your reference images and PBR/GLB spec | Best fit, unique look, clean license if work-for-hire | Cost and time |
| **D. Hybrid (recommended safety net)** | Render a short turntable or multi-angle image sequence from Blender for the dashboard hero and low-end devices; use the real 3D viewer only on the explorer | Looks like the reference immediately, loads fast on weak phones | Two pipelines to maintain |

**Suggested path:** Route A for the dissection/explorer, plus Route B or C for 3–4 hero organs (lungs, heart, brain, optionally kidney/liver), plus Route D renders for the dashboard and thumbnails.

### Preparation steps (you do in Blender; Gemini writes the scripts and docs)
1. Keep the part-of hierarchy. Name nodes with stable IDs that match `manifest.json` (e.g., `heart.left_ventricle`).
2. Clean up: apply transforms, reset origins to organ centers (needed for exploded view), remove hidden or duplicate meshes.
3. Decimate to ~50–150k triangles per organ system; bake normal and AO maps from higher-detail meshes where possible.
4. Export GLB (glTF 2.0, +Y up, apply modifiers, include materials).
5. Optimize with `glTF-Transform` (CLI): dedupe, prune, resize textures (1K for mobile, 2K for hero), compress meshes (Draco or meshopt) and textures (KTX2/Basis or WebP).
6. Targets: hero organ ≤ ~3 MB, each system ≤ ~5 MB, first interactive without any model < 3 s.
7. Place files in `wwwroot/models/{system}/{name}.glb` and add an entry in `Data/assets.json` with `source, url, license, author, retrievedOn, modified`.
8. Update `Credits.razor` from `assets.json` and write `ATTRIBUTION.md`.

**Acceptance:** at least heart, lungs, and brain load from GLB; every file has a license entry; a model-missing state is demonstrable by renaming a file.

---

## Phase 13 — Rebuild the viewer (Three.js)

**Setup:** vendor a pinned Three.js build into `wwwroot/js/lib/` and load via import map. Use `WebGLRenderer` (not WebGPU) for compatibility. Import only what you use: `GLTFLoader`, `DRACOLoader` / `MeshoptDecoder`, `KTX2Loader`, `OrbitControls`, `CSS2DRenderer`, and optionally `three-mesh-bvh` if picking on dense meshes is slow.

**Look (what makes it resemble the reference):**
- `MeshPhysicalMaterial` with **clearcoat** (wet, glossy organ surface), roughness maps, and normal maps; slight sheen for muscle.
- **Image-based lighting:** an HDR environment (`RoomEnvironment` for a free start, or a studio HDRI you are licensed to use) for soft reflections.
- Soft key light + cool rim light, ACES filmic tone mapping, correct sRGB output, soft contact shadow under the organ.
- The **stage:** a circular soft-gradient disc, a thin cyan orbit ring that rotates slowly, and a gentle idle rotation that stops on interaction.
- **Hotspots:** pulsing dots as CSS2D elements anchored to structures; clicking opens a floating detail card (like the reference).
- **Depth:** subtle fog and vignette so the organ feels lit, not pasted.

**Physiology-driven visuals (this is what makes it a simulator, not a picture):**
- Heart beats at the live HR (scale/vertex animation or a pre-baked animation clip with adjustable playback speed).
- Lungs expand and contract at the live RR, with depth reflecting work of breathing.
- Hypoxemia tints lungs, lips, and nail beds toward blue/grey as SpO₂ drops, and recovers as oxygen is titrated.
- The correct organ loads per scenario via `primaryOrganSystem` in each scenario JSON (respiratory → lungs and airway, hypertensive crisis → heart and kidneys, dengue → liver and vasculature, etc.).

**Interaction:** orbit/zoom limits, hover outline, click-to-select, **Isolate / Hide / Focus**, exploded view slider, axial/sagittal/coronal clipping plane, label and quiz modes, keyboard-accessible structure tree (3D-free alternative), `prefers-reduced-motion` support.

**Robustness:** loading skeleton with progress, WebGL context-loss recovery, dispose all geometries/materials/textures on navigation, `ResizeObserver`, quality tiers (high / medium / low: pixel ratio, shadows, texture size) chosen from device capability.

**Acceptance:** lungs on the COPD case at hero size; SpO₂ change visibly changes the tint; HR and RR animate; isolate and explode work on at least the heart; stable 60 fps on a mid-range laptop and ≥30 fps on a mid-range Android phone (test on a real device).

---

## Phase 14 — Patient, hands, and equipment (restore the first-person idea)

1. **Patient figure:** a layered illustrated bust or full-body (SVG/PNG layers or a low-poly 3D model) lying at 30–45° (High-Fowler's), driven by state: lip/nail cyanosis, diaphoresis, accessory-muscle use, chest-rise rate, posture, and facial distress. Use **a range of skin tones**, and show how cyanosis/jaundice/pallor appear on darker skin.
2. **Virtual hands HUD:** two hand slots at the bottom (left = diagnostic tool, right = intervention device), updated when the student equips an item.
3. **Equipment tray:** real artwork (original or CC0/CC-BY, no branding) for stethoscope, pulse oximeter, nasal cannula, NRB mask, Venturi mask, BP cuff, IV set, thermometer; drag-to-apply or click-to-equip then click the target body region.
4. **Auscultation map:** tappable lung fields (anterior and posterior) and cardiac areas; plays a sound per finding. Only ship sounds with a confirmed license (record your own with faculty if needed).
5. Interventions show consequences on the patient figure and in the vitals, not only in the log.

**Acceptance:** equipping the stethoscope changes the left hand; applying an NRB visibly changes the patient and starts a vitals response; every action appears in the event log.

---

## Phase 15 — Redesign the Simulation page (match reference 1 + 2)

**Layout (desktop):**
- **Left (≈60%):** 3D stage with title "General indicators of the *Lungs*" (organ per scenario), hotspots, zoom controls. Show the height ruler **only** in whole-body mode.
- **Top row:** four waveform cards (ECG, Resp, SpO₂, IBP) with continuous sweep traces drawn on canvas at fixed sample rate, aligned color-coding, and values bound to live vitals.
- **Right rail:** dark-green patient summary card (name, age, bed, chief complaint, key flags), then tabs (SBAR, Interview, Exam, Orders, Differentials) that **scroll or wrap** instead of clipping, then the event log.
- **Below stage:** "Organ status" list with live percentages (oxygenation, perfusion, etc.) and a small body silhouette highlighting the selected organ; "Condition cards" for CXR, ABG, ECG strip, each opening the finding.
- **Bottom:** hands HUD + equipment tray (Phase 14).

**Mobile:** stage on top, vitals in a horizontal scroller, panels as bottom sheets.

**Acceptance:** side-by-side screenshot review against both reference images by you; no clipped tabs; all numbers consistent across cards.

---

## Phase 16 — App-wide polish

- Replace emoji icons with one icon set (Lucide or Heroicons, MIT).
- **Case thumbnails:** a small organ render or illustration on each case card (use the Route D renders).
- Typography floor (11–12 px labels, 14 px body), consistent 8-px spacing scale, card elevation tokens, and focus rings.
- Skeleton loaders, empty states, and error states on every page.
- Make the dashboard coach card cleaner: keep "Rule Engine Active" labeling, and show "Sample data" until real tracking exists.
- Contrast check (WCAG 2.2 AA) for light theme, especially small gray mono labels on pale cards.

**Acceptance:** Lighthouse accessibility ≥ 90 on every page; no raw enum text; every case card has an image.

---

## Phase 17 — Clinical content verification

1. Create `docs/CLINICAL_REVIEW.md` with a checklist per case: objectives, vitals ranges, interventions and their effects, targets (including the COPD oxygen target above), medication doses, rationales, and references.
2. Add `reviewedBy`, `reviewedOn`, and `sources[]` fields to every scenario and every anatomy/glossary entry. The "Faculty Verified" badge appears only if all three exist.
3. Show "Draft content" on anything unreviewed (already done for the pediatric asthma case; extend it).
4. Keep PNLE questions original and faculty-reviewed. Do not scrape review materials.

**Acceptance:** zero cases show "Faculty Verified" without a named reviewer and date.

---

## Phase 18 — Quality, performance, offline

- Tests: physiology bands, scoring rubric, spaced-repetition scheduling, scenario JSON schema validation in CI, Playwright smoke test for the 3D page (canvas renders, no console errors).
- Service worker precaches the app shell and lazy-caches models after first view; version the cache.
- Replace the Tailwind CDN with a built stylesheet for production.
- Test on a real mid-range Android phone over throttled 4G; record load times and FPS in the README.
- Add a "Low-data mode" toggle that uses the pre-rendered hero images instead of loading GLBs.

**Acceptance:** works offline after first load of a system; first interactive < 3 s on the test phone (shell only).

---

## 4. What I need from you to refine this plan

1. Results of the 2-minute check (does `anatomyViewer.js` use Three.js at all?).
2. Screenshots of Anatomy Explorer, Results, Progress, Challenges, PNLE Practice, Review Deck.
3. Which route in Phase 12 you want, and your budget (free only, or willing to buy or commission models).
4. Whether the app might ever be sold or used commercially (this decides whether ShareAlike and NC licenses are acceptable).

---

## 5. Paste-ready prompt for Gemini (Phase 11 first, then continue)

```
You are continuing the ClinSim project (Blazor WASM, net10.0, Tailwind, Three.js). Phases 0–10 are done, but the 3D viewer is a placeholder and the UI does not match the reference images. Follow the attached ClinSim_Improvement_Plan.md, Phases 11–18, strictly in order.

Hard rules:
- Never fake 3D content with primitives, SVG, or CSS shapes. If a GLB is missing, render an explicit "Model not installed: <expected path>" state. You cannot create binary assets; tell me exactly which files I must supply and where to put them.
- Do not change clinical values. If a value looks wrong (e.g., COPD oxygen target), add a TODO and set reviewStatus: draft; do not silently edit.
- Keep the app runnable after every step. Small commits using Conventional Commits.

Start with Phase 11 only. First, inspect index.html and js/anatomyViewer.js and report exactly how the current viewer renders the heart (library used, geometry source). Then do the Phase 11 tasks, show the diff summary, how to run tests, and stop. Ask me the 4 open questions in section 4 before starting Phase 12.
```
