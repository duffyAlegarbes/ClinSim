# ClinSim
Blazor WASM (net10.0) clinical simulator for Philippine nursing students. Educational use only.

## Rules
- Follow docs/ClinSim_Improvement_Plan.md and docs/ClinSim_Free_Assets_and_Viewer_Plan.md, one phase at a time.
- Never draw organs from primitives or SVG. If a .glb is missing, show "Model not installed: <path>".
- Do not change clinical values. Flag concerns with a TODO and set reviewStatus: draft.
- Keep the app buildable after every step. Run `dotnet build` and tests before finishing.
- Use Conventional Commits. Do not read or edit binary files (.glb, .hdr, images).
- Every asset needs an entry in Data/assets.json (source, license, author) and in Credits.razor.