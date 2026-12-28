#!/usr/bin/env node
// Generate docs/CLINICAL_REVIEW.md, the faculty sign-off checklist (Phase 17), from the app's data:
//   node tools/clinical-review.mjs
// Reads wwwroot/data/scenarios/*.json, data/bedside/*.json, data/glossary.json,
// data/anatomy/manifest.json, data/cases/*.json (case engine v2) and every TODO(faculty) note in the code.
// Flagged values are listed first. Nothing in the data is changed. Re-run after any content edit.

import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const ROOT = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const DATA = path.join(ROOT, 'wwwroot', 'data');
const read = p => JSON.parse(fs.readFileSync(p, 'utf8'));
const rel = p => path.relative(ROOT, p).replaceAll('\\', '/');

const scenarioFiles = fs.readdirSync(path.join(DATA, 'scenarios')).filter(f => f.endsWith('.json')).sort();
const scenarios = scenarioFiles.map(f => ({ file: `wwwroot/data/scenarios/${f}`, ...read(path.join(DATA, 'scenarios', f)) }));
const bedside = Object.fromEntries(fs.readdirSync(path.join(DATA, 'bedside'))
  .map(f => path.join(DATA, 'bedside', f))
  .map(p => [p, read(p)])
  .filter(([, d]) => d.scenarioId)
  .map(([p, d]) => [d.scenarioId, { file: rel(p), ...d }]));
const glossary = read(path.join(DATA, 'glossary.json'));
const anatomy = read(path.join(DATA, 'anatomy', 'manifest.json'));
const presentation = read(path.join(DATA, 'bedside', 'presentation.json'));
const pnle = read(path.join(DATA, 'pnle', 'questions.json'));
const lungSounds = read(path.join(DATA, '..', 'audio', 'lung', 'lung-sounds.json'));

const verified = c => !!(c.reviewedBy && /^\d{4}-\d{2}-\d{2}$/.test(c.reviewedOn ?? '') && (c.sources ?? []).some(s => s?.trim()));
const status = c => verified(c) ? `Faculty Verified (${c.reviewedBy}, ${c.reviewedOn})` : 'Draft content';
const box = t => `- [ ] ${t}`;
const DOSE_I = /\d[\d.,–-]*\s*(?:mg\/kg(?:\/day)?|mg|mcg|units?|IU|million units|mL\/kg\/hour|mL\/kg|mL|L\/min|drops\/min|q\d+h)/i;
const DOSE = { test: t => DOSE_I.test(t) || /\d\s*g\b|\d\s*L\b/.test(t) }; // lower-case g only: 16G is a cannula gauge
const OXYGEN = /\boxygen\b|FiO₂|nasal cannula|non-rebreather|venturi|\bL\/min/i;
// Equipment that is a drug or fluid even when no dose is written next to it.
const DRUG = /\bIV (?!Infusion Set|Cannula|lines)|\bORS\b|Dextrose|Oxytocin|Inhaler|Salbutamol|Ipratropium|Prednisolone|antibiotic|crystalloid|antihypertensive|Penicillin|Ceftriaxone/i;
const TARGET = /target|maintain|SpO₂\s*[<>≤≥]|SpO₂ > |MAP|reduction|≤|≥|< ?\d|> ?\d/i;

// Case engine v2 (Phase 21): states, transitions, findings, actions, questions and scoring per case.
const caseFiles = Object.fromEntries(fs.readdirSync(path.join(DATA, 'cases'))
  .filter(f => f.endsWith('.json') && f !== 'actions.json' && f !== 'case.schema.json')
  .map(f => [f.replace(/\.json$/, ''), { file: `wwwroot/data/cases/${f}`, ...read(path.join(DATA, 'cases', f)) }]));
const actionCatalog = read(path.join(DATA, 'cases', 'actions.json'));

function caseSection(c) {
  const out = [];
  const target = t => typeof t === 'number' ? `${t}` : `${t.value} (rate ${t.rate}/s)`;
  const trigger = w => [
    w.action && `after "${w.action}"`,
    w.allActions && `after all of ${w.allActions.join(', ')}`,
    w.noneActive && `when none of ${w.noneActive.join(', ')} is running`,
    w.afterSeconds != null && `${w.afterSeconds} s in the state`,
    w.param && `${w.param}${w.below != null ? ` below ${w.below}` : ''}${w.above != null ? ` above ${w.above}` : ''}`,
  ].filter(Boolean).join(', ');
  out.push(`### Simulation states and responses (\`${c.file}\`)`, '');
  if (Object.keys(c.baseline ?? {}).length) out.push(box(`Starting values: ${Object.entries(c.baseline).map(([k, v]) => `${k} ${v}`).join(', ')}`));
  for (const st of c.states) {
    const t = Object.entries(st.targets ?? {}).map(([k, v]) => `${k} → ${target(v)}`).join(', ');
    const f = Object.entries(st.flows ?? {}).map(([k, v]) => `${k} ${v > 0 ? '+' : ''}${v}/s`).join(', ');
    out.push(box(`State "${st.label}" (${st.kind})${t ? `: ${t}` : ''}${f ? `; flows ${f}` : ''}${st.timeLimitSeconds ? `; time limit ${st.timeLimitSeconds} s` : ''}${st.presentation ? `. Appearance: ${st.presentation}` : ''}`));
  }
  for (const tr of c.transitions) out.push(box(`${tr.from} → ${tr.to}: ${trigger(tr.when)}${tr.message ? ` ("${tr.message}")` : ''}`));
  out.push('');

  out.push('### Findings revealed by actions', '');
  for (const f of c.findings ?? []) {
    const by = Object.entries(f.byState ?? {}).map(([k, v]) => `[${k}] ${v}`).join(' ');
    out.push(box(`${f.label}: ${f.text ?? ''}${by ? ` ${by}` : ''}${f.detail ? ` (${f.detail})` : ''}${f.sound ? ` Sound: ${f.sound.type} ${f.sound.pattern ?? f.sound.area ?? ''}` : ''}`));
  }
  out.push('');

  out.push('### Actions, effects and questions', '');
  for (const a of c.actions) {
    const from = a.use ? actionCatalog.actions.find(x => x.id === a.use) ?? {} : {};
    const label = a.label ?? from.label ?? a.id;
    const fx = (a.effects ?? []).map(e => `${e.param} ${e.change != null ? (e.change > 0 ? '+' : '') + e.change : e.target != null ? '→ ' + e.target : 'flow ' + e.flow}`).join(', ');
    const med = a.medication ? ` Order: ${a.medication.drug}, ${a.medication.dose}, ${a.medication.route}, ${a.medication.frequency}; ${a.medication.indication}.` : '';
    const notes = [fx && `effects ${fx}`, a.priority != null && `priority ${a.priority}`, (a.distractor || from.distractor) && 'distractor (not indicated)'].filter(Boolean).join('; ');
    const fb = a.feedback ?? from.feedback;
    if (!fx && !med && !(a.choices ?? []).length && !a.distractor && !from.distractor && !a.feedback) continue;
    out.push(box(`**${label}**${notes ? ` (${notes})` : ''}.${med}${fb ? ` Feedback: ${fb}` : ''}`));
    for (const q of a.choices ?? []) {
      const right = q.options.find(o => o.correct)?.text ?? '(no correct answer)';
      const wrong = q.options.filter(o => !o.correct).map(o => `"${o.text}"${o.why ? ` (${o.why})` : ''}`).join('; ');
      out.push(`  - [ ] ${q.prompt}${q.critical ? ' [critical]' : ''} Correct: "${right}". Wrong: ${wrong}`);
    }
  }
  out.push('');

  out.push('### Critical actions and scoring', '');
  for (const k of c.criticalActions ?? []) {
    const ids = k.anyOf?.length ? k.anyOf.join(' or ') : k.action;
    out.push(box(`${k.kind === 'must-do' ? 'Must do' : 'Must not do'} ${ids}${k.withinSeconds ? ` within ${k.withinSeconds} s` : ''}: ${k.reason}`));
  }
  for (const o of c.objectives ?? []) out.push(box(`Objective met by ${o.evidence.join(' + ')}${o.withinSeconds ? ` within ${o.withinSeconds} s` : ''}${o.afterAny?.length ? ` after ${o.afterAny.join(' or ')}` : ''} (Lasater: ${o.rubric}): ${o.text}`));
  for (const t of c.debrief?.takeaways ?? []) out.push(box(`Debrief take-home point: ${t}`));
  out.push('');
  return out;
}

// TODO(faculty) notes in code and data.
function codeTodos() {
  const out = [];
  const walk = dir => {
    for (const e of fs.readdirSync(dir, { withFileTypes: true })) {
      if (['bin', 'obj', 'node_modules', '.git', 'lib', 'models', 'tests', 'docs', 'tools'].includes(e.name)) continue;
      const p = path.join(dir, e.name);
      if (e.isDirectory()) walk(p);
      else if (/\.(cs|razor|js)$/.test(e.name)) {
        const lines = fs.readFileSync(p, 'utf8').split(/\r?\n/);
        lines.forEach((line, i) => {
          if (!line.includes('TODO(faculty)') || line.includes('TODO(faculty) notes')) return;
          // Follow the comment onto its continuation lines (// lines, or until *@ / */).
          const block = line.includes('@*') || line.includes('/*');
          const parts = [line];
          for (let j = i + 1; j < lines.length && (block ? !parts.at(-1).match(/\*@|\*\//) : /^\s*\/\/(?!\s*\d)/.test(lines[j])); j++) parts.push(lines[j]);
          const text = parts.map(l => l.replace(/^\s*(\/\/\/?|@\*|\/\*|\*(?!@))\s*/, '').replace(/\s*(\*@|\*\/)\s*$/, '').trim()).join(' ');
          out.push(`\`${rel(p)}:${i + 1}\` ${text.replace(/<\/?summary>/g, '').trim().replace(/^.*?TODO\(faculty\):\s*/, '')}`);
        });
      }
    }
  };
  walk(ROOT);
  return out;
}

const L = [];
const today = new Date().toISOString().slice(0, 10);
L.push('# ClinSim clinical content review', '');
L.push(`Generated ${today} by \`node tools/clinical-review.mjs\` from the app data. Do not edit by hand; re-run after content changes.`, '');
L.push('This checklist is for a clinical instructor (RN or physician) to check every clinical value students see in ClinSim. ClinSim is an educational simulation, not a clinical reference.', '');
L.push('## How to sign off', '');
L.push('1. Work through a case below. Tick each item that is correct. Write corrections beside any item that is not.');
L.push('2. Give the corrections to the developer. Values are only changed after your review.');
L.push('3. When a case is correct, the developer records your sign-off in its file:');
L.push('   `"reviewStatus": "reviewed"`, `"reviewedBy": "<name, credentials>"`, `"reviewedOn": "<yyyy-mm-dd>"`, `"sources": [...]`, and removes `reviewNotes`.');
L.push('4. Only then does the app show "Faculty Verified" for it. Without a reviewer, a date and at least one source it shows "Draft content" (enforced by unit tests).', '');

L.push('## Status', '');
L.push('| Case | File | Status |', '|---|---|---|');
for (const s of scenarios) L.push(`| ${s.title} | \`${s.file}\` | ${status(s)} |`);
L.push('', `Glossary: ${glossary.filter(verified).length} of ${glossary.length} entries verified. Anatomy: ${anatomy.filter(verified).length} of ${anatomy.length} entries verified.`, '');

L.push('## Flagged values (check these first)', '');
L.push('These values may conflict with common guidance, or are missing details. They have **not** been changed. Each item names where it lives.', '');
let n = 0;
// The active COPD case first: its oxygen target is the known conflict (GOLD/BTS 88-92%).
const flagged = [...scenarios].sort((a, b) => (b.id === 'respiratory-distress') - (a.id === 'respiratory-distress'));
for (const s of flagged) if (s.reviewNotes) L.push(`${++n}. **${s.title}** (\`${s.file}\`): ${s.reviewNotes.replace(/^TODO\(faculty\):\s*/, '')}`);
for (const s of flagged) { const c = caseFiles[s.id]; if (c?.reviewNotes) L.push(`${++n}. **Case engine, ${s.title}** (\`${c.file}\`): ${c.reviewNotes.replace(/^TODO\(faculty\):\s*/, '')}`); }
for (const b of Object.values(bedside)) if (b.reviewNotes) L.push(`${++n}. **Bedside responses, ${b.scenarioId}** (\`${b.file}\`): ${b.reviewNotes.replace(/^TODO\(faculty\):\s*/, '')}`);
if (lungSounds.reviewNotes) L.push(`${++n}. **Lung sound recordings** (\`wwwroot/audio/lung/lung-sounds.json\`: ${lungSounds.sounds.map((s) => s.pattern).join(', ')}): ${lungSounds.reviewNotes.replace(/^TODO\(faculty\):\s*/, '')}`);
if (presentation.reviewNotes) L.push(`${++n}. **Patient appearance** (\`wwwroot/data/bedside/presentation.json\`): ${presentation.reviewNotes.replace(/^TODO\(faculty\):\s*/, '')}`);
for (const q of pnle.questions) if (q.reviewNotes) L.push(`${++n}. **PNLE question ${q.id}** (\`wwwroot/data/pnle/questions.json\`): ${q.reviewNotes.replace(/^TODO\(faculty\):\s*/, '')}`);
for (const g of glossary) if (g.reviewNotes) L.push(`${++n}. **Glossary: ${g.term}** (\`wwwroot/data/glossary.json\`): ${g.reviewNotes.replace(/^TODO\(faculty\):\s*/, '')}`);
for (const t of codeTodos()) L.push(`${++n}. ${t.replace('TODO(faculty): ', '')}`);
L.push('');

for (const s of scenarios) {
  const p = s.patient, v = p.vitals;
  const eq = e => `${e.name}: ${e.description}`;
  const lines = [...s.objectives, ...s.availableEquipment.map(eq)];
  L.push(`## ${s.title}`, '');
  const words = t => String(t).replace(/(?<=[a-z])([A-Z])/g, ' $1');
  L.push(`\`${s.file}\` · ${words(s.category)} · ${words(s.difficulty)} · ${status(s)}`, '');
  if (s.reviewNotes) L.push(`> **Flag:** ${s.reviewNotes.replace(/^TODO\(faculty\):\s*/, '')}`, '');
  L.push(`**Scenario:** ${s.description}`, '');
  L.push(`**Patient:** ${p.fullName}, ${p.age}, ${p.gender}. Chief complaint: ${p.chiefComplaint} History: ${p.medicalHistory}`, '');

  L.push('### Vital signs on arrival', '');
  L.push(box(`BP ${v.bloodPressureSystolic}/${v.bloodPressureDiastolic} mmHg`));
  L.push(box(`HR ${v.heartRate} /min`));
  L.push(box(`RR ${v.respiratoryRate} /min`));
  L.push(box(`SpO₂ ${v.oxygenSaturation}%`));
  L.push(box(`Temperature ${v.temperatureCelsius} °C`));
  if (v.workOfBreathing) L.push(box(`Appearance / work of breathing: ${v.workOfBreathing}`));
  L.push(box('These values fit the scenario and its stage of illness'), '');

  const targets = s.objectives.filter(o => TARGET.test(o));
  const b = bedside[s.id];
  L.push('### Vital targets', '');
  if (!targets.length && !b) L.push('None stated in the case. ' + box('Confirm no target is needed, or supply one').slice(2));
  for (const t of targets) L.push(box(t));
  if (b) for (const i of Object.values(b.interventions ?? {})) {
    L.push(box(`Response to ${i.name} in the simulation: SpO₂ → ${i.targetSpO2}%, HR → ${i.targetHeartRate}, RR → ${i.targetRespRate}, systolic BP → ${i.targetSystolicBp} (\`${b.file}\`)`));
  }
  L.push('');

  const o2 = [...s.objectives.filter(l => OXYGEN.test(l)),
    ...s.availableEquipment.filter(e => /Oxygen$/.test(e.type) || OXYGEN.test(eq(e))).map(eq)];
  L.push('### Oxygen device and flow', '');
  if (!o2.length) L.push('None in this case.');
  for (const l of o2) L.push(box(l));
  if (b?.unavailable) for (const [k, why] of Object.entries(b.unavailable)) L.push(box(`${k}: ${why}`));
  L.push('');

  const meds = [...s.objectives.filter(l => (DOSE.test(l) || DRUG.test(l)) && !OXYGEN.test(l)),
    ...s.availableEquipment.filter(e => !/Oxygen$/.test(e.type) && (DRUG.test(e.name) || DOSE.test(eq(e)))).map(eq)];
  L.push('### Medications, fluids and doses', '');
  if (!meds.length) L.push('No doses stated in this case.');
  for (const l of meds) L.push(box(l));
  L.push('');

  L.push('### Objectives and rationale', '');
  for (const o of s.objectives) L.push(box(o));
  L.push('');

  if (caseFiles[s.id]) L.push(...caseSection(caseFiles[s.id]));
  if (b?.auscultation) {
    L.push('### Bedside auscultation points', '');
    {
      const findings = [...new Set(b.auscultation.map(a => a.finding))];
      for (const f of findings) L.push(box(`Auscultation: ${f} (${b.auscultation.filter(a => a.finding === f).map(a => a.label).join(', ')})`));
    }
    L.push('');
  }

  L.push('### Sources', '');
  if (!(s.sources ?? []).length) L.push(box('No sources listed: supply at least one'));
  for (const src of s.sources ?? []) L.push(box(`${src}: exists, is current, and supports the values above`));
  L.push('');
  L.push('**Sign-off:** Reviewer ______________________ Credentials ________ Date ____________ Signature ______________', '');
}

L.push('## Glossary (AI preceptor answers)', '');
L.push('The AI preceptor quotes these entries. Answers built on an unreviewed entry are labelled "Draft content" in the app.', '');
for (const g of glossary) {
  L.push(`### ${g.term}`, '');
  L.push(`${status(g)}${g.reviewNotes ? ` · **Flag:** ${g.reviewNotes.replace(/^TODO\(faculty\):\s*/, '')}` : ''}`, '');
  L.push(box(`Definition: ${g.definition}`));
  L.push(box(`Rationale: ${g.clinicalRationale}`));
  for (const src of g.sources ?? []) L.push(box(`Source: ${src}`));
  if (!(g.sources ?? []).length) L.push(box('No sources listed: supply at least one'));
  L.push('');
}

L.push('## Anatomy entries (3D viewer part cards)', '');
L.push('Text written for ClinSim. No sources are listed yet; the reviewer should name one (for example a standard anatomy text) for each entry they approve.', '');
L.push('| Structure | Latin (TA) | Filipino | Status |', '|---|---|---|---|');
for (const a of anatomy) L.push(`| ${a.name} | ${a.taName} | ${a.filipinoName} | ${status(a)} |`);
L.push('');
for (const a of anatomy) {
  L.push(box(`**${a.name}**: ${a.description} ${a.function} Clinical note: ${a.clinicalNotes}`));
}
L.push('');

// Study notes for every part of the whole-body model (data/anatomy/notes/<system>.json).
const notesDir = path.join(DATA, 'anatomy', 'notes');
const partNotes = fs.readdirSync(notesDir).filter((f) => f.endsWith('.json')).sort().map((f) => ({ file: f, ...read(path.join(notesDir, f)) }));
const noteCount = partNotes.reduce((s, f) => s + (f.notes ?? []).length + (f.patterns ?? []).length, 0);
L.push('## Body part study notes (Learn page)', '');
L.push(`Shown when a student picks a part of the whole-body model or an organ close-up. ${noteCount} notes in ${partNotes.length} files; each file is reviewed as a whole (its \`reviewStatus\`). A note may cover several parts; a pattern covers a numbered series, with $1, $2 filled in from the part name. Filipino names are given only where one is in common use: please check them too. \`node tools/anatomy-notes.mjs\` checks that every part has a note.`, '');
for (const f of partNotes) {
  L.push(`### ${f.system} (\`wwwroot/data/anatomy/notes/${f.file}\`)`, '');
  L.push(`${f.reviewStatus === 'reviewed' ? 'Reviewed' : 'Draft content'}`, '');
  for (const n of [...(f.notes ?? []), ...(f.patterns ?? [])]) {
    const name = n.title ?? n.parts?.[0] ?? n.re;
    const covers = n.re ? `pattern \`${n.re}\`` : n.parts.length > 1 || n.title ? `covers: ${n.parts.join('; ')}` : '';
    L.push(box(`**${name}**${n.fil ? ` (Filipino: ${n.fil})` : ''}${covers ? ` (${covers})` : ''}: ${n.d} ${n.f} Nursing: ${n.c}`));
  }
  L.push('');
}

L.push('## PNLE practice questions', '');
L.push(`\`wwwroot/data/pnle/questions.json\`: ${pnle.questions.length} original questions, not taken from review books. ${status(pnle)}. The bank is reviewed as a whole; tick each question whose stem, key and rationale are correct.`, '');
for (const q of pnle.questions) {
  L.push(box(`**${q.id}** (${q.area}, ${q.competency}): ${q.stem}`));
  q.options.forEach((o, i) => L.push(`  - ${String.fromCharCode(65 + i)}. ${o}${i === q.answer ? ' **(key)**' : ''}`));
  L.push(`  - Rationale: ${q.rationale}`);
}
L.push('');

L.push('## Other clinical text in the app', '');
L.push('Not covered by the per-case checklists above; please skim these too:', '');
L.push(box('Starter flashcard deck: `Services/SpacedRepetitionService.cs` (starter-1 to 4) and `Services/StarterCards.cs` (starter-5 to 40)'));
L.push(box('Challenges (escape room, branching, triage): `Pages/GamifiedHub.razor`'));
L.push(box('AI preceptor canned answers: `Services/CurriculumGroundedAiCompanion.cs`'));
L.push(box('Shared case actions, reading templates and the right-patient check: `wwwroot/data/cases/actions.json`'));
L.push(box('Debrief rubric levels and pass rule (Lasater; draft cut-offs): `Services/CaseScorer.cs`'));
L.push(box('Physiology parameter ranges, rates and the GCS to AVPU mapping: `Models/CaseRun.cs`'));
L.push(box('Synthesised lung sounds (teaching approximations): `wwwroot/js/auscultation.js`'));
L.push(box('Monitor alarm thresholds (HR > 100, RR > 20, SpO₂ < 92): `Services/VitalStatus.cs`'));
L.push('');

const out = path.join(ROOT, 'docs', 'CLINICAL_REVIEW.md');
fs.writeFileSync(out, L.join('\n'));
console.log(`Wrote ${rel(out)}: ${scenarios.length} cases, ${n} flagged items, ${glossary.length} glossary and ${anatomy.length} anatomy entries, ${noteCount} body part notes.`);
