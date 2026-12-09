#!/usr/bin/env node
// Generate docs/CLINICAL_REVIEW.md, the faculty sign-off checklist (Phase 17), from the app's data:
//   node tools/clinical-review.mjs
// Reads wwwroot/data/scenarios/*.json, data/bedside/*.json, data/glossary.json,
// data/anatomy/manifest.json, Models/CaseWorkup.cs and every TODO(faculty) note in the code.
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

const verified = c => !!(c.reviewedBy && /^\d{4}-\d{2}-\d{2}$/.test(c.reviewedOn ?? '') && (c.sources ?? []).some(s => s?.trim()));
const status = c => verified(c) ? `Faculty Verified (${c.reviewedBy}, ${c.reviewedOn})` : 'Draft content';
const box = t => `- [ ] ${t}`;
const DOSE_I = /\d[\d.,–-]*\s*(?:mg\/kg(?:\/day)?|mg|mcg|units?|IU|million units|mL\/kg\/hour|mL\/kg|mL|L\/min|drops\/min|q\d+h)/i;
const DOSE = { test: t => DOSE_I.test(t) || /\d\s*g\b|\d\s*L\b/.test(t) }; // lower-case g only: 16G is a cannula gauge
const OXYGEN = /\boxygen\b|FiO₂|nasal cannula|non-rebreather|venturi|\bL\/min/i;
// Equipment that is a drug or fluid even when no dose is written next to it.
const DRUG = /\bIV (?!Infusion Set|Cannula|lines)|\bORS\b|Dextrose|Oxytocin|Inhaler|Salbutamol|Ipratropium|Prednisolone|antibiotic|crystalloid|antihypertensive|Penicillin|Ceftriaxone/i;
const TARGET = /target|maintain|SpO₂\s*[<>≤≥]|SpO₂ > |MAP|reduction|≤|≥|< ?\d|> ?\d/i;

// Work-up for the respiratory-distress case lives in code (Models/CaseWorkup.cs).
function caseWorkup() {
  const src = fs.readFileSync(path.join(ROOT, 'Models', 'CaseWorkup.cs'), 'utf8');
  const grab = (label, value) => [...src.matchAll(new RegExp(`${label} = "([^"]+)",[\\s\\S]*?${value} = "([^"]+)"`, 'g'))].map(m => [m[1], m[2]]);
  return {
    exam: grab('ActionName', 'FindingRevealed'),
    orders: grab('TestName', 'ResultSummary'),
    differentials: grab('DiagnosisName', 'Rationale'),
  };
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
for (const b of Object.values(bedside)) if (b.reviewNotes) L.push(`${++n}. **Bedside responses, ${b.scenarioId}** (\`${b.file}\`): ${b.reviewNotes.replace(/^TODO\(faculty\):\s*/, '')}`);
if (presentation.reviewNotes) L.push(`${++n}. **Patient appearance** (\`wwwroot/data/bedside/presentation.json\`): ${presentation.reviewNotes.replace(/^TODO\(faculty\):\s*/, '')}`);
for (const g of glossary) if (g.reviewNotes) L.push(`${++n}. **Glossary: ${g.term}** (\`wwwroot/data/glossary.json\`): ${g.reviewNotes.replace(/^TODO\(faculty\):\s*/, '')}`);
for (const t of codeTodos()) L.push(`${++n}. ${t.replace('TODO(faculty): ', '')}`);
L.push('');

const workup = caseWorkup();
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

  if (s.id === 'respiratory-distress') {
    L.push('### Work-up shown in the simulation (`Models/CaseWorkup.cs`)', '');
    for (const [a, f] of workup.exam) L.push(box(`Exam, ${a}: ${f}`));
    for (const [t, r] of workup.orders) L.push(box(`Order, ${t}: ${r}`));
    for (const [d, r] of workup.differentials) L.push(box(`Differential, ${d}: ${r}`));
    if (b?.auscultation) {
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

L.push('## Other clinical text in the app', '');
L.push('Not covered by the per-case checklists above; please skim these too:', '');
L.push(box('PNLE practice questions and rationales: `Services/PnleService.cs` (original questions, not taken from review books)'));
L.push(box('Challenges (escape room, branching, triage): `Pages/GamifiedHub.razor`'));
L.push(box('AI preceptor canned answers: `Services/CurriculumGroundedAiCompanion.cs`'));
L.push(box('Results page rubric cue text: `Pages/Results.razor`'));
L.push(box('Monitor alarm thresholds (HR > 100, RR > 20, SpO₂ < 92): `Services/VitalStatus.cs`'));
L.push('');

const out = path.join(ROOT, 'docs', 'CLINICAL_REVIEW.md');
fs.writeFileSync(out, L.join('\n'));
console.log(`Wrote ${rel(out)}: ${scenarios.length} cases, ${n} flagged items, ${glossary.length} glossary and ${anatomy.length} anatomy entries.`);
