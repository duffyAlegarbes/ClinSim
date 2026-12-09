# ClinSim clinical content review

Generated 2026-12-09 by `node tools/clinical-review.mjs` from the app data. Do not edit by hand; re-run after content changes.

This checklist is for a clinical instructor (RN or physician) to check every clinical value students see in ClinSim. ClinSim is an educational simulation, not a clinical reference.

## How to sign off

1. Work through a case below. Tick each item that is correct. Write corrections beside any item that is not.
2. Give the corrections to the developer. Values are only changed after your review.
3. When a case is correct, the developer records your sign-off in its file:
   `"reviewStatus": "reviewed"`, `"reviewedBy": "<name, credentials>"`, `"reviewedOn": "<yyyy-mm-dd>"`, `"sources": [...]`, and removes `reviewNotes`.
4. Only then does the app show "Faculty Verified" for it. Without a reviewer, a date and at least one source it shows "Draft content" (enforced by unit tests).

## Status

| Case | File | Status |
|---|---|---|
| Acute Gastroenteritis with Moderate Dehydration | `wwwroot/data/scenarios/acute-gastroenteritis.json` | Draft content |
| Community-Acquired Pneumonia — Moderate Risk | `wwwroot/data/scenarios/community-acquired-pneumonia.json` | Draft content |
| Dengue with Warning Signs | `wwwroot/data/scenarios/dengue-warning-signs.json` | Draft content |
| Hypertensive Crisis with Impending Target Organ Damage | `wwwroot/data/scenarios/hypertensive-urgency.json` | Draft content |
| Acute Hypoglycemia in Type 2 Diabetes | `wwwroot/data/scenarios/hypoglycemia-t2dm.json` | Draft content |
| Leptospirosis following Typhoon Inundation | `wwwroot/data/scenarios/leptospirosis-flood.json` | Draft content |
| Pediatric Bronchial Asthma Exacerbation | `wwwroot/data/scenarios/pediatric-asthma.json` | Draft content |
| Postpartum Hemorrhage (PPH) — Uterine Atony | `wwwroot/data/scenarios/postpartum-hemorrhage.json` | Draft content |
| Pulmonary Tuberculosis (PTB) with Hemoptysis | `wwwroot/data/scenarios/pulmonary-tuberculosis.json` | Draft content |
| Acute Respiratory Distress | `wwwroot/data/scenarios/respiratory-distress.json` | Draft content |

Glossary: 0 of 5 entries verified. Anatomy: 0 of 6 entries verified.

## Flagged values (check these first)

These values may conflict with common guidance, or are missing details. They have **not** been changed. Each item names where it lives.

1. **Acute Respiratory Distress** (`wwwroot/data/scenarios/respiratory-distress.json`): The objective gives a non-rebreather at 10-15 L/min to target SpO2 94-98%, and the bedside NRB response reaches 97%. For COPD with risk of CO2 retention (PaCO2 52 in this case's ABG), GOLD and BTS guidance target SpO2 88-92% with controlled oxygen (Venturi mask or nasal cannula). Confirm the intended teaching point before marking reviewed. Also confirm that 'Philippine Practice Guidelines for COPD Exacerbation 2021' is the correct citation.
2. **Acute Gastroenteritis with Moderate Dehydration** (`wwwroot/data/scenarios/acute-gastroenteritis.json`): The objective includes zinc supplementation, which WHO/DOH recommend for children under 5 with diarrhoea; this patient is 19. Confirm whether zinc belongs in an adult case. Confirm the dehydration category (some vs severe) for HR 105, BP 100/65 and the IV fluid choice.
3. **Community-Acquired Pneumonia — Moderate Risk** (`wwwroot/data/scenarios/community-acquired-pneumonia.json`): Confirm the empiric antibiotic choice and the 4-hour timing against the 2021 Philippine CAP guideline, and confirm the CURB-65/CRB-65 teaching for this patient.
4. **Dengue with Warning Signs** (`wwwroot/data/scenarios/dengue-warning-signs.json`): The patient has a pulse pressure of 20 mmHg, cold clammy extremities and HR 118, which WHO/DOH classify as compensated shock rather than warning signs alone. The fluid objective (5-7 mL/kg/hour) is the regimen for warning signs without shock; compensated shock starts at 5-10 mL/kg/hour with reassessment. Confirm which stage the case teaches and align the title, vitals and fluid rate.
5. **Hypertensive Crisis with Impending Target Organ Damage** (`wwwroot/data/scenarios/hypertensive-urgency.json`): The file id says hypertensive urgency and the title says impending target organ damage, but the objectives use the hypertensive emergency rule (lower MAP by no more than 20-25% in the first hour) with an IV nicardipine infusion. Urgency (no acute organ damage) is usually managed with oral agents and gradual reduction over 24-48 hours; visual blurring and a prior TIA may point to an emergency. Confirm the intended diagnosis and align the title and objectives.
6. **Acute Hypoglycemia in Type 2 Diabetes** (`wwwroot/data/scenarios/hypoglycemia-t2dm.json`): The patient takes glibenclamide (a long-acting sulfonylurea), so hypoglycaemia can recur after D50W; confirm whether the case should teach extended monitoring or a dextrose infusion. Confirm D50W IV push versus oral glucose for a patient who is confused but may be able to swallow (GCS 13).
7. **Leptospirosis following Typhoon Inundation** (`wwwroot/data/scenarios/leptospirosis-flood.json`): Confirm the antibiotic doses (penicillin G 1.5 million units IV q6h; ceftriaxone 1 g IV once daily) against the DOH 2020 leptospirosis CPG.
8. **Pediatric Bronchial Asthma Exacerbation** (`wwwroot/data/scenarios/pediatric-asthma.json`): Confirm the ipratropium bromide dose (not stated) and add the maximum prednisolone dose (GINA: 1-2 mg/kg/day, maximum 40 mg for ages 6-11). Confirm the SpO2 target (GINA: 94-98% in children).
9. **Postpartum Hemorrhage (PPH) — Uterine Atony** (`wwwroot/data/scenarios/postpartum-hemorrhage.json`): Confirm the oxytocin regimen (20 IU in 1 L normal saline at 60 drops/min) and the second-line uterotonic choices, including the hypertension contraindication for methylergonovine.
10. **Pulmonary Tuberculosis (PTB) with Hemoptysis** (`wwwroot/data/scenarios/pulmonary-tuberculosis.json`): Confirm airborne precautions and specimen collection steps against the NTP Manual of Procedures 6th edition.
11. **Bedside responses, respiratory-distress** (`wwwroot/data/bedside/respiratory-distress.json`): The case gives a non-rebreather at 15 L/min a target of SpO2 97%. For COPD with CO2 retention, GOLD/BTS guidance targets SpO2 88-92% with controlled oxygen (Venturi or nasal cannula). Confirm the intended teaching point, add a Venturi response, and confirm the per-zone auscultation split before marking reviewed.
12. **Patient appearance** (`wwwroot/data/bedside/presentation.json`): confirm the SpO2 range over which cyanosis is drawn, and the RR/SpO2 cut-offs for accessory muscle use, diaphoresis and facial distress.
13. **Glossary: Non-Rebreather Mask** (`wwwroot/data/glossary.json`): The AI preceptor quotes this entry for the COPD case. For COPD with CO2 retention, GOLD/BTS target SpO2 88-92% with controlled oxygen rather than a non-rebreather; confirm how this entry should be worded for that case.
14. `Pages/Results.razor:51` the cue lines below (SpO2 89%, PaCO2 52, 15L Non-Rebreather, SpO2 97%) are fixed text, not engine values, and the 15 L NRB / 97% target conflicts with the COPD 88-92% target. Clinical values were left unchanged (CLAUDE.md); see docs/CLINICAL_REVIEW.md.
15. `Services/CurriculumGroundedAiCompanion.cs:54` this answer recommends a non-rebreather for the COPD case; GOLD/BTS target SpO2 88-92% with controlled oxygen when CO2 retention is a risk. Left unchanged pending review (docs/CLINICAL_REVIEW.md).
16. `Services/VitalStatus.cs:9` confirm these display thresholds (Phase 17 review).

## Acute Gastroenteritis with Moderate Dehydration

`wwwroot/data/scenarios/acute-gastroenteritis.json` · Nursing Skills · Beginner · Draft content

> **Flag:** The objective includes zinc supplementation, which WHO/DOH recommend for children under 5 with diarrhoea; this patient is 19. Confirm whether zinc belongs in an adult case. Confirm the dehydration category (some vs severe) for HR 105, BP 100/65 and the IV fluid choice.

**Scenario:** A 19-year-old college student presents with 8 episodes of watery diarrhea, recurrent vomiting, poor skin turgor, and sunken eyes after eating street food.

**Patient:** Kevin Morales, 19, Male. Chief complaint: Severe abdominal cramps, watery stool > 8 times, vomiting, dry mouth. History: Ate street food (isaw and fishballs) 18 hours prior; no prior hospitalizations.

### Vital signs on arrival

- [ ] BP 100/65 mmHg
- [ ] HR 105 /min
- [ ] RR 18 /min
- [ ] SpO₂ 98%
- [ ] Temperature 37.8 °C
- [ ] Appearance / work of breathing: Dry mucous membranes, skin pinch goes back slowly (> 2 seconds)
- [ ] These values fit the scenario and its stage of illness

### Vital targets

None stated in the case. [ ] Confirm no target is needed, or supply one

### Oxygen device and flow

None in this case.

### Medications, fluids and doses

- [ ] Initiate Oral Rehydration Salts (ORS) or IV Plasmalyte / Ringer's Lactate if vomiting persists.
- [ ] WHO Low-Osmolarity ORS Packets: Oral rehydration fluid.
- [ ] IV Ringer's Lactate / Plasmalyte 1L: Balanced crystalloid for parenteral rehydration.

### Objectives and rationale

- [ ] Assess degree of dehydration based on WHO/DOH diarrhea assessment matrix.
- [ ] Calculate fluid deficit and maintenance requirements.
- [ ] Initiate Oral Rehydration Salts (ORS) or IV Plasmalyte / Ringer's Lactate if vomiting persists.
- [ ] Educate on food safety, personal hygiene, and zinc supplementation.

### Sources

- [ ] WHO / DOH Guidelines for the Management of Acute Diarrhea in Children and Adults: exists, is current, and supports the values above

**Sign-off:** Reviewer ______________________ Credentials ________ Date ____________ Signature ______________

## Community-Acquired Pneumonia — Moderate Risk

`wwwroot/data/scenarios/community-acquired-pneumonia.json` · Clinical Assessment · Beginner · Draft content

> **Flag:** Confirm the empiric antibiotic choice and the 4-hour timing against the 2021 Philippine CAP guideline, and confirm the CURB-65/CRB-65 teaching for this patient.

**Scenario:** A 66-year-old retired teacher presents with 5 days of fever, productive rust-colored sputum, right pleuritic chest pain, and localized crackles at the right lung base.

**Patient:** Corazon Reyes, 66, Female. Chief complaint: Productive cough with rust-colored sputum, shaking chills, right-sided chest pain when breathing in. History: Diabetes mellitus controlled on Metformin; no history of antibiotic use in past 3 months.

### Vital signs on arrival

- [ ] BP 118/72 mmHg
- [ ] HR 96 /min
- [ ] RR 24 /min
- [ ] SpO₂ 92%
- [ ] Temperature 38.6 °C
- [ ] Appearance / work of breathing: Late inspiratory crackles over right lower lobe, increased tactile fremitus
- [ ] These values fit the scenario and its stage of illness

### Vital targets

None stated in the case. [ ] Confirm no target is needed, or supply one

### Oxygen device and flow

None in this case.

### Medications, fluids and doses

- [ ] Obtain sputum Gram stain and blood cultures prior to antibiotic initiation.
- [ ] Administer empiric antibiotics (beta-lactam + macrolide) within 4 hours of arrival.
- [ ] IV Ampicillin-Sulbactam / Ceftriaxone: First-line empiric beta-lactam antibiotic.

### Objectives and rationale

- [ ] Calculate the CURB-65 / CRB-65 score to determine inpatient vs outpatient admission.
- [ ] Recognize physical signs of pulmonary consolidation (bronchial breath sounds, egophony).
- [ ] Obtain sputum Gram stain and blood cultures prior to antibiotic initiation.
- [ ] Administer empiric antibiotics (beta-lactam + macrolide) within 4 hours of arrival.

### Sources

- [ ] Philippine Clinical Practice Guidelines for Community-Acquired Pneumonia in Adults 2021: exists, is current, and supports the values above

**Sign-off:** Reviewer ______________________ Credentials ________ Date ____________ Signature ______________

## Dengue with Warning Signs

`wwwroot/data/scenarios/dengue-warning-signs.json` · Emergency · Advanced · Draft content

> **Flag:** The patient has a pulse pressure of 20 mmHg, cold clammy extremities and HR 118, which WHO/DOH classify as compensated shock rather than warning signs alone. The fluid objective (5-7 mL/kg/hour) is the regimen for warning signs without shock; compensated shock starts at 5-10 mL/kg/hour with reassessment. Confirm which stage the case teaches and align the title, vitals and fluid rate.

**Scenario:** A 21-year-old student presents on Day 4 of fever with defervescence, severe persistent abdominal pain, mucosal bleeding, and rising hematocrit.

**Patient:** Joshua Ramos, 21, Male. Chief complaint: Persistent epigastric pain, spontaneous epistaxis (nosebleed), dizziness when standing. History: Prior Dengue infection 3 years ago; no chronic comorbidities.

### Vital signs on arrival

- [ ] BP 95/75 mmHg
- [ ] HR 118 /min
- [ ] RR 24 /min
- [ ] SpO₂ 96%
- [ ] Temperature 37.1 °C
- [ ] Appearance / work of breathing: Narrow pulse pressure (20 mmHg), cold clammy extremities
- [ ] These values fit the scenario and its stage of illness

### Vital targets

- [ ] Calculate narrowed pulse pressure (≤ 20 mmHg) indicating impending Dengue Shock.

### Oxygen device and flow

None in this case.

### Medications, fluids and doses

- [ ] Initiate isotonic crystalloid infusion (0.9% NaCl or Plasmalyte) at 5–7 mL/kg/hour.

### Objectives and rationale

- [ ] Identify Dengue Warning Signs during the critical phase of defervescence.
- [ ] Calculate narrowed pulse pressure (≤ 20 mmHg) indicating impending Dengue Shock.
- [ ] Order STAT complete blood count (Hematocrit and Platelet count) and Dengue NS1/IgM.
- [ ] Initiate isotonic crystalloid infusion (0.9% NaCl or Plasmalyte) at 5–7 mL/kg/hour.

### Sources

- [ ] DOH Clinical Practice Guidelines for Dengue in Children and Adults (Administrative Order 2012-0006): exists, is current, and supports the values above

**Sign-off:** Reviewer ______________________ Credentials ________ Date ____________ Signature ______________

## Hypertensive Crisis with Impending Target Organ Damage

`wwwroot/data/scenarios/hypertensive-urgency.json` · Emergency · Intermediate · Draft content

> **Flag:** The file id says hypertensive urgency and the title says impending target organ damage, but the objectives use the hypertensive emergency rule (lower MAP by no more than 20-25% in the first hour) with an IV nicardipine infusion. Urgency (no acute organ damage) is usually managed with oral agents and gradual reduction over 24-48 hours; visual blurring and a prior TIA may point to an emergency. Confirm the intended diagnosis and align the title and objectives.

**Scenario:** A 62-year-old barangay tanod presents with BP 210/120 mmHg, throbbing occipital headache, and visual blurring after missing medication for 2 weeks.

**Patient:** Eduardo Ramos, 62, Male. Chief complaint: Severe pounding headache, dizziness, epistaxis, blurry vision. History: Hypertension x 15 years, prior TIA 2 years ago, non-compliant on Losartan.

### Vital signs on arrival

- [ ] BP 210/120 mmHg
- [ ] HR 94 /min
- [ ] RR 20 /min
- [ ] SpO₂ 97%
- [ ] Temperature 36.8 °C
- [ ] Appearance / work of breathing: Alert, oriented, funduscopic examination shows arteriolar narrowing
- [ ] These values fit the scenario and its stage of illness

### Vital targets

- [ ] Differentiate Hypertensive Emergency (with target organ damage) from Hypertensive Urgency.
- [ ] Avoid precipitous BP drop; target controlled reduction of MAP by no more than 20–25% over the first hour.

### Oxygen device and flow

None in this case.

### Medications, fluids and doses

- [ ] Administer oral/IV antihypertensive titration (Nicardipine infusion or Clonidine/Captopril per protocol).
- [ ] IV Nicardipine Infusion: Titratable calcium channel blocker for acute BP control.

### Objectives and rationale

- [ ] Differentiate Hypertensive Emergency (with target organ damage) from Hypertensive Urgency.
- [ ] Avoid precipitous BP drop; target controlled reduction of MAP by no more than 20–25% over the first hour.
- [ ] Administer oral/IV antihypertensive titration (Nicardipine infusion or Clonidine/Captopril per protocol).
- [ ] Perform serial neurological checks (GCS and stroke scale) and 12-lead ECG.

### Sources

- [ ] Philippine Heart Association Clinical Practice Guidelines on Hypertension 2021: exists, is current, and supports the values above

**Sign-off:** Reviewer ______________________ Credentials ________ Date ____________ Signature ______________

## Acute Hypoglycemia in Type 2 Diabetes

`wwwroot/data/scenarios/hypoglycemia-t2dm.json` · Emergency · Beginner · Draft content

> **Flag:** The patient takes glibenclamide (a long-acting sulfonylurea), so hypoglycaemia can recur after D50W; confirm whether the case should teach extended monitoring or a dextrose infusion. Confirm D50W IV push versus oral glucose for a patient who is confused but may be able to swallow (GCS 13).

**Scenario:** A 54-year-old female with Type 2 Diabetes on Glibenclamide and Insulin glargine took her morning medication but skipped breakfast, presenting diaphoresis, tremors, and BGL 42 mg/dL.

**Patient:** Lourdes Villanueva, 54, Female. Chief complaint: Confusion, profuse cold sweating, palpitations, extreme hunger. History: Type 2 Diabetes Mellitus x 8 years, Diabetic Nephropathy Stage 2.

### Vital signs on arrival

- [ ] BP 138/82 mmHg
- [ ] HR 116 /min
- [ ] RR 18 /min
- [ ] SpO₂ 98%
- [ ] Temperature 36.4 °C
- [ ] Appearance / work of breathing: Diaphoretic, tremulous, Glasgow Coma Scale (GCS) 13
- [ ] These values fit the scenario and its stage of illness

### Vital targets

- [ ] Check immediate capillary blood glucose via glucometer (confirm BGL < 70 mg/dL).

### Oxygen device and flow

None in this case.

### Medications, fluids and doses

- [ ] Check immediate capillary blood glucose via glucometer (confirm BGL < 70 mg/dL).
- [ ] Administer 50 mL of 50% Dextrose in Water (D50W) IV push for symptomatic/unresponsive patient.
- [ ] 50% Dextrose in Water (D50W) 50mL Vial: Immediate IV glucose administration.

### Objectives and rationale

- [ ] Recognize autonomic symptoms (sweating, tremor, tachycardia) and neuroglycopenic signs of hypoglycemia.
- [ ] Check immediate capillary blood glucose via glucometer (confirm BGL < 70 mg/dL).
- [ ] Administer 50 mL of 50% Dextrose in Water (D50W) IV push for symptomatic/unresponsive patient.
- [ ] Recheck BGL after 15 minutes (Rule of 15) and initiate complex carbohydrate snack.

### Sources

- [ ] Philippine Society of Endocrinology, Diabetes and Metabolism (PSEDM) Clinical Practice Guidelines 2020: exists, is current, and supports the values above

**Sign-off:** Reviewer ______________________ Credentials ________ Date ____________ Signature ______________

## Leptospirosis following Typhoon Inundation

`wwwroot/data/scenarios/leptospirosis-flood.json` · Clinical Assessment · Intermediate · Draft content

> **Flag:** Confirm the antibiotic doses (penicillin G 1.5 million units IV q6h; ceftriaxone 1 g IV once daily) against the DOH 2020 leptospirosis CPG.

**Scenario:** A 36-year-old tricycle driver presents 8 days after wading in knee-deep floodwaters during Typhoon Carina with severe calf tenderness, conjunctival suffusion, and oliguria.

**Patient:** Nestor Bautista, 36, Male. Chief complaint: Intense bilateral calf pain, high fever, tea-colored urine, yellowish sclera. History: Waded in floodwaters in Marikina 8 days ago with open skin abrasions on feet.

### Vital signs on arrival

- [ ] BP 105/68 mmHg
- [ ] HR 108 /min
- [ ] RR 20 /min
- [ ] SpO₂ 96%
- [ ] Temperature 39.1 °C
- [ ] Appearance / work of breathing: Bilateral conjunctival suffusion (red eyes without exudates), severe gastrocnemius tenderness
- [ ] These values fit the scenario and its stage of illness

### Vital targets

None stated in the case. [ ] Confirm no target is needed, or supply one

### Oxygen device and flow

None in this case.

### Medications, fluids and doses

- [ ] Administer IV Penicillin G 1.5 million units q6h or IV Ceftriaxone 1g OD and monitor urine output strictly.
- [ ] IV Penicillin G / Ceftriaxone: Targeted antibiotic regimen for leptospiremia.

### Objectives and rationale

- [ ] Recognize the clinical presentation of moderate-to-severe Leptospirosis (Weil's disease triad).
- [ ] Differentiate conjunctival suffusion from infectious conjunctivitis.
- [ ] Order STAT Serum Creatinine, Blood Urea Nitrogen (BUN), Microscopic Agglutination Test (MAT), and urinalysis.
- [ ] Administer IV Penicillin G 1.5 million units q6h or IV Ceftriaxone 1g OD and monitor urine output strictly.

### Sources

- [ ] DOH Clinical Practice Guidelines for the Diagnosis and Management of Leptospirosis 2020: exists, is current, and supports the values above

**Sign-off:** Reviewer ______________________ Credentials ________ Date ____________ Signature ______________

## Pediatric Bronchial Asthma Exacerbation

`wwwroot/data/scenarios/pediatric-asthma.json` · Clinical Assessment · Intermediate · Draft content

> **Flag:** Confirm the ipratropium bromide dose (not stated) and add the maximum prednisolone dose (GINA: 1-2 mg/kg/day, maximum 40 mg for ages 6-11). Confirm the SpO2 target (GINA: 94-98% in children).

**Scenario:** A 7-year-old boy presents with severe wheezing, subcostal retractions, and nasal flaring triggered by cold weather and viral upper respiratory infection.

**Patient:** Lucas Dizon, 7, Male. Chief complaint: Labored breathing, cough, wheezing, unable to finish feeding or talking. History: Bronchial asthma diagnosed at age 4; mother has allergic rhinitis.

### Vital signs on arrival

- [ ] BP 102/64 mmHg
- [ ] HR 132 /min
- [ ] RR 36 /min
- [ ] SpO₂ 91%
- [ ] Temperature 37.5 °C
- [ ] Appearance / work of breathing: Marked subcostal retractions, nasal flaring, audible wheezes
- [ ] These values fit the scenario and its stage of illness

### Vital targets

- [ ] Administer supplemental humidified oxygen via pediatric nasal cannula to maintain SpO₂ > 94%.

### Oxygen device and flow

- [ ] Administer supplemental humidified oxygen via pediatric nasal cannula to maintain SpO₂ > 94%.

### Medications, fluids and doses

- [ ] Deliver nebulized Salbutamol (2.5 mg) with Ipratropium bromide every 20 minutes for 3 doses.
- [ ] Administer oral systemic corticosteroids (Prednisolone 1–2 mg/kg) and reassess pediatric respiratory score.
- [ ] Metered-Dose Inhaler with Valved Holding Chamber: Aerosol delivery device.

### Objectives and rationale

- [ ] Differentiate pediatric respiratory distress from failure (retractions, nasal flaring, grunting).
- [ ] Administer supplemental humidified oxygen via pediatric nasal cannula to maintain SpO₂ > 94%.
- [ ] Deliver nebulized Salbutamol (2.5 mg) with Ipratropium bromide every 20 minutes for 3 doses.
- [ ] Administer oral systemic corticosteroids (Prednisolone 1–2 mg/kg) and reassess pediatric respiratory score.

### Sources

- [ ] Global Initiative for Asthma (GINA) Pediatric Guidelines 2023: exists, is current, and supports the values above
- [ ] PAFP Guidelines: exists, is current, and supports the values above

**Sign-off:** Reviewer ______________________ Credentials ________ Date ____________ Signature ______________

## Postpartum Hemorrhage (PPH) — Uterine Atony

`wwwroot/data/scenarios/postpartum-hemorrhage.json` · Emergency · Advanced · Draft content

> **Flag:** Confirm the oxytocin regimen (20 IU in 1 L normal saline at 60 drops/min) and the second-line uterotonic choices, including the hypertension contraindication for methylergonovine.

**Scenario:** A 28-year-old G3P3 woman delivers a 4.1 kg infant and experiences continuous vaginal bleeding > 700 mL within 30 minutes postpartum with a boggy fundus.

**Patient:** Rosario Mercado, 28, Female. Chief complaint: Heavy persistent vaginal bleeding, dizziness, blurred vision. History: Multiparity, prolonged labor (14 hours), no history of bleeding disorders.

### Vital signs on arrival

- [ ] BP 88/55 mmHg
- [ ] HR 124 /min
- [ ] RR 24 /min
- [ ] SpO₂ 95%
- [ ] Temperature 36.6 °C
- [ ] Appearance / work of breathing: Pallor, diaphoresis, soft boggy uterus palpable 3 cm above umbilicus
- [ ] These values fit the scenario and its stage of illness

### Vital targets

None stated in the case. [ ] Confirm no target is needed, or supply one

### Oxygen device and flow

None in this case.

### Medications, fluids and doses

- [ ] Administer Oxytocin 20 units in 1L Normal Saline at 60 drops/min and second-line uterotonics (Methylergonovine / Misoprostol).
- [ ] Oxytocin 10 IU Ampule: First-line uterotonic agent.

### Objectives and rationale

- [ ] Identify uterine atony as the primary cause of immediate postpartum hemorrhage (the 4 Ts: Tone).
- [ ] Initiate immediate vigorous bimanual fundal massage until uterus becomes firm.
- [ ] Administer Oxytocin 20 units in 1L Normal Saline at 60 drops/min and second-line uterotonics (Methylergonovine / Misoprostol).
- [ ] Insert two large-bore IV lines (16G or 18G) and catheterize bladder to relieve uterine displacement.

### Sources

- [ ] WHO Recommendations for the Prevention and Treatment of Postpartum Haemorrhage 2018: exists, is current, and supports the values above
- [ ] DOH BEmONC Manual: exists, is current, and supports the values above

**Sign-off:** Reviewer ______________________ Credentials ________ Date ____________ Signature ______________

## Pulmonary Tuberculosis (PTB) with Hemoptysis

`wwwroot/data/scenarios/pulmonary-tuberculosis.json` · Clinical Assessment · Intermediate · Draft content

> **Flag:** Confirm airborne precautions and specimen collection steps against the NTP Manual of Procedures 6th edition.

**Scenario:** A 44-year-old construction worker presents with productive cough for 4 weeks, night sweats, significant weight loss, and an episode of blood-tinged sputum.

**Patient:** Danilo Cruz, 44, Male. Chief complaint: Chronic productive cough with 1 tablespoon of bright red blood this morning. History: Heavy smoker; living in an informal settlement with 6 family members in a single room.

### Vital signs on arrival

- [ ] BP 110/70 mmHg
- [ ] HR 92 /min
- [ ] RR 22 /min
- [ ] SpO₂ 93%
- [ ] Temperature 38.2 °C
- [ ] Appearance / work of breathing: Apical crackles, cachectic appearance
- [ ] These values fit the scenario and its stage of illness

### Vital targets

None stated in the case. [ ] Confirm no target is needed, or supply one

### Oxygen device and flow

None in this case.

### Medications, fluids and doses

No doses stated in this case.

### Objectives and rationale

- [ ] Implement immediate Airborne Precautions (N95 respirator and negative-pressure placement).
- [ ] Perform chest auscultation focusing on apical lung segments.
- [ ] Collect early-morning sputum specimen for GeneXpert MTB/RIF assay.
- [ ] Provide patient and family health education on the DOH DOTS regimen and contact tracing.

### Sources

- [ ] National Tuberculosis Control Program (NTP) Manual of Procedures 6th Ed., DOH Philippines: exists, is current, and supports the values above

**Sign-off:** Reviewer ______________________ Credentials ________ Date ____________ Signature ______________

## Acute Respiratory Distress

`wwwroot/data/scenarios/respiratory-distress.json` · Emergency · Intermediate · Draft content

> **Flag:** The objective gives a non-rebreather at 10-15 L/min to target SpO2 94-98%, and the bedside NRB response reaches 97%. For COPD with risk of CO2 retention (PaCO2 52 in this case's ABG), GOLD and BTS guidance target SpO2 88-92% with controlled oxygen (Venturi mask or nasal cannula). Confirm the intended teaching point before marking reviewed. Also confirm that 'Philippine Practice Guidelines for COPD Exacerbation 2021' is the correct citation.

**Scenario:** Evaluate and stabilize a 58-year-old female presenting with tachypnea (RR 28), severe wheezing, and critical room-air hypoxemia (SpO₂ 89%).

**Patient:** Maria Santos, 58, Female. Chief complaint: Severe shortness of breath, chest tightness, unable to complete sentences. History: COPD (chronic bronchitis), 25 pack-year smoking history, Hypertension.

### Vital signs on arrival

- [ ] BP 150/95 mmHg
- [ ] HR 112 /min
- [ ] RR 28 /min
- [ ] SpO₂ 89%
- [ ] Temperature 37.4 °C
- [ ] Appearance / work of breathing: Intercostal retractions, tripod positioning
- [ ] These values fit the scenario and its stage of illness

### Vital targets

- [ ] Recognize acute hypoxemia (SpO₂ < 90%) and compensatory sinus tachycardia.
- [ ] Select high-flow oxygen via Non-Rebreather Mask (10–15 L/min) to target 94–98% SpO₂.
- [ ] Response to Nasal Cannula (2 L/min) in the simulation: SpO₂ → 91%, HR → 104, RR → 24, systolic BP → 142 (`wwwroot/data/bedside/respiratory-distress.json`)
- [ ] Response to Non-Rebreather Mask (15 L/min) in the simulation: SpO₂ → 97%, HR → 86, RR → 18, systolic BP → 130 (`wwwroot/data/bedside/respiratory-distress.json`)

### Oxygen device and flow

- [ ] Select high-flow oxygen via Non-Rebreather Mask (10–15 L/min) to target 94–98% SpO₂.
- [ ] Nasal Cannula (2L): Low-flow delivery (24-28% FiO₂).
- [ ] Non-Rebreather (15L): High-flow delivery (80-95% FiO₂) with pre-filled reservoir bag.
- [ ] venturi-mask: No Venturi response is defined for this case yet (awaiting faculty review).

### Medications, fluids and doses

No doses stated in this case.

### Objectives and rationale

- [ ] Recognize acute hypoxemia (SpO₂ < 90%) and compensatory sinus tachycardia.
- [ ] Perform focused pulmonary inspection and auscultation.
- [ ] Select high-flow oxygen via Non-Rebreather Mask (10–15 L/min) to target 94–98% SpO₂.
- [ ] Reassess vital response within 2 minutes of therapy initiation.

### Work-up shown in the simulation (`Models/CaseWorkup.cs`)

- [ ] Exam, Auscultate Anterior & Posterior Lung Fields: Diffuse bilateral polyphonic expiratory wheezing; markedly prolonged expiratory phase; diminished breath sounds at bases.
- [ ] Exam, Inspect Work of Breathing & Posture: Orthopneic tripod position; prominent sternocleidomastoid & scalene accessory muscle retractions; pursed-lip breathing.
- [ ] Exam, Palpate Lower Extremities for Edema: No bilateral pitting pedal edema; calf compartments soft, non-tender, negative Homan's sign.
- [ ] Order, Arterial Blood Gas (ABG) on Room Air: pH 7.31 • PaCO₂ 52 mmHg • PaO₂ 58 mmHg • HCO₃ 28 mEq/L
- [ ] Order, Portable Chest Radiograph (AP View): Hyperinflated lung fields, flattened bilateral diaphragms.
- [ ] Order, 12-Lead Electrocardiogram (ECG): Sinus Tachycardia at 112 bpm • P-pulmonale in lead II
- [ ] Differential, Acute Exacerbation of COPD with Hypoxemic Respiratory Failure: Fits the clinical triad: smoking history, acute bronchospasm with wheezing, respiratory acidosis (PaCO₂ 52), and prompt response to oxygen therapy.
- [ ] Differential, Acute Massive Pulmonary Embolism (PE): Unlikely: patient has bilateral polyphonic wheezes rather than clear lungs, no calf DVT signs, and classic COPD hyperinflation on CXR.
- [ ] Differential, Cardiogenic Pulmonary Edema / Acute Heart Failure: Unlikely: chest X-ray shows hyperinflation without Kerley B lines or cardiomegaly; no bilateral pedal edema or elevated JVP.
- [ ] Differential, Tension Pneumothorax: Contraindicated: breath sounds and wheezes are bilateral and symmetrical; no tracheal deviation or unilateral hyperresonance.
- [ ] Auscultation: Polyphonic expiratory wheezing; prolonged expiratory phase. (Right upper zone (anterior), Left upper zone (anterior), Right middle lobe, Lingula, Right upper zone (posterior), Left upper zone (posterior), Right mid zone (posterior), Left mid zone (posterior))
- [ ] Auscultation: Diminished breath sounds at the base; expiratory wheeze. (Right lower zone (anterior), Left lower zone (anterior), Right base (posterior), Left base (posterior))
- [ ] Auscultation: Regular rhythm at the monitored heart rate. No further heart sound findings are recorded for this case. (Aortic area (2nd right ICS), Pulmonic area (2nd left ICS), Erb's point (3rd left ICS), Tricuspid area (4th left ICS, sternal border), Mitral area (5th ICS, midclavicular))

### Sources

- [ ] Philippine Practice Guidelines for COPD Exacerbation 2021: exists, is current, and supports the values above
- [ ] AHA ACLS 2020: exists, is current, and supports the values above

**Sign-off:** Reviewer ______________________ Credentials ________ Date ____________ Signature ______________

## Glossary (AI preceptor answers)

The AI preceptor quotes these entries. Answers built on an unreviewed entry are labelled "Draft content" in the app.

### Non-Rebreather Mask

Draft content · **Flag:** The AI preceptor quotes this entry for the COPD case. For COPD with CO2 retention, GOLD/BTS target SpO2 88-92% with controlled oxygen rather than a non-rebreather; confirm how this entry should be worded for that case.

- [ ] Definition: High-flow oxygen delivery device with an attached reservoir bag and one-way valves preventing entrainment of room air.
- [ ] Rationale: Indicated in severe hypoxemic respiratory distress (SpO₂ < 90%, RR > 25). Delivers FiO₂ of 80% to 95% at 10–15 L/min flow rate. Reservoir bag must be pre-inflated before applying to patient.
- [ ] Source: British Thoracic Society Guideline for Oxygen Use in Adults 2017

### Dengue Defervescence & Warning Signs

Draft content

- [ ] Definition: The transition period (Days 3–7 of illness) when high fever drops to normal (37.5°C or below), marking the onset of the Critical Phase.
- [ ] Rationale: Severe plasma leakage, hemoconcentration, and mucosal bleeding occur during defervescence. A narrowed pulse pressure (≤ 20 mmHg) indicates impending Dengue Shock Syndrome requiring rapid isotonic crystalloids.
- [ ] Source: DOH Administrative Order 2012-0006 Dengue Clinical Practice Guidelines

### Respiratory Acidosis in COPD

Draft content

- [ ] Definition: Acid-base imbalance characterized by arterial pH < 7.35 and PaCO₂ > 45 mmHg.
- [ ] Rationale: In chronic COPD, kidneys retain bicarbonate (HCO₃ > 26 mEq/L) as compensation. Acute deterioration presents with acute-on-chronic respiratory acidosis when respiratory muscle exhaustion prevents adequate CO₂ clearance.
- [ ] Source: GOLD Global Strategy for COPD Diagnosis and Management 2023

### Postpartum Uterine Atony

Draft content

- [ ] Definition: Failure of the myometrium to contract effectively following delivery of the placenta, causing severe maternal hemorrhage.
- [ ] Rationale: The most common cause of primary PPH (the 'Tone' of the 4 Ts). Immediate management requires vigorous bimanual fundal massage, bladder catheterization, and IV Oxytocin 20–40 IU infusion.
- [ ] Source: WHO Guidelines for the Management of Postpartum Haemorrhage
- [ ] Source: DOH BEmONC

### Airborne Precautions & GeneXpert

Draft content

- [ ] Definition: Infection control measures for pathogens transmitted via droplet nuclei (< 5 μm), specifically Mycobacterium tuberculosis.
- [ ] Rationale: Requires negative-pressure isolation room (minimum 12 air changes/hour) and N95 particulate respirator mask with user seal check before room entry. GeneXpert MTB/RIF provides rapid molecular confirmation within 2 hours.
- [ ] Source: Philippine National Tuberculosis Control Program (NTP) Manual 6th Edition

## Anatomy entries (3D viewer part cards)

Text written for ClinSim. No sources are listed yet; the reviewer should name one (for example a standard anatomy text) for each entry they approve.

| Structure | Latin (TA) | Filipino | Status |
|---|---|---|---|
| Left Ventricle | Ventriculus sinister cordis | Kaliwang Silid ng Puso | Draft content |
| Right Ventricle | Ventriculus dexter cordis | Kanang Silid ng Puso | Draft content |
| Atrial Complex (Left & Right) | Atrium cordis | Itaas na Silid ng Puso | Draft content |
| Ascending Aorta & Arch | Arcus aortae | Pangunahing Malaking Ugat | Draft content |
| Pulmonary Artery Trunk | Truncus pulmonalis | Ugat Patungong Baga | Draft content |
| Coronary Artery System (LAD) | Arteria coronaria sinistra | Ugat na Nagpapakain sa Puso | Draft content |

- [ ] **Left Ventricle**: Thickest muscular chamber responsible for generating systemic systolic blood pressure. Pumps oxygenated blood through the aortic valve into the systemic arterial circulation. Clinical note: Evaluated for left ventricular hypertrophy (LVH) in chronic hypertension. Hyperdynamic in compensatory tachycardia during acute hypoxemia.
- [ ] **Right Ventricle**: Anterior crescent-shaped chamber pumping deoxygenated blood under low pressure. Pumps venous blood through the pulmonary valve into the pulmonary arterial trunk for gas exchange. Clinical note: Monitored for Cor Pulmonale (right-sided heart strain) in COPD exacerbation and pulmonary hypertension.
- [ ] **Atrial Complex (Left & Right)**: Receiving chambers of the heart containing the SA node pacemaker and AV node junction. Right atrium receives systemic venous return; left atrium receives oxygenated blood from pulmonary veins. Clinical note: Site of origin for atrial fibrillation (AF) and supraventricular tachycardias.
- [ ] **Ascending Aorta & Arch**: Primary great systemic arterial trunk originating from the left ventricular outflow tract. Distributes high-pressure oxygenated stroke volume to brachiocephalic and systemic arteries. Clinical note: Critical conduit evaluated in hypertensive crisis, aortic aneurysm, and coarctation.
- [ ] **Pulmonary Artery Trunk**: Great vessel emerging from right ventricle branching into right and left pulmonary arteries. Transports deoxygenated blood to alveolar capillary networks. Clinical note: Occlusion by thromboembolism causes life-threatening acute pulmonary embolism (PE).
- [ ] **Coronary Artery System (LAD)**: Myocardial arterial microcirculation branching from aortic sinuses. Delivers oxygenated blood and metabolic nutrients to ventricular myocardium during diastole. Clinical note: Atherosclerotic occlusion causes ST-segment elevation myocardial infarction (STEMI).

## Other clinical text in the app

Not covered by the per-case checklists above; please skim these too:

- [ ] PNLE practice questions and rationales: `Services/PnleService.cs` (original questions, not taken from review books)
- [ ] Challenges (escape room, branching, triage): `Pages/GamifiedHub.razor`
- [ ] AI preceptor canned answers: `Services/CurriculumGroundedAiCompanion.cs`
- [ ] Results page rubric cue text: `Pages/Results.razor`
- [ ] Monitor alarm thresholds (HR > 100, RR > 20, SpO₂ < 92): `Services/VitalStatus.cs`
