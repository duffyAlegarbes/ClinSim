# ClinSim — Claude Code Runbook

How to have Claude Code (VS Code extension) carry out `ClinSim_Improvement_Plan.md` and `ClinSim_Free_Assets_and_Viewer_Plan.md`, one session at a time.

---

## 0. One-time setup (10 minutes)

1. In your repo, create a `docs/` folder and copy in:
   - `docs/ClinSim_Improvement_Plan.md`
   - `docs/ClinSim_Free_Assets_and_Viewer_Plan.md` (this one **replaces Phases 12–13** of the improvement plan)
   - `docs/ClinSim_Claude_Code_Runbook.md` (this file)
2. Create `CLAUDE.md` at the repo root (text in §5 below).
3. Commit everything: `git add -A && git commit -m "docs: add improvement plans and runbook"`.
4. Make sure `dotnet build` passes before you start. If it doesn't, the first session is "make it build".

---

## 1. The ritual for every session

Do this for each phase. It keeps your Pro usage low and stops the project from drifting.

1. **New branch:** `git checkout -b phase-11` (one branch per phase).
2. **New session:** start a fresh Claude Code session (or `/clear`) for each phase. Old conversation history costs usage and confuses later phases.
3. **Plan mode first:** switch the mode indicator to **Plan** (or type `/plan`), paste the phase prompt from §3. Read the plan, comment on anything wrong, then approve.
4. **Manual mode for edits:** review the diffs it proposes. Use **Accept edits** only for low-risk phases (docs, renames).
5. **Verify yourself:** run `dotnet watch`, look at the page in the browser. If something looks off, **paste a screenshot** into the chat (images are supported) and describe what's wrong.
6. **Finish:** ask it to run `dotnet build` and `dotnet test`, summarize, and commit. Then merge: `git checkout main && git merge phase-11`.
7. **Check usage:** `/usage`. Pro has a 5-hour session limit and a weekly limit shared with the Claude app. If you're close, stop at a commit and continue later.

**If it goes wrong:** hover the message to rewind with a checkpoint, or `git checkout .` / `git reset --hard` to throw away uncommitted work.

---

## 2. Order of work

| # | Session | Who | Notes |
|---|---|---|---|
| S0 | Onboarding and audit | Claude | No code changes; it reads the repo and reports |
| S1 | Phase 11a: cleanup | Claude | Folder moves, enum labels, IBP bug, nav name |
| S2 | Phase 11b: tests | Claude | New test project + first tests |
| S3 | Phase 12: assets | **You + Claude** | Claude can fetch GitHub repos and run the optimizer; you handle Sketchfab/NIH downloads and license checks |
| S4 | Phase 13a: viewer core | Claude | Modern Three.js, loader, lifecycle, model-missing state |
| S5 | Phase 13b: look + physiology | Claude | Lighting, materials, heartbeat, breathing, cyanosis tint |
| S6 | Phase 13c: interaction | Claude | Select, isolate, explode, clip, hotspots, structure tree |
| S7 | Waveforms | Claude | Rewrite monitor traces driven by live vitals |
| S8 | Phase 14: patient, hands, equipment | Claude (+ art) | |
| S9 | Phase 15: Simulation page layout | Claude | Match the references |
| S10 | Phase 16: app-wide polish | Claude | Icons, thumbnails, type scale, states |
| S11 | Phase 17: clinical review fields | Claude + **faculty** | You get a reviewer to check the cases |
| S12 | Phase 18: performance, offline, final QA | Claude | |

Expect each session to take 30–90 minutes of your time. Split a session if it runs long.

---

## 3. Prompts to paste (one per session)

### S0 — Onboarding and audit (no edits)
```
Read CLAUDE.md, docs/ClinSim_Improvement_Plan.md and docs/ClinSim_Free_Assets_and_Viewer_Plan.md. Then explore the repo.

Do not edit anything. Report:
1. The actual target framework, project structure, and how pages, services and JS interop are wired.
2. How the Simulation page renders the heart (HeartStagePlaceholder?) and how the 3D Anatomy page uses js/anatomyViewer.js.
3. Which findings in the plans are confirmed, which are wrong, and anything important the plans missed.
4. Whether `dotnet build` passes.
5. A short list of risks for the next phases.
Keep it under one screen.
```

### S1 — Phase 11a: cleanup
```
Implement Phase 11 of docs/ClinSim_Improvement_Plan.md, excluding the test project (that is the next session):
- Move wwwroot/data/scenarios/anatomy/manifest.json to wwwroot/data/anatomy/manifest.json and update all references.
- Rename pulmonary-tubercolosis.json to pulmonary-tuberculosis.json and update references.
- Add display names for enums (ClinicalAssessment -> "Clinical Assessment", etc.) everywhere they are shown.
- Fix the IBP card header so it binds to the live vitals (it shows 120/80 while the value shows 150/95).
- Rename the "Analysis" nav item to "Simulation" (keep the route working).
- Fix the clipped "Differentials" tab (wrap or scroll).
- Label demo learner statistics as "Sample data".
- Set a minimum font size of 11px for labels.
- Update DOCUMENTATION.md (net10.0, light theme tokens, folders).
Run dotnet build, then summarize changed files and commit with Conventional Commits.
```

### S2 — Phase 11b: tests
```
Create a ClinSim.Tests project (xUnit + bUnit) and add it to the solution.
Write tests for:
- The physiology engine: applying oxygen devices changes SpO2 in the expected direction over ticks; vitals stay within physiological bounds.
- The scoring service: a known event log produces the expected score and categories.
- The spaced-repetition scheduler: intervals and ease change as expected for each grade.
- Scenario JSON: every file in wwwroot/data/scenarios loads and has required fields.
Do not change clinical values to make tests pass; if a test reveals a likely clinical or logic bug, report it instead.
Run dotnet test, summarize, commit.
```

### S3 — Phase 12: assets (you + Claude)
**Before this session (you, in a browser):**
1. Open the repos in §2A of the assets plan. Confirm each has a `models/` folder, check the file sizes, read `LICENSE`/`NOTICE`, and pick one (`nqwrc/3d-anatomy` is the most complete).
2. NIH 3D: download the heart, lungs and brain `.glb` files (entries listed in §2B). Put them in a folder like `C:\clinsim-assets\nih\`.
3. Sketchfab (free login): download "Realistic Human Lungs" (and the heart if it has textures) as glTF. Put them in `C:\clinsim-assets\sketchfab\`.
4. Poly Haven: download one soft studio HDRI at 1K as `.hdr`.

**Then paste:**
```
Implement Phase 12 per docs/ClinSim_Free_Assets_and_Viewer_Plan.md sections 2, 3 and 7.

1. Clone <REPO URL I CHOSE> into a temporary folder OUTSIDE the project (sparse checkout of the models folder only if possible) and copy the GLBs into wwwroot/models/zanatomy/. Copy its license and notice files to wwwroot/models/zanatomy/.
2. Take my downloads from <MY ASSET FOLDER> and place them in wwwroot/models/{nih,sketchfab}/ and wwwroot/hdri/.
3. Install @gltf-transform/cli via npx (no global install) and optimize the NIH and Sketchfab models: dedupe, prune, resize textures to 1024 (2048 for one hero), meshopt or Draco compression. Keep originals outside wwwroot.
4. Write a small Node script (tools/inspect-glb.mjs) that prints each GLB's node names, mesh count, triangle count and file size. Run it and save the output to docs/model-inventory.md.
5. Create Data/assets.json entries (source, url, license, author, retrievedOn, modified) for every file, ATTRIBUTION.md, and make Credits.razor render from assets.json.
6. Report the total size of wwwroot/models and anything over the size targets.
Never open or edit binary files directly; use the scripts. Commit when done.
```

### S4 — Phase 13a: viewer core
```
Implement the viewer core per docs/ClinSim_Free_Assets_and_Viewer_Plan.md sections 1 and 4 (rendering setup and lifecycle only; materials and physiology are the next session).
- Remove the r128 CDN scripts. Add an import map for a recent pinned Three.js release (tell me the version and why). Vendor the files into wwwroot/js/lib/ so it works offline.
- Rewrite js/anatomyViewer.js as an ES module with a ViewerInstance class: init(container, options), loadModel(url), dispose(); ResizeObserver; one render loop; pause when hidden or off-screen; WebGL context-loss recovery; quality tiers.
- GLTFLoader + DRACOLoader + MeshoptDecoder (+ KTX2Loader if needed); vendor the decoders.
- Load the viewer with dynamic import only on pages that need it. Use IJSObjectReference from Blazor and dispose it on navigation.
- Delete buildHeartModel and HeartStagePlaceholder. If a model is missing, show "Model not installed: <path>".
- Use docs/model-inventory.md for node names.
- Use the same viewer on both the 3D Anatomy page and the Simulation page. The Simulation page loads the organ(s) named by the scenario (add a primaryOrganSystem field; the respiratory case shows lungs + heart).
Run dotnet build, describe how to verify, commit.
```

### S5 — Phase 13b: look and physiology
```
Implement the rendering look and physiology hooks per section 4 of docs/ClinSim_Free_Assets_and_Viewer_Plan.md:
- sRGB output, ACES filmic tone mapping, PMREM environment from wwwroot/hdri (fallback RoomEnvironment), soft key + cyan rim light, contact shadow, the circular stage with a slowly rotating orbit ring, gentle idle rotation that stops on interaction.
- MeshPhysicalMaterial tissue presets from the table, applied by node-name mapping (put the mapping in wwwroot/data/anatomy/materials.json, not in code). Keep textured models' own textures.
- setPhysiology({hr, rr, spo2, effort}) called from the physiology engine tick: heart pulse at HR, lung expansion at RR scaled by effort, hypoxemia tint as SpO2 falls. Respect prefers-reduced-motion.
I will compare against the two reference images in docs/ (I will add them as reference-1.jpg and reference-2.jpg). Commit when done.
```
(Add your two reference images to `docs/` before this session.)

### S6 — Phase 13c: interaction
```
Implement viewer interaction per section 4 of docs/ClinSim_Free_Assets_and_Viewer_Plan.md:
- Hover outline; select on pointerup only if the pointer moved less than 4px.
- Clone a mesh's material before highlighting it; restore the shared material afterwards.
- Isolate / hide / focus (camera frames the selection).
- Exploded view computed from bounding-box centers relative to the parent.
- Clipping plane with axis choice (axial, sagittal, coronal) and a slider.
- CSS2D hotspots defined in data (not code), each opening the existing detail card.
- A keyboard-accessible structure tree that mirrors the 3D selection, with search.
Add Playwright or bUnit checks where practical. Commit when done.
```

### S7 — Waveforms
```
Rewrite the monitor waveforms per section 5 of docs/ClinSim_Free_Assets_and_Viewer_Plan.md:
- Move the code out of index.html into js/waveforms.js (ES module).
- Time-based sweep, independent of screen refresh rate, with an erase gap ahead of the cursor.
- Synthesize ECG (Gaussian P-QRS-T, interval 60/HR), respiration (RR), SpO2 pleth (HR) and arterial pressure (SBP/DBP/HR).
- setVitals({hr, rr, spo2, sbp, dbp}) is called from the physiology engine; the canvas never owns numbers.
- One manager owns the animation loop, resize and dispose.
Make the traces fill their cards like a real monitor. Commit when done.
```

### S8 — Phase 14: patient, hands, equipment
```
Implement Phase 14 of docs/ClinSim_Improvement_Plan.md.
For artwork: use original SVG illustration you write yourself (layered, state-driven), or CC0/CC-BY assets I provide; never use branded equipment. Include a range of skin tones and show cyanosis appropriately on darker skin (lips, nail beds, mucosa).
Every action must update the event log and the vitals. Commit when done.
```

### S9 — Phase 15: Simulation page layout
```
Implement Phase 15 of docs/ClinSim_Improvement_Plan.md. Use docs/reference-1.jpg and docs/reference-2.jpg as the visual target and follow the anti-"AI slop" rules in section 6 of docs/ClinSim_Free_Assets_and_Viewer_Plan.md.
Remove the height ruler unless whole-body mode is active. Make the page title follow the scenario's organ ("General indicators of the Lungs").
Do desktop first, then mobile (stage on top, vitals in a horizontal scroller, panels as bottom sheets). Commit when done.
```

### S10 — Phase 16: app-wide polish
```
Implement Phase 16 of docs/ClinSim_Improvement_Plan.md across every page:
- Replace all emoji icons with Lucide (vendored SVGs, MIT).
- Generate organ thumbnails for case cards by rendering the viewer offscreen to WebP once (tools/render-thumbnails), not at runtime.
- Apply one type scale, spacing scale and radius scale; loading, empty and error states everywhere.
- Make the dashboard lead with one hero (active case + organ render), not the coach block.
Show before/after notes per page. Commit when done.
```

### S11 — Phase 17: clinical review
```
Implement Phase 17 of docs/ClinSim_Improvement_Plan.md:
- Add reviewedBy, reviewedOn and sources[] to every scenario, glossary and anatomy entry.
- Show "Faculty Verified" only when reviewedBy and reviewedOn exist; otherwise show "Draft content".
- Generate docs/CLINICAL_REVIEW.md: one checklist per case listing every vital target, oxygen device and flow, medication and dose, and rationale, for a faculty reviewer to sign off.
- Flag (do not change) values that conflict with common guidance, e.g. the COPD oxygen target. List them at the top of the checklist.
Commit when done.
```
Then **you** take `docs/CLINICAL_REVIEW.md` to a clinical instructor and enter their corrections.

### S12 — Phase 18: performance, offline, final QA
```
Implement Phase 18 of docs/ClinSim_Improvement_Plan.md:
- Replace the Tailwind CDN with a built stylesheet (Tailwind CLI via npx), purge unused classes.
- Service worker: precache the shell, lazily cache models and HDRI after first use, versioned cache.
- Low-data mode toggle that uses pre-rendered hero images instead of loading GLBs.
- Playwright smoke tests: every route loads with no console errors; the viewer canvas renders.
- Lighthouse pass for accessibility and performance; fix what you can and list the rest.
- Final README with setup, credits and known limitations.
Commit when done.
```

---

## 4. Tips that save usage and avoid bad output

- **Reference files with `@`** (e.g., `@Pages/Simulation.razor`) instead of letting it search the whole repo.
- **Keep binary files out of context.** The `CLAUDE.md` rule covers this; also consider adding `wwwroot/models/` to `.claudeignore`-style exclusions if your setup supports it, or just never `@` them.
- **One phase, one session.** If a session gets long, ask it to "write a handoff note to docs/HANDOFF.md", then `/clear` and start the next session with "Read docs/HANDOFF.md and continue."
- **Screenshots beat words** for visual issues. Paste the screenshot plus the reference image and say what differs.
- **Ask "what did you not do?"** at the end of each session. It surfaces skipped items.
- **Don't let it "simplify" by deleting features.** If a diff removes more than it adds, ask why before accepting.

---

## 5. CLAUDE.md (put at repo root)

```md
# ClinSim
Blazor WASM (net10.0) clinical simulator for Philippine nursing students. Educational use only; a school subject requirement.

## Source of truth
- docs/ClinSim_Improvement_Plan.md (Phases 11–18)
- docs/ClinSim_Free_Assets_and_Viewer_Plan.md (replaces Phases 12–13; assets, viewer, waveforms, design rules)
- docs/ClinSim_Claude_Code_Runbook.md (session order)
Work on one phase at a time. Do not start the next phase unless asked.

## Hard rules
- Never draw organs from primitives, SVG or CSS shapes. If a .glb is missing, show "Model not installed: <path>".
- Do not change clinical values. Flag concerns with a TODO and set reviewStatus: draft.
- Never read, open or edit binary files (.glb, .hdr, images); use scripts in tools/.
- Every asset needs an entry in Data/assets.json and must appear on the Credits page.
- No emoji icons; use Lucide SVGs.
- Numbers on screen come from the physiology engine, never hard-coded.
- Keep the app buildable after every step. Run `dotnet build` (and `dotnet test` once tests exist) before finishing.
- Conventional Commits, small commits.

## Commands
- Run: `dotnet watch`
- Build: `dotnet build`
- Test: `dotnet test`
```
