# ClinSim Batch 2: Panel Critique and Improvement Plan (Phases 19–27)

Date: 2026-12-11. Batch 1 (Phases 11–18, runbook S0–S12) is complete; this plan follows it.

---

## Part A. Panel critique

This is written as a Clinical Instructor and CHED evaluation panel for an allied-health program would review the app. It is based on the repository as of commit `ebb7222`, after Phases 15–18.

### A1. What the panel would credit

- **Local relevance.**
  - Dengue with warning signs, leptospirosis after flooding, pulmonary TB, postpartum hemorrhage and hypoglycemia match the Philippine disease burden and the cases students meet in RLE.
  - Patients have Filipino names and ward settings.
- **Live physiology.** Vitals change over time and respond to oxygen therapy. The monitor, waveforms and the 3D patient's signs (work of breathing, cyanosis) all come from the same engine.
- **Visual fidelity.** There is a 3D bedside with a real patient model, equipment placed on the body, and five skin tones.
- **Attribution discipline.** Every asset has a source, a licence and a credit.
- **Honest review status.** Phase 17 added `reviewedBy`, `reviewedOn` and `sources`. Every case is now `draft`, and "Faculty Verified" appears only with a named reviewer.
- **Accessibility.** Lighthouse accessibility is 97–100 on every route.
- **Offline-first design.** This suits students with unreliable data connections.

### A2. Findings

Severity:
- **Major:** the panel would not accept the work without a fix.
- **Moderate:** must be addressed before defense.
- **Minor:** polish.

#### Curriculum alignment (CMO No. 15, s. 2017)

| # | Severity | Finding |
|---|---|---|
| C1 | Major | **The "CHED CMO No. 15 s. 2017 Aligned" header badge is unsubstantiated.** The repository has no mapping matrix from cases and objectives to the BSN program outcomes or to the 11 Key Areas of Responsibility. A panel will ask for the matrix. Without it, the badge reads as a marketing claim. |
| C2 | Major | **The PNLE practice is tagged with NCLEX client-needs categories** ("Physiological Integrity", "Safe & Quality Care"). The PNLE is organised by PRC's Nursing Practice I–V test areas. Items should be tagged by NP area and by competency, against PRC's current table of specifications (verify the current version). |
| C3 | Moderate | **Objectives are not measurable as written.** For example, the CAP case says "Recognize physical signs of consolidation", but the student has no way to show that recognition, and nothing measures it. Each objective needs an observable action and a criterion. |
| C4 | Moderate | **The nursing process is not visible.** There is no assessment → diagnosis (NANDA-I label) → planning → implementation → evaluation flow, no nursing care plan output, and no FDAR/DAR charting. These are core RLE deliverables. |

#### Simulation pedagogy (INACSL Healthcare Simulation Standards of Best Practice)

| # | Severity | Finding |
|---|---|---|
| S1 | Major | **Cases have no scenario design.** None of the 10 case files has a `steps` list. Every case runs the same oxygen-centred engine. The CAP case's own objectives cannot be performed: CURB-65, cultures before antibiotics, and antibiotics within 4 hours. The dengue case cannot be managed with fluids, and the hypoglycemia case cannot be treated with glucose. |
| S2 | Major | **There is no structured debriefing.** Debriefing is where most simulation learning happens. The results page shows a score and feedback text. It has no reflective debrief such as PEARLS (reactions, description, analysis, summary) or the GAS model. |
| S3 | Moderate | **Prebriefing is thin.** The Briefing page exists. INACSL prebriefing also expects a fiction contract, psychological safety, orientation to the equipment and environment, and stated objectives with time limits. |
| S4 | Moderate | **No facilitator role.** No instructor can run, pause, inject an event, or observe a student live or afterwards. |

#### Assessment validity

| # | Severity | Finding |
|---|---|---|
| E1 | Major | **Scoring is deductive and not tied to a rubric.** The score starts at 100 and loses points. It does not map to objectives or to a validated instrument such as the Lasater Clinical Judgment Rubric (noticing, interpreting, responding, reflecting) or the Creighton Competency Evaluation Instrument. Without that mapping, a grade cannot be defended. |
| E2 | Major | **The item bank is too small.** There are 5 PNLE questions and 4 flashcards, all hard-coded in C#. A review tool needs hundreds of items, each with a rationale, a reference and a reviewer. |
| E3 | Moderate | **No item analysis.** There is no difficulty index, discrimination index, or distractor analysis. A CI uses these to improve items. |
| E4 | Moderate | **No critical-action rule.** Patient safety errors should fail a scenario regardless of the total score. Examples: wrong patient identification, giving antibiotics before cultures when cultures are ordered, or insulin given to a hypoglycemic patient. |

#### Clinical accuracy and content governance

| # | Severity | Finding |
|---|---|---|
| G1 | Moderate | **No case has faculty sign-off yet.** The review fields and the Draft label are in place (Phase 17), but all 10 cases are draft. A panel will want at least the cases used in the defense signed off by a licensed nurse educator. (Clinical values are not changed by this plan.) |
| G2 | Moderate | **The physiology engine models only oxygen therapy.** Fluids, blood loss, glucose, blood-pressure medicines, temperature, consciousness (AVPU/GCS), urine output and pain are not modelled. Most cases depend on them. |
| G3 | Minor | **Fixed equipment lists.** Each case offers only a couple of items. Real wards present distractors, and choosing correctly is part of the skill. |

#### Usability and navigation

| # | Severity | Finding |
|---|---|---|
| U1 | Major | **No clear first step.** The header has 8 links (Overview, Simulation, Case Library, 3D Anatomy, PNLE Practice, Review Deck, Challenges, Progress) plus a Launch Sim button. A first-year student who opens the app does not know where to begin, and Simulation and Case Library overlap. |
| U2 | Moderate | **Fake identity.** "J. Doe, SN, BSN Level 3 #2401" is hard-coded in the header. A panel will read this as a demo, not a working system. |
| U3 | Moderate | **Clutter on the Simulation page.** Phase 15 matched the reference layout, which puts the organ stage, the bedside, four waveforms, the patient summary, organ status, condition cards, tabs, the coach and the event log on one page. A student does not know where to look first. |
| U4 | Moderate | **No complete body.** The seven Z-Anatomy system models (skeletal, muscular, nervous, visceral, lymphatic, joints, cardiovascular) are installed in `wwwroot/models/zanatomy/`, but nothing loads them. The app shows one organ stage at a time, and the structure catalogue (`manifest.json`) describes only 6 cardiovascular parts. |

#### Platform, data and ethics

| # | Severity | Finding |
|---|---|---|
| P1 | Major | **No accounts, classes or instructor role.** Everything lives in the browser's localStorage, on one device. An instructor cannot assign, collect or grade work. |
| P2 | Major (once accounts exist) | **Data Privacy Act of 2012 (RA 10173).** Student records are personal data. The app needs a privacy notice, consent, the minimum necessary fields, a retention period and a named data protection contact. Cases must stay fictional: no real patient data. |
| P3 | Moderate | **Non-commercial licence.** The Z-Anatomy models in use are CC BY-NC-SA 4.0 (non-commercial). That is fine for a school requirement. It would block a commercial platform (see Part C, Licensing). |

### A3. Panel verdict

The app is a strong visual prototype. It is not yet an instructional system. To pass a CHED-style review, it needs to show these four things:
1. A curriculum mapping that can be traced from each case to the program outcomes.
2. Cases with designed, assessable actions and a validated rubric.
3. Debriefing.
4. A faculty workflow to author, review, assign and grade.

Batch 2 targets exactly these.

---

## Part B. Batch 2 goals

1. **A simulator that teaches.**
   - A complete body.
   - Cases with real decisions and consequences.
   - Physiology beyond oxygen.
   - Rubric scoring and debriefing.
2. **No confusion on first open.** One obvious next step, four navigation items, and less on screen at once.
3. **Student-made flashcards** in the Review Deck.
4. **An instructor side**, modelled on how a class platform such as CodeChum or GradeChum works (classes, join codes, assignments, auto-grading, gradebook). It uses ClinSim's own design, not a copy of those products. From it, instructors:
   - author cases, review decks and quizzes;
   - assign them to classes;
   - grade, and see analytics.
5. **More open assets**, plus our own Blender-made equipment where nothing free exists.

---

## Part C. Phases

Order: the student-side simulator comes first and works with no server. The platform phases come after it. Every phase keeps the app buildable and tested, and the CLAUDE.md hard rules still apply.

### Phase 19: App shell and navigation (no backend)

- **Role-based home.**
  - A student opening the app sees one primary button: **Continue**, or **Start your first case** on first visit. Below it:
    - "Assigned to you" (empty until Phase 25);
    - "Due for review" (a card count);
    - recent results.
  - A first-run guide of three short steps, dismissible and never shown again: what a case is, how to act on the patient, and where review lives.
- **Four navigation items:**
  - **Home**.
  - **Learn**: the 3D body and glossary.
  - **Practice**: the case library. A case opens Briefing → Simulation → Debrief.
  - **Review**: flashcards, PNLE quiz and challenges. "Challenges" becomes a tab here.
  - Progress moves to a profile menu. "Simulation" is no longer a menu item: you reach it only through a case, so a student is always in a case.
- **Simulation page focus.**
  - One stage with a mode switch: **Bedside** (default), **Body**, **Monitor**.
  - The right rail has the tabs Assess, Act, Chart and Event log.
  - The coach is collapsed by default.
- **Remove the fake identity** and the alignment badge. The badge comes back as a link to the mapping matrix (Phase 26).
- **Acceptance:**
  - A new user reaches a running case in 2 clicks or fewer.
  - The header has 4 or fewer items.
  - Lighthouse accessibility stays at 97 or higher.
  - The smoke tests pass.

### Phase 20: Complete body

- **Use the installed Z-Anatomy system models** (`wwwroot/models/zanatomy/*.glb`, already credited). No download is needed. Build the structure catalogue from their node names (`extras.za_name`) with a script in `tools/`, instead of the hand-written 6 entries.
- **One body viewer with system layers.**
  - Skin (the MakeHuman patient) and the systems, each with toggles and opacity.
  - Search by structure name, then isolate it.
  - Region focus (head, thorax, abdomen, pelvis, limbs).
  - The existing isolate, explode, clip and part card tools carry over.
- **Case links.** A case opens the body at its organ. A structure's card lists the cases and flashcards that use it.
- ~~Licence option: rebuild from the CC BY-SA source.~~ Dropped: commercial use is not planned (Part F).
- **Acceptance:**
  - All 7 systems load.
  - Any structure can be found by name in 3 keystrokes or fewer.
  - Performance is profiled, with each system loaded on demand.

### Phase 21: Case engine v2 (the core simulator upgrade)

- **Case schema v2**, validated by a JSON Schema and tests:
  - **States**, for example "Baseline", "Worsening" and "Improving". Each state has vitals targets, findings and a time limit.
  - **Transitions** triggered by actions, time or vitals thresholds.
  - **Actions** from a shared catalogue: assess, intervene, give a medication (with the 10 rights check), communicate (ISBAR), and document. Some are distractors.
  - **Findings** revealed by assessment actions: auscultation, inspection, labs and ABG.
  - **Critical actions** that fail the case on a safety error.
  - **Objectives** linked to the actions that show them, and to rubric criteria.
- **Physiology engine v2.** The existing parameters are modelled with rates and effects. New parameters:
  - blood volume and loss;
  - fluid balance and urine output;
  - glucose;
  - temperature;
  - AVPU/GCS;
  - pain score.

  Interventions declare their effects in data, not in code. All values are taken from the existing case files. New values are marked `reviewStatus: draft` with a TODO for faculty.
- **Convert the 10 cases** to v2. Their current clinical values stay unchanged. Each new step and effect is draft until reviewed.
- **Auscultation with sound.**
  - Heart sounds come from CirCor DigiScope recordings (ODC-BY 1.0).
  - Lung sounds are synthesised with Web Audio (vesicular, bronchial, crackles, wheeze), driven by the engine. No openly licensed, redistributable lung-sound set was found (see Assets).
- **Rubric scoring.** The Lasater Clinical Judgment Rubric dimensions plus the critical-action rule. Scores are explained per objective.
- **Debrief page** (replaces Results): PEARLS phases, then the student's own reflection (free text), the timeline of actions against expected actions, and a "make a flashcard from this" button.
- **Acceptance:**
  - Every case has at least 3 states, at least one wrong-path consequence and one critical action.
  - Tests cover each transition.
  - The debrief shows each objective as met or not met, with evidence.

### Phase 22: Student flashcards (Review Deck)

- **Decks.** Students create, rename and delete their own decks. They add cards of three kinds:
  - **Basic** (front/back);
  - **Cloze** (`{{c1::...}}`);
  - **Multiple choice with rationale**.
- **Card links.** Optional tags, PNLE NP area, and a link to a body structure or a case.
- **Create cards from anywhere:** the debrief, a body part card, or a glossary term.
- **Spaced repetition.** It keeps the existing SM-2 scheduling, now per card across all decks, with a "Study all due" button.
- **Import and export** as CSV and as a ClinSim deck file (JSON) to share with classmates. This works offline and is stored locally until Phase 23 adds sync.
- **Instructor content separation.** The built-in sample cards become a read-only "Starter deck", clearly separate from instructor decks (Phase 24).
- **Acceptance:**
  - Create → study → reschedule works offline.
  - Export → import round-trips.
  - bUnit tests cover the editor.

### Phase 23: Platform backend, accounts and classes

**Decided: Supabase** (see Part F). The notes below compare it with the alternative that was considered: **ASP.NET Core Web API + EF Core + PostgreSQL**, hosted alongside the Blazor app.
- It is the same C# stack, so the code is defensible in a panel.
- The school can host it on a campus server, or for free with student cloud credits.
- The alternative is Supabase (hosted Postgres, auth and row-level security, with a free tier), which needs much less server code. Free projects pause when idle, and the data model is less visible to a panel.

**Roles:**
- **Student**: joins a class with a code.
- **Instructor**: creates classes and content.
- **Admin**: approves instructors and reviews content.

**Data:** users, classes, enrolments, content (cases, decks, quizzes) with versions, assignments, attempts, grades and review records.

**Sync:**
- The app stays local-first. Attempts made offline upload when back online.
- Results are signed by the server when graded, so a student cannot edit their score in the browser.

**RA 10173:**
- privacy notice and consent on sign-up;
- minimum fields (name, student number, school email);
- data export and delete requests;
- a retention policy;
- passwords hashed by the identity framework, never stored in plain text.

**Acceptance:**
- An instructor creates a class and a student joins it by code.
- The data survives a device change.
- Auth tests and a privacy notice page exist.

### Phase 24: Instructor authoring

**Case Builder.** A step-by-step form over the v2 schema:
1. patient and history;
2. states and vitals;
3. findings;
4. actions and effects;
5. objectives, rubric and critical actions.

It also has:
- **Validation:** missing effects, unreachable states and objectives without actions are reported.
- **Preview:** runs the case in the real simulator.
- **Duplicate:** starts a new case from a built-in one.

**Deck and Quiz Builder:**
- An item bank of MCQ (single and multiple answer), true/false, and cards.
- A rationale and a reference are required for every item.
- Tags: NP I–V area, competency, Key Area of Responsibility and difficulty.
- Import of Moodle GIFT/Aiken formats and CSV, so existing review materials the instructor owns can be loaded.

**Structure Notes Editor.** Instructors edit and add the study notes shown when a body part is clicked (`data/anatomy/manifest.json`):
- Fields: name, Latin (TA) name, Filipino name, description, function, PNLE pearl and sources.
- **Link to parts:** pick the parts of the whole-body model a note covers, by searching the structure catalogue or clicking in 3D. This replaces editing the rules in `tools/map-body-structures.mjs` by hand.
- **Starting point:** 34 draft notes already exist (added 2026-12-11, outside the numbered phases): the 6 heart notes plus 28 organs (lungs, airways, digestive organs, kidneys and urinary tract, endocrine glands, spleen, thymus, brain and spinal cord, male reproductive organs). They were drafted with AI assistance, are listed in `docs/CLINICAL_REVIEW.md`, and stay Draft until a reviewer publishes them.
- Instructors can add notes for any other structure (bones, muscles, vessels, nerves) the same way.
- **Acceptance:** an instructor corrects a draft note, links it to an extra part and publishes it, and the Learn page shows the change with the Faculty Verified badge, without touching JSON.

**Content status:** draft → in review → published. Publishing fills the Phase 17 fields (`reviewedBy`, `reviewedOn`, `sources`) from the reviewer's account, plus an optional licence number, so instructor-made content gets the same Faculty Verified rule as the built-in cases.

**Acceptance:**
- An instructor builds a 3-state case and a 20-item quiz without touching JSON.
- Both pass validation and run.

### Phase 25: Assignments, gradebook and analytics

**Assignments.** Content is assigned to a class with:
- open and close dates;
- a time limit;
- an attempt limit;
- question and option shuffling;
- a setting for when rationales are shown (after submit or after close).

**Auto-grading.** Quizzes and simulation rubrics are graded automatically. A **manual grading queue** handles the free-text debrief reflections and FDAR charting, with an instructor rubric and comments.

**Gradebook.** Rows are students and columns are assignments. It exports to CSV and Excel for the class record.

**Analytics:**
- per item: difficulty index, discrimination index, distractor counts;
- per case: the most-missed actions and the most common critical errors;
- per student: the mastery trend by NP area.

**Student side:** "Assigned to you" on Home, with due dates, status and released grades.

**Acceptance:**
- A full loop works: assign → attempt → auto-grade → manual grade → export.
- The item analysis is correct against a hand-computed sample.

### Phase 26: Documentation, debriefing depth and curriculum mapping

- **Charting.**
  - FDAR charting inside the case.
  - A nursing care plan builder (assessment cues, a NANDA-I label typed by the student, goals, interventions with rationales, evaluation), graded with an instructor rubric.
  - Note: NANDA-I's label list is copyrighted, so labels are typed free text or come from an instructor-entered list. We do not ship the NANDA-I list.
- **ISBAR handoff**, graded at the end of the case.
- **Curriculum mapping matrix** at `docs/CURRICULUM_MAP.md`, plus an in-app page: case → objectives → program outcomes and Key Areas of Responsibility → PNLE NP area. It is filled in with faculty input. The header badge links here only once it is complete.
- **Facilitator view** (stretch): watch a student's attempt timeline live or on replay, and inject an event such as "patient desaturates".
- **Acceptance:** every published case appears in the matrix, and a faculty reviewer signs off at least 3 cases.

### Phase 27: Assets, bedside finish and field testing

- **Bedside fixes:**
  - a bed with a raised backrest;
  - a ward room;
  - a wall oxygen outlet and flowmeter (unbranded);
  - an IV bag with drip chamber;
  - a venturi mask;
  - a glucometer;
  - a urine bag.
- **More patients:** a MakeHuman (CC0) pediatric patient for the asthma case and an older adult.
- **Performance:** the service worker, low-data mode and built stylesheet are done (Phase 18). Still open:
  - the real mid-range Android test the README lists as outstanding;
  - caching for the new body systems and the case and deck content from the server.
- **Field test:** one class section uses ClinSim for one case and one quiz; collect a usability survey (SUS) and the instructor's feedback.
- **Acceptance:** the shell is interactive in under 3 s on the test phone; the SUS score and the feedback are written up in the README.

---

## Part D. Assets

Every source below needs its licence re-checked at download, and every asset gets an `assets.json` entry and appears on the Credits page.

| Need | Source | Licence | Notes |
|---|---|---|---|
| Body systems | `github.com/nqwrc/3d-anatomy` (Z-Anatomy + BodyParts3D) | CC BY-NC-SA 4.0 | Installed and credited; used by the whole-body viewer since Phase 20. |
| Body with no NC restriction | `github.com/Z-Anatomy/Models-of-human-anatomy` (`.blend`, about 630 MB) | CC BY-SA 4.0 | Exported by our Blender script without the NC parts. |
| Extra organs (kidneys, large intestine, eye and others) | NIH 3D / HuBMAP CCF 3D Reference Object Library | CC BY 4.0 | GLB downloads, no account. |
| Heart sounds (normal, murmurs) | PhysioNet CirCor DigiScope | ODC-BY 1.0 | Pick short, clean clips. Cite the dataset and the paper. |
| Lung sounds | None suitable found. ICBHI 2017 is "free for research" with no redistribution licence, so it is excluded. Update 2026-12-16: Fraiwan et al., "A dataset of lung sounds recorded from the chest wall using an electronic stethoscope" (Mendeley Data V3) is CC BY 4.0 and is now used for vesicular, wheeze, crackles and bronchial. | CC BY 4.0 | Synthesise only diminished and absent; faculty check the recordings. |
| Room HDRIs, wall and floor textures | Poly Haven, ambientCG | CC0 | |
| More patients | MakeHuman / MPFB assets | CC0 | Same pipeline as `build-patient.py`. |
| Ward equipment with no free model | Made by us in Blender | Ours (CC BY 4.0) | See below. |

**Making our own.**
- Equipment (not organs) is modelled in Blender. We already drive Blender 5.3 headless from scripts in `tools/blender/`, which is reproducible and needs no plugin.
- Optionally, **mcp-for-blender** (formerly blender-mcp, MIT) lets Claude work in a live Blender window: `claude mcp add blender uvx mcp-for-blender`. Turn its **telemetry off**; with telemetry on, its README grants the maintainer a licence to your prompts and screenshots.
- The CLAUDE.md rule stays: **organs are never modelled from primitives.** Only equipment and room props are.

**Licensing note.** The current body models are non-commercial (NC). That is fine for a school requirement. If ClinSim might ever be offered to other schools for a fee, as a CodeChum-like product would be, switch to the CC BY-SA rebuild in Phase 20 and NIH organs. Share-alike also means our modified models must carry CC BY-SA.

---

## Part E. Status

| Phase | State | Notes |
|---|---|---|
| 19 | Done (2026-12-11) | Four destinations, profile menu, footer; Home with one next step and a first-visit guide; Review tabs; cases open by id, with "Simulation ready" or "Briefing only"; Simulation stage switches between Bedside (default) and Body. Deviation: no separate "Monitor" stage mode, because the monitor row stays visible in both modes (a nurse watches it while acting). The rail keeps its current tabs; Assess/Act/Chart come with case engine v2 (Phase 21) and charting (Phase 26). |
| 20 | Done (2026-12-11) | Learn opens the whole body: 7 Z-Anatomy systems simplified to 8.7 MB (Draco), bones with the page and the rest on demand; system toggles and opacity; region focus; search over 2,827 structures; case organ links and "Used in" on the structure card; organ close-ups kept under "Organ close-up". Deviations: no skin layer, because the bedside patient is seated and does not align with the standing body (Blender skin moved to Phase 27). Three keystrokes reach every case structure and about 60% of all structures; the rest share prefixes with many others ("Left ..."), so they need a second word. Load times in headless software WebGL are 7 to 14 s per system; a real GPU is much faster. |
| 21 | Done (2026-12-11) | Case schema v2 with JSON Schema; engine v2 with glucose, GCS/AVPU, pain, urine output, fluid balance and blood loss; all 10 cases converted (3 to 5 states each, wrong-path states, critical actions, objectives word for word); actions panel (Assess, Analyse, Act, Medicate, Report) with the 10 rights dialog; CirCor heart recordings and synthesised lung sounds; PEARLS debrief with Lasater dimensions, timeline, reflection and flashcards; Results removed (`/results` opens the debrief). Deviations: time is compressed (minutes for hours); Reflecting is the student's written reflection, reviewed by the instructor, not auto-scored; the rubric cut-offs and the pass rule are drafts for faculty; only the respiratory case has a bedside scene, the others start on Body. Every new clinical value is draft with a TODO(faculty) (see docs/CLINICAL_REVIEW.md). |
| 22 | Done (2026-12-11) | Student decks (create, rename, delete); basic, cloze and multiple-choice cards with tags, PNLE area, case and body structure links; read-only Starter deck; SM-2 per card with Study all due and per-deck study; make-a-flashcard dialog from the debrief, the body part card and glossary answers; export and import as a ClinSim deck file and CSV; saved in IndexedDB and tested offline. Deviations: glossary terms are reached through the AI drawer's answers (there is no separate glossary page yet); CSV options are separated by "|", so an option cannot contain "|"; the PNLE area titles come from the PRC examination programme and stay draft until checked against the Enhanced TOS. |
| 23 | Built (2026-12-14); needs a Supabase project to switch on | Supabase schema with row-level security, where every write is a checked database function; sign-up with consent, sign-in, password reset; student, instructor and admin roles with admin approval; classes with join codes and rosters; local-first sync of attempts and flashcard decks; data export, account deletion, retention clean-up; draft privacy notice. Tested on a local Postgres (`tools/test-database.mjs`) and end to end in two browsers (`tools/smoke-accounts.mjs`). Setup: docs/BACKEND_SETUP.md. Also fixed: finished cases were never saved on the device (wrong key case), and Progress showed a sample record instead. Deviations: not yet run against a hosted Supabase project; content tables come with Phase 24 and grades with Phase 25; the privacy notice needs the school's data protection officer. |
| 24 | Built (2026-12-14); needs the Phase 23 Supabase project | Teaching content pages (`/author`): case builder over schema v2 with checks, preview in the real simulator and copies of built-in cases; quiz builder (single, multiple, true/false) with rationale, reference and tags, and import of GIFT, Aiken and CSV; instructor decks; anatomy notes linked to body parts by search; draft, in review, published, with a second instructor as reviewer and the reviewer's name, licence and date on each published version. Reviewed cases, decks and notes are cached on the device. Deviations: cards of an instructor deck are written in the normal Flashcards pages and copied in; parts are linked by search, not by clicking in 3D; the Key Areas of Responsibility use the 2005 competency standards until faculty confirm (TODO in `Models/AuthoredContent.cs`). A medicine with no effect is advice, not an error, because some act after the case ends. |
| 25 | Built (2026-12-14); needs the Phase 23 Supabase project | Assign a case or quiz to a class with dates, attempts, time limit, shuffling and when to show answers; quizzes and cases graded on the server (answers are never sent before handing in, and the server's case grading is checked against the app on 40 recorded runs); the reflection graded by the instructor with points and a comment; gradebook with CSV and Excel export; item analysis (difficulty, discrimination, options nobody chose), case analysis (missed actions and objectives) and mastery by PNLE area, also on the student's Progress page in place of the sample bars. Deviations: grading screens show 0-10 points per written part, not per rubric level; discrimination is shown from 8 students; the advice cut-offs need faculty confirmation (TODO in `Services/Analytics.cs`). |
| 26 | Built (2026-12-14); waits for faculty sign-off | FDAR charting during the case (the clock stops while writing, readings and findings can be copied in); after the case an ISBAR handoff with a check of the facts it names, and a nursing care plan builder with typed diagnoses (no NANDA-I list); all saved with the attempt, handed in with assigned cases and graded with ready-made criteria; the instructor sees the student's action log; curriculum map in `docs/CURRICULUM_MAP.md` and at `/curriculum`, with every case and objective tagged. Deviations: of the facilitator view only the replay of the student's actions is built, not live watching or injected events; the program outcome wording follows the list nursing schools publish, because CHED's own file could not be downloaded (TODO in `Models/Curriculum.cs`). Not met yet: faculty sign-off of at least 3 cases. |
| 27 | Partly built (2026-12-14) | Made in Blender for ClinSim, about 250 KB in all: ward room with wall oxygen outlet, flowmeter and humidifier, bed with a raised backrest that fits the patient, IV pole, IV bag with drip chamber and tubing that appears when the IV is placed, venturi mask, glucometer. Second bedside case: hypoglycemia, with the glucometer and the IV set doing the case's own actions. The patient's hair shows again (a viewer setting hid it). Models are cached one by one, so an update downloads only what changed; body systems and the rest work offline after one visit (`tools/smoke-offline.mjs`). Added 2026-12-15: a boy of about 7 for paediatric asthma and a woman of about 66 for pneumonia, each with a bedside that uses the case's own actions. Still open: the urine bag; adult men (five cases have a male patient and no bedside); the test on a real mid-range Android phone; the field test with one class, the SUS survey and the instructor's feedback. |

## Part F. Decisions (2026-12-11)

1. **Backend:** Supabase (free tier: Postgres, auth, row-level security). The user left the stack to us as long as it has free use. Supabase needs no server of our own: the app stays a static site on GitHub Pages and talks to Supabase directly, with access rules enforced in the database. Free projects pause after a week without use and are resumed from the dashboard; this is noted for instructors. Phase 23 is updated accordingly.
2. **Commercial use:** not planned. The CC BY-NC-SA Z-Anatomy models stay; the CC BY-SA rebuild in Phase 20 is dropped.
3. **Faculty reviewer:** the Dean of the College of Allied Health and Sciences, when the user is ready to approach them. Until then every case and item stays Draft.
4. **PRC table of specifications:** the user cannot obtain it. Before tagging items (Phases 22 and 24) we look up PRC's published PNLE coverage and record the source; tags stay draft until faculty confirm them.
