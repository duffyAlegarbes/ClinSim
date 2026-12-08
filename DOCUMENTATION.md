# ClinSim — Developer Documentation

Blazor WebAssembly clinical simulator for Philippine BSN students. Educational use only.

## Stack
- **Framework:** .NET 10 (`net10.0`), Blazor WebAssembly (`Microsoft.AspNetCore.Components.WebAssembly` 10.0.x).
- **Styling:** Tailwind CSS (CDN, configured inline in `wwwroot/index.html`) plus `wwwroot/css/app.css`.
- **3D:** Three.js via `wwwroot/js/anatomyViewer.js` (to be rebuilt in Phase 13).
- **Storage:** IndexedDB through `wwwroot/js/storageInterop.js` and `Services/OfflineStorageService.cs`. Offline caching via `wwwroot/service-worker.js`.

## Commands
| Task | Command |
|---|---|
| Run with hot reload | `dotnet watch` |
| Build | `dotnet build` |
| Test | `dotnet test` (runs `tests/ClinSim.Tests` through `ClinSim.slnx`) |

## Folders
| Path | Contents |
|---|---|
| `Pages/` | Routable pages (Dashboard, Scenarios, Briefing, Simulation, Results, AnatomyExplorer, PnlePractice, ReviewDeck, Progress, GamifiedHub, Credits) |
| `Components/` | Reusable UI (waveforms, patient panel, event log, coach, AI drawer, `SampleDataBadge`) |
| `Layout/` | `MainLayout.razor` (top navigation) |
| `Models/` | Domain models and enums; `EnumDisplay.cs` gives UI labels for enums |
| `Services/` | Physiology engine, scenario provider, learner model, spaced repetition, storage, AI companion |
| `wwwroot/data/scenarios/` | One JSON file per clinical case (listed in `ScenarioProvider` and `service-worker.js`) |
| `wwwroot/data/anatomy/manifest.json` | Anatomy structure catalogue (`AnatomyCatalogService`) |
| `wwwroot/data/glossary.json` | Glossary used by the AI companion |
| `wwwroot/js/` | JS interop modules |
| `docs/` | Improvement plan, assets/viewer plan, Claude Code runbook |
| `tests/ClinSim.Tests/` | xUnit + bUnit tests: physiology engine, scoring, SM-2, scenario JSON, components. Excluded from the app's compile globs in `ClinSim.csproj`. Skipped tests document known bugs and give the reason. |

### Testing notes
- `PhysiologyEngine.Tick()` is `internal` (visible to the test assembly). Tests call it directly instead of waiting on the 1 Hz timer.
- Scenario tests read the real files in `wwwroot/data/scenarios/`, which are copied to the test output. A new scenario file must also be added to `ScenarioProvider.ScenarioFiles`, or a test fails.

## Light theme tokens
Defined in `tailwind.config` in `wwwroot/index.html`.

| Token | Value | Use |
|---|---|---|
| `studio-bg` | `#F8FAFC` | Page background |
| `studio-surface` | `#FFFFFF` | Cards |
| `studio-border` | `#E8EDF2` | Card and divider borders |
| `studio-dark` | `#0F172A` | Primary text |
| `studio-muted` | `#64748B` | Secondary text |
| `studio-blue` | `#1E60F2` | Primary accent, active states |
| `studio-cyan` | `#00C2CB` | Rim / highlight accent |
| `studio-orbit` | `#38BDF8` | 3D stage orbit ring |
| `shadow-soft` / `shadow-floating` | — | Card / raised element shadows |

Fonts: Plus Jakarta Sans (UI), JetBrains Mono (data, labels).

## UI conventions
- Minimum label size is **11px** (`text-[11px]`); do not use smaller text.
- Show enums with `value.ToDisplayName()`, never the raw enum name.
- Demo or seeded learner statistics must carry `<SampleDataBadge />`.
- On-screen vitals come from `PhysiologyEngine.CurrentVitals`, never hard-coded.
- The "Simulation" nav item routes to `/simulation`.
