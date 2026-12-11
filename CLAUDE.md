# ClinSim
Blazor WASM (net10.0) clinical simulator for Philippine nursing students. Educational use only; a school subject requirement.

## Source of truth
- docs/ClinSim_Improvement_Plan.md (Phases 11–18)
- docs/ClinSim_Free_Assets_and_Viewer_Plan.md (replaces Phases 12–13; assets, viewer, waveforms, design rules)
- docs/ClinSim_Claude_Code_Runbook.md (session order)
- docs/ClinSim_Batch2_Plan.md (Batch 2, Phases 19–27; follows the completed runbook)
Work on one phase at a time. Do not start the next phase unless asked.

## Hard rules
- Never draw organs from primitives, SVG or CSS shapes. If a .glb is missing, show "Model not installed: <path>".
- Do not change clinical values. Flag concerns with a TODO and set reviewStatus: draft.
- Never read, open or edit binary files (.glb, .hdr, images); use scripts in tools/.
- Every asset needs an entry in wwwroot/data/assets.json (source, license, author) and must appear on the Credits page.
- No emoji icons; use Lucide SVGs.
- Numbers on screen come from the physiology engine, never hard-coded.
- Keep the app buildable after every step. Run `dotnet build` (and `dotnet test` once tests exist) before finishing.
- Conventional Commits, small commits.

## Commands
- Run: `dotnet watch`
- Build: `dotnet build`
- Test: `dotnet test`
