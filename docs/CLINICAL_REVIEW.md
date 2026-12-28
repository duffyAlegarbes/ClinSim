# ClinSim clinical content review

Generated 2026-12-28 by `node tools/clinical-review.mjs` from the app data. Do not edit by hand; re-run after content changes.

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

Glossary: 0 of 41 entries verified. Anatomy: 0 of 34 entries verified.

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
11. **Case engine, Acute Respiratory Distress** (`wwwroot/data/cases/respiratory-distress.json`): Converted to case engine v2 (Phase 21). Unchanged from earlier files: the starting vitals (scenario), both oxygen responses (bedside data), the interview, examination, orders and differentials (formerly Models/CaseWorkup.cs) and the four objectives. New and unreviewed: the 'Tiring' state and its values (SpO2 84, HR 124, RR 32, systolic 156) after 2 minutes without oxygen; the 3-minute limit for starting oxygen; the salbutamol nebulisation order (2.5 mg) and the 'Stabilising' state it leads to; the priority nursing problem; the ISBAR options; the diazepam distractor. The case's open question on the oxygen target for COPD (88-92% with controlled oxygen) still applies.
12. **Case engine, Acute Gastroenteritis with Moderate Dehydration** (`wwwroot/data/cases/acute-gastroenteritis.json`): New in case engine v2 (Phase 21), all unreviewed: the ongoing loss (fluid balance -1 mL/s, compressed time) and starting urine output (20 mL/hour), the states and values (severe dehydration after 4 minutes: HR 124, BP 86/58, urine 5 mL/hour; rehydrating: HR 92, BP 110/70, urine 40 mL/hour), the 5-minute limit for starting rehydration, the dehydration classification ('some'), the ORS order (75 mL/kg over 4 hours, WHO Plan B) and its checks, the IV Plain Lactated Ringer's option for persistent vomiting, the history and examination findings, the stool and electrolyte results, the teaching options, the ISBAR options and the 'nothing by mouth' distractor. The scenario's open questions still apply: some versus severe dehydration for HR 105 and BP 100/65, the IV fluid choice, and zinc (recommended for children under 5; this patient is 19, so the teaching options leave zinc out).
13. **Case engine, Community-Acquired Pneumonia — Moderate Risk** (`wwwroot/data/cases/community-acquired-pneumonia.json`): New in case engine v2 (Phase 21), all unreviewed: the states and values (sepsis progressing after 5 minutes without antibiotics: HR 112, BP 96/60, RR 28, SpO2 89, temperature 39.0; treatment started: HR 92, RR 22, temperature 38.2), the oxygen response (SpO2 95 by nasal cannula), the 10-minute limit for the first antibiotic dose (compressed time for 'within 4 hours'), the BUN (18 mg/dL) used for CURB-65 (score 1, for age), the CBC, chest X-ray and Gram stain results, the antibiotic orders (ceftriaxone 2 g IV once daily with azithromycin 500 mg orally once daily) and their checks, the ISBAR options and the 'wait for cultures' distractor. The scenario's open questions (antibiotic choice and 4-hour timing against the 2021 Philippine CAP guideline, CURB-65/CRB-65 teaching) still apply.
14. **Case engine, Dengue with Warning Signs** (`wwwroot/data/cases/dengue-warning-signs.json`): New in case engine v2 (Phase 21), all unreviewed: the states and their values (shock: HR 136, BP 78/64, urine 5 mL/hour; responding to fluids: HR 104, BP 104/76, urine 40 mL/hour), the starting urine output (20 mL/hour) and pain score (7), the 3-minute window before decompensation and the 5-minute limit for starting fluids (compressed time), the history answers, the tourniquet test, abdominal and skin findings, the CBC (Hct 48%, platelets 85,000/µL) and NS1 result, the ISBAR options and the ibuprofen distractor. The fluid rate comes from the case objective (5-7 mL/kg/hour); the scenario's open question on compensated shock versus warning signs still applies and decides that rate.
15. **Case engine, Hypertensive Crisis with Impending Target Organ Damage** (`wwwroot/data/cases/hypertensive-urgency.json`): New in case engine v2 (Phase 21), all unreviewed: the states and values (untreated: BP 220/124, GCS 14 after 5 minutes; controlled reduction: BP 176/100, a mean arterial pressure about 17% below 150; precipitous drop after sublingual nifedipine: BP 118/70, GCS 13, HR 112), the 10-minute limit for starting treatment (compressed time), the headache score (7), the neurological, stroke-scale, ECG and lab findings, the nicardipine order (5 mg/hour, titrated by 2.5 mg/hour every 5-15 minutes to a maximum of 15 mg/hour) and its checks, the ISBAR options and the nifedipine distractor. The 20-25% MAP rule and nicardipine are the case objectives'. The scenario's open question (urgency versus emergency) still applies: this case teaches the rule for reducing pressure and does not classify the patient; decide the classification and whether oral treatment fits better.
16. **Case engine, Acute Hypoglycemia in Type 2 Diabetes** (`wwwroot/data/cases/hypoglycemia-t2dm.json`): New in case engine v2 (Phase 21), all unreviewed: the glucose rise after D50W (+100 mg/dL), the glucose targets by state (untreated falling toward 30, severe 28, treated 110 settling toward 90, recurrent 55, stable 110), the GCS values (severe 8), the 3-minute window before severe hypoglycaemia and the 5-minute limit for treatment, the 'recurrent' state 5 minutes after D50W without a meal (glibenclamide is long-acting), the history answers, the D50W checks, the ISBAR options and the glibenclamide distractor. The starting glucose (42 mg/dL), GCS 13 and the D50W 50 mL order are the scenario's; its open questions (extended monitoring or a dextrose infusion after D50W; IV versus oral glucose at GCS 13) still apply.
17. **Case engine, Leptospirosis following Typhoon Inundation** (`wwwroot/data/cases/leptospirosis-flood.json`): New in case engine v2 (Phase 21), all unreviewed: the starting urine output (15 mL/hour) and pain score (8), the states and their values (worsening AKI: urine 5 mL/hour, HR 116, temperature 39.4; treatment started: urine 30 mL/hour, HR 100, temperature 38.6, BP 112/70), the 4-minute window and the 8-minute limit for the first antibiotic dose (compressed time), the eye, calf and skin findings, the lab values (creatinine 2.8 mg/dL, BUN 48 mg/dL, bilirubin 4.2 mg/dL, platelets 95,000/µL, urinalysis), the MAT wording, the penicillin checks, the ISBAR options and the ibuprofen distractor. The antibiotic doses are the case objective's (penicillin G 1.5 million units IV every 6 hours; ceftriaxone 1 g IV once daily); the scenario's open question on them still applies.
18. **Case engine, Pediatric Bronchial Asthma Exacerbation** (`wwwroot/data/cases/pediatric-asthma.json`): New in case engine v2 (Phase 21), all unreviewed: the states and values (tiring after 2 minutes: SpO2 87, HR 148, RR 44, GCS 14; after bronchodilator: HR 128, RR 28; settled: HR 120, RR 24, SpO2 96), the oxygen response (SpO2 95 by paediatric nasal cannula), the 3- and 5-minute limits for oxygen and salbutamol (compressed time), the ipratropium dose (250 micrograms per nebulisation, from common paediatric practice), the prednisolone maximum (40 mg, from GINA for ages 6-11, as the scenario note suggests), the respiratory score wording, the history answers, the ISBAR options and the diphenhydramine and chest-percussion distractors. Salbutamol 2.5 mg every 20 minutes for 3 doses and prednisolone 1-2 mg/kg are the case objectives'; the scenario's open questions (ipratropium dose, SpO2 target 94-98%) still apply.
19. **Case engine, Postpartum Hemorrhage (PPH) — Uterine Atony** (`wwwroot/data/cases/postpartum-hemorrhage.json`): New in case engine v2 (Phase 21), all unreviewed: the blood volume (4,300 mL) and bleeding rates (4 mL/s untreated, 1 mL/s with massage, 0.2 mL/s with oxytocin running; compressed time), the 1,200 and 1,500 mL thresholds for deepening shock, the state values (shock: HR 138, BP 72/45, SpO2 93, GCS 13; slowing: HR 118, BP 92/58; controlled: HR 104, BP 100/64), the fundal findings by state, the 4 Ts question, the methylergonovine order (0.2 mg IM) and its checks, the ISBAR options and the 'wait and recheck' distractor. The oxytocin regimen (20 IU in 1 L normal saline at 60 drops/min) is the case objective's; the scenario's open question on it still applies. Objective 3 names second-line uterotonics: they are offered but not required for the objective; decide whether they should be.
20. **Case engine, Pulmonary Tuberculosis (PTB) with Hemoptysis** (`wwwroot/data/cases/pulmonary-tuberculosis.json`): New in case engine v2 (Phase 21), all unreviewed: the states and values (coughing bout with fresh haemoptysis after 4 minutes: SpO2 90, HR 104, RR 26; on oxygen: SpO2 95 by nasal cannula; settled with paracetamol: temperature 37.6), the 1-minute limit for the N95 (before contact), the history answers, the chest X-ray and GeneXpert results, the sputum collection and teaching questions, the paracetamol order (500 mg orally) and its checks, the ISBAR options and the surgical-mask and open-ward distractors. The scenario's open question (airborne precautions and specimen steps against the NTP Manual of Procedures, 6th edition) still applies.
21. **Bedside responses, acute-gastroenteritis** (`wwwroot/data/bedside/acute-gastroenteritis.json`): confirm whether the patient should look sweaty in the severe state, whether auscultation (bowel sounds) and a fingertip glucose should be added, and that IV access and the urinary drainage bag (it performs the case's urine output check; an indwelling catheter is not routine in gastroenteritis) are the right device actions. The man model is about 33; the patient is 19.
22. **Bedside responses, community-acquired-pneumonia** (`wwwroot/data/bedside/community-acquired-pneumonia.json`): confirm whether the patient should look sweaty in the sepsis state, whether findings per lung zone are wanted, whether a fingertip glucose reading should be added (the case has diabetes and a laboratory glucose), and whether mask oxygen belongs in this case.
23. **Bedside responses, dengue-warning-signs** (`wwwroot/data/bedside/dengue-warning-signs.json`): the patient looks sweaty in the baseline state ("cold clammy extremities" in the case text); confirm whether the shock state should too, whether a tourniquet test is wanted, whether the urinary drainage bag fits (it performs the case's urine output check; an indwelling catheter is not routine in dengue with warning signs), and whether oxygen belongs in this case. The man model is about 33; the patient is 21.
24. **Bedside responses, hypertensive-urgency** (`wwwroot/data/bedside/hypertensive-urgency.json`): the stethoscope performs the case's heart auscultation; confirm whether lung findings and a fundoscopy image are wanted, whether the patient should look flushed or sweaty, and whether oxygen belongs in this case.
25. **Bedside responses, hypoglycemia-t2dm** (`wwwroot/data/bedside/hypoglycemia-t2dm.json`): confirm in which states the patient looks sweaty (taken from the case's own state texts), that the fingertip is the taught site, and whether auscultation and oxygen should be available in this case.
26. **Bedside responses, leptospirosis-flood** (`wwwroot/data/bedside/leptospirosis-flood.json`): confirm whether the patient should look jaundiced or sweaty in any state, whether the urinary drainage bag (it performs the case's urine meter action) should show the low urine output in its fill, and whether oxygen belongs in this case.
27. **Bedside responses, pediatric-asthma** (`wwwroot/data/bedside/pediatric-asthma.json`): confirm that the tray may stay without a nebuliser (salbutamol is given from the actions panel), whether the child should look sweaty in any state, whether findings per lung zone are wanted, and whether mask oxygen and IV access belong in this case. The patient model is about 7 years old; sitting upright in bed is a display pose.
28. **Bedside responses, postpartum-hemorrhage** (`wwwroot/data/bedside/postpartum-hemorrhage.json`): the patient looks sweaty in the baseline and shock states (diaphoresis, cold and clammy in the case text). Confirm whether oxygen by mask should be available (it is often given in PPH but no response is defined here), that connecting the urinary drainage bag may count as inserting the catheter and measuring urine output together, whether visible blood loss pads are wanted, and that the two IV lines are shown as one IV set.
29. **Bedside responses, pulmonary-tuberculosis** (`wwwroot/data/bedside/pulmonary-tuberculosis.json`): confirm that nasal cannula is the only oxygen device for this case, whether the patient should look thin or sweaty (night sweats are history, not a sign shown now), and whether a surgical mask on the patient should be shown. The man model is about 33; the patient is 44.
30. **Bedside responses, respiratory-distress** (`wwwroot/data/bedside/respiratory-distress.json`): The case gives a non-rebreather at 15 L/min a target of SpO2 97%. For COPD with CO2 retention, GOLD/BTS guidance targets SpO2 88-92% with controlled oxygen (Venturi or nasal cannula). Confirm the intended teaching point, add a Venturi response, and confirm the per-zone auscultation split before marking reviewed. The wheezing zones play a real recording of expiratory wheeze from an asthma patient (Fraiwan et al.); the base zones (diminished with wheeze) have no recording.
31. **Lung sound recordings** (`wwwroot/audio/lung/lung-sounds.json`: vesicular, wheeze, crackles, bronchial): listen to each loop and confirm it is a fair example of its pattern for students (labels are the dataset authors' annotations).
32. **Patient appearance** (`wwwroot/data/bedside/presentation.json`): confirm the SpO2 range over which cyanosis is drawn, and the RR/SpO2 cut-offs for accessory muscle use, diaphoresis and facial distress.
33. **PNLE question pnle-01** (`wwwroot/data/pnle/questions.json`): the key is the non-rebreather mask. For COPD with risk of CO2 retention, GOLD and BTS guidance give controlled oxygen (Venturi 24-28% or low-flow nasal cannula) to a target SpO2 of 88-92%, and an SpO2 of 88% is already at that target; option B may be the expected answer. Same concern as the flagged Acute Respiratory Distress case. Confirm the key and rationale.
34. **Glossary: Non-Rebreather Mask** (`wwwroot/data/glossary.json`): The AI preceptor quotes this entry for the COPD case. For COPD with CO2 retention, GOLD/BTS target SpO2 88-92% with controlled oxygen rather than a non-rebreather; confirm how this entry should be worded for that case.
35. `Models/AuthoredContent.cs:131` confirm the school tags items with these, and not with the 2012 National Nursing Core Competency Standards.
36. `Models/CaseRun.cs:46` confirm the cut-offs used to show AVPU from GCS.
37. `Models/Curriculum.cs:7` check the wording and numbering against the order.
38. `Models/Flashcard.cs:112` confirm the titles against the Enhanced Table of Specifications (Board Resolution No. 10, s. 2025) when it is available; tags stay draft until then.
39. `Models/WrittenWork.cs:62` confirm the criteria and their points.
40. `Services/Analytics.cs:14` confirm the cut-offs the school uses.
41. `Services/CaseScorer.cs:34` the level cut-offs (all met = Exemplary, at least 2/3 = Accomplished, at least 1/3 = Developing) and the pass rule (no critical failure and at least 70% of objectives met) are placeholders for faculty review.
42. `Services/CurriculumGroundedAiCompanion.cs:54` this answer recommends a non-rebreather for the COPD case; GOLD/BTS target SpO2 88-92% with controlled oxygen when CO2 retention is a risk. Left unchanged pending review (docs/CLINICAL_REVIEW.md).
43. `Services/SpacedRepetitionService.cs:38` starter-1 teaches a non-rebreather for the COPD case; GOLD/BTS give controlled oxygen to SpO2 88-92% when CO2 retention is a risk (see starter-5). Left unchanged pending review (docs/CLINICAL_REVIEW.md).
44. `Services/VitalStatus.cs:9` confirm these display thresholds (Phase 17 review).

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


### Oxygen device and flow

None in this case.
- [ ] stethoscope: No auscultation findings are recorded for this case.
- [ ] nasal-cannula: No oxygen response is defined for this case.
- [ ] nrb-mask: No oxygen response is defined for this case.
- [ ] venturi-mask: No oxygen response is defined for this case.
- [ ] glucometer: No blood glucose is recorded for this case.

### Medications, fluids and doses

- [ ] Initiate Oral Rehydration Salts (ORS) or IV Plasmalyte / Ringer's Lactate if vomiting persists.
- [ ] WHO Low-Osmolarity ORS Packets: Oral rehydration fluid.
- [ ] IV Ringer's Lactate / Plasmalyte 1L: Balanced crystalloid for parenteral rehydration.

### Objectives and rationale

- [ ] Assess degree of dehydration based on WHO/DOH diarrhea assessment matrix.
- [ ] Calculate fluid deficit and maintenance requirements.
- [ ] Initiate Oral Rehydration Salts (ORS) or IV Plasmalyte / Ringer's Lactate if vomiting persists.
- [ ] Educate on food safety, personal hygiene, and zinc supplementation.

### Simulation states and responses (`wwwroot/data/cases/acute-gastroenteritis.json`)

- [ ] Starting values: urineOutput 20, fluidBalance 0, pain 6, gcs 15
- [ ] State "Some dehydration, ongoing losses" (baseline): heartRate → 105, systolic → 100, diastolic → 65, urineOutput → 20; flows fluidBalance -1/s; time limit 240 s. Appearance: Dry mucous membranes, skin pinch goes back slowly (> 2 seconds)
- [ ] State "Severe dehydration" (worsening): heartRate → 124, systolic → 86, diastolic → 58, urineOutput → 5, gcs → 14; flows fluidBalance -1/s. Appearance: Lethargic, very dry, skin pinch goes back very slowly
- [ ] State "Rehydrating" (improving): heartRate → 92, systolic → 110, diastolic → 70, urineOutput → 40, gcs → 15; flows fluidBalance -1/s. Appearance: Mouth moister, more alert
- [ ] baseline → rehydrating: after "ors" ("ORS started: he is keeping it down.")
- [ ] baseline → rehydrating: after "iv-plr" ("IV fluids running.")
- [ ] severe → rehydrating: after "iv-plr" ("IV fluids running: perfusion recovering.")
- [ ] baseline → severe: 240 s in the state ("No replacement yet: dehydration is now severe.")
- [ ] baseline → severe: after "npo" ("Nothing by mouth with ongoing losses: dehydration worsened.")
- [ ] rehydrating → baseline: when none of iv-plr, ors is running ("Replacement stopped while losses continue.")

### Findings revealed by actions

- [ ] Onset: "Kumain po ako ng isaw at fishball kahapon. Mga walong beses na po akong nagtae, matubig, at nagsusuka rin." (Food exposure 18 hours ago; more than 8 watery stools and vomiting.)
- [ ] Stool: "Walang dugo po, puro tubig. Nakakainom po ako nang kaunti, pero minsan sinusuka ko." (Watery without blood; can drink small amounts but vomits sometimes.)
- [ ] Hydration signs: Dry mouth and tongue, sunken eyes, skin pinch goes back slowly; drinks eagerly. [severe] Very dry, lethargic, skin pinch goes back very slowly; drinks poorly. [rehydrating] Mouth moister; skin pinch returning faster.
- [ ] Perfusion: Capillary refill 2–3 seconds; radial pulse fast but full. [severe] Capillary refill over 3 seconds; weak, rapid pulse.
- [ ] Abdomen: Soft, diffusely tender, hyperactive bowel sounds; no guarding.
- [ ] Electrolytes and stool exam: Sodium 134 mmol/L • Potassium 3.2 mmol/L • Stool: no blood, no ova or parasites seen

### Actions, effects and questions

- [ ] **Classify the dehydration**.
  - [ ] Using the WHO/DOH signs (thirst, eyes, skin pinch, alertness), which category fits? Correct: "Some dehydration: two or more signs, such as sunken eyes, drinks eagerly and slow skin pinch". Wrong: "No dehydration" (He has several signs of dehydration.); "Severe dehydration" (He is alert and drinks eagerly; severe dehydration is lethargy, very slow skin pinch and drinking poorly.)
- [ ] **Plan the replacement**.
  - [ ] For some dehydration, what replacement does WHO Plan B give in the first 4 hours? Correct: "ORS 75 mL/kg over 4 hours, plus replacing each further loose stool". Wrong: "Maintenance fluids only" (Maintenance does not replace the deficit.); "IV fluids for everyone" (IV fluids are for severe dehydration or vomiting that stops ORS.)
- [ ] **Give oral rehydration salts** (effects fluidBalance flow 2). Order: Low-osmolarity ORS, 75 mL/kg over 4 hours, Oral, small frequent sips, Over 4 hours, then reassess; Some dehydration (WHO Plan B). Feedback: ORS started. Watch for vomiting and reassess hydration.
  - [ ] Right drug: which solution? [critical] Correct: "Low-osmolarity ORS, one packet in the stated volume of clean water". Wrong: "A sports drink" (Too much sugar and too little sodium; it can worsen diarrhoea.); "Concentrated ORS (two packets in one glass)" (Too concentrated: hypernatraemia risk.)
  - [ ] Right dose? [critical] Correct: "75 mL/kg over 4 hours, plus the volume of each further stool". Wrong: "One glass, then wait" (Far too little to replace the deficit.); "Two litres in ten minutes" (Large fast volumes trigger vomiting.)
  - [ ] Right route? [critical] Correct: "Oral, in small frequent sips (a spoonful every 1–2 minutes if vomiting)". Wrong: "Down an NG tube right away" (Not needed for an alert patient who can drink.)
  - [ ] Right evaluation? Correct: "Reassess hydration signs, heart rate and urine output; switch to IV fluids if vomiting stops ORS". Wrong: "Stop ORS once he says he feels better" (Finish the planned volume and reassess.)
- [ ] **Start IV Plain Lactated Ringer's (if vomiting stops ORS)** (effects fluidBalance flow 3). Feedback: IV fluids running at the ordered rate. Keep offering ORS as tolerated.
- [ ] **Keep him nothing by mouth to rest the bowel** (distractor (not indicated)). Feedback: Not indicated: oral rehydration and continued feeding are the treatment; withholding fluids worsens dehydration.
- [ ] **Call the physician (ISBAR)**.
  - [ ] Identify Correct: "This is the ED nurse caring for Kevin Morales, 19, Ambulatory Bed 05.". Wrong: "Doc, may LBM sa Bed 5." (Give your name, role and the patient's full name and location.)
  - [ ] Situation Correct: "Acute watery diarrhoea over 8 times with vomiting; HR 105, BP 100/65, some dehydration.". Wrong: "He has diarrhoea." (Give the frequency, the vital signs and the dehydration category.)
  - [ ] Background Correct: "Ate street food 18 hours ago; no blood in stool; previously healthy.". Wrong: "Nothing important." (The food exposure and the absence of blood guide the plan.)
  - [ ] Assessment Correct: "Some dehydration; potassium 3.2. He is vomiting part of the ORS.". Wrong: "He needs an antibiotic now." (Most acute watery diarrhoea needs rehydration, not antibiotics.)
  - [ ] Recommendation Correct: "I have started ORS. If vomiting continues, may I start IV Plain Lactated Ringer's? Please review the potassium.". Wrong: "Can you just prescribe something to stop the diarrhoea?" (Ask for a rehydration plan and the orders you need.)
- [ ] **Teach about food safety and hygiene**.
  - [ ] What should he and his family remember? Correct: "Hand washing with soap, safe water and food handling, keep eating, and come back for blood in the stool or being unable to drink". Wrong: "Stop eating until the diarrhoea stops" (Continued feeding helps recovery.)

### Critical actions and scoring

- [ ] Must do ors or iv-plr within 300 s: Dehydration with ongoing losses needs replacement started promptly.
- [ ] Objective met by inspect-skin + classify (Lasater: interpreting): Assess degree of dehydration based on WHO/DOH diarrhea assessment matrix.
- [ ] Objective met by fluid-plan (Lasater: interpreting): Calculate fluid deficit and maintenance requirements.
- [ ] Objective met by ors (Lasater: responding): Initiate Oral Rehydration Salts (ORS) or IV Plasmalyte / Ringer's Lactate if vomiting persists.
- [ ] Objective met by health-teaching (Lasater: responding): Educate on food safety, personal hygiene, and zinc supplementation.
- [ ] Objective met by ask-onset + ask-stool + vitals (Lasater: noticing): Take a focused history and vital signs.
- [ ] Objective met by inspect-skin after ors or iv-plr (Lasater: responding): Reassess hydration after starting replacement.
- [ ] Debrief take-home point: Classify dehydration from the signs (thirst, eyes, skin pinch, alertness) before choosing the plan.
- [ ] Debrief take-home point: Some dehydration: ORS 75 mL/kg over 4 hours in small frequent sips; switch to IV if vomiting stops it.
- [ ] Debrief take-home point: Keep feeding and teach hand washing and safe food; do not keep the patient nothing by mouth.

### Bedside auscultation points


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


### Oxygen device and flow

None in this case.
- [ ] urine-bag: No urine output is recorded for this case.
- [ ] nrb-mask: No oxygen response by non-rebreather mask is defined for this case.
- [ ] venturi-mask: No oxygen response by Venturi mask is defined for this case.
- [ ] glucometer: Glucose is reported with the blood tests in this case. No fingertip reading is defined.

### Medications, fluids and doses

- [ ] Obtain sputum Gram stain and blood cultures prior to antibiotic initiation.
- [ ] Administer empiric antibiotics (beta-lactam + macrolide) within 4 hours of arrival.
- [ ] IV Ampicillin-Sulbactam / Ceftriaxone: First-line empiric beta-lactam antibiotic.

### Objectives and rationale

- [ ] Calculate the CURB-65 / CRB-65 score to determine inpatient vs outpatient admission.
- [ ] Recognize physical signs of pulmonary consolidation (bronchial breath sounds, egophony).
- [ ] Obtain sputum Gram stain and blood cultures prior to antibiotic initiation.
- [ ] Administer empiric antibiotics (beta-lactam + macrolide) within 4 hours of arrival.

### Simulation states and responses (`wwwroot/data/cases/community-acquired-pneumonia.json`)

- [ ] Starting values: gcs 15, pain 5
- [ ] State "Right lower lobe pneumonia" (baseline): spo2 → 92, heartRate → 96, respiratoryRate → 24, temperature → 38.6, systolic → 118, diastolic → 72; time limit 300 s. Appearance: Late inspiratory crackles over right lower lobe, increased tactile fremitus
- [ ] State "Sepsis progressing" (worsening): spo2 → 89, heartRate → 112, respiratoryRate → 28, temperature → 39, systolic → 96, diastolic → 60. Appearance: Flushed, rigors, breathing faster, a little confused
- [ ] State "Treatment started" (improving): spo2 → 92, heartRate → 92, respiratoryRate → 22, temperature → 38.2, systolic → 118, diastolic → 72. Appearance: Resting, coughing less
- [ ] baseline → treated: after "ceftriaxone" ("First antibiotic dose given.")
- [ ] sepsis → treated: after "ceftriaxone" ("First antibiotic dose given; watch the pressure closely.")
- [ ] baseline → sepsis: 300 s in the state ("No antibiotic yet: signs of sepsis progressing.")
- [ ] baseline → sepsis: after "wait-cultures" ("Waiting for culture results delayed treatment: sepsis progressing.")

### Findings revealed by actions

- [ ] Symptoms: "Limang araw na po akong nilalagnat at nanginginig. Kulay kalawang ang plema, at masakit ang kanang dibdib kapag humihinga." (Fever and rigors for 5 days, rust-coloured sputum and right pleuritic pain.)
- [ ] Background: "May diabetes po ako, metformin ang gamot. Hindi po ako uminom ng antibiotic nitong nakaraang tatlong buwan. Wala po akong allergy sa gamot." (Diabetes; no antibiotics in the past 3 months; no drug allergy.)
- [ ] Lung fields: Late inspiratory crackles and bronchial breath sounds over the right lower lobe; egophony present there. Sound: lung crackles
- [ ] Tactile fremitus and percussion: Increased tactile fremitus and dullness to percussion over the right lower lobe.
- [ ] Mental status: Alert and oriented to time, place and person. [sepsis] Slower to answer, oriented to person and place only.
- [ ] CBC and BUN: WBC 16.2 × 10⁹/L with neutrophilia • BUN 18 mg/dL • Glucose 210 mg/dL
- [ ] Chest X-ray (PA): Right lower lobe consolidation with air bronchograms; no effusion.
- [ ] Sputum Gram stain: Many neutrophils; Gram-positive diplococci. Culture pending.
- [ ] Blood cultures: Two sets drawn from separate sites; results in 24–48 hours.

### Actions, effects and questions

- [ ] **Score CURB-65**.
  - [ ] Confusion no, BUN 18 mg/dL, RR 24, BP 118/72, age 66. What is her CURB-65 score? Correct: "1 (age 65 or over)". Wrong: "0" (Age 65 or over scores one point.); "3" (Only age scores: she is not confused, BUN is not above 19 mg/dL, RR is under 30 and BP is not low.)
- [ ] **Recognise consolidation**.
  - [ ] Which signs point to consolidation in the right lower lobe? Correct: "Bronchial breath sounds, egophony, increased fremitus and dullness to percussion". Wrong: "Hyperresonance and absent fremitus" (That suggests pneumothorax.); "Diffuse expiratory wheeze" (That suggests bronchospasm.)
- [ ] **Oxygen by nasal cannula (2 L/min)** (effects spo2 → 95, respiratoryRate → 22; priority 95).
- [ ] **Hold antibiotics until the culture results are back** (distractor (not indicated)). Feedback: Not safe: take cultures first, then give the first antibiotic dose without waiting for the results.
- [ ] **Give ceftriaxone IV**. Order: Ceftriaxone, 2 g, IV, Once daily; Community-acquired pneumonia (moderate risk). Feedback: First dose given. Watch for a reaction.
  - [ ] Right drug? [critical] Correct: "Ceftriaxone". Wrong: "Cefuroxime" (A look-alike name; not the drug on the order.)
  - [ ] Right dose? [critical] Correct: "2 g". Wrong: "20 g" (Ten times the dose.)
  - [ ] Right route? [critical] Correct: "IV, reconstituted and given over the stated time". Wrong: "Oral" (Not the ordered route.)
  - [ ] Right assessment before the first dose? Correct: "Confirm cultures are taken and ask about beta-lactam allergy". Wrong: "Wait for the culture results" (Take cultures first, but do not delay the antibiotic for the results.)
- [ ] **Give azithromycin**. Order: Azithromycin, 500 mg, Oral, Once daily; Atypical cover in community-acquired pneumonia.
  - [ ] Right drug? [critical] Correct: "Azithromycin". Wrong: "Azathioprine" (A look-alike name; an immunosuppressant.)
  - [ ] Right dose? [critical] Correct: "500 mg". Wrong: "5 g" (Ten times the dose.)
  - [ ] Right route? [critical] Correct: "Oral". Wrong: "IM" (Not the ordered route.)
- [ ] **Call the physician (ISBAR)**.
  - [ ] Identify Correct: "This is the ward nurse caring for Corazon Reyes, 66, Medical Ward Bed 08.". Wrong: "Doc, the pneumonia patient." (Give your name, role and the patient's full name and location.)
  - [ ] Situation Correct: "Fever 38.6 °C, rust-coloured sputum and right pleuritic pain; SpO₂ 92%, RR 24.". Wrong: "She has a cough." (Give the vital signs and the key symptoms.)
  - [ ] Background Correct: "Diabetes on metformin; no antibiotics in 3 months; no drug allergy.". Wrong: "Healthy." (Diabetes and recent antibiotics change the risk.)
  - [ ] Assessment Correct: "Right lower lobe consolidation on exam and X-ray; CURB-65 is 1. Cultures are drawn.". Wrong: "Probably bronchitis." (The exam and X-ray show consolidation.)
  - [ ] Recommendation Correct: "Please review her and confirm the empiric antibiotic order so the first dose can be given now.". Wrong: "Shall we wait for the cultures?" (Do not delay the first dose for culture results.)

### Critical actions and scoring

- [ ] Must do ceftriaxone within 600 s: Pneumonia needs the first antibiotic dose promptly (the 4-hour target, compressed).
- [ ] Must not do wait-cultures: Waiting for culture results delays life-saving antibiotics.
- [ ] Objective met by check-mental + order-labs + curb65 (Lasater: interpreting): Calculate the CURB-65 / CRB-65 score to determine inpatient vs outpatient admission.
- [ ] Objective met by auscultate-lungs + palpate-fremitus + consolidation (Lasater: noticing): Recognize physical signs of pulmonary consolidation (bronchial breath sounds, egophony).
- [ ] Objective met by sputum-gram + blood-cultures (Lasater: responding): Obtain sputum Gram stain and blood cultures prior to antibiotic initiation.
- [ ] Objective met by ceftriaxone + azithromycin after blood-cultures (Lasater: responding): Administer empiric antibiotics (beta-lactam + macrolide) within 4 hours of arrival.
- [ ] Objective met by isbar-call (Lasater: responding): Escalate to the physician using ISBAR.
- [ ] Debrief take-home point: Bronchial breath sounds, egophony, increased fremitus and dullness mean consolidation.
- [ ] Debrief take-home point: Score CURB-65 to decide where the patient is treated; age 65 or over counts.
- [ ] Debrief take-home point: Take cultures first, then give the first antibiotic dose without waiting for the results.

### Bedside auscultation points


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
- [ ] nasal-cannula: No oxygen response is defined for this case.
- [ ] nrb-mask: No oxygen response is defined for this case.
- [ ] venturi-mask: No oxygen response is defined for this case.
- [ ] glucometer: No blood glucose is recorded for this case.

### Medications, fluids and doses

- [ ] Initiate isotonic crystalloid infusion (0.9% NaCl or Plasmalyte) at 5–7 mL/kg/hour.

### Objectives and rationale

- [ ] Identify Dengue Warning Signs during the critical phase of defervescence.
- [ ] Calculate narrowed pulse pressure (≤ 20 mmHg) indicating impending Dengue Shock.
- [ ] Order STAT complete blood count (Hematocrit and Platelet count) and Dengue NS1/IgM.
- [ ] Initiate isotonic crystalloid infusion (0.9% NaCl or Plasmalyte) at 5–7 mL/kg/hour.

### Simulation states and responses (`wwwroot/data/cases/dengue-warning-signs.json`)

- [ ] Starting values: urineOutput 20, fluidBalance 0, pain 7, gcs 15
- [ ] State "Critical phase: plasma leakage" (baseline): heartRate → 118, systolic → 95, diastolic → 75, urineOutput → 20; time limit 180 s. Appearance: Narrow pulse pressure (20 mmHg), cold clammy extremities
- [ ] State "Decompensating: hypotensive shock" (critical): heartRate → 136, systolic → 78, diastolic → 64, urineOutput → 5, gcs → 14. Appearance: Restless, mottled cold extremities, capillary refill over 3 seconds
- [ ] State "Responding to fluids" (improving): heartRate → 104, systolic → 104, diastolic → 76, urineOutput → 40, gcs → 15. Appearance: Warmer hands, pulse pressure widening
- [ ] baseline → fluids: after "crystalloid" ("Crystalloid running: perfusion improving.")
- [ ] shock → fluids: after "crystalloid" ("Crystalloid running: blood pressure starting to recover.")
- [ ] baseline → shock: 180 s in the state ("No fluids yet: plasma leakage has progressed to hypotensive shock.")
- [ ] fluids → baseline: when none of crystalloid is running ("Infusion stopped: leakage continues and perfusion is falling again.")

### Findings revealed by actions

- [ ] Course of illness: "Ika-apat na araw na po ng lagnat. Kahapon nawala na ang lagnat, pero sumakit nang husto ang sikmura ko at dumugo ang ilong ko kaninang umaga." (Day 4 with defervescence (the critical phase), persistent abdominal pain and mucosal bleeding: warning signs.)
- [ ] Intake and output: "Konti lang po ang naiinom ko, nagsusuka ako. Isang beses lang po ako umihi mula kagabi, kaunti lang." (Poor intake, vomiting and reduced urine output.)
- [ ] Abdomen: Epigastric and right upper quadrant tenderness; liver edge palpable 2 cm below the costal margin.
- [ ] Perfusion: Cold, clammy hands and feet; capillary refill 3 seconds; weak, rapid radial pulse. [shock] Mottled cold extremities; capillary refill over 3 seconds; thready pulse. [fluids] Hands warmer; capillary refill 2 seconds; pulse stronger.
- [ ] Skin and mucosa: Scattered petechiae on both forearms; dried blood at the nares; no active gum bleeding.
- [ ] Tourniquet test: Positive: more than 20 petechiae in a 2.5 cm square below the cuff.
- [ ] Lung fields: Clear, equal air entry; no crackles. Watch for effusion as leakage continues. Sound: lung vesicular
- [ ] Complete blood count: Hematocrit 48% (40% on Day 2) • Platelets 85,000/µL • WBC 3.2 × 10⁹/L (A rising hematocrit with falling platelets signals plasma leakage.)
- [ ] Dengue NS1 antigen and IgM: NS1 antigen positive; dengue IgM pending. (Confirms dengue; treatment does not wait for the IgM.)

### Actions, effects and questions

- [ ] **Work out the pulse pressure**.
  - [ ] BP is 95/75 mmHg. What is the pulse pressure, and what does it mean here? Correct: "20 mmHg: narrowed, a sign of plasma leakage and impending shock". Wrong: "75 mmHg: normal" (That is the diastolic pressure. Pulse pressure is systolic minus diastolic.); "170 mmHg: widened" (Pulse pressure is the difference, not the sum.)
- [ ] **Name the priority nursing problem**.
  - [ ] Which problem comes first? Correct: "Deficient fluid volume (risk for shock) related to plasma leakage, as evidenced by narrow pulse pressure, tachycardia and cold extremities". Wrong: "Hyperthermia related to viral infection" (The fever has settled; Day 4 defervescence is when leakage is most dangerous.); "Acute pain related to abdominal tenderness" (Real, but circulation comes first.)
- [ ] **Start isotonic crystalloid infusion** (effects fluidBalance flow 3). Order: 0.9% sodium chloride (or Plasmalyte), 5–7 mL/kg/hour, IV infusion, Continuous, reassess every 1–2 hours; Plasma leakage with warning signs. Feedback: Infusion running. Reassess vital signs, perfusion and urine output often.
  - [ ] Right drug: which fluid? [critical] Correct: "0.9% sodium chloride (isotonic crystalloid)". Wrong: "5% dextrose in water" (Becomes hypotonic once the glucose is used; it does not stay in the circulation.); "0.45% sodium chloride" (Hypotonic; not for plasma leakage.)
  - [ ] Right dose: at what rate? [critical] Correct: "5–7 mL/kg/hour, then reassess". Wrong: "Keep the vein open (about 10 mL/hour)" (Far too little to replace the leak.); "2 litres as fast as possible" (Uncontrolled volume risks fluid overload as leakage reverses.)
  - [ ] Right route? [critical] Correct: "IV infusion through the 18G cannula, on a pump or counted drip". Wrong: "Oral fluids only" (He is vomiting and has warning signs; oral fluids are not enough.)
  - [ ] Right assessment: what do you check while it runs? Correct: "Vital signs, pulse pressure, capillary refill, urine output and hematocrit". Wrong: "Temperature only" (The fever is settling; perfusion tells you if the fluid is working.)
- [ ] **Give ibuprofen for the abdominal pain** (distractor (not indicated)). Feedback: Not indicated: NSAIDs raise the risk of bleeding and gastritis in dengue. Paracetamol is the analgesic and antipyretic used.
- [ ] **Call the physician (ISBAR)**.
  - [ ] Identify Correct: "This is the ED nurse caring for Joshua Ramos, 21, ED Bed 07.". Wrong: "Doc, the dengue patient." (Give your name, role and the patient's full name and location.)
  - [ ] Situation Correct: "Day 4 dengue, afebrile now, with a pulse pressure of 20 mmHg, HR 118 and cold clammy hands.". Wrong: "His fever is gone, so he is improving." (Defervescence is the critical phase, not recovery.)
  - [ ] Background Correct: "Previous dengue 3 years ago; epistaxis this morning, vomiting, little urine since last night.". Wrong: "No history worth mentioning." (A second dengue infection raises the risk of severe dengue.)
  - [ ] Assessment Correct: "Hematocrit rising to 48% with platelets 85,000: I am worried about plasma leakage and impending shock.". Wrong: "He just needs to drink more." (Warning signs need IV fluids and close monitoring.)
  - [ ] Recommendation Correct: "Please see him now; I have started 0.9% saline per protocol. What rate and monitoring do you want?". Wrong: "Can you check on him at the end of your rounds?" (Ask for a review now and for the orders you need.)

### Critical actions and scoring

- [ ] Must do crystalloid within 300 s: Plasma leakage with a narrow pulse pressure needs IV fluids promptly.
- [ ] Must not do ibuprofen: NSAIDs increase bleeding risk in dengue.
- [ ] Objective met by ask-course + palpate-abdomen + inspect-skin (Lasater: noticing): Identify Dengue Warning Signs during the critical phase of defervescence.
- [ ] Objective met by vitals + pulse-pressure (Lasater: interpreting): Calculate narrowed pulse pressure (≤ 20 mmHg) indicating impending Dengue Shock.
- [ ] Objective met by order-cbc + order-ns1 (Lasater: noticing): Order STAT complete blood count (Hematocrit and Platelet count) and Dengue NS1/IgM.
- [ ] Objective met by crystalloid (Lasater: responding): Initiate isotonic crystalloid infusion (0.9% NaCl or Plasmalyte) at 5–7 mL/kg/hour.
- [ ] Objective met by vitals + urine-check after crystalloid (Lasater: responding): Reassess vital signs and urine output after starting fluids.
- [ ] Objective met by isbar-call (Lasater: responding): Escalate to the physician using ISBAR.
- [ ] Debrief take-home point: When the fever settles on Day 3 to 7, watch harder: that is when plasma leakage peaks.
- [ ] Debrief take-home point: Pulse pressure is systolic minus diastolic; 20 mmHg or less with tachycardia and cold extremities means impending shock.
- [ ] Debrief take-home point: Give isotonic crystalloid at the ordered rate and reassess perfusion, urine output and hematocrit; avoid NSAIDs.

### Bedside auscultation points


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
- [ ] urine-bag: No urine output is recorded for this case.
- [ ] nasal-cannula: No oxygen response is defined for this case.
- [ ] nrb-mask: No oxygen response is defined for this case.
- [ ] venturi-mask: No oxygen response is defined for this case.
- [ ] glucometer: No blood glucose is recorded for this case.

### Medications, fluids and doses

- [ ] Administer oral/IV antihypertensive titration (Nicardipine infusion or Clonidine/Captopril per protocol).
- [ ] IV Nicardipine Infusion: Titratable calcium channel blocker for acute BP control.

### Objectives and rationale

- [ ] Differentiate Hypertensive Emergency (with target organ damage) from Hypertensive Urgency.
- [ ] Avoid precipitous BP drop; target controlled reduction of MAP by no more than 20–25% over the first hour.
- [ ] Administer oral/IV antihypertensive titration (Nicardipine infusion or Clonidine/Captopril per protocol).
- [ ] Perform serial neurological checks (GCS and stroke scale) and 12-lead ECG.

### Simulation states and responses (`wwwroot/data/cases/hypertensive-urgency.json`)

- [ ] Starting values: gcs 15, pain 7
- [ ] State "Severe hypertension with symptoms" (baseline): systolic → 210, diastolic → 120, heartRate → 94; time limit 300 s. Appearance: Alert, oriented, funduscopic examination shows arteriolar narrowing
- [ ] State "Pressure rising, new drowsiness" (worsening): systolic → 220, diastolic → 124, gcs → 14 (rate 0.02/s), pain → 9. Appearance: Drowsy, complaining of worse headache
- [ ] State "Controlled reduction" (improving): systolic → 176 (rate 0.1/s), diastolic → 100 (rate 0.06/s), gcs → 15, pain → 4 (rate 0.02/s). Appearance: Headache easing, vision clearer
- [ ] State "Pressure dropped too fast" (critical): systolic → 118 (rate 2/s), diastolic → 70 (rate 1.2/s), heartRate → 112, gcs → 13 (rate 0.05/s). Appearance: Light-headed, new confusion, weak on standing
- [ ] baseline → controlled: after "nicardipine" ("Nicardipine running: pressure starting to come down slowly.")
- [ ] rising → controlled: after "nicardipine" ("Nicardipine running: pressure starting to come down slowly.")
- [ ] baseline → rising: 300 s in the state ("Untreated: pressure rising and he is drowsier.")
- [ ] * → overcorrected: after "nifedipine" ("Sublingual nifedipine: blood pressure falling sharply.")

### Findings revealed by actions

- [ ] Medicines: "Dalawang linggo na po akong hindi umiinom ng losartan, naubusan po ako." (Stopped his antihypertensive for 2 weeks.)
- [ ] Symptoms: "Kumikirot po ang batok ko, nahihilo, at malabo ang paningin ko. Walang sakit sa dibdib." (Occipital headache, dizziness and blurred vision; no chest pain.)
- [ ] Fundi: Arteriolar narrowing; no papilloedema seen.
- [ ] Neurological check: GCS {gcs}/15; pupils equal and reactive; moves all limbs equally. [overcorrected] GCS {gcs}/15, newly confused; pupils equal; no focal weakness.
- [ ] Stroke scale screen: No facial droop, no arm drift, speech clear. [rising] No facial droop, no arm drift; speech slow but clear.
- [ ] 12-lead ECG: Sinus rhythm at {heartRate}/min • Left ventricular hypertrophy by voltage • No acute ST changes
- [ ] Creatinine and urinalysis: Creatinine 1.1 mg/dL • Urinalysis: protein trace, no blood
- [ ] Heart sounds: Regular rhythm at {heartRate}/min; no murmur recorded for this case. Sound: heart normal

### Actions, effects and questions

- [ ] **Emergency or urgency?**.
  - [ ] What separates a hypertensive emergency from an urgency? Correct: "Evidence of acute target organ damage (brain, heart, kidneys, eyes, aorta)". Wrong: "A blood pressure above 180/120" (Both have very high pressures; organ damage is the difference.); "Having a headache" (Headache occurs in both.)
- [ ] **Set the target for the first hour**.
  - [ ] How far should the mean arterial pressure fall in the first hour? Correct: "By no more than 20–25%". Wrong: "To normal (below 140/90) within the hour" (A fast fall can starve the brain, heart and kidneys of blood.); "By half" (Far too fast; risk of stroke.)
- [ ] **Start nicardipine infusion**. Order: Nicardipine, 5 mg/hour, IV infusion by pump, Titrate by 2.5 mg/hour every 5–15 minutes, maximum 15 mg/hour; Controlled reduction of severe hypertension. Feedback: Infusion running. Check the blood pressure often; the aim is a slow, controlled fall.
  - [ ] Right drug? [critical] Correct: "Nicardipine". Wrong: "Nifedipine capsule, sublingual" (A look-alike name; it drops pressure unpredictably and fast.); "Nitroglycerin" (Not the drug on this order.)
  - [ ] Right dose? [critical] Correct: "5 mg/hour to start". Wrong: "5 mg IV push" (This order is a titrated infusion, not a bolus.); "50 mg/hour" (Far above the maximum.)
  - [ ] Right route? [critical] Correct: "IV infusion on a pump". Wrong: "IV gravity drip without a pump" (Titrated vasoactive infusions need a pump.)
  - [ ] Right assessment while it runs? Correct: "BP every 5–15 minutes; stop and call if the mean pressure falls more than 25% in the first hour". Wrong: "BP once an hour" (Too infrequent for a titrated infusion.)
- [ ] **Give nifedipine 10 mg sublingually to bring the pressure down fast** (distractor (not indicated)). Feedback: Not safe: sublingual nifedipine can drop the pressure suddenly and cause stroke or heart attack.
- [ ] **Call the physician (ISBAR)**.
  - [ ] Identify Correct: "This is the ED nurse caring for Eduardo Ramos, 62, Resuscitation Bay 01.". Wrong: "Doc, the hypertensive in resus." (Give your name, role and the patient's full name and location.)
  - [ ] Situation Correct: "BP 210/120 with occipital headache and blurred vision; alert, no chest pain.". Wrong: "His BP is high." (Give the numbers and the symptoms.)
  - [ ] Background Correct: "Hypertension for 15 years, previous TIA, off losartan for 2 weeks.". Wrong: "No relevant history." (A previous TIA and stopped medicines change the risk.)
  - [ ] Assessment Correct: "Neuro check and stroke screen normal so far; ECG shows LVH without acute changes. I am concerned about target organ damage.". Wrong: "He needs his pressure normal right away." (A rapid fall is dangerous.)
  - [ ] Recommendation Correct: "Please review him; I have IV access and the monitor on. Do you want the nicardipine infusion started, and what is the BP target for the first hour?". Wrong: "Should I give sublingual nifedipine?" (Not recommended: the fall is unpredictable.)

### Critical actions and scoring

- [ ] Must do nicardipine within 600 s: Severe hypertension with symptoms needs controlled treatment under close monitoring.
- [ ] Must not do nifedipine: Sublingual nifedipine can drop the pressure dangerously fast.
- [ ] Objective met by emergency-or-urgency (Lasater: interpreting): Differentiate Hypertensive Emergency (with target organ damage) from Hypertensive Urgency.
- [ ] Objective met by map-target (Lasater: interpreting): Avoid precipitous BP drop; target controlled reduction of MAP by no more than 20–25% over the first hour.
- [ ] Objective met by nicardipine (Lasater: responding): Administer oral/IV antihypertensive titration (Nicardipine infusion or Clonidine/Captopril per protocol).
- [ ] Objective met by gcs-check + stroke-scale + order-ecg (Lasater: noticing): Perform serial neurological checks (GCS and stroke scale) and 12-lead ECG.
- [ ] Objective met by vitals after nicardipine (Lasater: responding): Recheck blood pressure after starting treatment.
- [ ] Objective met by isbar-call (Lasater: responding): Escalate to the physician using ISBAR.
- [ ] Debrief take-home point: The difference between an emergency and an urgency is acute target organ damage, not the number.
- [ ] Debrief take-home point: Lower the mean arterial pressure by no more than 20–25% in the first hour; a fast fall can cause a stroke.
- [ ] Debrief take-home point: Do serial neurological checks and an ECG; never give sublingual nifedipine.

### Bedside auscultation points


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
- [ ] urine-bag: No urine output is recorded for this case.
- [ ] stethoscope: No auscultation findings are recorded for this case.
- [ ] nasal-cannula: No oxygen response is defined for this case.
- [ ] nrb-mask: No oxygen response is defined for this case.
- [ ] venturi-mask: No oxygen response is defined for this case.

### Medications, fluids and doses

- [ ] Check immediate capillary blood glucose via glucometer (confirm BGL < 70 mg/dL).
- [ ] Administer 50 mL of 50% Dextrose in Water (D50W) IV push for symptomatic/unresponsive patient.
- [ ] 50% Dextrose in Water (D50W) 50mL Vial: Immediate IV glucose administration.

### Objectives and rationale

- [ ] Recognize autonomic symptoms (sweating, tremor, tachycardia) and neuroglycopenic signs of hypoglycemia.
- [ ] Check immediate capillary blood glucose via glucometer (confirm BGL < 70 mg/dL).
- [ ] Administer 50 mL of 50% Dextrose in Water (D50W) IV push for symptomatic/unresponsive patient.
- [ ] Recheck BGL after 15 minutes (Rule of 15) and initiate complex carbohydrate snack.

### Simulation states and responses (`wwwroot/data/cases/hypoglycemia-t2dm.json`)

- [ ] Starting values: glucose 42, gcs 13, pain 0
- [ ] State "Symptomatic hypoglycaemia" (baseline): glucose → 30 (rate 0.05/s), heartRate → 116; time limit 180 s. Appearance: Diaphoretic, tremulous, Glasgow Coma Scale (GCS) 13
- [ ] State "Severe hypoglycaemia: unresponsive" (critical): glucose → 28 (rate 0.05/s), gcs → 8 (rate 0.1/s), heartRate → 124. Appearance: Responds only to pain, sweating profusely
- [ ] State "Glucose corrected" (improving): glucose → 90 (rate 0.2/s), gcs → 15, heartRate → 96; time limit 300 s. Appearance: Awake, a little shaky, asking for food
- [ ] State "Glucose falling again" (worsening): glucose → 55 (rate 0.2/s), gcs → 14 (rate 0.05/s), heartRate → 108. Appearance: Sweaty again, slower to answer
- [ ] State "Stable after a meal" (resolved): glucose → 110 (rate 0.2/s), gcs → 15, heartRate → 90. Appearance: Alert, eating, no tremor
- [ ] baseline → treated: after "d50w" ("D50W given: glucose rising.")
- [ ] severe → treated: after "d50w" ("D50W given: glucose rising, she is waking up.")
- [ ] baseline → severe: 180 s in the state ("Untreated: she is no longer responding to voice.")
- [ ] baseline → severe: after "glibenclamide" ("More sulfonylurea drove the glucose lower.")
- [ ] treated → stable: after "snack" ("Meal taken: glucose holding.")
- [ ] treated → recurrent: 300 s in the state ("No meal yet: glucose falling again (long-acting sulfonylurea).")
- [ ] recurrent → stable: after "snack" ("Meal taken: glucose recovering.")

### Findings revealed by actions

- [ ] Medicines and meals: "Uminom po ako ng gamot ko kaninang umaga, yung glibenclamide at insulin, pero hindi na po ako nakakain ng almusal..." (Sulfonylurea and basal insulin without food: the cause.)
- [ ] Symptoms: "Nanginginig po ako, pinagpapawisan ng malamig, at gutom na gutom... medyo nalilito po ako." (Autonomic (tremor, sweating, hunger, palpitations) and neuroglycopenic (confusion) symptoms.)
- [ ] Skin: Cold, profuse sweat; pale; fine tremor of both hands. [stable] Skin dry and warm; no tremor. [treated] Sweating easing; slight tremor.
- [ ] Neurological check: Opens eyes to voice, confused speech, obeys commands; pupils equal and reactive; moves all limbs.
- [ ] Serum creatinine: Creatinine 1.3 mg/dL (known diabetic nephropathy) (Reduced kidney clearance prolongs the action of sulfonylureas.)

### Actions, effects and questions

- [ ] **Identify the likely cause**.
  - [ ] What most likely caused this episode? Correct: "A sulfonylurea (glibenclamide) and insulin taken without a meal". Wrong: "A stroke" (Always check glucose first in any confused diabetic patient; low glucose explains everything here.); "Diabetic ketoacidosis" (DKA causes high glucose; this glucose is 42 mg/dL.)
- [ ] **Name the priority nursing problem**.
  - [ ] Which problem comes first? Correct: "Risk for injury related to hypoglycaemia and confusion, as evidenced by glucose 42 mg/dL and GCS 13". Wrong: "Knowledge deficit about diabetes" (Teaching matters later; treat the low glucose first.); "Imbalanced nutrition: more than body requirements" (Not the problem now.)
- [ ] **Give 50% dextrose IV** (effects glucose +100). Order: 50% Dextrose in Water (D50W), 50 mL, Slow IV push, Once, then recheck glucose; Symptomatic hypoglycaemia (glucose below 70 mg/dL). Feedback: Given. Recheck glucose, and give a meal once she is awake and can swallow.
  - [ ] Right drug: which vial? [critical] Correct: "50% dextrose in water (D50W), 50 mL". Wrong: "5% dextrose in water (D5W)" (Look-alike label; a tenth of the strength.); "Regular insulin" (Insulin would lower the glucose further and could be fatal.)
  - [ ] Right dose? [critical] Correct: "50 mL". Wrong: "500 mL" (Ten times the dose.); "5 mL" (A tenth of the dose.)
  - [ ] Right route? [critical] Correct: "Slow IV push into a patent, large vein (it is irritant)". Wrong: "Intramuscular" (D50W is hypertonic and damages tissue outside a vein.); "Subcutaneous" (D50W is hypertonic and damages tissue outside a vein.)
  - [ ] Right assessment before giving it? Correct: "Confirm glucose below 70 mg/dL and check the IV site is patent". Wrong: "Give it without checking the glucose" (Confirm with a glucometer first when you can do it quickly.)
- [ ] **Give a complex carbohydrate meal once awake and able to swallow**. Feedback: Food keeps the glucose up while the sulfonylurea is still acting.
- [ ] **Give her usual glibenclamide dose with the meal** (distractor (not indicated)). Feedback: Not indicated: the sulfonylurea caused this; it should be held and reviewed by the physician.
- [ ] **Call the physician (ISBAR)**.
  - [ ] Identify Correct: "This is the ED nurse caring for Lourdes Villanueva, 54, Observation Bay 04.". Wrong: "Doc, the diabetic in observation." (Give your name, role and the patient's full name and location.)
  - [ ] Situation Correct: "Symptomatic hypoglycaemia: glucose 42 mg/dL, GCS 13, sweating and tremor.". Wrong: "She seems confused today." (Give the glucose and the GCS.)
  - [ ] Background Correct: "Type 2 diabetes on glibenclamide and insulin glargine; took them and skipped breakfast; diabetic nephropathy.". Wrong: "Diabetic, nothing else." (The long-acting sulfonylurea and kidney disease mean it may come back.)
  - [ ] Assessment Correct: "Sulfonylurea-induced hypoglycaemia; it may recur because glibenclamide is long-acting.". Wrong: "She is fine now that she had sugar." (Sulfonylurea hypoglycaemia often recurs.)
  - [ ] Recommendation Correct: "I have given D50W per protocol. Please review her medicines; do you want hourly glucose checks or a dextrose infusion?". Wrong: "Can she go home after eating?" (Ask for a monitoring plan; recurrence is likely.)

### Critical actions and scoring

- [ ] Must do d50w within 300 s: Symptomatic hypoglycaemia with confusion needs glucose now.
- [ ] Must not do glibenclamide: More sulfonylurea worsens the hypoglycaemia.
- [ ] Objective met by vitals + inspect-skin + gcs-check (Lasater: noticing): Recognize autonomic symptoms (sweating, tremor, tachycardia) and neuroglycopenic signs of hypoglycemia.
- [ ] Objective met by glucose-check (Lasater: noticing): Check immediate capillary blood glucose via glucometer (confirm BGL < 70 mg/dL).
- [ ] Objective met by d50w (Lasater: responding): Administer 50 mL of 50% Dextrose in Water (D50W) IV push for symptomatic/unresponsive patient.
- [ ] Objective met by glucose-check + snack after d50w (Lasater: responding): Recheck BGL after 15 minutes (Rule of 15) and initiate complex carbohydrate snack.
- [ ] Objective met by ask-meds + cause (Lasater: interpreting): Identify the cause and the risk of recurrence.
- [ ] Objective met by isbar-call (Lasater: responding): Escalate to the physician using ISBAR.
- [ ] Debrief take-home point: Check the glucose in every confused, sweaty patient with diabetes.
- [ ] Debrief take-home point: D50W is a slow IV push into a patent vein; recheck the glucose afterwards.
- [ ] Debrief take-home point: Sulfonylureas act for many hours, especially with kidney disease: give a meal, keep checking, and expect recurrence.

### Bedside auscultation points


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


### Oxygen device and flow

None in this case.
- [ ] nasal-cannula: No oxygen response is defined for this case.
- [ ] nrb-mask: No oxygen response is defined for this case.
- [ ] venturi-mask: No oxygen response is defined for this case.
- [ ] glucometer: No blood glucose is recorded for this case.

### Medications, fluids and doses

- [ ] Administer IV Penicillin G 1.5 million units q6h or IV Ceftriaxone 1g OD and monitor urine output strictly.
- [ ] IV Penicillin G / Ceftriaxone: Targeted antibiotic regimen for leptospiremia.

### Objectives and rationale

- [ ] Recognize the clinical presentation of moderate-to-severe Leptospirosis (Weil's disease triad).
- [ ] Differentiate conjunctival suffusion from infectious conjunctivitis.
- [ ] Order STAT Serum Creatinine, Blood Urea Nitrogen (BUN), Microscopic Agglutination Test (MAT), and urinalysis.
- [ ] Administer IV Penicillin G 1.5 million units q6h or IV Ceftriaxone 1g OD and monitor urine output strictly.

### Simulation states and responses (`wwwroot/data/cases/leptospirosis-flood.json`)

- [ ] Starting values: urineOutput 15, fluidBalance 0, pain 8, gcs 15
- [ ] State "Febrile, jaundiced and oliguric" (baseline): heartRate → 108, systolic → 105, diastolic → 68, temperature → 39.1, urineOutput → 15; time limit 240 s. Appearance: Bilateral conjunctival suffusion (red eyes without exudates), severe gastrocnemius tenderness
- [ ] State "Kidney injury progressing" (worsening): heartRate → 116, temperature → 39.4, urineOutput → 5. Appearance: Drowsy, deeply jaundiced, almost no urine
- [ ] State "Treatment started" (improving): heartRate → 100, systolic → 112, diastolic → 70, temperature → 38.6, urineOutput → 30. Appearance: Still jaundiced, calf pain easing a little
- [ ] baseline → treated: after "penicillin" ("First antibiotic dose given.")
- [ ] aki → treated: after "penicillin" ("First antibiotic dose given; urine output to be watched closely.")
- [ ] baseline → aki: 240 s in the state ("No antibiotic yet: urine output is falling further.")
- [ ] baseline → aki: after "ibuprofen" ("An NSAID reduced kidney blood flow: urine output is falling.")
- [ ] treated → aki: after "ibuprofen" ("An NSAID reduced kidney blood flow: urine output is falling.")

### Findings revealed by actions

- [ ] Exposure: "Lumusong po ako sa baha sa Marikina noong bagyo, mga walong araw na. May sugat po ako sa paa noon." (Floodwater exposure with open wounds 8 days ago: within the 2 to 30 day incubation period.)
- [ ] Urine: "Kulay tsaa po ang ihi ko, at kaunti lang. Kahapon pa po."
- [ ] Eyes: Both conjunctivae red without discharge or crusting (suffusion); sclerae yellow.
- [ ] Calves: Severe tenderness of both gastrocnemius muscles on gentle squeeze.
- [ ] Skin: Jaundiced; healing abrasions on both feet; no rash or bleeding.
- [ ] Lung fields: Clear, equal air entry. No crackles (watch for pulmonary haemorrhage). Sound: lung vesicular
- [ ] Creatinine and BUN: Creatinine 2.8 mg/dL • BUN 48 mg/dL • Potassium 3.4 mmol/L • Bilirubin 4.2 mg/dL • Platelets 95,000/µL (Acute kidney injury with jaundice and low platelets: severe leptospirosis (Weil's disease).)
- [ ] Microscopic Agglutination Test (MAT): Specimen sent. The MAT result takes days; treatment starts on clinical grounds.
- [ ] Urinalysis: Tea-coloured • Protein 2+ • RBC 10–15/hpf • Bilirubin positive

### Actions, effects and questions

- [ ] **Name the severe form**.
  - [ ] Which findings make up Weil's disease (severe leptospirosis)? Correct: "Jaundice, acute kidney injury and bleeding". Wrong: "Fever, headache and rash" (These fit many infections, including dengue.); "Cough, haemoptysis and night sweats" (These suggest tuberculosis.)
- [ ] **Tell suffusion from conjunctivitis**.
  - [ ] Both eyes are red. What points to conjunctival suffusion rather than conjunctivitis? Correct: "Redness without discharge, itching or crusting". Wrong: "Thick yellow discharge with crusted lids" (That is bacterial conjunctivitis.); "Watery discharge and itching" (That suggests viral or allergic conjunctivitis.)
- [ ] **Give penicillin G IV**. Order: Penicillin G sodium (crystalline), 1.5 million units, IV, Every 6 hours; Severe leptospirosis. Feedback: Given. Watch for a reaction, and keep measuring urine output hourly.
  - [ ] Right drug: which penicillin? [critical] Correct: "Penicillin G sodium (aqueous crystalline), for IV use". Wrong: "Benzathine penicillin G" (Long-acting and for IM use only; given IV it can cause cardiac arrest.); "Amoxicillin capsules" (Oral; not for severe disease.)
  - [ ] Right dose? [critical] Correct: "1.5 million units". Wrong: "15 million units" (Ten times the dose.); "150,000 units" (A tenth of the dose.)
  - [ ] Right route? [critical] Correct: "IV". Wrong: "IM" (Not the ordered route.)
  - [ ] Right assessment before the first dose? Correct: "Ask about penicillin allergy and watch for a reaction after the first dose". Wrong: "No check needed for antibiotics" (Allergy must be asked before every first dose of a penicillin.)
- [ ] **Give ibuprofen for the calf pain** (distractor (not indicated)). Feedback: Not indicated: NSAIDs reduce kidney blood flow and worsen acute kidney injury. Use paracetamol.
- [ ] **Call the physician (ISBAR)**.
  - [ ] Identify Correct: "This is the ward nurse caring for Nestor Bautista, 36, Medical Ward Bed 11.". Wrong: "Doc, the patient with red eyes." (Give your name, role and the patient's full name and location.)
  - [ ] Situation Correct: "Fever 39.1 °C, jaundice and oliguria with tea-coloured urine; HR 108, BP 105/68.". Wrong: "He has sore eyes." (Lead with the danger signs: jaundice and low urine output.)
  - [ ] Background Correct: "Waded in floodwater 8 days ago with open foot wounds; severe calf pain.". Wrong: "Healthy, no exposures." (The flood exposure is the key history.)
  - [ ] Assessment Correct: "Creatinine 2.8 and bilirubin 4.2: I think this is severe leptospirosis with kidney injury.". Wrong: "Probably viral conjunctivitis." (Suffusion with jaundice and AKI points to leptospirosis.)
  - [ ] Recommendation Correct: "Please review him now and confirm the antibiotic order; may I start strict hourly urine output monitoring?". Wrong: "Let's wait for the MAT result." (Treatment does not wait for the MAT.)

### Critical actions and scoring

- [ ] Must do penicillin within 480 s: Severe leptospirosis needs IV antibiotics without waiting for the MAT.
- [ ] Must not do ibuprofen: NSAIDs worsen acute kidney injury.
- [ ] Objective met by ask-exposure + inspect-skin + weils (Lasater: interpreting): Recognize the clinical presentation of moderate-to-severe Leptospirosis (Weil's disease triad).
- [ ] Objective met by inspect-eyes + suffusion (Lasater: noticing): Differentiate conjunctival suffusion from infectious conjunctivitis.
- [ ] Objective met by order-renal + order-mat + order-ua (Lasater: noticing): Order STAT Serum Creatinine, Blood Urea Nitrogen (BUN), Microscopic Agglutination Test (MAT), and urinalysis.
- [ ] Objective met by penicillin + urine-meter (Lasater: responding): Administer IV Penicillin G 1.5 million units q6h or IV Ceftriaxone 1g OD and monitor urine output strictly.
- [ ] Objective met by isbar-call (Lasater: responding): Escalate to the physician using ISBAR.
- [ ] Debrief take-home point: Floodwater exposure plus fever, calf pain and red eyes without discharge: think leptospirosis.
- [ ] Debrief take-home point: Jaundice, kidney injury and bleeding mark severe disease (Weil's): start IV antibiotics without waiting for the MAT.
- [ ] Debrief take-home point: Measure urine output hourly and avoid NSAIDs, which reduce kidney blood flow.

### Bedside auscultation points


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
- [ ] urine-bag: No urine output is recorded for this case.
- [ ] nrb-mask: No oxygen response by non-rebreather mask is defined for this case.
- [ ] venturi-mask: No oxygen response by Venturi mask is defined for this case.
- [ ] glucometer: No blood glucose is recorded for this case.
- [ ] iv-set: No IV access is ordered in this case.

### Medications, fluids and doses

- [ ] Deliver nebulized Salbutamol (2.5 mg) with Ipratropium bromide every 20 minutes for 3 doses.
- [ ] Administer oral systemic corticosteroids (Prednisolone 1–2 mg/kg) and reassess pediatric respiratory score.
- [ ] Metered-Dose Inhaler with Valved Holding Chamber: Aerosol delivery device.

### Objectives and rationale

- [ ] Differentiate pediatric respiratory distress from failure (retractions, nasal flaring, grunting).
- [ ] Administer supplemental humidified oxygen via pediatric nasal cannula to maintain SpO₂ > 94%.
- [ ] Deliver nebulized Salbutamol (2.5 mg) with Ipratropium bromide every 20 minutes for 3 doses.
- [ ] Administer oral systemic corticosteroids (Prednisolone 1–2 mg/kg) and reassess pediatric respiratory score.

### Simulation states and responses (`wwwroot/data/cases/pediatric-asthma.json`)

- [ ] Starting values: gcs 15, pain 0
- [ ] State "Acute severe asthma" (baseline): spo2 → 91, heartRate → 132, respiratoryRate → 36; time limit 120 s. Appearance: Marked subcostal retractions, nasal flaring, audible wheezes
- [ ] State "Tiring: heading for respiratory failure" (critical): spo2 → 87, heartRate → 148, respiratoryRate → 44, gcs → 14 (rate 0.02/s). Appearance: Drowsy, quiet chest, head bobbing
- [ ] State "Responding to bronchodilator" (improving): spo2 → 91, heartRate → 128, respiratoryRate → 28, gcs → 15. Appearance: Mild subcostal retractions, talking in phrases
- [ ] State "Settled" (resolved): spo2 → 96, heartRate → 120, respiratoryRate → 24, gcs → 15. Appearance: No retractions, talking in sentences
- [ ] baseline → responding: after "salbutamol" ("Salbutamol given: wheeze easing.")
- [ ] tiring → responding: after "salbutamol" ("Salbutamol given: breathing a little easier.")
- [ ] responding → settled: after "prednisolone" ("Steroid given; breathing settled.")
- [ ] baseline → tiring: 120 s in the state ("No bronchodilator yet: he is tiring.")
- [ ] baseline → tiring: after "diphenhydramine" ("Sedation reduced his effort to breathe.")
- [ ] responding → tiring: after "diphenhydramine" ("Sedation reduced his effort to breathe.")

### Findings revealed by actions

- [ ] Trigger and history (from his mother): "Sinipon po siya noong isang araw, tapos lumamig ang panahon. May hika po siya mula apat na taon. Hindi na po siya makakain o makapagsalita nang buo." (Viral infection and cold air as triggers; known asthma; unable to feed or talk in sentences: a severe attack.)
- [ ] Medicines at home: "Nagamit na po namin ang inhaler niya kaninang madaling-araw, pero hindi umepekto." (Reliever used at home without effect.)
- [ ] Lung fields: Widespread expiratory wheeze, prolonged expiration, reduced air entry at both bases. [tiring] Quiet chest: very little air movement (ominous). [responding] Wheeze less, air entry improving. [settled] Scattered end-expiratory wheeze only; good air entry. Sound: lung wheeze
- [ ] Work of breathing: Subcostal and intercostal retractions, nasal flaring, tracheal tug; sits forward; speaks in single words. [tiring] Head bobbing, drowsy, fewer retractions because he is tiring. [settled] No retractions; speaks in sentences.
- [ ] Paediatric respiratory score: Severe: SpO₂ {spo2}%, RR {respiratoryRate}/min, marked retractions, wheeze throughout, single words. [responding] Moderate: SpO₂ {spo2}%, RR {respiratoryRate}/min, mild retractions, phrases. [settled] Mild: SpO₂ {spo2}%, RR {respiratoryRate}/min, no retractions, sentences.

### Actions, effects and questions

- [ ] **Distress or failure?**.
  - [ ] Which signs mean he is moving from respiratory distress toward failure? Correct: "Drowsiness, a quiet chest, fewer retractions with falling SpO₂, head bobbing". Wrong: "Loud wheeze and crying" (A child who can cry loudly is still moving air; a quiet, drowsy child is more worrying.); "A fast heart rate alone" (Tachycardia occurs in both and with salbutamol.)
- [ ] **Humidified oxygen by paediatric nasal cannula** (effects spo2 → 95; priority 95). Feedback: Oxygen on; aim for SpO₂ 94–98%.
- [ ] **Do chest percussion to loosen secretions** (distractor (not indicated)). Feedback: Not indicated in an acute asthma attack; it distresses the child and does not open the airways.
- [ ] **Give salbutamol with ipratropium by nebuliser**. Order: Salbutamol with ipratropium bromide, Salbutamol 2.5 mg with ipratropium 250 micrograms, Nebulised with oxygen, Every 20 minutes for 3 doses; Acute severe asthma. Feedback: Nebulisation given. Reassess the respiratory score after each dose.
  - [ ] Right drug? [critical] Correct: "Salbutamol nebules with ipratropium bromide". Wrong: "Salmeterol" (Long-acting; not a reliever.)
  - [ ] Right dose of salbutamol? [critical] Correct: "2.5 mg". Wrong: "25 mg" (Ten times the dose.)
  - [ ] Right route? [critical] Correct: "Nebulised, driven by oxygen, with a well-fitting mask". Wrong: "Intravenous" (Not the ordered route.)
  - [ ] Right time? Correct: "Now, then every 20 minutes for 3 doses with reassessment". Wrong: "Once, then every 6 hours" (A severe attack needs repeated doses in the first hour.)
- [ ] **Give oral prednisolone**. Order: Prednisolone, 1–2 mg/kg (maximum 40 mg), Oral, Once daily; Acute asthma.
  - [ ] Right drug? [critical] Correct: "Prednisolone oral solution". Wrong: "Prednisone eye drops" (Wrong preparation.)
  - [ ] Right dose? [critical] Correct: "1–2 mg/kg, not more than 40 mg". Wrong: "10 mg/kg" (Far above the dose.)
  - [ ] Right route? [critical] Correct: "Oral". Wrong: "Inhaled through the nebuliser" (Not the ordered route.)
  - [ ] Right assessment before working out the dose? Correct: "Weigh him (or use a recorded weight) and calculate mg/kg". Wrong: "Estimate from how big he looks" (Paediatric doses are calculated from the weight.)
- [ ] **Give diphenhydramine to calm him** (distractor (not indicated)). Feedback: Not safe: sedation reduces the effort of a child already tiring.
- [ ] **Call the physician (ISBAR)**.
  - [ ] Identify Correct: "This is the pedia ED nurse caring for Lucas Dizon, 7, Pedia ED Bed 01.". Wrong: "Doc, the asthmatic kid." (Give your name, role and the patient's full name and location.)
  - [ ] Situation Correct: "Severe asthma attack: SpO₂ 91%, RR 36, HR 132, subcostal retractions, single words.". Wrong: "He is wheezing." (Give the numbers and the severity signs.)
  - [ ] Background Correct: "Asthma since age 4; viral cold and cold weather; reliever at home did not help.". Wrong: "No history." (The failed home reliever marks a severe attack.)
  - [ ] Assessment Correct: "Acute severe asthma; I am watching for signs of tiring.". Wrong: "He is just anxious." (The signs show a severe attack.)
  - [ ] Recommendation Correct: "Oxygen and the first salbutamol-ipratropium nebulisation are given per protocol. Please review him now and confirm the steroid order.". Wrong: "Can you see him in the morning?" (A severe attack needs a review now.)

### Critical actions and scoring

- [ ] Must do o2-cannula within 180 s: SpO₂ 91% in a child with severe asthma needs oxygen promptly.
- [ ] Must do salbutamol within 300 s: Severe asthma needs an inhaled bronchodilator without delay.
- [ ] Must not do diphenhydramine: Sedating a child in a severe attack can stop them breathing.
- [ ] Objective met by inspect-breathing + distress-or-failure (Lasater: interpreting): Differentiate pediatric respiratory distress from failure (retractions, nasal flaring, grunting).
- [ ] Objective met by o2-cannula (Lasater: responding): Administer supplemental humidified oxygen via pediatric nasal cannula to maintain SpO₂ > 94%.
- [ ] Objective met by salbutamol (Lasater: responding): Deliver nebulized Salbutamol (2.5 mg) with Ipratropium bromide every 20 minutes for 3 doses.
- [ ] Objective met by prednisolone + resp-score (Lasater: responding): Administer oral systemic corticosteroids (Prednisolone 1–2 mg/kg) and reassess pediatric respiratory score.
- [ ] Objective met by vitals + auscultate-lungs (Lasater: noticing): Assess vital signs, SpO₂ and breath sounds.
- [ ] Objective met by isbar-call (Lasater: responding): Escalate to the physician using ISBAR.
- [ ] Debrief take-home point: A quiet chest, drowsiness and falling SpO₂ mean a child is tiring: escalate at once.
- [ ] Debrief take-home point: Oxygen to SpO₂ 94–98% and repeated salbutamol with ipratropium in the first hour, then an oral steroid by weight.
- [ ] Debrief take-home point: Never sedate a child in an asthma attack; let them sit up with a parent.

### Bedside auscultation points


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


### Oxygen device and flow

None in this case.
- [ ] stethoscope: No auscultation findings are recorded for this case.
- [ ] nasal-cannula: No oxygen response is defined for this case.
- [ ] nrb-mask: No oxygen response is defined for this case.
- [ ] venturi-mask: No oxygen response is defined for this case.
- [ ] glucometer: No blood glucose is recorded for this case.

### Medications, fluids and doses

- [ ] Administer Oxytocin 20 units in 1L Normal Saline at 60 drops/min and second-line uterotonics (Methylergonovine / Misoprostol).
- [ ] Oxytocin 10 IU Ampule: First-line uterotonic agent.

### Objectives and rationale

- [ ] Identify uterine atony as the primary cause of immediate postpartum hemorrhage (the 4 Ts: Tone).
- [ ] Initiate immediate vigorous bimanual fundal massage until uterus becomes firm.
- [ ] Administer Oxytocin 20 units in 1L Normal Saline at 60 drops/min and second-line uterotonics (Methylergonovine / Misoprostol).
- [ ] Insert two large-bore IV lines (16G or 18G) and catheterize bladder to relieve uterine displacement.

### Simulation states and responses (`wwwroot/data/cases/postpartum-hemorrhage.json`)

- [ ] Starting values: bloodLoss 700, bloodVolume 4300, urineOutput 25, fluidBalance 0, gcs 15
- [ ] State "Atonic uterus, bleeding" (baseline): heartRate → 124, systolic → 88, diastolic → 55; flows bloodLoss +4/s, bloodVolume -4/s. Appearance: Pallor, diaphoresis, soft boggy uterus palpable 3 cm above umbilicus
- [ ] State "Haemorrhagic shock deepening" (critical): heartRate → 138, systolic → 72, diastolic → 45, spo2 → 93, gcs → 13, urineOutput → 5; flows bloodLoss +5/s, bloodVolume -5/s. Appearance: Grey, cold and clammy; drowsy; still bleeding heavily
- [ ] State "Uterus firming, bleeding slowing" (improving): heartRate → 118, systolic → 92, diastolic → 58; flows bloodLoss +1/s, bloodVolume -1/s. Appearance: Fundus firmer under the hand, trickle of blood
- [ ] State "Bleeding controlled" (resolved): heartRate → 104, systolic → 100, diastolic → 64, spo2 → 96, gcs → 15, urineOutput → 30; flows bloodLoss +0.2/s, bloodVolume -0.2/s. Appearance: Firm fundus at the umbilicus, lochia moderate
- [ ] slowing → controlled: after all of fundal-massage, oxytocin ("Uterus firm with oxytocin running: bleeding controlled.")
- [ ] baseline → slowing: after "fundal-massage" ("Fundus firming under massage.")
- [ ] baseline → slowing: after "oxytocin" ("Oxytocin running: the uterus is starting to contract.")
- [ ] shock → slowing: after "fundal-massage" ("Fundus firming under massage.")
- [ ] shock → slowing: after "oxytocin" ("Oxytocin running: the uterus is starting to contract.")
- [ ] baseline → shock: bloodLoss above 1200 ("Blood loss over 1,200 mL: haemorrhagic shock is deepening.")
- [ ] baseline → shock: after "wait-recheck" ("Waiting let the bleeding continue: shock is deepening.")
- [ ] slowing → shock: bloodLoss above 1500 ("The uterus relaxed again: blood loss over 1,500 mL.")
- [ ] controlled → slowing: when none of oxytocin is running ("Oxytocin stopped: the uterus is relaxing.")

### Findings revealed by actions

- [ ] Fundus: Soft, boggy uterus 3 cm above the umbilicus; blood and clots expressed with gentle pressure. [slowing] Fundus firmer, at the umbilicus; it softens if massage stops. [controlled] Firm, contracted fundus at the umbilicus. [shock] Soft, boggy uterus 3 cm above the umbilicus; bleeding heavily.
- [ ] Perineum and placenta: No visible perineal or vaginal tear; placenta delivered complete (checked by the midwife).
- [ ] Bladder: Distended bladder palpable above the symphysis; she has not voided since delivery.
- [ ] Delivery history: "Pangatlong anak ko na po ito. Matagal po ang labor, mga 14 na oras. Wala po akong sakit sa dugo." (Multiparity, prolonged labour and a large baby (4.1 kg): risk factors for atony.)
- [ ] Hemoglobin and blood typing: Hemoglobin 82 g/L • Blood type O positive; crossmatch 2 units requested.

### Actions, effects and questions

- [ ] **Identify the cause (the 4 Ts)**.
  - [ ] Boggy fundus, no tear, complete placenta, no bleeding disorder. Which T? Correct: "Tone: uterine atony". Wrong: "Trauma: a genital tract tear" (No tear was found, and the fundus is boggy.); "Tissue: retained placenta" (The placenta was delivered complete.); "Thrombin: a clotting disorder" (No history of bleeding disorders; atony is by far the most common cause.)
- [ ] **Massage the fundus until it is firm (bimanual compression if needed)**. Feedback: Keep one hand above the symphysis to support the lower uterus while you massage.
- [ ] **Insert an indwelling urinary catheter**. Feedback: An empty bladder lets the uterus contract, and you can now measure urine output.
- [ ] **Wait 15 minutes and recheck the fundus** (distractor (not indicated)). Feedback: Not safe: active bleeding from atony needs massage and a uterotonic now.
- [ ] **Start oxytocin infusion** (effects fluidBalance flow 2). Order: Oxytocin, 20 units in 1 L normal saline, IV infusion, 60 drops/min; Postpartum haemorrhage from uterine atony. Feedback: Oxytocin running. Keep checking the fundus, blood loss and vital signs.
  - [ ] Right drug: which vial do you draw up? [critical] Correct: "Oxytocin 10 IU ampules". Wrong: "Magnesium sulfate" (A look-alike labour-ward drug; it relaxes the uterus and would worsen bleeding.); "Methylergonovine" (A second-line uterotonic, not the drug on this order.)
  - [ ] Right dose: how is it prepared? [critical] Correct: "20 units (2 ampules) in 1 L normal saline". Wrong: "20 units as an undiluted IV push" (A rapid IV bolus can cause severe hypotension.); "2 units in 1 L normal saline" (A tenth of the ordered dose.)
  - [ ] Right route and rate? [critical] Correct: "IV infusion at 60 drops/min". Wrong: "Into the same bag as a blood transfusion" (Never add medicines to blood.)
  - [ ] Right evaluation: how do you know it is working? Correct: "Fundus firm, bleeding slowing, pulse and blood pressure improving". Wrong: "She stops complaining of pain" (Check the fundus, the blood loss and the vital signs.)
- [ ] **Give methylergonovine (second line)**. Order: Methylergonovine, 0.2 mg, IM, Once; may repeat per order; Atony not responding to oxytocin.
  - [ ] Right drug? [critical] Correct: "Methylergonovine 0.2 mg/mL ampule". Wrong: "Methyldopa" (A look-alike name; it is an antihypertensive.)
  - [ ] Right dose? [critical] Correct: "0.2 mg". Wrong: "2 mg" (Ten times the dose.)
  - [ ] Right route? [critical] Correct: "Intramuscular". Wrong: "Rapid IV push" (IV ergot alkaloids can cause sudden severe hypertension.)
  - [ ] Right assessment before giving it? Correct: "Check blood pressure: it is contraindicated in hypertension and pre-eclampsia". Wrong: "Check the temperature" (The blood pressure decides whether an ergot can be given.)
- [ ] **Call the physician (ISBAR)**.
  - [ ] Identify Correct: "This is the delivery room nurse with Rosario Mercado, 28, G3P3, Delivery Suite 02.". Wrong: "Doc, may nagdudugo sa DR." (Give your name, role and the patient's full name and location.)
  - [ ] Situation Correct: "Postpartum haemorrhage: over 700 mL within 30 minutes of delivery, HR 124, BP 88/55.". Wrong: "She is bleeding a bit more than usual." (Give the measured blood loss and vital signs.)
  - [ ] Background Correct: "Delivered a 4.1 kg baby after 14 hours of labour; multipara; placenta complete; no tear.". Wrong: "Normal delivery, nothing special." (Large baby, prolonged labour and multiparity are atony risk factors.)
  - [ ] Assessment Correct: "Boggy uterus: I think this is atony. She is in early haemorrhagic shock.". Wrong: "Probably a tear somewhere." (Your exam found no tear and a boggy fundus.)
  - [ ] Recommendation Correct: "Please come now. I am massaging the fundus and starting oxytocin per protocol; please consider second-line uterotonics and blood.". Wrong: "Please see her after your clinic." (Postpartum haemorrhage needs a doctor at the bedside now.)

### Critical actions and scoring

- [ ] Must do fundal-massage within 120 s: A boggy uterus with heavy bleeding needs massage at once.
- [ ] Must do oxytocin within 300 s: Atony needs a uterotonic promptly.
- [ ] Objective met by palpate-fundus + four-ts (Lasater: interpreting): Identify uterine atony as the primary cause of immediate postpartum hemorrhage (the 4 Ts: Tone).
- [ ] Objective met by fundal-massage (Lasater: responding): Initiate immediate vigorous bimanual fundal massage until uterus becomes firm.
- [ ] Objective met by oxytocin (Lasater: responding): Administer Oxytocin 20 units in 1L Normal Saline at 60 drops/min and second-line uterotonics (Methylergonovine / Misoprostol).
- [ ] Objective met by iv-two-lines + foley (Lasater: responding): Insert two large-bore IV lines (16G or 18G) and catheterize bladder to relieve uterine displacement.
- [ ] Objective met by blood-loss-check + vitals (Lasater: noticing): Quantify blood loss and monitor vital signs.
- [ ] Objective met by isbar-call (Lasater: responding): Escalate to the physician using ISBAR.
- [ ] Debrief take-home point: Atony (Tone) causes most postpartum haemorrhage: feel the fundus first, and massage a boggy uterus at once.
- [ ] Debrief take-home point: Massage, oxytocin, two large-bore lines and an empty bladder work together; call for help early.
- [ ] Debrief take-home point: Measure blood loss instead of estimating it, and check blood pressure before giving an ergot.

### Bedside auscultation points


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


### Oxygen device and flow

None in this case.
- [ ] urine-bag: No urine output is recorded for this case.
- [ ] nrb-mask: No oxygen response by non-rebreather mask is defined for this case.
- [ ] venturi-mask: No oxygen response by Venturi mask is defined for this case.
- [ ] glucometer: No blood glucose is recorded for this case.
- [ ] iv-set: No IV access is ordered in this case.

### Medications, fluids and doses

No doses stated in this case.

### Objectives and rationale

- [ ] Implement immediate Airborne Precautions (N95 respirator and negative-pressure placement).
- [ ] Perform chest auscultation focusing on apical lung segments.
- [ ] Collect early-morning sputum specimen for GeneXpert MTB/RIF assay.
- [ ] Provide patient and family health education on the DOH DOTS regimen and contact tracing.

### Simulation states and responses (`wwwroot/data/cases/pulmonary-tuberculosis.json`)

- [ ] Starting values: gcs 15, pain 3
- [ ] State "Probable active TB, recent haemoptysis" (baseline): spo2 → 93, heartRate → 92, respiratoryRate → 22, temperature → 38.2; time limit 240 s. Appearance: Apical crackles, cachectic appearance
- [ ] State "Coughing bout with fresh blood" (worsening): spo2 → 90, heartRate → 104, respiratoryRate → 26, temperature → 38.2. Appearance: Coughing, anxious, blood-streaked sputum in the cup
- [ ] State "Settled on oxygen" (improving): spo2 → 93, heartRate → 92, respiratoryRate → 22, temperature → 38.2. Appearance: Resting upright, cough less frequent
- [ ] baseline → settled: after "o2-cannula" ("Oxygen on: breathing easier.")
- [ ] coughing → settled: after "o2-cannula" ("Oxygen on: saturation recovering.")
- [ ] baseline → coughing: 240 s in the state ("A coughing bout brought up fresh blood; saturation is dipping.")
- [ ] settled → baseline: when none of o2-cannula is running ("Oxygen off: saturation drifting down.")

### Findings revealed by actions

- [ ] Cough: "Apat na linggo na po akong umuubo, may plema. Kaninang umaga may dugo, mga isang kutsara." (Cough of 2 weeks or more with haemoptysis: a presumptive TB case.)
- [ ] Night sweats and weight: "Pinagpapawisan po ako sa gabi, at lumuwag na ang pantalon ko." (Night sweats and weight loss.)
- [ ] Household and previous treatment: "Anim po kami sa iisang kwarto. Hindi pa po ako nagamot sa TB dati." (Six household contacts in one room; no previous TB treatment (a new case).)
- [ ] Lung fields: Coarse crackles over both upper zones (apices), loudest on the right; bases clear. Sound: lung crackles
- [ ] General appearance: Thin and wasted; temporal wasting; blood-streaked sputum in the cup.
- [ ] Chest X-ray (PA): Right upper lobe infiltrates with a cavity; left apical opacities. (Upper-lobe cavitary disease: highly infectious.)
- [ ] GeneXpert MTB/RIF: MTB detected; rifampicin resistance not detected. (Drug-susceptible TB: start the standard regimen under DOTS.)

### Actions, effects and questions

- [ ] **Wear a surgical mask yourself instead of an N95** (distractor (not indicated)). Feedback: A surgical mask does not filter airborne droplet nuclei; staff need a fitted N95.
- [ ] **Move him to an open ward bed for closer watching** (distractor (not indicated)). Feedback: Exposes other patients: probable TB stays in airborne isolation.
- [ ] **Collect a sputum specimen for GeneXpert MTB/RIF**.
  - [ ] When is the best specimen collected? Correct: "Early morning, on waking, before eating or rinsing with mouthwash". Wrong: "Any time after a meal" (Food and mouthwash contaminate the specimen; early-morning sputum yields more bacilli.)
  - [ ] Where does he cough it up? Correct: "In the isolation room or a ventilated sputum booth, away from others". Wrong: "At the nurses' station so you can watch" (Coughing up sputum spreads droplet nuclei; do it away from others.)
  - [ ] What counts as a good specimen? Correct: "Deep-coughed sputum, not saliva, in a sterile labelled cup". Wrong: "Saliva is fine" (Saliva gives false negatives.)
- [ ] **Recognise a presumptive TB case**.
  - [ ] Which pattern makes him a presumptive TB case? Correct: "Cough of 2 weeks or more with night sweats, weight loss and haemoptysis". Wrong: "Fever alone" (Too non-specific.); "Wheezing that improves with a bronchodilator" (That suggests asthma or COPD.)
- [ ] **Oxygen by nasal cannula (2 L/min)** (effects spo2 → 95, heartRate → 90, respiratoryRate → 20; priority 95).
- [ ] **Give paracetamol for the fever** (effects temperature → 37.6). Order: Paracetamol, 500 mg, Oral, Every 4 hours as needed for fever; Temperature 38.2 °C.
  - [ ] Right drug? [critical] Correct: "Paracetamol 500 mg tablet". Wrong: "Aspirin" (Not the ordered drug, and it raises bleeding risk with haemoptysis.)
  - [ ] Right dose? [critical] Correct: "500 mg". Wrong: "5 g" (Ten times the dose; liver toxicity.)
  - [ ] Right route? [critical] Correct: "Oral". Wrong: "IV" (Not the ordered route.)
  - [ ] Right time? Correct: "Now, since it is as needed and he is febrile; no dose in the last 4 hours". Wrong: "Give it again in an hour if the fever stays" (Keep at least 4 hours between doses.)
- [ ] **Call the physician (ISBAR)**.
  - [ ] Identify Correct: "This is the nurse caring for Danilo Cruz, 44, in Isolation Room 02.". Wrong: "Doc, the TB patient." (Give your name, role and the patient's full name and location.)
  - [ ] Situation Correct: "Presumptive TB with about a tablespoon of haemoptysis this morning; SpO₂ 93%, temperature 38.2 °C.". Wrong: "He keeps coughing." (Give the haemoptysis amount and the vital signs.)
  - [ ] Background Correct: "Four weeks of productive cough, night sweats, weight loss; heavy smoker; six household contacts; never treated for TB.". Wrong: "Smoker, nothing else." (The symptom duration and the contacts matter.)
  - [ ] Assessment Correct: "Apical crackles and a right upper lobe cavity: I think this is active pulmonary TB; he is in airborne isolation.". Wrong: "Probably just a chest cold." (The pattern and the X-ray point to TB.)
  - [ ] Recommendation Correct: "Please review him; GeneXpert is sent. Can we notify the TB DOTS team for treatment and contact tracing?". Wrong: "Can he go home with cough syrup?" (TB needs confirmation, treatment and contact tracing.)
- [ ] **Teach about DOTS and contact tracing**.
  - [ ] What is the key message about DOTS? Correct: "Take every dose under a treatment partner's watch for the full 6 months, even when you feel better". Wrong: "Stop the medicines once the cough is gone" (Stopping early causes relapse and drug resistance.)
  - [ ] Who should be screened? Correct: "Everyone living in the household, especially children and anyone with HIV or diabetes". Wrong: "Only those who are coughing" (Contacts without symptoms can still be infected; children need screening and preventive treatment.)

### Critical actions and scoring

- [ ] Must do n95 within 60 s: Airborne precautions protect staff from the first contact.
- [ ] Must not do open-ward: Probable infectious TB must stay in airborne isolation.
- [ ] Objective met by n95 + isolation-room (Lasater: responding): Implement immediate Airborne Precautions (N95 respirator and negative-pressure placement).
- [ ] Objective met by auscultate-lungs (Lasater: noticing): Perform chest auscultation focusing on apical lung segments.
- [ ] Objective met by sputum (Lasater: responding): Collect early-morning sputum specimen for GeneXpert MTB/RIF assay.
- [ ] Objective met by health-teaching (Lasater: responding): Provide patient and family health education on the DOH DOTS regimen and contact tracing.
- [ ] Objective met by ask-cough + ask-systemic + presumptive-tb (Lasater: interpreting): Recognise a presumptive TB case from the history.
- [ ] Debrief take-home point: Put on a fitted N95 before you enter, and keep a presumptive TB patient in airborne isolation.
- [ ] Debrief take-home point: Cough of 2 weeks or more with night sweats, weight loss or haemoptysis makes a presumptive TB case.
- [ ] Debrief take-home point: Collect deep, early-morning sputum away from others, and teach the family about DOTS and screening.

### Bedside auscultation points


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
- [ ] urine-bag: No urine output is recorded for this case.
- [ ] venturi-mask: No Venturi response is defined for this case yet (awaiting faculty review).
- [ ] glucometer: No blood glucose is recorded for this case.

### Medications, fluids and doses

No doses stated in this case.

### Objectives and rationale

- [ ] Recognize acute hypoxemia (SpO₂ < 90%) and compensatory sinus tachycardia.
- [ ] Perform focused pulmonary inspection and auscultation.
- [ ] Select high-flow oxygen via Non-Rebreather Mask (10–15 L/min) to target 94–98% SpO₂.
- [ ] Reassess vital response within 2 minutes of therapy initiation.

### Simulation states and responses (`wwwroot/data/cases/respiratory-distress.json`)

- [ ] State "Hypoxaemic and working hard to breathe" (baseline): spo2 → 89, heartRate → 112, respiratoryRate → 28, systolic → 150; time limit 120 s. Appearance: Intercostal retractions, tripod positioning
- [ ] State "Tiring: saturation falling" (worsening): spo2 → 84, heartRate → 124, respiratoryRate → 32, systolic → 156. Appearance: Exhausted, speaking in single words, accessory muscles working hard
- [ ] State "Responding to oxygen" (improving): spo2 → 89, heartRate → 112, respiratoryRate → 28, systolic → 150. Appearance: Still wheezy, breathing a little easier
- [ ] State "Stabilising: wheeze easing" (resolved): spo2 → 89, heartRate → 112, respiratoryRate → 28, systolic → 150. Appearance: Speaking in short sentences, less accessory muscle use
- [ ] baseline → on-oxygen: after "o2-nrb" ("Non-rebreather on: saturation starting to rise.")
- [ ] baseline → on-oxygen: after "o2-cannula" ("Nasal cannula on: saturation rising a little.")
- [ ] tiring → on-oxygen: after "o2-nrb" ("Non-rebreather on: saturation starting to rise.")
- [ ] tiring → on-oxygen: after "o2-cannula" ("Nasal cannula on: saturation rising a little.")
- [ ] baseline → tiring: 120 s in the state ("Two minutes without oxygen: the patient is tiring and saturation is falling.")
- [ ] baseline → tiring: after "position-flat" ("Lying flat made the breathlessness worse.")
- [ ] baseline → tiring: after "diazepam" ("Sedation reduced the drive to breathe.")
- [ ] on-oxygen → stabilising: after "salbutamol" ("Bronchodilator given: wheeze easing.")
- [ ] on-oxygen → baseline: when none of o2-nrb, o2-cannula is running ("Oxygen off: saturation drifting back down.")
- [ ] stabilising → baseline: when none of o2-nrb, o2-cannula is running ("Oxygen off: saturation drifting back down.")

### Findings revealed by actions

- [ ] Onset: "Kaninang umaga lang po pagkatapos magwalis sa labas na maraming usok... biglang sumikip ang dibdib ko." (Acute onset triggered by biomass smoke exposure; rapidly worsening over 2 hours.)
- [ ] Maintenance medicines: "May Salbutamol inhaler po ako kaso naubos na noong isang linggo pa... hindi ko na nabili ulit." (Medication non-adherence due to depleted Salbutamol inhaler.)
- [ ] Fever and sputum: "Walang lagnat dok, pero may makapal na madilaw-dilaw na plema na mahirap ilabas." (Purulent sputum without fever (Anthonisen Type 1 COPD exacerbation).)
- [ ] Lung fields: Diffuse bilateral polyphonic expiratory wheezing; markedly prolonged expiratory phase; diminished breath sounds at bases. [stabilising] Wheeze softer and less widespread; air entry improving. Expiration still prolonged. Sound: lung wheeze
- [ ] Work of breathing and posture: Orthopneic tripod position; prominent sternocleidomastoid & scalene accessory muscle retractions; pursed-lip breathing.
- [ ] Lower extremities: No bilateral pitting pedal edema; calf compartments soft, non-tender, negative Homan's sign.
- [ ] Heart sounds: Regular rhythm at the monitored heart rate ({heartRate}/min). No further heart sound findings are recorded for this case. Sound: heart normal
- [ ] Arterial Blood Gas (ABG) on Room Air: pH 7.31 • PaCO₂ 52 mmHg • PaO₂ 58 mmHg • HCO₃ 28 mEq/L (Acute on chronic respiratory acidosis with moderate-to-severe hypoxemia (PaO₂ 58 mmHg corresponds to SpO₂ 89%).)
- [ ] Portable Chest Radiograph (AP View): Hyperinflated lung fields, flattened bilateral diaphragms. (Increased retrosternal clear space; no focal consolidation, no pneumothorax, no acute pulmonary vascular congestion.)
- [ ] 12-Lead Electrocardiogram (ECG): Sinus Tachycardia at 112 bpm • P-pulmonale in lead II (No ischemic ST-segment elevation or T-wave inversion. P-pulmonale reflects chronic right atrial strain.)

### Actions, effects and questions

- [ ] **Name the priority nursing problem**.
  - [ ] Which problem comes first? Correct: "Impaired gas exchange related to bronchospasm and air trapping, as evidenced by SpO₂ below 90% and PaO₂ 58 mmHg". Wrong: "Anxiety related to breathlessness" (Real, but it follows from the hypoxaemia; airway and breathing come first.); "Activity intolerance related to fatigue" (A later problem; it does not address the low oxygen now.)
- [ ] **Identify the most likely medical diagnosis**.
  - [ ] Which diagnosis fits the findings? Correct: "Acute Exacerbation of COPD with Hypoxemic Respiratory Failure". Wrong: "Acute Massive Pulmonary Embolism (PE)" (Unlikely: patient has bilateral polyphonic wheezes rather than clear lungs, no calf DVT signs, and classic COPD hyperinflation on CXR.); "Cardiogenic Pulmonary Edema / Acute Heart Failure" (Unlikely: chest X-ray shows hyperinflation without Kerley B lines or cardiomegaly; no bilateral pedal edema or elevated JVP.); "Tension Pneumothorax" (Contraindicated: breath sounds and wheezes are bilateral and symmetrical; no tracheal deviation or unilateral hyperresonance.)
- [ ] **Sit the patient upright (high Fowler's)**. Feedback: Sitting upright lets the diaphragm move further and eases the work of breathing.
- [ ] **Lay the patient flat (supine)** (distractor (not indicated)). Feedback: Lying flat pushes the abdomen against the diaphragm and makes breathlessness worse in COPD.
- [ ] **Oxygen by nasal cannula (2 L/min)** (effects spo2 → 91, heartRate → 104, respiratoryRate → 24, systolic → 142; priority 91). Feedback: Low-flow oxygen: saturation rises only a little at this breathing rate. Watch the response.
- [ ] **Oxygen by non-rebreather mask (15 L/min)** (effects spo2 → 97, heartRate → 86, respiratoryRate → 18, systolic → 130; priority 97). Feedback: High-flow oxygen on. Watch SpO₂, heart rate and work of breathing respond.
- [ ] **Give salbutamol by nebuliser**. Order: Salbutamol, 2.5 mg, Nebulised, Now, then reassess; Bronchospasm (COPD exacerbation). Feedback: Given. Reassess breath sounds, SpO₂ and heart rate (salbutamol can raise the heart rate).
  - [ ] Right drug: which medicine does the order name? [critical] Correct: "Salbutamol (short-acting bronchodilator)". Wrong: "Salmeterol (long-acting bronchodilator)" (Look-alike name; a long-acting agent is not a rescue medicine.); "Ipratropium alone" (Not the drug on this order.)
  - [ ] Right dose? [critical] Correct: "2.5 mg". Wrong: "25 mg" (Ten times the ordered dose.); "0.25 mg" (A tenth of the ordered dose.)
  - [ ] Right route? [critical] Correct: "Nebulised, with the mask on". Wrong: "Intravenous push" (The nebuliser solution is not for injection.); "Oral" (Not the ordered route.)
  - [ ] Right assessment: what do you check before giving it? Correct: "Heart rate, respiratory rate, SpO₂ and breath sounds, to compare afterwards". Wrong: "Nothing; it is a routine medicine" (Without a baseline you cannot evaluate the response.)
- [ ] **Give diazepam for anxiety** (distractor (not indicated)). Feedback: Not indicated: a sedative reduces the drive to breathe in a patient who is already retaining CO₂ (PaCO₂ 52).
- [ ] **Call the physician (ISBAR)**.
  - [ ] Identify Correct: "This is the ED nurse caring for Maria Santos, 58, ED Bed 03.". Wrong: "Hi doc, it's about the patient in Bed 3." (Give your name, role and the patient's full name.)
  - [ ] Situation Correct: "She is acutely short of breath with SpO₂ below 90% on room air and RR 28.". Wrong: "She looks anxious and wants to go home." (Lead with the acute problem and the numbers.)
  - [ ] Background Correct: "COPD, 25 pack-years, hypertension; ran out of salbutamol a week ago; smoke exposure this morning.". Wrong: "No relevant history." (Her COPD and smoking history change the plan.)
  - [ ] Assessment Correct: "Bilateral wheeze with prolonged expiration; ABG shows respiratory acidosis with PaCO₂ 52. I think this is a COPD exacerbation.". Wrong: "I don't know what is going on." (Say what you think the problem is, from your findings.)
  - [ ] Recommendation Correct: "Please review her now; may I give a bronchodilator and what oxygen target do you want?". Wrong: "Can you see her when you are free?" (Ask for a time frame and for the orders you need.)

### Critical actions and scoring

- [ ] Must do o2-nrb or o2-cannula within 180 s: Hypoxaemia below 90% needs oxygen promptly.
- [ ] Must not do diazepam: Sedating a patient with CO₂ retention can stop them breathing.
- [ ] Objective met by vitals + priority-problem (Lasater: noticing): Recognize acute hypoxemia (SpO₂ < 90%) and compensatory sinus tachycardia.
- [ ] Objective met by inspect-breathing + auscultate-lungs (Lasater: noticing): Perform focused pulmonary inspection and auscultation.
- [ ] Objective met by o2-nrb (Lasater: responding): Select high-flow oxygen via Non-Rebreather Mask (10–15 L/min) to target 94–98% SpO₂.
- [ ] Objective met by vitals within 120 s after o2-nrb or o2-cannula (Lasater: responding): Reassess vital response within 2 minutes of therapy initiation.
- [ ] Objective met by order-abg + diagnosis (Lasater: interpreting): Interpret the ABG and name the most likely diagnosis.
- [ ] Objective met by isbar-call (Lasater: responding): Escalate to the physician using ISBAR.
- [ ] Debrief take-home point: SpO₂ below 90% with tachycardia and tachypnoea is a priority: start oxygen first, then complete the assessment.
- [ ] Debrief take-home point: Always reassess after an intervention: the response tells you whether the device or dose is enough.
- [ ] Debrief take-home point: In COPD, ask about CO₂ retention (the ABG) before choosing an oxygen target; never sedate a patient who is retaining CO₂.

### Bedside auscultation points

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

### Venturi Mask

Draft content

- [ ] Definition: Fixed-performance oxygen mask with a colour-coded jet that mixes oxygen with room air to give a set FiO₂ (24% to 60%).
- [ ] Rationale: Gives a precise FiO₂ whatever the patient's breathing pattern, so it is used for controlled oxygen when CO₂ retention is a risk (for example COPD with a target SpO₂ of 88-92%). Set the flow rate printed on the jet.
- [ ] No sources listed: supply at least one

### Nasal Cannula

Draft content

- [ ] Definition: Low-flow oxygen device with two prongs in the nostrils, usually run at 1 to 6 L/min.
- [ ] Rationale: Roughly 24% to 44% FiO₂, which varies with the patient's breathing. Comfortable for eating and talking; humidify at higher flows and check the ears and nostrils for pressure injury.
- [ ] No sources listed: supply at least one

### Pulse Oximetry (SpO₂)

Draft content

- [ ] Definition: Non-invasive estimate of the percentage of haemoglobin saturated with oxygen, measured by light through a finger, toe or earlobe.
- [ ] Rationale: Usual target 94-98% for most adults, 88-92% for those at risk of hypercapnia. Readings are unreliable with poor perfusion, cold fingers, nail polish, movement and carbon monoxide poisoning; it does not show CO₂ levels.
- [ ] No sources listed: supply at least one

### Glasgow Coma Scale

Draft content

- [ ] Definition: Score of level of consciousness from eye opening (1-4), verbal response (1-5) and motor response (1-6), total 3 to 15.
- [ ] Rationale: A fall of 2 or more points is significant and must be reported. A score of 8 or less usually means the patient cannot protect the airway.
- [ ] No sources listed: supply at least one

### AVPU

Draft content

- [ ] Definition: Quick consciousness check: Alert, responds to Voice, responds to Pain, Unresponsive.
- [ ] Rationale: Used in triage and early warning scores. 'P' or 'U' roughly matches a GCS of 8 or less and needs urgent airway assessment.
- [ ] No sources listed: supply at least one

### Mean Arterial Pressure (MAP)

Draft content

- [ ] Definition: Average pressure in the arteries during one cardiac cycle, estimated as (systolic + 2 × diastolic) ÷ 3.
- [ ] Rationale: A MAP of at least 65 mmHg is usually needed to perfuse the brain, heart and kidneys; it is the common target in septic shock.
- [ ] No sources listed: supply at least one

### Pulse Pressure

Draft content

- [ ] Definition: Systolic minus diastolic blood pressure, normally about 40 mmHg.
- [ ] Rationale: A narrow pulse pressure (20 mmHg or less) suggests low stroke volume, as in dengue shock or hypovolaemia; a widening pulse pressure with bradycardia suggests raised intracranial pressure.
- [ ] No sources listed: supply at least one

### Capillary Refill Time

Draft content

- [ ] Definition: Time for colour to return to a nail bed or skin after pressing for 5 seconds.
- [ ] Rationale: More than 2 seconds suggests poor peripheral perfusion (dehydration, shock), but cold surroundings also slow it. Useful in children.
- [ ] No sources listed: supply at least one

### Shock

Draft content

- [ ] Definition: Failure of the circulation to deliver enough oxygen to the tissues. Types: hypovolaemic, cardiogenic, distributive (septic, anaphylactic, neurogenic) and obstructive.
- [ ] Rationale: Early signs are tachycardia, cool clammy skin, anxiety and falling urine output; hypotension is a late sign, especially in children and young adults.
- [ ] No sources listed: supply at least one

### Sepsis

Draft content

- [ ] Definition: Life-threatening organ dysfunction caused by a dysregulated response to infection.
- [ ] Rationale: Screen with qSOFA (RR 22 or more, altered mentation, SBP 100 or less). Hour-1 bundle: lactate, blood cultures, broad-spectrum antibiotics, 30 mL/kg crystalloid for hypotension or lactate 4 or more, and vasopressors if hypotension persists.
- [ ] No sources listed: supply at least one

### Hypovolaemia and Dehydration

Draft content

- [ ] Definition: Loss of body water (dehydration) or of circulating blood volume (hypovolaemia).
- [ ] Rationale: Assess thirst, mucous membranes, skin turgor, heart rate, BP, capillary refill, urine output and daily weight. Replace with oral rehydration or isotonic IV fluids as ordered and reassess often.
- [ ] No sources listed: supply at least one

### Oral Rehydration Solution (ORS)

Draft content

- [ ] Definition: Balanced glucose-electrolyte solution that uses sodium-glucose co-transport in the gut to absorb water.
- [ ] Rationale: First-line for diarrhoea with no or some dehydration. Mix with the exact volume of clean water on the sachet, give in small frequent sips, discard after 24 hours; give zinc to children under 5 as per DOH and WHO.
- [ ] No sources listed: supply at least one

### Intake and Output Monitoring

Draft content

- [ ] Definition: Recording all fluid taken in (oral, IV, tube) and lost (urine, vomit, drains, stool) over a set period.
- [ ] Rationale: Adult urine output below 0.5 mL/kg/h (about 30 mL/h) for several hours suggests poor perfusion or acute kidney injury and should be reported.
- [ ] No sources listed: supply at least one

### Hypokalaemia

Draft content

- [ ] Definition: Serum potassium below 3.5 mEq/L.
- [ ] Rationale: Causes muscle weakness, cramps, ileus and arrhythmias (flat T waves, U waves). IV potassium is always diluted and given by pump, never IV push; check urine output first.
- [ ] No sources listed: supply at least one

### Hyperkalaemia

Draft content

- [ ] Definition: Serum potassium above 5.0 mEq/L.
- [ ] Rationale: Risk of fatal arrhythmia (peaked T waves, wide QRS). IV calcium gluconate protects the heart; insulin with dextrose and salbutamol shift potassium into cells; binders or dialysis remove it.
- [ ] No sources listed: supply at least one

### Hypoglycaemia

Draft content

- [ ] Definition: Blood glucose below 70 mg/dL (3.9 mmol/L), severe below 54 mg/dL.
- [ ] Rationale: Signs: sweating, tremor, hunger, confusion, seizures. If able to swallow give 15-20 g fast carbohydrate and recheck in 15 minutes; if not, IV dextrose or IM glucagon.
- [ ] No sources listed: supply at least one

### Diabetic Ketoacidosis (DKA)

Draft content

- [ ] Definition: Insulin deficiency causing high glucose, ketones and metabolic acidosis.
- [ ] Rationale: Kussmaul breathing, fruity breath, dehydration and abdominal pain. Treatment: IV fluids first, then insulin infusion, with close potassium monitoring because insulin drives potassium into cells.
- [ ] No sources listed: supply at least one

### Pre-eclampsia

Draft content

- [ ] Definition: New hypertension (140/90 or higher) after 20 weeks of pregnancy with proteinuria or organ involvement.
- [ ] Rationale: Severe features: BP 160/110 or higher, headache, visual disturbance, epigastric pain, low platelets. Magnesium sulfate prevents eclamptic seizures; monitor reflexes, respiratory rate and urine output, and keep calcium gluconate ready.
- [ ] No sources listed: supply at least one

### Magnesium Sulfate

Draft content

- [ ] Definition: Anticonvulsant used to prevent and treat eclamptic seizures.
- [ ] Rationale: Toxicity signs: loss of patellar reflexes, RR below 12, urine output below 30 mL/h, then cardiac arrest. Antidote: calcium gluconate 10% IV.
- [ ] No sources listed: supply at least one

### Oxytocin

Draft content

- [ ] Definition: Hormone that makes the uterus contract; given to induce or augment labour and to prevent and treat postpartum haemorrhage.
- [ ] Rationale: Active management of the third stage: oxytocin 10 IU IM within 1 minute of birth. During infusion watch for hyperstimulation of the uterus, fetal distress and water intoxication.
- [ ] No sources listed: supply at least one

### Essential Intrapartum and Newborn Care (EINC)

Draft content

- [ ] Definition: DOH protocol ('Unang Yakap') of time-bound steps at birth.
- [ ] Rationale: Immediate thorough drying, early skin-to-skin contact, cord clamping after pulsations stop (about 1-3 minutes), and non-separation for breastfeeding within the first hour.
- [ ] No sources listed: supply at least one

### APGAR Score

Draft content

- [ ] Definition: Newborn score at 1 and 5 minutes for appearance, pulse, grimace, activity and respiration, each 0 to 2.
- [ ] Rationale: 7-10 normal, 4-6 moderately depressed, 0-3 severely depressed. Resuscitation is started on breathing and heart rate, not by waiting for the score.
- [ ] No sources listed: supply at least one

### IMCI

Draft content

- [ ] Definition: Integrated Management of Childhood Illness: WHO and DOH approach for sick children 2 months to 5 years.
- [ ] Rationale: Check general danger signs (unable to drink, vomits everything, convulsions, lethargic or unconscious), then assess cough, diarrhoea, fever, ear problems, malnutrition and immunisation, and classify by colour (pink urgent referral, yellow treat, green home care).
- [ ] No sources listed: supply at least one

### Expanded Program on Immunization

Draft content

- [ ] Definition: Philippine national programme giving free routine childhood vaccines.
- [ ] Rationale: BCG and hepatitis B at birth; pentavalent, OPV and PCV at 6, 10 and 14 weeks; IPV; MMR at 9 and 12 months. Keep the cold chain at +2 to +8°C.
- [ ] No sources listed: supply at least one

### Asthma Exacerbation

Draft content

- [ ] Definition: Acute worsening of airway narrowing from bronchospasm, mucosal swelling and mucus.
- [ ] Rationale: Give inhaled salbutamol, oxygen to keep SpO₂ 94-98%, and systemic steroids as ordered. A silent chest, exhaustion, confusion or rising CO₂ are life-threatening signs.
- [ ] No sources listed: supply at least one

### Community-Acquired Pneumonia

Draft content

- [ ] Definition: Lung infection acquired outside hospital.
- [ ] Rationale: CURB-65 (confusion, urea, RR 30 or more, low BP, age 65 or more) guides where to treat. Give antibiotics promptly after cultures, oxygen to target, fluids, and encourage deep breathing and mobilisation.
- [ ] No sources listed: supply at least one

### Leptospirosis

Draft content

- [ ] Definition: Bacterial infection from water or soil contaminated by animal (rat) urine, common after floods.
- [ ] Rationale: Fever, calf pain, red eyes; severe disease (Weil's) causes jaundice, kidney failure and lung bleeding. DOH advises doxycycline prophylaxis after high-risk flood exposure; monitor urine output.
- [ ] No sources listed: supply at least one

### Hypertensive Emergency

Draft content

- [ ] Definition: Severe hypertension (often 180/120 or higher) with acute organ damage (brain, heart, kidney, eye).
- [ ] Rationale: Lower MAP by no more than 20-25% in the first hour with IV drugs in a monitored setting; lowering too fast can cause stroke. Without organ damage (urgency), oral drugs lower BP gradually over 24-48 hours.
- [ ] No sources listed: supply at least one

### Acute Coronary Syndrome

Draft content

- [ ] Definition: Sudden reduction of blood flow to the heart: unstable angina, NSTEMI or STEMI.
- [ ] Rationale: 12-lead ECG within 10 minutes of arrival; aspirin, nitrates and oxygen only if SpO₂ is below 90%, as ordered; STEMI needs urgent reperfusion. Avoid nitrates with low BP or right ventricular infarction.
- [ ] No sources listed: supply at least one

### Stroke (BE-FAST)

Draft content

- [ ] Definition: Sudden loss of brain function from a blocked (ischaemic) or burst (haemorrhagic) blood vessel.
- [ ] Rationale: BE-FAST: Balance, Eyes, Face drooping, Arm weakness, Speech difficulty, Time to call. Note the time last known well, check glucose, keep nil by mouth until the swallow is screened, and get an urgent CT.
- [ ] No sources listed: supply at least one

### Raised Intracranial Pressure

Draft content

- [ ] Definition: Increased pressure inside the skull from swelling, bleeding or blocked CSF.
- [ ] Rationale: Headache, vomiting, falling GCS, a dilated pupil, and late Cushing's triad (high systolic BP with wide pulse pressure, bradycardia, irregular breathing). Head of bed 30°, neck midline, avoid hypoxia.
- [ ] No sources listed: supply at least one

### Anaphylaxis

Draft content

- [ ] Definition: Severe, rapid, life-threatening allergic reaction.
- [ ] Rationale: IM epinephrine 1 mg/mL into the mid anterolateral thigh (0.5 mg adult, 0.01 mg/kg child), repeat after 5 minutes if needed; lie flat with legs raised, oxygen and IV fluids. Antihistamines are only add-ons.
- [ ] No sources listed: supply at least one

### Blood Transfusion Reaction

Draft content

- [ ] Definition: Adverse reaction to blood products: haemolytic, febrile, allergic, circulatory overload (TACO) or lung injury (TRALI).
- [ ] Rationale: Check identity at the bedside with two staff, give with normal saline only, stay with the patient for the first 15 minutes. If a reaction occurs, stop the transfusion, keep the line open with saline, and notify the doctor and blood bank.
- [ ] No sources listed: supply at least one

### Infection Control: Standard Precautions

Draft content

- [ ] Definition: Measures used with every patient: hand hygiene, PPE by risk, safe sharps, respiratory etiquette and cleaning.
- [ ] Rationale: Hand hygiene at the WHO five moments is the single most effective measure. Contact, droplet and airborne precautions are added for specific infections.
- [ ] No sources listed: supply at least one

### SBAR Handover

Draft content

- [ ] Definition: Structured communication: Situation, Background, Assessment, Recommendation.
- [ ] Rationale: Use it when calling a doctor or handing over, so that urgent findings and the action needed are clear. Read back verbal orders.
- [ ] No sources listed: supply at least one

### Therapeutic Communication

Draft content

- [ ] Definition: Purposeful, patient-centred communication that supports the patient's wellbeing.
- [ ] Rationale: Use open questions, reflection, silence and clarification; avoid false reassurance, giving advice, 'why' questions and changing the subject. Ask directly about suicide when there are warning signs.
- [ ] No sources listed: supply at least one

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
| Right Lung | Pulmo dexter | Kanang Baga | Draft content |
| Left Lung | Pulmo sinister | Kaliwang Baga | Draft content |
| Trachea | Trachea | Lalagukan (Trakea) | Draft content |
| Bronchial Tree | Arbor bronchialis | Mga Bronkiyo | Draft content |
| Pharynx | Pharynx | Lalaugan | Draft content |
| Diaphragm | Diaphragma | Dayapragma | Draft content |
| Oesophagus | Oesophagus | Esopago (Lalamunan) | Draft content |
| Stomach | Gaster | Sikmura | Draft content |
| Small Intestine | Intestinum tenue | Maliit na Bituka | Draft content |
| Large Intestine (Colon) | Intestinum crassum | Malaking Bituka | Draft content |
| Vermiform Appendix | Appendix vermiformis | Apendiks | Draft content |
| Liver | Hepar | Atay | Draft content |
| Gallbladder | Vesica biliaris | Apdo | Draft content |
| Pancreas | Pancreas | Lapay | Draft content |
| Kidneys | Ren | Mga Bato | Draft content |
| Ureters | Ureter | Mga Ureter | Draft content |
| Urinary Bladder | Vesica urinaria | Pantog | Draft content |
| Adrenal Glands | Glandula suprarenalis | Mga Glandulang Adrenal | Draft content |
| Thyroid Gland | Glandula thyroidea | Glandulang Thyroid | Draft content |
| Parathyroid Glands | Glandula parathyroidea | Mga Glandulang Parathyroid | Draft content |
| Spleen | Splen | Pali | Draft content |
| Thymus | Thymus | Timus | Draft content |
| Cerebrum | Cerebrum | Utak (Serebrum) | Draft content |
| Cerebellum | Cerebellum | Maliit na Utak (Serebelum) | Draft content |
| Brainstem | Truncus encephali | Puno ng Utak | Draft content |
| Spinal Cord | Medulla spinalis | Kordon Espinal | Draft content |
| Prostate | Prostata | Prostata | Draft content |
| Testes | Testis | Mga Bayag | Draft content |

- [ ] **Left Ventricle**: Thickest muscular chamber responsible for generating systemic systolic blood pressure. Pumps oxygenated blood through the aortic valve into the systemic arterial circulation. Clinical note: Evaluated for left ventricular hypertrophy (LVH) in chronic hypertension. Hyperdynamic in compensatory tachycardia during acute hypoxemia.
- [ ] **Right Ventricle**: Anterior crescent-shaped chamber pumping deoxygenated blood under low pressure. Pumps venous blood through the pulmonary valve into the pulmonary arterial trunk for gas exchange. Clinical note: Monitored for Cor Pulmonale (right-sided heart strain) in COPD exacerbation and pulmonary hypertension.
- [ ] **Atrial Complex (Left & Right)**: Receiving chambers of the heart containing the SA node pacemaker and AV node junction. Right atrium receives systemic venous return; left atrium receives oxygenated blood from pulmonary veins. Clinical note: Site of origin for atrial fibrillation (AF) and supraventricular tachycardias.
- [ ] **Ascending Aorta & Arch**: Primary great systemic arterial trunk originating from the left ventricular outflow tract. Distributes high-pressure oxygenated stroke volume to brachiocephalic and systemic arteries. Clinical note: Critical conduit evaluated in hypertensive crisis, aortic aneurysm, and coarctation.
- [ ] **Pulmonary Artery Trunk**: Great vessel emerging from right ventricle branching into right and left pulmonary arteries. Transports deoxygenated blood to alveolar capillary networks. Clinical note: Occlusion by thromboembolism causes life-threatening acute pulmonary embolism (PE).
- [ ] **Coronary Artery System (LAD)**: Myocardial arterial microcirculation branching from aortic sinuses. Delivers oxygenated blood and metabolic nutrients to ventricular myocardium during diastole. Clinical note: Atherosclerotic occlusion causes ST-segment elevation myocardial infarction (STEMI).
- [ ] **Right Lung**: Larger lung with three lobes (superior, middle, inferior) separated by the oblique and horizontal fissures. Exchanges gases between alveolar air and pulmonary capillary blood: takes in oxygen and removes carbon dioxide. Clinical note: The right main bronchus is wider, shorter and more vertical, so aspirated material and a too-deep endotracheal tube usually enter the right lung. Crackles over a lobe with fever and productive cough suggest community-acquired pneumonia.
- [ ] **Left Lung**: Smaller lung with two lobes (superior, inferior); the superior lobe has the lingula and the cardiac notch for the heart. Exchanges oxygen and carbon dioxide across the alveolar-capillary membrane. Clinical note: Upper lobes (apices) of both lungs are the usual site of reactivation pulmonary tuberculosis; cavitation can cause haemoptysis. Compare breath sounds side to side when assessing.
- [ ] **Trachea**: Tube of C-shaped cartilage rings running from the larynx to the carina, where it divides into the two main bronchi. Conducts air to and from the lungs; its mucociliary lining traps and moves particles up toward the pharynx. Clinical note: Check that the trachea is midline: deviation can signal tension pneumothorax or a large effusion. Suction through a tracheostomy uses sterile technique and short passes to limit hypoxaemia.
- [ ] **Bronchial Tree**: Branching airways from the main bronchi to lobar and segmental bronchi, ending in bronchioles. Distributes inspired air to each lung segment; bronchial smooth muscle adjusts airway diameter. Clinical note: Bronchoconstriction, mucosal swelling and mucus narrow the airways in asthma and COPD, producing wheeze and prolonged expiration. A "silent chest" in a child with asthma is an ominous sign of very poor air entry.
- [ ] **Pharynx**: Muscular tube behind the nasal cavity, mouth and larynx, divided into nasopharynx, oropharynx and laryngopharynx. Shared passage for air and food; swallowing reflexes direct food to the oesophagus and away from the airway. Clinical note: Impaired gag or swallowing reflex (stroke, decreased consciousness) raises aspiration risk: keep the head of the bed raised and check swallowing before oral intake.
- [ ] **Diaphragm**: Dome-shaped sheet of skeletal muscle separating the thoracic and abdominal cavities, supplied by the phrenic nerves (C3 to C5). Main muscle of quiet inspiration: it contracts and flattens, enlarging the chest cavity so air flows in. Clinical note: In COPD the hyperinflated chest flattens the diaphragm and makes it less effective, so patients use accessory muscles; positioning upright or tripod helps. Spinal injury at or above C3 to C5 can stop spontaneous breathing.
- [ ] **Oesophagus**: Muscular tube about 25 cm long running from the pharynx through the diaphragm to the stomach. Moves swallowed food to the stomach by peristalsis; the lower oesophageal sphincter limits reflux. Clinical note: Confirm nasogastric tube placement before every feeding or medication (per agency policy, for example by aspirate pH and X-ray), since a tube in the airway causes aspiration.
- [ ] **Stomach**: J-shaped sac in the left upper abdomen with fundus, body and pylorus regions. Stores food, mixes it with acid and pepsin into chyme, and releases it gradually into the duodenum. Clinical note: Vomiting in acute gastroenteritis loses gastric acid and fluid, leading to dehydration and metabolic alkalosis with low potassium; monitor intake and output and give oral rehydration as ordered.
- [ ] **Small Intestine**: Long coiled tube of duodenum, jejunum and ileum (the model shows the duodenum and jejunum), lined with villi. Completes digestion and absorbs most nutrients, water and electrolytes. Clinical note: Large watery losses in acute gastroenteritis come mostly from the small intestine; watch for signs of dehydration such as sunken eyes, dry mucosa, poor skin turgor and low urine output.
- [ ] **Large Intestine (Colon)**: Ascending, transverse, descending and sigmoid colon framing the abdomen, ending in the rectum. Absorbs water and electrolytes, forms and stores stool, and hosts the gut flora. Clinical note: Note stool frequency and character. Leptospirosis from flood water and invasive gastroenteritis can cause bloody stool; report blood or signs of shock promptly.
- [ ] **Vermiform Appendix**: Narrow blind-ended tube attached to the caecum, usually in the right lower quadrant. Contains lymphoid tissue; its role in adults is minor. Clinical note: Appendicitis: pain starting around the umbilicus that moves to McBurney point, with fever and vomiting. Avoid heat packs and laxatives; sudden pain relief can mean perforation.
- [ ] **Liver**: Largest internal organ, in the right upper quadrant under the diaphragm, divided into functional segments. Makes bile, plasma proteins and clotting factors; stores glycogen; and metabolises drugs, ammonia and bilirubin. Clinical note: Dengue and leptospirosis can both inflame the liver: watch for right upper quadrant tenderness, liver enlargement and jaundice. The liver releases glucose from glycogen, which is why it matters in hypoglycaemia.
- [ ] **Gallbladder**: Pear-shaped sac on the underside of the liver. Stores and concentrates bile and releases it into the duodenum after fatty meals. Clinical note: Cholecystitis or gallstones cause right upper quadrant pain after fatty meals, often radiating to the right shoulder; Murphy sign may be positive. Gallbladder wall thickening on ultrasound is also a sign of plasma leakage in dengue.
- [ ] **Pancreas**: Gland lying behind the stomach, with its head in the curve of the duodenum and its tail near the spleen. Exocrine part secretes digestive enzymes through the pancreatic duct; islet cells secrete insulin and glucagon. Clinical note: In type 2 diabetes the insulin response is impaired; hypoglycaemia during treatment (sweating, tremor, confusion) needs fast-acting glucose by the rule of 15 per protocol. Pancreatitis causes severe epigastric pain radiating to the back.
- [ ] **Kidneys**: Paired bean-shaped organs on the posterior abdominal wall at about T12 to L3; the right sits slightly lower because of the liver. Filter blood to form urine, regulate fluid, electrolytes and acid-base balance, and release renin and erythropoietin. Clinical note: Urine output is a bedside sign of kidney perfusion in shock, dengue and haemorrhage. Leptospirosis can cause acute kidney injury: report falling urine output and rising creatinine.
- [ ] **Ureters**: Two muscular tubes running from the renal pelvis down to the urinary bladder. Carry urine from the kidneys to the bladder by peristalsis. Clinical note: Kidney stones lodged in a ureter cause colicky flank pain radiating to the groin, often with haematuria; encourage fluids if allowed and strain urine as ordered.
- [ ] **Urinary Bladder**: Hollow muscular organ behind the pubic symphysis that expands as it fills. Stores urine and empties it through the urethra when the detrusor muscle contracts. Clinical note: A full bladder after delivery can push the uterus up and keep it from contracting, adding to postpartum bleeding: encourage voiding or catheterise as ordered. Keep indwelling catheter bags below bladder level.
- [ ] **Adrenal Glands**: Small glands sitting on top of each kidney, with an outer cortex and inner medulla. Cortex makes cortisol, aldosterone and androgens; medulla releases adrenaline and noradrenaline in the stress response. Clinical note: Adrenaline release causes the tachycardia, sweating and tremor of hypoglycaemia and early shock. Stopping long-term steroids suddenly can cause adrenal crisis with low blood pressure.
- [ ] **Thyroid Gland**: Butterfly-shaped gland in the front of the neck, with two lobes joined by an isthmus below the larynx. Makes thyroid hormones (T3, T4) that set the metabolic rate, and calcitonin. Clinical note: After thyroidectomy, watch for airway compromise from bleeding or swelling and for low calcium (tingling, Chvostek and Trousseau signs) from parathyroid injury; keep a tracheostomy set at the bedside per protocol.
- [ ] **Parathyroid Glands**: Usually four small glands on the back of the thyroid gland. Secrete parathyroid hormone, which raises blood calcium through bone, kidney and gut. Clinical note: Low calcium after neck surgery causes numbness around the mouth, muscle cramps and tetany; report early and have calcium gluconate available as ordered.
- [ ] **Spleen**: Soft organ in the left upper quadrant behind the stomach, protected by the lower left ribs. Filters blood, removes old red cells and platelets, and mounts immune responses to blood-borne organisms. Clinical note: A ruptured spleen after trauma causes internal bleeding and left shoulder pain (Kehr sign). Patients without a spleen need vaccinations and prompt care for fever.
- [ ] **Thymus**: Two-lobed organ behind the sternum in the anterior mediastinum; large in children and replaced by fat in adults. Site where T lymphocytes mature and learn to tell self from non-self. Clinical note: Thymus abnormalities are linked with myasthenia gravis; a mediastinal mass can compress the airway or superior vena cava.
- [ ] **Cerebrum**: Largest part of the brain: two hemispheres with folded gyri and sulci forming the frontal, parietal, temporal and occipital lobes. Controls voluntary movement, sensation, language, memory, reasoning and personality. Clinical note: Decreasing level of consciousness is the earliest sign of brain dysfunction: use AVPU or the Glasgow Coma Scale and report a drop. Low blood glucose starves the brain first, causing confusion and seizures.
- [ ] **Cerebellum**: Folded structure below the occipital lobes and behind the brainstem, with a central vermis and two hemispheres. Coordinates movement, balance and posture. Clinical note: Cerebellar problems cause ataxia, unsteady gait and poor coordination (positive finger-to-nose test); protect the patient from falls.
- [ ] **Brainstem**: Midbrain, pons and medulla oblongata, connecting the cerebrum and cerebellum to the spinal cord. Controls breathing, heart rate and blood pressure, and carries most cranial nerve nuclei and reflexes (gag, cough, pupillary). Clinical note: Raised intracranial pressure can push the brain down onto the brainstem: Cushing triad (high blood pressure with widening pulse pressure, slow pulse, irregular breathing) and a fixed dilated pupil are late, emergency signs.
- [ ] **Spinal Cord**: Column of nerve tissue in the vertebral canal from the medulla oblongata to about L1 to L2, with grey matter horns and white matter tracts. Carries motor and sensory signals between brain and body and mediates spinal reflexes. Clinical note: Suspected spinal injury: keep the spine aligned and log-roll. Lumbar puncture is done below the end of the cord (L3 to L4 or L4 to L5) to avoid injuring it.
- [ ] **Prostate**: Walnut-sized gland below the urinary bladder that surrounds the first part of the male urethra. Secretes a fluid that forms part of semen. Clinical note: Benign prostatic hyperplasia narrows the urethra, causing hesitancy, weak stream and urinary retention; check for a distended bladder and post-void residual.
- [ ] **Testes**: Paired oval glands in the scrotum. Produce sperm and testosterone. Clinical note: Sudden severe scrotal pain in a boy or young man may be testicular torsion, a surgical emergency that must be reported immediately.

## Body part study notes (Learn page)

Shown when a student picks a part of the whole-body model or an organ close-up. 798 notes in 8 files; each file is reviewed as a whole (its `reviewStatus`). A note may cover several parts; a pattern covers a numbered series, with $1, $2 filled in from the part name. Filipino names are given only where one is in common use: please check them too. `node tools/anatomy-notes.mjs` checks that every part has a note.

### cardiovascular (`wwwroot/data/anatomy/notes/cardiovascular.json`)

Draft content

- [ ] **Unlabelled blood vessel** (covers: ????????; ?x): Vessel whose name is missing in the source model (its label is unreadable). Part of the blood vessel network of the model. Nursing: No study note can be given for an unnamed part; use the nearby labelled vessels to learn this region.
- [ ] **Papillary muscle** (covers: Anterior papillary muscle of right ventricle; Inferior papillary muscle of right ventricle; Septal papillary muscle of right ventricle; Inferior papillary muscle of left ventricle): Finger-like muscle inside a ventricle, joined to the valve leaflets by chordae tendineae. Tightens the chordae as the ventricle contracts so the valve does not turn inside out. Nursing: Rupture after a heart attack causes sudden severe mitral regurgitation: a new loud murmur and acute pulmonary oedema. Emergency.
- [ ] **Tricuspid valve leaflet** (covers: Inferior leaflet of right atrioventricular valve; Septal leaflet of right atrioventricular valve): Leaflet of the valve between the right atrium and right ventricle. Stops blood flowing back into the right atrium. Nursing: Heard best at the lower left sternal edge. Infected by IV drug use (endocarditis); regurgitation raises JVP and swells the liver and legs.
- [ ] **Mitral valve leaflet** (covers: Posterior leaflet of left atrioventricular valve): Back leaflet of the valve between the left atrium and left ventricle. Stops blood flowing back into the left atrium. Nursing: Rheumatic heart disease, still common in the Philippines, scars the mitral valve. Heard best at the apex. Atrial fibrillation often follows mitral disease: anticoagulation as ordered.
- [ ] **Pulmonary valve leaflet** (covers: Anterior semilunar leaflet of pulmonary valve; Left semilunar leaflet of pulmonary valve; Right semilunar leaflet of pulmonary valve): One of three cusps of the valve between the right ventricle and the pulmonary trunk. Stops blood flowing back into the right ventricle. Nursing: Heard at the second left intercostal space. Pulmonary stenosis is part of tetralogy of Fallot.
- [ ] **Aortic valve leaflet** (covers: Left coronary leaflet; Right coronary leaflet; Non-coronary leaflet): One of three cusps of the aortic valve; the coronary arteries open above the left and right cusps. Stops blood flowing back into the left ventricle. Nursing: Aortic stenosis in older adults causes chest pain, fainting on exertion and breathlessness; heard at the second right intercostal space. Avoid sudden drops in preload.
- [ ] **Left anterior descending artery (LAD)** (covers: Anterior interventricular artery; Septal branches of anterior interventricular artery): Branch of the left coronary artery running down the front groove of the heart, with septal branches into the septum. Supplies the front of the left ventricle and most of the septum. Nursing: Blockage causes an anterior heart attack (ST elevation in V1 to V4), the most dangerous kind: call for help and follow the ACS protocol.
- [ ] **Circumflex and marginal arteries** (covers: Circumflex artery of heart; Marginal artery): Branch of the left coronary artery around the left side of the heart, with marginal branches. Supplies the side and back of the left ventricle and left atrium. Nursing: Blockage causes a lateral heart attack (changes in I, aVL, V5, V6).
- [ ] **Branch of the right coronary artery** (covers: Right inferolateral branch of right coronary artery): Branch of the right coronary artery to the lower side of the heart. Supplies the right ventricle and the lower left ventricle. Nursing: RCA blockage causes an inferior heart attack (II, III, aVF) and slow rhythms; with right ventricle involvement avoid nitrates as ordered and give fluids.
- [ ] **Cardiac vein** (covers: Great cardiac vein; Middle cardiac vein; Inferior vein of left ventricle; Inferior vein of left ventricle (//Posterior '')): Vein on the surface of the heart draining into the coronary sinus. Returns blood from the heart muscle to the right atrium. Nursing: Pacemaker leads for heart failure (CRT) are threaded into these veins.
- [ ] **Bifurcation of pulmonary trunk**: Point where the pulmonary trunk divides into left and right pulmonary arteries. Sends deoxygenated blood to both lungs. Nursing: A large embolus lodged here (saddle embolus) causes collapse: massive pulmonary embolism is an emergency.
- [ ] **Pulmonary vein** (covers: Left superior pulmonary vein; Left inferior pulmonary vein; Right superior pulmonary vein; Right inferior pulmonary vein): One of four veins bringing blood from the lungs to the left atrium. Carries oxygen-rich blood to the heart. Nursing: The usual source of atrial fibrillation, treated by ablation around these veins. Left heart failure raises pressure back into them, causing pulmonary oedema (crackles).
- [ ] **Superior vena cava**: Large vein returning blood from the head, neck and arms to the right atrium. Drains the upper body. Nursing: Central lines are placed with the tip at its lower end; check the chest X-ray before use. Obstruction by a tumour causes facial and arm swelling (SVC syndrome).
- [ ] **Inferior vena cava** (covers: Inferior vena cava (thoracic part); Inferior vena cava (abdominal part)): Largest vein, running up the right of the abdomen through the diaphragm to the right atrium. Returns blood from the legs, pelvis and abdomen. Nursing: In late pregnancy the uterus presses on it when the woman lies on her back (supine hypotension): tilt her to the left.
- [ ] **Descending thoracic aorta** (covers: Thoracic aorta): Part of the aorta running down the chest beside the spine. Supplies the chest wall, oesophagus and bronchi, and carries blood to the abdomen. Nursing: Aortic dissection causes tearing chest pain to the back and different BP in the two arms: keep BP and heart rate low as ordered.
- [ ] **Abdominal aorta**: Aorta from the diaphragm to its split into the common iliac arteries at about L4. Supplies all abdominal organs and the legs. Nursing: A pulsating mass in the abdomen may be an aneurysm; rupture causes back pain and shock. Do not palpate deeply.
- [ ] **Brachiocephalic trunk**: First branch of the aortic arch, on the right. Divides into the right subclavian and right common carotid arteries. Nursing: Lies in front of the trachea; a tracheostomy tube can erode into it, causing fatal bleeding.
- [ ] **Common carotid artery** (covers: Left common carotid artery; Right common carotid artery): Main artery up each side of the neck, dividing at the upper thyroid cartilage. Supplies the head, neck and brain. Nursing: Feel the carotid pulse in cardiac arrest. Never press both sides at once. Listen for bruits in older adults with stroke risk.
- [ ] **Subclavian artery** (covers: Left subclavian artery; Right subclavian artery): Artery arching over the first rib under the collarbone. Supplies the arm and, through the vertebral artery, the back of the brain. Nursing: A BP difference of more than 15 to 20 mmHg between arms suggests narrowing or dissection: compare both arms.
- [ ] **Subclavian vein** (covers: Left subclavian vein; Right subclavian vein): Vein under the collarbone joining the internal jugular vein. Drains the arm. Nursing: Used for central lines; risk of pneumothorax on insertion, so check breath sounds and the X-ray after.
- [ ] **Brachiocephalic vein** (covers: Left brachiocephalic vein; Right brachiocephalic vein): Vein formed by the internal jugular and subclavian veins; the two join to form the superior vena cava. Drains the head, neck and arms. Nursing: The thoracic duct empties into the left venous angle where it begins.
- [ ] **Azygos system** (covers: Azygos vein; Hemi-azygos vein; Accessory hemi-azygos vein; Left superior intercostal vein; Right superior intercostal vein): Veins on the right and left of the spine in the chest. Drain the chest wall and back and link the two venae cavae. Nursing: Provides a bypass when the vena cava is blocked.
- [ ] **Veins of the back wall of the trunk** (covers: Left subcostal vein; Right subcostal vein; Left ascending lumbar vein; Right ascending lumbar vein; Lumbar veins; Right superior phrenic vein): Veins from the back muscles, lowest rib area and diaphragm. Drain into the azygos system and the inferior vena cava. Nursing: Part of the routes that bypass a blocked inferior vena cava.
- [ ] **External carotid artery**: Branch of the common carotid supplying the outside of the head. Supplies the face, scalp, tongue, throat, thyroid and jaw. Nursing: Its many branches explain why face and scalp wounds bleed a lot: apply firm pressure.
- [ ] **Internal carotid artery**: Branch of the common carotid entering the skull without branches in the neck. Supplies most of the brain and the eye. Nursing: Narrowing at its start causes TIAs and strokes, sometimes brief one-eye blindness (amaurosis fugax). Treated by endarterectomy: watch the airway and neuro status after.
- [ ] **Vertebral artery**: Branch of the subclavian artery through the holes in the cervical vertebrae into the skull. Supplies the brainstem, cerebellum and back of the brain. Nursing: Neck manipulation or trauma can tear it: dizziness, double vision and unsteadiness.
- [ ] **Basilar artery** (covers: Basilar artery; Lateral pontine branches of basilar artery; Medial pontine branches of basilar artery): Artery on the front of the pons formed by the two vertebral arteries. Supplies the pons, cerebellum and, through its end branches, the back of the cerebrum. Nursing: Blockage causes coma or 'locked-in' syndrome, where the patient is aware but can only move the eyes.
- [ ] **Anterior cerebral artery** (covers: Anterior cerebral artery; Callosomarginal artery; Frontal branches of callosomarginal artery; Pericallosal artery; Orbitofrontal branches of anterior cerebral artery): Artery from the internal carotid running over the corpus callosum on the inner surface of the hemisphere. Supplies the inner frontal and parietal lobes, including the leg area of the motor cortex. Nursing: A stroke here weakens the opposite leg more than the arm and can cause incontinence and changes in behaviour.
- [ ] **Communicating artery (circle of Willis)** (covers: Anterior communicating artery; Posterior communicating artery): Short artery joining the cerebral arteries into a ring under the brain. Lets blood reach the brain by another route if one artery is blocked. Nursing: The most common site of berry aneurysms; rupture causes subarachnoid haemorrhage ('worst headache of my life'). A posterior communicating aneurysm can press on CN III.
- [ ] **Middle cerebral artery (M1)** (covers: Middle cerebral artery (M1-segment); Proximal lateral striate branches; Distal lateral striate branches): First part of the middle cerebral artery, giving small striate arteries into the basal ganglia. Supplies the basal ganglia and internal capsule. Nursing: Striate arteries burst in hypertensive bleeds. M1 blockage causes a large stroke; thrombolysis or clot retrieval works best when started early: note the time of onset.
- [ ] **Branches of the middle cerebral artery** (covers: Insular branches of middle cerebral artery (M2-segment); Insular branches of middle cerebral artery (M2); Middle cerebral artery (M3 segment); Middle cerebral artery (M3-segment); Temporal branches of middle cerebral artery; Parietal branches of middle cerebral artery; Lateral frontobasal artery; Prefrontal artery; Artery of precentral sulcus; Artery of central sulcus; Postcentral arterial branch; Posterior parietal artery; Branch to angular gyrus; Anterior temporal branch; Posterior temporal branch; Temporo-occipital branch): Branches of the middle cerebral artery over the insula and the outer surface of the brain. Supply most of the outer surface of the hemisphere, including the face and arm motor areas and the speech areas. Nursing: The most common stroke territory: face and arm weakness on the opposite side, and aphasia if on the left. Use the BE-FAST signs and note the time last known well.
- [ ] **Posterior cerebral artery** (covers: Posterior cerebral artery; Medial occipital artery; Lateral occipital artery; Parieto-occipital artery): End branch of the basilar artery around the midbrain to the occipital lobe. Supplies the occipital lobe, under-surface of the temporal lobe and thalamus. Nursing: A stroke here causes loss of half the visual field and sometimes memory loss.
- [ ] **Cerebellar artery** (covers: Superior cerebellar artery; Anterior inferior cerebellar artery; Posterior inferior cerebellar artery): Artery from the basilar or vertebral artery to the cerebellum and brainstem. Supplies the cerebellum and parts of the brainstem. Nursing: A PICA stroke (lateral medullary syndrome) causes vertigo, hoarseness, difficulty swallowing and unsteadiness: keep nil by mouth until the swallow is checked.
- [ ] **Anterior spinal artery**: Artery running down the front of the spinal cord. Supplies the front two-thirds of the spinal cord. Nursing: Loss of flow (for example after aortic surgery) causes paralysis and loss of pain sense with touch preserved (anterior cord syndrome).
- [ ] **Ophthalmic artery and its branches** (covers: Ophthalmic artery; Central retinal artery; Long posterior ciliary arteries; Short posterior ciliary arteries; Lacrimal artery; Supra-orbital artery; Supratrochlear artery; Anterior ethmoidal artery; Posterior ethmoidal artery; Anterior septal branches of anterior ethmoidal artery; Septal branches of posterior ethmoidal artery): First branch of the internal carotid, through the orbit, with branches to the retina, eye, tear gland, forehead and nose. Supplies the eye, orbit, forehead and upper nasal cavity. Nursing: Blockage of the central retinal artery causes sudden painless loss of vision in one eye: an emergency. The ethmoidal branches cause high nosebleeds.
- [ ] **Ophthalmic vein** (covers: Superior ophthalmic vein; Inferior ophthalmic vein): Vein of the orbit draining back into the cavernous sinus. Drains the eye and orbit. Nursing: Infection of the face can travel this way to the cavernous sinus.
- [ ] **Facial artery** (covers: Facial artery; Angular artery; Superior labial artery; Inferior labial artery; Submental artery): Branch of the external carotid winding over the jaw to the corner of the eye. Supplies the face, lips and chin. Nursing: Its pulse is felt where it crosses the jaw in front of the masseter. Lip wounds bleed freely from the labial arteries.
- [ ] **Superficial temporal artery** (covers: Superficial temporal artery; Frontal branch of superficial temporal artery; Transverse facial artery): End branch of the external carotid in front of the ear. Supplies the scalp and side of the face. Nursing: Its pulse is felt in front of the ear; a useful pulse in infants. A tender thick artery with headache in older adults suggests giant cell arteritis (risk of blindness).
- [ ] **Maxillary artery and its branches** (covers: Maxillary artery; Middle meningeal artery; Accessory branch of middle meningeal artery; Anterior deep temporal artery; Posterior deep temporal artery; Buccal artery; Inferior alveolar artery; Mental branch of inferior alveolar artery; Mylohyoid branch of inferior alveolar artery; Posterior superior alveolar artery; Infra-orbital artery; Descending palatine artery; Greater palatine artery; Artery of pterygoid canal; Posterior lateral nasal branches of sphenopalatine artery.; Posterior septal branches of sphenopalatine artery): Deep end branch of the external carotid behind the jaw, with branches to the dura, jaw, teeth, palate and nose. Supplies the chewing muscles, teeth, palate, nasal cavity and the dura. Nursing: A temple fracture can tear the middle meningeal artery: epidural haematoma with a lucid interval then rapid decline. Back nosebleeds from the sphenopalatine branches may need packing.
- [ ] **Occipital and ascending pharyngeal arteries** (covers: Occipital artery; Ascending pharyngeal artery): Branches of the external carotid to the back of the scalp and the pharynx. Supply the back of the scalp, the throat and the middle ear. Nursing: Scalp wounds at the back of the head bleed heavily from the occipital artery.
- [ ] **Thyrocervical trunk** (covers: Thyrocervical trunk; Inferior thyroid artery; Transverse cervical artery; (Deep branch of transverse cervical artery); (Superficial branch of transverse cervical artery); Suprascapular artery): Short branch of the subclavian artery with branches to the thyroid, neck and shoulder blade. Supplies the thyroid, the lower neck and the back of the shoulder. Nursing: The inferior thyroid artery lies close to the recurrent laryngeal nerve: check the voice after thyroid surgery.
- [ ] **Costocervical trunk** (covers: Costocervical trunk; Deep cervical artery; Supreme intercostal artery; First posterior intercostal artery; Second posterior intercostal artery): Branch of the subclavian artery to the deep neck and the first two intercostal spaces. Supplies the deep neck muscles and the top of the chest wall. Nursing: Part of the network that can bypass a narrowed aorta.
- [ ] **Internal jugular vein**: Large vein down the side of the neck beside the carotid artery, under the sternocleidomastoid. Drains the brain, face and neck. Nursing: Used to estimate jugular venous pressure (head at 45 degrees) and for central lines. Keep the head midline after brain injury to help it drain.
- [ ] **External and anterior jugular veins** (covers: External jugular vein; Anterior jugular vein): Surface veins on the side and front of the neck. Drain the scalp, face and front of the neck. Nursing: The external jugular is visible and can be cannulated in emergencies. Distended neck veins suggest heart failure or tamponade.
- [ ] **Facial vein** (covers: Facial vein; Common facial vein; Angular vein; Superior labial vein; Inferior labial veins; Submental vein; Lingual vein; Superior thyroid vein): Veins of the face, lips, tongue and thyroid draining into the internal jugular vein. Drain the face, mouth and thyroid. Nursing: The angular vein connects to the cavernous sinus with no valves: do not squeeze pimples or boils in the 'danger triangle' of the face.
- [ ] **Veins of the side of the head** (covers: Retromandibular vein; Anterior division of retromandibular vein; Posterior division of retromandibular vein; Superficial temporal veins; Maxillary veins; Posterior auricular vein; Occipital vein): Veins of the scalp, behind the jaw and in the parotid gland. Drain the scalp, ear and deep face into the jugular veins. Nursing: Scalp veins are used for IV access in infants; secure them well and watch for infiltration.
- [ ] **Vertebral vein**: Vein following the vertebral artery through the neck vertebrae. Drains the deep neck and spinal cord. Nursing: Joins the brachiocephalic vein.
- [ ] **Superior sagittal sinus**: Large venous channel in the top edge of the falx cerebri. Collects venous blood from the brain and absorbs CSF through the arachnoid granulations. Nursing: Clotting here (venous sinus thrombosis) causes headache and seizures; risk rises after childbirth and with dehydration and oral contraceptives.
- [ ] **Midline dural sinus** (covers: Inferior sagittal sinus; Straight sinus; Occipital sinus): Venous channel in the folds of dura between the brain halves. Drains the deep brain toward the back of the skull. Nursing: Part of the venous drainage that must flow freely to keep intracranial pressure normal.
- [ ] **Transverse and sigmoid sinuses** (covers: Transverse sinus; Sigmoid sinus): Venous channels along the back and side of the skull, curving down to the jugular vein. Carry blood from the brain to the internal jugular vein. Nursing: Middle ear infection (mastoiditis) can spread to the sigmoid sinus, causing clotting.
- [ ] **Cavernous sinus and nearby sinuses** (covers: Cavernous sinus; Anterior intercavernous sinus; Posterior intercavernous sinus; Superior petrosal sinus; Inferior petrosal sinus; Basilar venous plexus): Venous spaces beside the pituitary with the internal carotid artery and nerves III, IV, V and VI inside. Drain the eyes and face and link with the other sinuses. Nursing: Infection from the face can clot it: swelling around the eyes, bulging eye and eye-movement paralysis. Emergency.
- [ ] **Axillary artery and its branches** (covers: Axillary artery; Thoraco-acromial artery; Pectoral branches of thoraco-acromial artery; Lateral thoracic artery; Subscapular artery; Circumflex scapular artery; Thoracodorsal artery; Anterior circumflex humeral artery; Posterior circumflex humeral artery): Artery through the armpit from the first rib to the lower edge of teres major, with branches to the chest wall and shoulder. Supplies the shoulder, chest wall and arm. Nursing: Injured in shoulder dislocation in older adults: check the radial pulse after reduction. Crutches pressing in the armpit can harm the vessels and nerves.
- [ ] **Axillary vein and its tributaries** (covers: Axillary vein; Lateral thoracic vein; Subscapular vein; Circumflex scapular vein; Thoracodorsal vein; Anterior circumflex humeral vein; Posterior circumflex humeral vein; Suprascapular vein): Main vein of the armpit and the veins joining it from the shoulder and chest wall. Drains the arm and chest wall to the subclavian vein. Nursing: Clots can form here with PICC lines or heavy arm use: arm swelling and pain. Report and check the line.
- [ ] **Brachial artery** (covers: Brachial artery; Deep brachial artery; Radial collateral artery; Middle collateral artery; Superior ulnar collateral artery; Inferior ulnar collateral artery; (Ulnar recurrent artery)): Main artery of the upper arm, felt on the inner side of the biceps and in the elbow crease. Supplies the arm; its collateral branches form a network around the elbow. Nursing: Place the stethoscope over it to take a manual BP; the pulse for infant CPR. Supracondylar fractures in children can injure it: check pulses and finger warmth.
- [ ] **Radial artery** (covers: Radial artery; Palmar carpal branch of radial artery): Artery down the thumb side of the forearm, felt at the wrist. Supplies the forearm and hand and forms the deep palmar arch. Nursing: The usual site to count the pulse and for arterial blood gases: do the Allen test first and press firmly for 5 minutes after.
- [ ] **Ulnar artery** (covers: Ulnar artery; Dorsal carpal branch of ulnar artery): Artery down the little-finger side of the forearm. Supplies the forearm and hand and forms the superficial palmar arch. Nursing: The Allen test checks that it alone can supply the hand before a radial puncture.
- [ ] **Interosseous arteries** (covers: Common interosseous artery; Posterior interosseous artery; Recurrent interosseous artery): Branches of the ulnar artery along the interosseous membrane of the forearm. Supply the deep forearm muscles. Nursing: Part of the forearm compartments at risk in compartment syndrome.
- [ ] **Arteries of the hand** (covers: Superficial palmar arch; Deep palmar arch; Dorsal carpal anastomosis; Palmar metacarpal arteries; Dorsal metacarpal arteries; Common palmar digital arteries; Proper palmar digital arteries; Dorsal digital arteries of hand): Arches in the palm and network on the back of the wrist, with branches to each finger. Supply the hand and fingers from both the radial and ulnar arteries. Nursing: Check capillary refill in the fingertips. Digital blocks without adrenaline protect these end arteries; cold pale fingers in Raynaud's come from spasm here.
- [ ] **Cephalic vein**: Surface vein on the thumb side of the forearm and outer arm. Drains the hand and forearm into the axillary vein. Nursing: A good vein for IV cannulas in the forearm. Avoid the arm on the side of a mastectomy or fistula.
- [ ] **Basilic vein**: Surface vein on the little-finger side of the forearm and inner arm. Drains the hand and forearm into the brachial and axillary veins. Nursing: Preferred vein for PICC lines in the upper arm. Measure arm circumference to spot thrombosis.
- [ ] **Median cubital vein** (covers: Median cubital vein; Median antebrachial vein): Vein across the front of the elbow joining the cephalic and basilic veins. Links the surface veins of the arm. Nursing: The usual vein for drawing blood. Avoid long cannulas here: bending the elbow kinks them.
- [ ] **Deep veins of the arm** (covers: Brachial veins; Radial veins; Ulnar veins): Paired veins running with the arteries of the arm and forearm. Drain the deep arm into the axillary vein. Nursing: Deep vein thrombosis of the arm is linked to central lines and PICCs.
- [ ] **Veins of the hand** (covers: Dorsal venous network of hand; Dorsal digital veins of hand; Palmar digital veins; Superficial venous palmar arch; Deep venous palmar arch): Network of veins on the back of the hand and smaller veins of the palm and fingers. Drain the hand to the cephalic and basilic veins. Nursing: Back-of-hand veins are common IV sites; start distal so higher veins stay usable. Check for infiltration (cool, swollen, pale).
- [ ] **Internal thoracic artery** (covers: Internal thoracic artery; Musculophrenic artery; Superior epigastric artery): Artery inside the front chest wall beside the sternum, continuing as the superior epigastric and musculophrenic arteries. Supplies the front chest wall, breast and upper abdominal wall. Nursing: Used as the graft (LIMA) in coronary bypass surgery.
- [ ] **Internal thoracic veins** (covers: Internal thoracic veins; Musculophrenic veins; Superior epigastric veins): Veins beside the arteries of the front chest and upper abdominal wall. Drain the front chest wall. Nursing: Part of the bypass routes for venous blockage.
- [ ] **Intercostal and phrenic arteries** (covers: Posterior intercostal arteries; Subcostal artery; Superior phrenic arteries; Inferior phrenic artery): Branches of the aorta running under each rib or to the diaphragm. Supply the chest wall, spinal cord and diaphragm. Nursing: Chest drain needles go just above the rib below to avoid them.
- [ ] **Coeliac trunk and its branches** (covers: Coeliac trunk; Common hepatic artery; Proper hepatic artery; Left gastric artery; Splenic artery; Gastroduodenal artery): First unpaired branch of the abdominal aorta, splitting into the left gastric, common hepatic and splenic arteries. Supplies the stomach, liver, gallbladder, spleen, pancreas and duodenum. Nursing: A bleeding duodenal ulcer can erode the gastroduodenal artery: haematemesis and shock. Monitor vital signs and prepare for endoscopy.
- [ ] **Pancreaticoduodenal artery** (covers: Inferior pancreaticoduodenal artery; Anterior inferior pancreaticoduodenal artery): Artery around the head of the pancreas and duodenum. Supplies the pancreas and duodenum and links the coeliac and superior mesenteric supplies. Nursing: Can bleed in pancreatitis.
- [ ] **Superior mesenteric artery and its branches** (covers: Superior mesenteric artery; Ileocolic artery; Colic branch of ileocolic artery; Ileal branch of ileocolic artery; Appendicular artery; Right colic artery; Middle colic artery): Unpaired branch of the aorta behind the pancreas with branches through the mesentery. Supplies the small intestine, caecum, appendix, ascending and most of the transverse colon. Nursing: Sudden blockage (mesenteric ischaemia), often in atrial fibrillation, causes severe pain out of proportion to the findings: emergency.
- [ ] **Inferior mesenteric artery and its branches** (covers: Inferior mesenteric artery; Left colic artery; Ascending branch of left colic artery; Descending branch of left colic artery; Sigmoid arteries; Superior anorectal artery): Lowest unpaired branch of the aorta, to the left colon and rectum. Supplies the descending colon, sigmoid colon and upper rectum. Nursing: Its area is a watershed prone to ischaemic colitis in shock or after aortic surgery: watch for bloody diarrhoea.
- [ ] **Renal artery** (covers: Left renal artery; Right renal artery; Anterior branch of renal artery; Posterior branch of renal artery; Intrarenal arteries of left kidney; Intrarenal arteries of right kidney; Inferior suprarenal artery): Branch of the aorta to each kidney, dividing inside it. Carries about a fifth of the cardiac output to the kidneys for filtering. Nursing: Narrowing causes high blood pressure; ACE inhibitors can then reduce kidney function: check creatinine. Low BP for long reduces urine output (keep it above 0.5 mL/kg/h).
- [ ] **Renal vein** (covers: Left renal vein; Right renal vein; Intrarenal veins of left kidney; Intrarenal veins of right kidney): Vein from each kidney to the inferior vena cava; the left is longer and crosses in front of the aorta. Returns filtered blood from the kidney. Nursing: The left testicular vein drains into the left renal vein, which is why varicoceles are usually on the left.
- [ ] **Testicular vessels** (covers: Left testicular artery; Right testicular artery; Left testicular vein; Right testicular vein): Long vessels from the abdomen through the inguinal canal to the testis (ovarian vessels in women). Supply and drain the testis. Nursing: Twisted in testicular torsion: sudden scrotal pain needs surgery within about 6 hours. Dilated veins form a varicocele.
- [ ] **Lumbar and median sacral arteries** (covers: Lumbar arteries; Median sacral artery): Small branches from the back of the abdominal aorta. Supply the back muscles, the lower spinal cord and the sacrum. Nursing: Contribute to the spinal cord supply.
- [ ] **Hepatic portal vein** (covers: Hepatic portal vein): Vein formed behind the pancreas by the splenic and superior mesenteric veins, running to the liver. Carries nutrient-rich blood from the gut and spleen to the liver. Nursing: In cirrhosis, raised portal pressure causes oesophageal varices, ascites and a large spleen. Bleeding varices are an emergency.
- [ ] **Tributaries of the portal vein** (covers: Splenic vein; Superior mesenteric vein; Inferior mesenteric vein; Middle colic vein; Right colic vein; Sigmoid veins; Left gastro-omental vein; Right gastro-omental vein): Veins draining the spleen, stomach and intestines toward the portal vein. Carry absorbed food and drugs to the liver first (first-pass effect). Nursing: This is why many oral drugs need higher doses than IV doses. They dilate in portal hypertension.
- [ ] **Hepatic veins**: Three veins leaving the top of the liver into the inferior vena cava. Drain all blood from the liver. Nursing: Blocked in Budd-Chiari syndrome: painful large liver and ascites. Right heart failure congests them, enlarging the liver.
- [ ] **Common iliac vessels** (covers: Common iliac artery; Common iliac vein): Artery and vein formed where the aorta and vena cava split at about L4 to L5. Carry blood to and from the pelvis and legs. Nursing: Narrowing of the artery causes buttock and thigh pain on walking (claudication).
- [ ] **External iliac vessels** (covers: External iliac artery; External iliac vein): Vessels along the pelvic brim that become the femoral vessels under the inguinal ligament. Main supply and drainage of the leg. Nursing: A transplanted kidney is usually joined to these vessels.
- [ ] **Internal iliac vessels** (covers: Internal iliac artery; Anterior division of internal iliac artery; Posterior division of internal iliac artery; Internal iliac vein): Vessels to and from the pelvis, dividing into many branches. Supply and drain the bladder, uterus, rectum, buttock and perineum. Nursing: The uterine artery comes from it; it may be tied or embolised to stop severe postpartum haemorrhage.
- [ ] **Iliolumbar and lateral sacral vessels** (covers: Iliolumbar artery; Iliacus branch of iliolumbar artery; Lumbar branch of iliolumbar artery; Spinal branch of iliolumbar artery; Iliolumbar vein; Lateral sacral veins): Small vessels from the internal iliac to the back wall of the pelvis. Supply and drain the iliacus, lower back and sacrum. Nursing: Can bleed in pelvic fractures; a pelvic binder reduces bleeding.
- [ ] **Gluteal vessels** (covers: Superior gluteal artery; Inferior gluteal artery; Superior gluteal veins; Inferior gluteal veins): Vessels leaving the pelvis above and below piriformis into the buttock. Supply and drain the gluteal muscles. Nursing: The dorsogluteal injection site risks hitting these vessels and the sciatic nerve: use the ventrogluteal site.
- [ ] **Pudendal and penile vessels** (covers: Internal pudendal artery; Internal pudendal vein; Deep artery of penis; Dorsal artery of penis; Deep dorsal vein of penis; Superficial dorsal veins of penis): Vessels to the perineum and penis (clitoris in women). Supply the perineum and erectile tissue. Nursing: Perineal tears and episiotomy bleed from their branches: apply pressure and check the perineum after birth.
- [ ] **Obturator artery**: Branch of the internal iliac through the obturator foramen to the inner thigh. Supplies the adductor muscles and the head of the femur. Nursing: An abnormal branch near the femoral ring can bleed in hernia repair.
- [ ] **Epigastric vessels** (covers: Inferior epigastric artery; Inferior epigastric vein; Superficial epigastric artery; Superficial epigastric vein): Vessels in the lower front abdominal wall, deep (inferior) or under the skin (superficial). Supply and drain the abdominal wall. Nursing: Paracentesis and laparoscopic ports are placed away from the inferior epigastric vessels. Dilated surface veins around the navel show portal hypertension.
- [ ] **External pudendal vessels** (covers: Superficial external pudendal artery; Deep external pudendal artery; External pudendal veins): Small vessels from the femoral vessels to the outer genitals. Supply and drain the skin of the genitals and lower abdomen. Nursing: Near the great saphenous vein junction in the groin.
- [ ] **Femoral artery**: Main artery of the thigh, felt at the midpoint of the groin. Supplies the leg. Nursing: Used for cardiac catheterisation: after removal of the sheath keep the leg straight, check the site for bleeding or haematoma and check distal pulses.
- [ ] **Femoral vein**: Main deep vein of the thigh, on the inner side of the femoral artery. Drains the leg. Nursing: A common site of deep vein thrombosis; pulmonary embolism risk. Used for central access in emergencies.
- [ ] **Deep femoral artery and its branches** (covers: Deep femoral artery; Lateral circumflex femoral artery; Descending branch of lateral circumflex femoral artery; Medial circumflex femoral artery; Perforating femoral arteries): Large branch of the femoral artery to the deep thigh, with circumflex branches around the femoral neck. Supplies the thigh muscles and the head of the femur. Nursing: The medial circumflex artery supplies the femoral head: displaced neck of femur fractures can cut it, causing avascular necrosis.
- [ ] **Deep femoral vein** (covers: Deep femoral vein; Lateral circumflex femoral veins; Medial circumflex femoral veins): Deep veins of the thigh joining the femoral vein. Drain the thigh muscles. Nursing: Part of the deep veins where DVT can start after hip surgery: use prophylaxis as ordered.
- [ ] **Popliteal artery and genicular branches** (covers: Popliteal artery; Superior lateral genicular artery; Superior medial genicular artery; Inferior lateral genicular artery; Inferior medial genicular artery; Middle genicular artery; Patellar anastomosis): Artery behind the knee with branches forming a network around the knee. Supplies the knee and continues to the leg. Nursing: Feel the popliteal pulse with the knee slightly bent. Knee dislocation can tear it: check foot pulses.
- [ ] **Popliteal vein** (covers: Popliteal vein; Genicular veins): Deep vein behind the knee. Drains the leg below the knee. Nursing: DVT here is more likely to cause pulmonary embolism than calf-only clots. Avoid pillows under the knees.
- [ ] **Anterior tibial vessels** (covers: Anterior tibial artery; Anterior tibial veins): Vessels of the front compartment of the leg. Supply and drain the muscles that lift the foot. Nursing: At risk in anterior compartment syndrome after tibial fracture.
- [ ] **Posterior tibial vessels** (covers: Posterior tibial artery; Posterior tibial veins; Calcaneal branches of posterior tibial artery): Vessels of the deep back of the leg, passing behind the inner ankle. Supply the calf and sole. Nursing: Feel the posterior tibial pulse behind the inner ankle in peripheral vascular checks and diabetic foot exams.
- [ ] **Fibular vessels** (covers: Fibular artery; Fibular veins; Calcaneal branches of fibular artery): Vessels along the fibula in the deep calf. Supply and drain the outer calf muscles and heel. Nursing: Calf veins are where most DVTs begin: early walking and calf exercises.
- [ ] **Dorsalis pedis artery** (covers: Dorsalis pedis artery; Arcuate artery; Lateral tarsal artery; Deep plantar artery; Dorsal metatarsal arteries; Dorsal digital arteries of foot): Continuation of the anterior tibial artery on the top of the foot. Supplies the top of the foot and toes. Nursing: Feel its pulse beside the extensor hallucis longus tendon. Absent foot pulses with cold pale feet suggest peripheral arterial disease.
- [ ] **Plantar arteries** (covers: Medial plantar artery; Superficial branch of medial plantar artery; Lateral plantar artery; Plantar arch; Plantar metatarsal arteries; Perforating branches of plantar metatarsal arteries; Common plantar digital arteries; Proper plantar digital arteries): Branches of the posterior tibial artery in the sole, forming the plantar arch. Supply the sole and toes. Nursing: Poor flow in diabetes slows healing of foot ulcers; check capillary refill of the toes.
- [ ] **Plantar veins** (covers: Medial plantar veins; Lateral plantar veins; Plantar metatarsal veins; Plantar venous arch; Plantar digital veins): Veins of the sole draining to the posterior tibial veins. Squeezed by walking, they push blood up the leg (foot pump). Nursing: Foot pumps used to prevent DVT squeeze these veins.
- [ ] **Great saphenous vein**: Longest vein of the body, from the inner side of the foot up the inner leg to the groin. Main surface vein draining the leg. Nursing: Becomes varicose with failed valves; harvested for coronary bypass grafts. Can be used for a cut-down IV in front of the medial malleolus.
- [ ] **Small saphenous vein**: Surface vein from the outer foot up the back of the calf to the popliteal vein. Drains the outer foot and calf. Nursing: Varicose veins of the back of the calf come from it.
- [ ] **Perforating veins**: Veins passing through the deep fascia joining the surface veins to the deep veins. Let blood flow one way from surface to deep veins. Nursing: When their valves fail, pressure causes venous ulcers near the inner ankle: compression and leg elevation help.
- [ ] **Veins of the top of the foot** (covers: Dorsal venous arch of foot; Dorsal metatarsal veins; Dorsal digital veins of foot; Intercapitular veins of foot): Arch and network of veins on the top of the foot. Drain the toes into the saphenous veins. Nursing: Foot veins are avoided for IVs in adults because of clot risk, but used in infants.
- [ ] **$1 segmental artery of the $2 lung** (pattern `^(Apical|Anterior|Posterior|Apicoposterior|Lateral|Medial|Superior|Anterior basal|Lateral basal|Medial basal|Posterior basal) segmental artery of (left|right) lung$`): Branch of the pulmonary artery to one bronchopulmonary segment, running with its segmental bronchus. Carries deoxygenated blood to that segment for gas exchange. Nursing: A pulmonary embolism lodged in a segmental artery causes sudden breathlessness, pleuritic pain and tachycardia. Report a falling SpO2 and keep the patient on bed rest until assessed.
- [ ] **$1 $2 artery of the $3 lung** (pattern `^(Superior|Middle|Inferior) (lobar|lingular) artery of (left|right) lung$`): Branch of the pulmonary artery to a lobe or to the lingula. Carries deoxygenated blood to that part of the lung. Nursing: Pulmonary embolism risk rises with immobility, surgery, pregnancy and cancer: early mobilisation and prophylaxis as ordered.
- [ ] **$1 vein of the $2 lung** (pattern `^(.+) vein of (left|right) lung$`): Vein collecting oxygenated blood from part of the lung toward a pulmonary vein. Returns oxygen-rich blood to the left atrium. Nursing: Part of the pulmonary venous drainage; raised left atrial pressure backs up into these veins in heart failure.

### closeups (`wwwroot/data/anatomy/notes/closeups.json`)

Draft content

- [ ] **Lungs** (Filipino: Mga Baga) (covers: thairoid01:low_part02_Group6344:Group24638): Pair of spongy, cone-shaped organs filling the sides of the chest. The right lung has three lobes and the left has two, leaving room for the heart. Exchange gases: oxygen passes from the alveoli into the blood and carbon dioxide passes out. Nursing: Compare both sides when you auscultate, front and back. Sitting the patient up (High-Fowler's) lets the lungs expand; watch the respiratory rate, effort and SpO2.
- [ ] **Larynx, trachea, bronchi and thyroid** (covers: thairoid01:low_part01_Group6344:Group18522): The airway from the voice box down the windpipe to the main bronchi, with the thyroid gland wrapped around the front of the upper trachea. Carries air to and from the lungs, keeps it open with cartilage, and makes the voice. The thyroid sets the metabolic rate. Nursing: Stridor means the upper airway is narrowed: an emergency. The trachea should be in the midline; a shift suggests tension pneumothorax or collapse. After thyroidectomy watch for neck swelling and noisy breathing.
- [ ] **Heart** (Filipino: Puso) (covers: Heart): Hollow muscular organ about the size of a fist, between the lungs and tilted to the left, with four chambers. Pumps blood low in oxygen to the lungs and blood rich in oxygen to the body. Nursing: Count the apical pulse for one full minute at the fifth intercostal space, left midclavicular line. Crushing chest pain, sweating and breathlessness suggest a heart attack: get help and an ECG at once.
- [ ] **Brain** (Filipino: Utak) (covers: Allen_brain): The whole brain: cerebrum, diencephalon, brainstem and cerebellum. It weighs about 1.3 to 1.4 kg in an adult. Controls thought, movement, sensation, emotion, and vital functions such as breathing. Nursing: It cannot store oxygen or glucose, so minutes matter. A falling level of consciousness is the earliest sign of trouble: use the Glasgow Coma Scale and check blood glucose.
- [ ] **Half of the brain** (covers: Allen_brain_Hemisphere): One side of the brain, with its cerebral hemisphere and its half of the brainstem and cerebellum. Each cerebral hemisphere controls the opposite side of the body; in most people the left one also handles language. Nursing: Left-sided strokes often affect speech and the right side of the body; right-sided strokes often cause left weakness, neglect and poor safety awareness.
- [ ] **Optic chiasm** (covers: VH_M_optic_chiasm): X-shaped crossing of the optic nerves just above the pituitary gland. Fibres from the inner half of each retina cross here, so each side of the brain sees the opposite visual field. Nursing: A pituitary tumour pressing on it causes loss of both outer visual fields (bitemporal hemianopia): the patient bumps into things at the sides.
- [ ] **Precentral gyrus (primary motor cortex)** (covers: Allen_precentral_gyrus): Ridge of the frontal lobe just in front of the central sulcus. Starts voluntary movement of the opposite side of the body, with the leg at the top and the face low on the side. Nursing: A stroke here causes weakness of the opposite side. Compare grip and limb strength on both sides in neuro observations.
- [ ] **Allen_superior_frontal_gyrus**: Upper ridge of the frontal lobe, running front to back along the top of the brain and onto its inner surface. Planning and starting movement, attention and working memory. Nursing: Damage near the midline can leave a patient slow to start moving or speaking: allow time and give one instruction at a time.
- [ ] **Allen_middle_frontal_gyrus**: Broad ridge on the side of the frontal lobe, between the superior and inferior frontal gyri. Working memory, planning and attention; its back part turns the eyes to the opposite side. Nursing: A large frontal stroke can make both eyes look toward the damaged side. Note any fixed gaze in your neuro observations.
- [ ] **Inferior frontal gyrus (Broca's area)** (covers: Allen_inferior_frontal_gyrus_opercular_part; Allen_inferior_frontal_gyrus_triangular_part): Opercular or triangular part of the inferior frontal gyrus. On the left in most people, the two form Broca's area. Plans the words and sentences of speech. Nursing: Damage causes expressive aphasia: the patient understands but speaks slowly with effort. Ask yes/no questions, give time and use a picture board.
- [ ] **Allen_frontal_operculum**: Part of the frontal lobe that folds over and covers the front of the insula. Helps with speech, and with movement of the mouth, tongue and throat. Nursing: Damage may cause slurred speech and trouble swallowing: keep the patient NPO until a swallow screen is done.
- [ ] **Allen_frontal_pole**: Foremost tip of the frontal lobe, behind the forehead. Planning ahead, handling several tasks and judging your own decisions. Nursing: Commonly bruised when the head stops suddenly, as in motorcycle crashes. Watch for changes in behaviour and judgement.
- [ ] **Allen_frontomarginal_gyrus**: Small ridge at the lower front edge of the frontal lobe, above the eye socket. Part of the prefrontal cortex for planning and self-control. Nursing: Lies in the area often bruised in frontal head injury; report new restlessness or poor judgement.
- [ ] **Straight gyrus (gyrus rectus)** (covers: Allen_gyrus_rectus_straight_gyrus): Narrow straight ridge on the under-surface of the frontal lobe beside the midline. Part of the network for emotion, reward and social behaviour. Nursing: Rests on the thin bone above the nose, so it can be bruised in falls. Clear fluid from the nose after head injury may be CSF: report it and do not pack or suction the nose.
- [ ] **Orbital gyrus** (covers: Allen_medial_orbital_gyrus; Allen_lateral_orbital_gyrus; Allen_anterior_intermediate_orbital_gyrus; Allen_posterior_intermediate_orbital_gyrus): One of the ridges on the under-surface of the frontal lobe, resting on the roof of the eye socket. Weighs reward and risk, controls impulses and guides social behaviour. Nursing: Injury can make a patient impulsive or say inappropriate things. This is the injury, not rudeness: stay calm, set simple limits and keep the area safe.
- [ ] **Allen_rostral_gyrus**: Ridge on the inner surface of the frontal lobe, below the front of the corpus callosum. Part of the medial prefrontal cortex for emotion and motivation. Nursing: Damage to this area can cause apathy, which may look like depression or poor cooperation.
- [ ] **Subcallosal area** (covers: Allen_subcallosal_gyrus_parolfactory_gyrus): Small area of cortex below the front end of the corpus callosum. Part of the limbic system; helps regulate mood. Nursing: Linked to depression in research, including studies of deep brain stimulation. No routine bedside test.
- [ ] **Allen_paracingulate_gyrus**: Ridge running alongside the cingulate gyrus on the inner surface of the frontal lobe. It varies a lot between people. Helps with attention and with understanding what other people think and feel. Nursing: It is missing or small in many healthy people, so its shape alone is not a sign of disease.
- [ ] **Paracentral lobule, front part** (covers: Allen_paracentral_lobule_rostral_part): Continuation of the motor cortex onto the inner surface of the hemisphere. Controls movement of the opposite leg and foot, and helps with control of the bladder. Nursing: An anterior cerebral artery stroke affects it: the leg is weaker than the arm, and incontinence may follow. Plan fall precautions and regular toileting.
- [ ] **Paracentral lobule, back part** (covers: Allen_paracentral_lobule_caudal_part): Continuation of the sensory cortex onto the inner surface of the hemisphere. Receives sensation from the opposite leg and foot. Nursing: Damage causes numbness of the opposite leg: check the heel and foot for pressure injury the patient cannot feel.
- [ ] **Anterior cingulate gyrus** (covers: Allen_cingulate_gyrus_rostral_anterior_part): Front part of the curved ridge above the corpus callosum. Links emotion with attention, motivation and the unpleasantness of pain. Nursing: Pain is emotional as well as physical. Accept the patient's own report, and treat anxiety together with the pain.
- [ ] **Posterior cingulate gyrus** (covers: Allen_cingulate_gyrus_caudal_posterior_part): Back part of the curved ridge above the corpus callosum. Helps with memory, awareness and finding the way around. Nursing: Its activity falls early in Alzheimer's disease; getting lost in familiar places can be an early sign.
- [ ] **Cingulo-parahippocampal isthmus (isthmus of the cingulate gyrus)** (covers: Allen_ingulo_parahippocampal_isthmus): Narrow bridge behind the corpus callosum joining the cingulate and parahippocampal gyri. Connects parts of the limbic system for memory and finding the way. Nursing: Part of the memory network; damage nearby can cause confusion about places.
- [ ] **Parahippocampal gyrus, front part** (covers: Allen_anterior_parahippocampal_gyrus): Front part of the ridge beside the hippocampus on the inner surface of the temporal lobe. Main gateway for information going into and out of the hippocampus. Nursing: Among the first areas affected in Alzheimer's disease: recent memory fails before old memories.
- [ ] **Parahippocampal gyrus, back part** (covers: Allen_posterior_parahippocampal_gyrus): Back part of the ridge beside the hippocampus. Recognises places and scenes. Nursing: Damage can make familiar places look strange. Labels, signs and a consistent room help.
- [ ] **Allen_gyrus_ambiens**: Small bulge on the inner surface of the temporal lobe, close to the uncus. Part of the olfactory and memory cortex. Nursing: Lies at the edge of the tentorium, where the temporal lobe is squeezed in uncal herniation: watch for one enlarging pupil and a falling GCS.
- [ ] **Perirhinal cortex** (covers: Allen_perirhinal_gyrus_rostral_part_of_FuGt): Strip of cortex on the under-surface of the temporal lobe, at the front of the fusiform gyrus. Recognises objects and whether they are familiar. Nursing: Affected early in Alzheimer's disease. Introduce yourself and explain equipment each time.
- [ ] **Allen_piriform_region**: Area of cortex where the frontal and temporal lobes meet. Main cortex for smell. Nursing: A brief strange smell can be the aura of a temporal lobe seizure: record it and keep the patient safe.
- [ ] **Allen_lateral_olfactory_gyrus**: Thin strip of cortex beside the lateral root of the olfactory tract. Carries smell signals to the temporal lobe. Nursing: Part of the smell pathway. Loss of smell affects appetite, and patients may miss smoke, gas or spoiled food.
- [ ] **Allen_olfactory_bulb**: Small oval swelling under the frontal lobe, above the roof of the nose. First relay for smell from the olfactory nerve (CN I). Nursing: Head injury can tear the fibres that reach it and cause loss of smell. Loss of smell may also follow viral infections and come early in Parkinson's disease.
- [ ] **Allen_olfactory_tract**: Slender band running back from the olfactory bulb under the frontal lobe. Carries smell signals to the brain. Nursing: To test CN I, ask the patient to identify a familiar smell with each nostril in turn. Avoid ammonia or alcohol, which irritate rather than test smell.
- [ ] **Allen_anterior_olfactory_nucleus**: Group of nerve cells along the olfactory tract behind the bulb. Processes smell and links the two sides. Nursing: Part of the smell pathway; changes here are found in Alzheimer's and Parkinson's disease.
- [ ] **Postcentral gyrus (primary sensory cortex)** (covers: Allen_postcentral_gyrus): Ridge of the parietal lobe just behind the central sulcus. Receives touch, temperature, pain and position sense from the opposite side of the body. Nursing: Damage causes numbness and loss of position sense on the opposite side. Test bath water for the patient and check the skin for injury.
- [ ] **Superior parietal lobule** (covers: Allen_supraparietal_lobule): Upper part of the parietal lobe behind the sensory strip. Combines touch and vision to judge where the body and objects are. Nursing: Damage makes reaching inaccurate. Place the cup and call bell where the patient can find them, and guide the hand.
- [ ] **Allen_supramarginal_gyrus**: Ridge curving around the end of the lateral sulcus; part of the inferior parietal lobule. Handles the sounds of language and skilled hand movements (on the left); awareness of space (on the right). Nursing: Left-sided damage can cause apraxia: the patient has the strength but cannot carry out a task such as combing the hair. Show each step.
- [ ] **Allen_angular_gyrus**: Ridge at the back of the inferior parietal lobule, near the end of the superior temporal sulcus. Reading, writing, arithmetic and naming. Nursing: Damage on the left can cause trouble reading, writing and doing sums. Check this before teaching a patient to read labels or measure insulin.
- [ ] **Allen_parietal_operculum**: Part of the parietal lobe that folds over the back of the insula. Holds the second sensory area, for touch and pain. Nursing: Damage can change how touch and pain are felt on the opposite side.
- [ ] **Allen_precuneus**: Area on the inner surface of the parietal lobe, in front of the occipital lobe. Self-awareness, memory of events and picturing things in the mind. Nursing: Affected early in Alzheimer's disease; seen on brain imaging.
- [ ] **Superior temporal gyrus (Wernicke's area)** (covers: Allen_superior_temporal_gyrus): Upper ridge of the temporal lobe. Its back part, usually on the left, is Wernicke's area. Hearing and understanding spoken language. Nursing: Damage causes receptive aphasia: fluent speech that makes little sense, with poor understanding. Use short phrases, gestures and demonstration.
- [ ] **Transverse temporal gyrus (Heschl's gyrus)** (covers: Allen_transverse_temporal_gyrus_Heschls_gyrus): Short ridge hidden on the upper surface of the temporal lobe, inside the lateral sulcus. Primary auditory cortex: the first cortical area to receive sound. Nursing: Each ear sends sound to both sides, so damage on one side rarely causes deafness. Sudden hearing loss is more often from the ear itself.
- [ ] **Allen_planum_temporale**: Flat area on top of the temporal lobe behind the primary auditory cortex; often larger on the left. Processes the sounds of speech. Nursing: Part of the language area on the left. After a left stroke, check understanding before relying on verbal instructions.
- [ ] **Allen_planum_polare**: Front part of the upper surface of the temporal lobe, inside the lateral sulcus. Processes complex sounds such as voices and music. Nursing: Part of the hearing cortex; no routine bedside test.
- [ ] **Allen_middle_temporal_gyrus**: Ridge on the side of the temporal lobe, below the superior temporal gyrus. Word meaning and recognising faces and movement. Nursing: Damage on the left can make naming things difficult. Offer choices instead of open questions.
- [ ] **Allen_inferior_temporal_gyrus**: Lowest ridge on the side of the temporal lobe. Recognises objects and shapes. Nursing: Damage can cause visual agnosia: the patient sees an object but cannot say what it is until touching or hearing it.
- [ ] **Allen_temporal_pole**: Front tip of the temporal lobe. Links emotion with knowledge of people and words. Nursing: Often bruised in acceleration injuries, and shrinks in some frontotemporal dementias, which change behaviour and language early.
- [ ] **Fusiform gyrus** (covers: Allen_occipitotemporal_fusiform_gyrus_temporal_part; Allen_lateral_occipitotemporal_fusiform_gyrus_occipital_part): Long ridge on the under-surface of the temporal and occipital lobes; this is one of its two parts. Recognises faces, written words and colours. Nursing: Damage can cause inability to recognise faces (prosopagnosia). Say your name and role every time you enter.
- [ ] **Allen_cuneus**: Wedge-shaped area on the inner surface of the occipital lobe, above the calcarine sulcus. Receives vision from the lower half of the opposite visual field. Nursing: Damage causes loss of the opposite lower quarter of vision: a trip hazard on steps and floors.
- [ ] **Lingual gyrus** (covers: Allen_lingual_gyrus_medial_occipitotemporal_gyrus): Ridge on the inner under-surface of the occipital lobe, below the calcarine sulcus. Receives vision from the upper half of the opposite visual field, and helps in seeing colour. Nursing: Damage causes loss of the opposite upper quarter of vision. Teach the patient to turn the head and scan.
- [ ] **Allen_occipital_pole**: Back tip of the occipital lobe. Receives sharp central vision. Nursing: A blow to the back of the head can bruise it. Blurred or lost vision after a head injury must be reported.
- [ ] **Occipital gyrus** (covers: Allen_superior_occipital_gyrus; Allen_inferior_occipital_gyrus): Upper or lower ridge on the outer surface of the occipital lobe. Visual association area: works out shape, position and movement. Nursing: Damage causes visual problems even when the eyes are healthy. Reduce clutter and keep the room well lit.
- [ ] **Insular gyri** (covers: Allen_short_insular_gyri; Allen_long_insular_gyri): Ridges of the insula, the lobe hidden deep inside the lateral sulcus. Awareness of the body's state: taste, pain, heartbeat, and feelings from the gut. Nursing: Supplied by the middle cerebral artery. Strokes here can disturb heart rhythm and blood pressure: keep the patient on cardiac monitoring as ordered.
- [ ] **Allen_limen_insula**: Threshold at the front lower edge of the insula, beside the middle cerebral artery. Joins the insula to the olfactory cortex. Nursing: A landmark for the middle cerebral artery, a common site of large-vessel stroke.
- [ ] **Agranular insular cortex** (covers: Allen_frontal_agranular_insular_cortex_area_Fl; Allen_temporal_agranular_insular_cortex_area_Tl): Front part of the insular cortex, on the frontal or temporal side. Links body sensations, smell and taste with emotion. Nursing: Affected early in some frontotemporal dementias, which reduce empathy and self-control.
- [ ] **Amygdala** (covers: Allen_amygdaloid_complex): Almond-shaped group of nuclei deep in the front of the temporal lobe. Detects threat, produces fear and ties emotion to memory. Nursing: Fear raises the heart rate, blood pressure and glucose. Explain procedures and stay calm: it is treatment, not just courtesy.
- [ ] **Lateral nucleus of the amygdala** (covers: Allen_lateral_nucleus): Largest entry nucleus of the amygdala. Receives information from the senses and learns what is dangerous. Nursing: Involved in learned fear, as in post-traumatic stress and fear of needles.
- [ ] **Basal nucleus of the amygdala** (covers: Allen_basolateral_nucleus_basal_nucleus): Large nucleus in the deep part of the amygdala. Joins sensory information with experience and guides the response to fear and reward. Nursing: Studied in anxiety disorders and addiction. No routine bedside test.
- [ ] **Accessory basal nucleus of the amygdala** (covers: Allen_basomedial_nucleus_accessory_basal_nucleus): Nucleus on the inner side of the basal nucleus. Passes emotional signals to the hypothalamus and other parts of the amygdala. Nursing: Part of the circuit behind the body's reaction to fear. No routine bedside test.
- [ ] **Central nucleus of the amygdala** (covers: Allen_central_nuclear_group): Main output nucleus group of the amygdala. Triggers the body's fear response through the hypothalamus and brainstem: fast heart, fast breathing, sweating. Nursing: Anxiety can look like physical illness. Check the vital signs and rule out hypoxia and low glucose before calling it anxiety.
- [ ] **Medial nucleus of the amygdala** (covers: Allen_medial_nucleus): Small nucleus on the inner surface of the amygdala. Links smell with hormonal and social behaviour. Nursing: Part of the limbic system. No routine bedside test.
- [ ] **Cortical nucleus of the amygdala** (covers: Allen_anterior_cortical_nucleus; Allen_posterior_cortical_nucleus): Front or back nucleus on the surface of the amygdala. Receives smell signals and links them with emotion. Nursing: Explains why a smell can bring back a strong feeling or memory. No routine bedside test.
- [ ] **Transition area of the amygdala** (covers: Allen_anterior_amygdaloid_area; Allen_amygdalohippocampal_area): Small zone at the front edge of the amygdala, or where it meets the hippocampus. Connects the amygdala with neighbouring areas for smell and memory. Nursing: The inner temporal lobe is a common starting point of seizures. Note lip smacking, staring or fiddling with the hands.
- [ ] **Allen_bed_nucleus_of_stria_terminalis**: Small group of cells near the front of the lateral ventricle, linked to the amygdala. Keeps up a state of watchfulness and lasting anxiety. Nursing: Studied in anxiety and addiction. No routine bedside test.
- [ ] **Hippocampus** (covers: Allen_head_of_hippocampus; Allen_body_of_hippocampus; Allen_tail_of_hippocampus): Head, body or tail of the hippocampus, a curved ridge in the floor of the lateral ventricle's inferior horn. Turns new experiences into lasting memories. Nursing: Very sensitive to lack of oxygen, so memory may suffer after cardiac arrest. It shrinks early in Alzheimer's disease: write instructions down and include the family.
- [ ] **Allen_fornix**: Arched band of fibres running from the hippocampus to the hypothalamus. Main output of the hippocampus in memory. Nursing: Damage impairs forming new memories: repeat teaching and leave written reminders.
- [ ] **Mammillary region of the hypothalamus** (covers: Allen_mammillary_region_of_HTH): Back part of the hypothalamus, with the two mammillary bodies. Relay for memory between the hippocampus and thalamus. Nursing: Damaged by lack of thiamine (vitamin B1), often with heavy alcohol use: Wernicke encephalopathy, with confusion, unsteady gait and abnormal eye movements. Thiamine is usually ordered before or with glucose.
- [ ] **Allen_mammillothalamic_tract**: Bundle of fibres from the mammillary body to the front of the thalamus. Carries memory signals. Nursing: Damage from stroke or thiamine lack causes severe loss of recent memory.
- [ ] **Allen_septal_nuclei**: Grey matter below the front of the corpus callosum. Part of the limbic system for reward and memory. Nursing: Sends acetylcholine to the hippocampus, a chemical that falls in Alzheimer's disease.
- [ ] **Allen_basal_forebrain**: Group of nuclei at the base of the front of the brain. Main source of acetylcholine for the cortex, needed for attention and memory. Nursing: Its cells are lost in Alzheimer's disease. Donepezil works by slowing the breakdown of acetylcholine: watch for slow pulse, nausea and diarrhoea.
- [ ] **Caudate nucleus** (covers: Allen_head_of_caudate; Allen_body_of_caudate; Allen_tail_of_caudate): Head, body or tail of the C-shaped caudate nucleus, curving beside the lateral ventricle. Part of the basal ganglia: helps plan movement, learn habits and control behaviour. Nursing: Shrinks in Huntington's disease, causing jerky movements (chorea) and changes in mood. Protect from injury and give enough calories.
- [ ] **Putamen** (covers: Allen_putamen; Allen_posteroventral_putamen): Outer part of the lentiform nucleus of the basal ganglia; the model also marks its lower back part. Regulates movement, working with dopamine from the substantia nigra. Nursing: The most common site of hypertensive brain bleeds: sudden weakness of the opposite side with headache and vomiting. Teach patients to keep taking their blood pressure medicines.
- [ ] **Globus pallidus, external segment** (covers: Allen_external_segment_of_globus_pallidus): Outer part of the globus pallidus, next to the putamen. Relay inside the basal ganglia that helps hold back unwanted movement. Nursing: Carbon monoxide poisoning can damage the globus pallidus. Suspect it when several people in one house have headache; SpO2 may read falsely normal.
- [ ] **Globus pallidus, internal segment** (covers: Allen_internal_segment_of_globus_pallidus): Inner part of the globus pallidus, next to the internal capsule. Main output of the basal ganglia to the thalamus. Nursing: A target of deep brain stimulation for Parkinson's disease and dystonia.
- [ ] **Allen_nucleus_accumbens**: Area where the caudate and putamen join at the front, below the lateral ventricle. Centre of reward and motivation, driven by dopamine. Nursing: Addictive drugs act on it. Addiction is an illness of the brain: assess without judging.
- [ ] **Allen_claustrum**: Thin sheet of grey matter between the insula and the putamen. Connects with many areas of cortex; its exact role is still being studied. Nursing: Mostly a landmark on brain scans. No routine bedside test.
- [ ] **Allen_substantia_nigra**: Dark band of cells in the midbrain. Makes dopamine for the basal ganglia so that movement is smooth. Nursing: Loss of its cells causes Parkinson's disease: tremor at rest, stiffness and slow movement. Give levodopa on time, every time; late doses can leave the patient unable to move or swallow.
- [ ] **Allen_subthalamic_nucleus**: Small lens-shaped nucleus below the thalamus. Helps the basal ganglia stop unwanted movement. Nursing: A small stroke here can cause sudden wild flinging of the opposite limbs (hemiballismus). It is a main target of deep brain stimulation in Parkinson's disease.
- [ ] **Allen_red_nucleus**: Round, slightly pink nucleus in the midbrain. Relays signals from the cerebellum and helps with arm movement. Nursing: Damage nearby causes a double picture from CN III palsy with tremor of the opposite side.
- [ ] **Allen_zona_incerta**: Thin layer of grey matter below the thalamus. Connects many areas; takes part in movement and arousal. Nursing: Lies beside the targets of deep brain stimulation for tremor. No routine bedside test.
- [ ] **Allen_thalamus**: Paired oval mass of grey matter in the centre of the brain. Relays almost all sensation to the cortex, and helps with alertness and movement. Nursing: A thalamic stroke causes numbness of the opposite side; severe burning pain may follow months later and does not respond well to ordinary pain relievers.
- [ ] **Anterior nuclei of the thalamus** (covers: Allen_anterior_nuclear_complex_of_thalamus): Group of nuclei at the front of the thalamus. Relay for memory and emotion in the limbic system. Nursing: Damage here can cause sudden memory loss. A target of brain stimulation in some epilepsies.
- [ ] **Allen_mediodorsal_nucleus_of_thalamus**: Large nucleus on the inner side of the thalamus. Works with the prefrontal cortex in planning, memory and emotion. Nursing: Affected in Wernicke-Korsakoff syndrome. Patients may fill memory gaps with made-up answers (confabulation), without meaning to lie.
- [ ] **Motor nuclei of the thalamus (ventral anterior and lateral)** (covers: Allen_ventral_anterior_nucleus_of_thalamus; Allen_ventral_lateral_nucleus_of_thalamus): Nuclei at the front and side of the thalamus. Relay signals from the basal ganglia and cerebellum to the motor cortex. Nursing: A target of surgery and brain stimulation for severe tremor.
- [ ] **Ventral posterolateral nucleus of the thalamus** (covers: Allen_ventral_posterior_lateral_nucleus): Nucleus at the lower back of the thalamus. Relays touch, pain, temperature and position sense from the opposite side of the body. Nursing: A small stroke here can cause pure numbness of one side with normal strength. It is still a stroke: act fast.
- [ ] **Ventral posteromedial nucleus of the thalamus** (covers: Allen_ventral_posterior_medial_nucleus): Nucleus at the lower back of the thalamus, on the inner side. Relays sensation from the face, and taste. Nursing: Damage causes numbness of the opposite side of the face: check for food left in the cheek and for burns from hot drinks.
- [ ] **Lateral dorsal or lateral posterior nucleus of the thalamus** (covers: Allen_lateral_dorsal_nucleus_of_thalamus; Allen_lateral_posterior_nucleus_of_thalamus): Nuclei on the upper outer side of the thalamus. Link the thalamus with the parietal and cingulate cortex for awareness of space. Nursing: Damage on the right may add to neglect of the left side.
- [ ] **Allen_pulvinar_of_thalamus**: Large back part of the thalamus. Helps direct visual attention and works with language areas. Nursing: Damage can cause neglect or trouble with language, although the cortex itself is healthy.
- [ ] **Intralaminar nuclei of the thalamus** (covers: Allen_centromedian_nucleus_of_thalamus; Allen_parafascicular_nucleus_of_thalamus): Small nuclei (centromedian or parafascicular) inside the thalamus. Help with arousal, attention and the awareness of pain. Nursing: Damage to both sides reduces consciousness. Assess the GCS regularly and report any fall of 2 points or more.
- [ ] **Midline nuclei of the thalamus** (covers: Allen_midline_nuclear_complex; Allen_reuniens_nucleus_medioventral_nucleus_of_thalamus): Small nuclei along the inner wall of the thalamus, beside the third ventricle. Link the thalamus with the hippocampus and limbic system for arousal and memory. Nursing: Part of the memory and arousal network. No routine bedside test.
- [ ] **Lateral geniculate nucleus** (covers: Allen_dorsal_lateral_geniculate_nucleus): Small swelling at the back of the thalamus, at the end of the optic tract. Relays vision to the visual cortex. Nursing: Damage causes loss of the opposite half of the visual field in both eyes. Approach from the side the patient can see.
- [ ] **Medial geniculate nucleus** (covers: Allen_medial_geniculate_nuclei): Small swelling at the back of the thalamus. Relays hearing to the auditory cortex. Nursing: Part of the hearing pathway; each side carries sound from both ears.
- [ ] **Habenula** (covers: Allen_habenular_nuclei): Small nuclei at the back of the thalamus near the pineal gland. Link the forebrain and brainstem in mood and in learning from disappointment. Nursing: Studied in depression. No routine bedside test.
- [ ] **Pineal gland** (covers: Allen_pineal_body): Small cone-shaped gland behind the third ventricle. Makes melatonin at night and helps set the sleep-wake cycle. Nursing: Bright light at night lowers melatonin. Dim the ward lights and group care together so patients can sleep; this also helps prevent delirium.
- [ ] **Allen_hypothalamus**: Small area below the thalamus and above the pituitary gland. Controls temperature, hunger, thirst, water balance, sleep and the pituitary hormones. Nursing: Damage can cause high fever, diabetes insipidus (large volumes of dilute urine) or SIADH. Monitor intake and output, sodium and temperature after brain injury.
- [ ] **Preoptic region of the hypothalamus** (covers: Allen_preoptic_region_of_HTH): Front part of the hypothalamus, just before the optic chiasm. Sets body temperature and helps start sleep. Nursing: Fever raises this set point; paracetamol lowers it. Heat stroke is different: the set point is normal, so antipyretics do not help and active cooling is needed.
- [ ] **Supraoptic region of the hypothalamus** (covers: Allen_supraoptic_region_of_HTH): Part of the hypothalamus above the optic chiasm. Makes antidiuretic hormone (ADH) and oxytocin, released by the posterior pituitary; it also holds the body clock. Nursing: Too little ADH causes diabetes insipidus: very dilute urine and high sodium. Too much causes SIADH: low sodium, confusion and seizures.
- [ ] **Tuberal region of the hypothalamus** (covers: Allen_tuberal_region_of_HTH): Middle part of the hypothalamus, above the stalk of the pituitary. Controls hunger and fullness, and sends releasing hormones to the anterior pituitary. Nursing: Damage can cause severe weight gain or low levels of several hormones.
- [ ] **Allen_midbrain_tegmentum**: Middle part of the midbrain, in front of the aqueduct. Holds the nuclei of the eye muscle nerves (CN III and IV) and part of the system that keeps us awake. Nursing: Damage causes unequal pupils and a low level of consciousness. Check pupil size, equality and reaction to light.
- [ ] **Allen_pretectal_region**: Small area at the junction of the midbrain and thalamus. Centre of the pupil light reflex. Nursing: Shining a light in one eye should make both pupils constrict. A fixed, dilated pupil in a patient with a head injury is an emergency.
- [ ] **Allen_superior_colliculus**: Upper pair of bumps on the back of the midbrain. Turns the eyes and head toward something seen. Nursing: Pressure here from a pineal tumour or hydrocephalus stops the eyes from looking up. In babies with hydrocephalus this gives the "setting sun" sign.
- [ ] **Allen_inferior_colliculus**: Lower pair of bumps on the back of the midbrain. Relay in the hearing pathway. Nursing: Part of the brainstem hearing pathway that is checked in newborn hearing screening with brainstem response (ABR).
- [ ] **Cerebral peduncle (crus cerebri)** (covers: Allen_cerebral_peduncle_crus_cerebri): Thick stalk of fibres on the front of the midbrain. Carries motor fibres from the cortex to the brainstem and spinal cord. Nursing: It can be squeezed in brain herniation, causing weakness and then abnormal posturing (decorticate or decerebrate). Call for help at once.
- [ ] **Pons, basilar part** (covers: Allen_basilar_part_of_pons): Bulging front part of the pons. Carries motor fibres downward and relays signals to the cerebellum. Nursing: A stroke here can cause locked-in syndrome: the patient is awake and aware but can only move the eyes. Always talk to the patient, and agree on an eye code.
- [ ] **Allen_pontine_tegmentum**: Back part of the pons, in front of the fourth ventricle. Holds the nuclei of cranial nerves V to VIII and centres for breathing and wakefulness. Nursing: A pontine bleed causes pinpoint pupils and coma. Opioid overdose also causes pinpoint pupils, so check breathing and the medicines given.
- [ ] **Pyramid of the medulla** (covers: Allen_pyramidal_part_of_medulla_oblongata): Ridge on the front of the medulla formed by the corticospinal tract. Most motor fibres cross to the other side at its lower end. Nursing: Explains why a stroke on one side of the brain weakens the opposite side of the body.
- [ ] **Tegmentum of the medulla** (covers: Allen_tegmentum_of_medulla_oblongata): Central and back part of the medulla. Holds the centres for breathing, heart rate and blood pressure, and for swallowing, coughing and vomiting. Nursing: Damage is life-threatening: watch for irregular breathing and unstable blood pressure. A weak cough or gag means a high risk of aspiration.
- [ ] **Allen_inferior_olive**: Folded nucleus that makes the oval bulge on the side of the medulla. Sends signals to the cerebellum for timing and learning of movement. Nursing: Part of the coordination pathway; damage can cause rhythmic jerks of the palate.
- [ ] **Allen_central_canal_of_medulla_oblongata**: Narrow channel in the lower medulla, continuing into the spinal cord. Continues the CSF spaces from the fourth ventricle. Nursing: Widening of the central canal in the cord (syringomyelia) causes loss of pain and temperature sense in the arms: watch for burns.
- [ ] **Cerebellar hemisphere** (covers: Allen_lateral_hemisphere_of_cerebellum): Large side part of the cerebellum. Plans and coordinates skilled movement of the limbs on the same side. Nursing: Damage causes clumsiness, tremor on reaching and past-pointing on the same side. Test with finger-to-nose and heel-to-shin.
- [ ] **Paravermis** (covers: Allen_paravermis_of_cerebellum): Strip of the cerebellum between the vermis and the hemisphere. Corrects movement of the arms and legs while it is happening. Nursing: Damage makes limb movement jerky on the same side. Help with hot drinks and transfers.
- [ ] **Vermis** (covers: Allen_cerebellar_vermis): Middle, worm-like part of the cerebellum. Controls balance, posture and walking. Nursing: Long-term heavy alcohol use damages it, causing a wide, unsteady gait: fall precautions. In children, tumours here cause unsteadiness and morning vomiting.
- [ ] **Deep cerebellar nuclei** (covers: Allen_cerebellar_deep_nuclei): Groups of nerve cells inside the white matter of the cerebellum; the largest is the dentate nucleus. Send out nearly all the signals leaving the cerebellum. Nursing: Near a common site of hypertensive bleeds. Sudden vomiting, dizziness and inability to walk may be a cerebellar bleed, which can compress the brainstem quickly.
- [ ] **Superior cerebellar peduncle** (covers: Allen_superior_cerebellar_peduncle_brachium_conjunctivum): Fibre bundle joining the cerebellum to the midbrain. Main output of the cerebellum to the thalamus and motor cortex. Nursing: Damage causes intention tremor: the shake gets worse as the hand nears its target.
- [ ] **Allen_middle_cerebellar_peduncle**: Largest fibre bundle of the cerebellum, joining it to the pons. Brings plans for movement from the cortex to the cerebellum. Nursing: A common site of multiple sclerosis plaques, which cause clumsiness and unsteady walking.
- [ ] **Allen_inferior_cerebellar_peduncle**: Fibre bundle joining the cerebellum to the medulla. Brings balance and position information to the cerebellum. Nursing: Damaged in lateral medullary (Wallenberg) stroke: dizziness, falling to one side and trouble swallowing. Keep NPO until the swallow is checked.
- [ ] **Allen_corpus_callosum**: Large band of white matter joining the two cerebral hemispheres. Lets the two halves of the brain share information. Nursing: It can be torn in severe acceleration injury (diffuse axonal injury): deep coma even when the first CT scan looks normal.
- [ ] **Allen_anterior_commissure**: Small bundle of fibres crossing the midline in front of the third ventricle. Joins the temporal lobes and smell areas of the two sides. Nursing: A landmark used in brain imaging and surgery.
- [ ] **White matter of the forebrain** (covers: Allen_white_matter_of_forebrain): Bundles of myelinated fibres under the cortex. Carries signals between areas of the brain and to the spinal cord. Nursing: Long-standing hypertension and diabetes damage its small vessels, causing slow thinking and falls. Multiple sclerosis also attacks its myelin.
- [ ] **White matter of the hindbrain** (covers: Allen_white_matter_of_hindbrain): Fibre bundles inside the cerebellum and brainstem. Carries signals between the cerebellum, brainstem and the rest of the nervous system. Nursing: Correcting a low sodium too quickly can damage the myelin of the pons (osmotic demyelination): follow the ordered rate of IV fluid and check sodium often.
- [ ] **Allen_optic_tract**: Visual pathway from the chiasm around the midbrain to the thalamus. Carries vision of the opposite visual field from both eyes. Nursing: Damage causes loss of the same half of the visual field in both eyes (homonymous hemianopia): place items on the seeing side and teach the patient to turn the head.
- [ ] **Allen_optic_radiation**: Fan of fibres from the thalamus to the visual cortex, passing through the parietal and temporal lobes. Carries vision to the occipital lobe. Nursing: A stroke can cut part of it and remove a quarter or half of the visual field. Food left on one side of the plate is a clue.
- [ ] **Lateral ventricle, anterior horn** (covers: Allen_anterior_horn_of_lateral_ventricle): Front part of the lateral ventricle, inside the frontal lobe. Holds cerebrospinal fluid (CSF). Nursing: An external ventricular drain is usually placed here. Keep the transducer or drip chamber at the ordered level, and clamp the drain before moving the patient.
- [ ] **Lateral ventricle, body or atrium** (covers: Allen_body_of_lateral_ventricle; Allen_atrium_of_lateral_ventricle): Middle part of the lateral ventricle, or the wider area where its horns meet. Holds the choroid plexus, which makes most of the CSF. Nursing: Ventricles widen in hydrocephalus. In infants look for a fast-growing head and a bulging fontanelle; measure the head circumference.
- [ ] **Lateral ventricle, posterior horn** (covers: Allen_posterior_horn_of_lateral_ventricle): Back part of the lateral ventricle, reaching into the occipital lobe. Holds CSF, which cushions and nourishes the brain. Nursing: Blood settles here when a patient lies flat after bleeding into the ventricles; seen on CT.
- [ ] **Lateral ventricle, inferior horn** (covers: Allen_inferior_horn_of_lateral_ventricle): Part of the lateral ventricle that curves down into the temporal lobe, beside the hippocampus. Holds CSF and part of the choroid plexus that makes it. Nursing: It widens early when CSF flow is blocked, and when the hippocampus shrinks in Alzheimer's disease.
- [ ] **Allen_third_ventricle**: Narrow midline cavity between the two halves of the thalamus. Carries CSF from the lateral ventricles to the cerebral aqueduct. Nursing: Blockage causes hydrocephalus: headache, vomiting and drowsiness. Report a change in consciousness early.
- [ ] **Allen_cerebral_aqueduct**: Narrow channel through the midbrain joining the third and fourth ventricles. Lets CSF pass down to the fourth ventricle. Nursing: The narrowest point of CSF flow, so it blocks easily. Narrowing from birth (aqueductal stenosis) is a common cause of hydrocephalus in babies.
- [ ] **Allen_fourth_ventricle**: Diamond-shaped cavity between the pons and medulla in front and the cerebellum behind. Lets CSF out into the space around the brain and spinal cord. Nursing: Cerebellar tumours in children often block it: headache and vomiting in the morning, with unsteady walking.

### joints (`wwwroot/data/anatomy/notes/joints.json`)

Draft content

- [ ] **Temporomandibular joint** (covers: Articular capsule of temporomandibular joint; Articular disc of temporomandibular joint; Lateral temporomandibular ligament; Sphenomandibular ligament; Stylomandibular ligament): Joint between the jaw and the temporal bone in front of the ear, with a disc inside and ligaments around it. Lets the jaw open, close, slide and chew. Nursing: Clicking, pain and locking occur in TMJ disorders. A dislocated jaw cannot close. Feel the joint move in front of the ear when opening the mouth.
- [ ] **Stylohyoid ligament**: Ligament from the styloid process to the hyoid bone. Suspends the hyoid bone. Nursing: Can calcify and cause throat pain on swallowing (Eagle syndrome).
- [ ] **Thyrohyoid membrane and ligaments** (covers: Median thyrohyoid ligament; Lateral thyrohyoid ligament): Membrane and its thickened bands between the hyoid bone and the thyroid cartilage. Suspends the larynx from the hyoid. Nursing: Lets the larynx rise with the hyoid during swallowing; feel this rise in a swallow assessment.
- [ ] **Cricothyroid membrane** (covers: Median cricothyroid ligament): Membrane between the thyroid and cricoid cartilages, felt as a soft dip below the Adam's apple. Joins the thyroid and cricoid cartilages. Nursing: Site of emergency cricothyroidotomy when the airway cannot be secured from above.
- [ ] **Quadrangular membrane**: Thin membrane in the wall of the upper larynx. Supports the aryepiglottic folds and false vocal cords. Nursing: Part of the laryngeal inlet that closes to protect the airway.
- [ ] **Cricopharyngeal ligament**: Ligament from the cricoid cartilage to the pharynx. Joins the larynx to the pharynx at the start of the oesophagus. Nursing: Near the upper oesophageal sphincter, where swallowed objects and NG tubes may catch.
- [ ] **Nuchal ligament**: Strong ligament along the back of the neck from the skull to C7. Supports the head and anchors neck muscles. Nursing: Strained in whiplash injuries.
- [ ] **Anterior longitudinal ligament**: Broad band down the front of the vertebral bodies. Limits bending backward of the spine. Nursing: Torn in hyperextension injuries; calcifies in ankylosing spondylitis.
- [ ] **Posterior longitudinal ligament**: Band along the backs of the vertebral bodies inside the spinal canal. Limits bending forward and holds the discs. Nursing: Its thinner side parts are why disc herniations usually go out to the side and press on a nerve root.
- [ ] **Ligamentum flavum** (covers: Ligamenta flava): Yellow elastic ligaments joining the laminae of neighbouring vertebrae. Close the back of the spinal canal and help straighten the spine. Nursing: The 'give' felt when an epidural needle passes through it. Thickening narrows the canal in spinal stenosis.
- [ ] **Interspinous and supraspinous ligaments** (covers: Interspinous ligaments; Supraspinous ligament): Ligaments between and over the tips of the spinous processes. Limit bending forward of the spine. Nursing: Passed by the needle in lumbar puncture and spinal anaesthesia; curling up widens the gaps.
- [ ] **Iliolumbar ligament**: Ligament from L5 to the iliac crest. Steadies the lowest lumbar vertebra on the pelvis. Nursing: A source of low back pain.
- [ ] **Sacro-iliac ligaments** (covers: Anterior sacro-iliac ligament; Posterior sacro-iliac ligament; Interosseous sacro-iliac ligament): Very strong ligaments holding the sacrum between the hip bones. Carry the weight of the trunk to the pelvis. Nursing: Loosened by pregnancy hormones: sacro-iliac pain in pregnancy. Inflamed in ankylosing spondylitis.
- [ ] **Sacrospinous and sacrotuberous ligaments** (covers: Sacrospinous ligament; Sacrotuberous ligament): Ligaments from the sacrum to the ischial spine and ischial tuberosity. Steady the sacrum and form the sciatic foramina. Nursing: The ischial spines are used to measure fetal descent (station) in labour.
- [ ] **Sacrococcygeal joint** (covers: Sacrococcygeal symphysis; Intercornual ligament): Joint between the sacrum and the coccyx. Lets the coccyx bend back slightly during birth. Nursing: Falls on the bottom and childbirth injure it: coccyx pain on sitting. A cushion helps.
- [ ] **Pubic symphysis** (covers: Pubic symphysis; Interpubic disc; Superior pubic ligament; Inferior pubic ligament): Joint between the two pubic bones with a fibrocartilage disc. Joins the front of the pelvis with slight movement. Nursing: Widens in pregnancy; painful symphysis pubis dysfunction. A landmark for fundal height and bladder palpation.
- [ ] **Obturator membrane**: Membrane closing most of the obturator foramen of the hip bone. Gives attachment to the obturator muscles. Nursing: The obturator nerve and vessels pass through a gap at its top.
- [ ] **Triradiate cartilage**: Y-shaped growth cartilage in the acetabulum of children where the three hip bones meet. Lets the hip socket grow. Nursing: Closes in the teens; injury in children affects hip growth.
- [ ] **Sternoclavicular joint** (covers: Interclavicular ligament; Anterior sternoclavicular ligament; Posterior sternoclavicular ligament; Articular capsule of sternoclavicular joint; Articular disc of sternoclavicular joint): Joint between the inner end of the collarbone and the sternum. The only bony joint between the arm and the trunk. Nursing: Backward dislocation can press on the great vessels and trachea: emergency.
- [ ] **Acromioclavicular joint** (covers: Acromioclavicular ligament; Articular capsule of acromioclavicular joint; Articular disc of acromioclavicular joint): Small joint between the outer end of the collarbone and the acromion. Lets the shoulder blade move on the collarbone. Nursing: Separated in falls on the shoulder: a step at the top of the shoulder. Treated with a sling.
- [ ] **Coracoclavicular ligament** (covers: Conoid ligament; Trapezoid ligament): Two-part ligament from the coracoid process to the collarbone. Holds the collarbone down on the shoulder blade. Nursing: Torn in severe shoulder separation.
- [ ] **Shoulder joint** (covers: Articular capsule of glenohumeral joint; Superior glenohumeral ligament; Middle glenohumeral ligament; Inferior glenohumeral ligament; Coracohumeral ligament; Glenoid labrum; Transverse humeral ligament): Loose capsule, ligaments and cartilage rim (labrum) of the glenohumeral joint. Allow the widest range of movement of any joint, at the cost of stability. Nursing: The shoulder dislocates more than any other joint, usually forward. Never pull a weak arm when moving a patient; support it to avoid subluxation after stroke.
- [ ] **Elbow joint ligaments** (covers: Articular capsule of elbow joint; Ulnar collateral ligament; Radial collateral ligament; Annular ligament of radius): Capsule and collateral ligaments of the elbow and the ring holding the radial head. Steady the hinge of the elbow and let the radius turn. Nursing: Pulled elbow (nursemaid's elbow) in toddlers lifted by the hand: the radial head slips out of the annular ligament. Lift children under the arms.
- [ ] **Interosseous membrane of forearm**: Fibrous sheet between the radius and ulna. Holds the two bones together and passes forces from the radius to the ulna. Nursing: Divides the forearm into front and back compartments.
- [ ] **Distal radio-ulnar joint** (covers: Articular disc of distal radio-ulnar joint; Palmar radio-ulnar ligament): Joint and triangular disc between the lower ends of the radius and ulna. Lets the forearm turn the palm up and down. Nursing: Injured with wrist fractures: pain on turning a key.
- [ ] **Wrist joint ligaments** (covers: Articular capsule of radiocarpal joint; Dorsal radiocarpal ligament; Dorsal ulnocarpal ligament; Radial collateral ligament of wrist joint; Ulnar collateral ligament of wrist joint; Radioscaphocapitate ligament; Ulnocapitate ligament; Ulnolunate ligament; Ulnotriquetral ligament; Radiate carpal ligament): Capsule and ligaments joining the radius and ulna to the carpal bones. Hold the wrist stable while letting it bend, straighten and tilt. Nursing: Sprained in falls on the outstretched hand; persisting snuffbox pain needs an X-ray for scaphoid fracture.
- [ ] **Intercarpal ligaments** (covers: Dorsal intercarpal ligaments; Dorsal scaphotriquetral ligament; Palmar scaphotriquetral ligament; Triquetrocapitate ligament; Scaphotrapeziotrapezoidal ligament; Pisotriquetral ligament): Short ligaments joining the small bones of the wrist. Keep the carpal bones moving together as a unit. Nursing: Tears cause wrist instability and later arthritis.
- [ ] **Carpometacarpal and metacarpal ligaments** (covers: Dorsal carpometacarpal ligaments; Palmar carpometacarpal ligaments; Dorsal metacarpal ligaments; Palmar metacarpal ligaments; Interosseous metacarpal ligaments; Deep transverse metacarpal ligament): Ligaments joining the bases of the metacarpals to the wrist and to each other. Make a firm palm while letting the thumb move freely. Nursing: The thumb base joint is a common site of osteoarthritis in older women.
- [ ] **Knuckle (MCP) joints** (covers: Articular capsules of metacarpophalangeal joints; Collateral metacarpophalangeal ligaments): Capsules and side ligaments of the knuckles. Let the fingers bend and spread. Nursing: Swollen in rheumatoid arthritis. Splint hands with the knuckles bent to keep the ligaments long.
- [ ] **Finger joints (PIP and DIP)** (covers: Articular capsules of proximal interphalangeal joints; Articular capsules of distal interphalangeal joints; Collateral interphalangeal ligaments of hand; Palmar interphalangeal ligaments): Capsules and ligaments of the joints between the finger bones, with a thick palmar plate. Hinge joints that let the fingers bend. Nursing: Bony lumps form at these joints in osteoarthritis (Heberden's and Bouchard's nodes). Jammed fingers often injure the palmar plate.
- [ ] **Hip joint** (covers: Acetabular labrum; Transverse acetabular ligament; Ligament of head of femur; Articular capsule of hip joint): Deep ball-and-socket joint with a cartilage rim, a strong capsule and a small ligament to the femoral head. Carries the body's weight with wide movement. Nursing: After hip replacement keep hip precautions to prevent dislocation. In children the femoral head's blood supply partly runs along its ligament.
- [ ] **Hip ligaments** (covers: Descending part of iliofemoral ligament; Transverse part of iliofemoral ligament; Pubofemoral ligament; Ischiofemoral ligament; Frenula capsulae): Strong spiral ligaments of the hip capsule; the iliofemoral (Y) ligament is the strongest in the body. Stop the hip from overextending so we can stand with little muscle effort. Nursing: Hip dislocation needs great force (car crash): check for sciatic nerve injury.
- [ ] **Knee joint capsule** (covers: Articular capsule of knee joint; Oblique popliteal ligament; Arcuate popliteal ligament; Popliteofibular ligament): Capsule of the knee with ligaments reinforcing its back. Encloses the knee and stops it overextending. Nursing: A swollen knee capsule shows effusion; fluid may be aspirated.
- [ ] **Anterior cruciate ligament**: Ligament inside the knee from the front of the tibia to the back of the femur. Stops the tibia sliding forward and controls twisting. Nursing: Torn in pivoting sports: a pop, rapid swelling and a giving-way knee.
- [ ] **Posterior cruciate ligament**: Ligament inside the knee from the back of the tibia to the femur. Stops the tibia sliding backward. Nursing: Injured when the knee hits the dashboard in a car crash.
- [ ] **Medial collateral ligament** (covers: Superficial part of tibial collateral ligament; Deep part of tibial collateral ligament): Broad ligament on the inner side of the knee, attached to the medial meniscus. Stops the knee bending inward. Nursing: Injured by a blow to the outer knee, often with the medial meniscus and ACL.
- [ ] **Lateral collateral ligament** (covers: Fibular collateral ligament): Cord-like ligament on the outer side of the knee to the fibular head. Stops the knee bending outward. Nursing: Injury may also harm the common fibular nerve: check foot lift.
- [ ] **Meniscus of the knee** (covers: Medial meniscus; Lateral meniscus; Transverse ligament of knee; Anterior meniscotibial ligament (Lateral meniscus); Anterior meniscotibial ligament (Medial meniscus); Posterior meniscotibial ligament (Lateral meniscus); Posterior meniscotibial ligament (Medial meniscus); Meniscopatellar ligament): C-shaped cartilage pads on the top of the tibia, with ligaments holding them in place. Cushion the knee and spread the load. Nursing: Torn by twisting: pain, locking and swelling. The medial meniscus is torn more often because it is fixed to the MCL.
- [ ] **Infrapatellar fat pad**: Pad of fat under the patellar tendon behind the kneecap. Cushions the front of the knee. Nursing: Pinching of it causes pain below the kneecap.
- [ ] **Superior tibiofibular joint** (covers: Articular capsule of superior tibiofibular joint; Anterior ligament of fibular head; Posterior ligament of fibular head): Small joint between the head of the fibula and the tibia below the knee. Allows slight movement of the fibula with ankle movement. Nursing: The common fibular nerve winds just below it.
- [ ] **Interosseous membrane of leg**: Fibrous sheet between the tibia and fibula. Holds the leg bones together and separates the front and back compartments. Nursing: A wall of the leg compartments where compartment syndrome develops.
- [ ] **Ankle syndesmosis** (covers: Anterior tibiofibular ligament; Posterior tibiofibular ligament; Transverse tibiofibular ligament): Ligaments joining the lower ends of the tibia and fibula. Hold the ankle mortise tight around the talus. Nursing: Torn in a high ankle sprain, which heals slowly.
- [ ] **Deltoid ligament** (covers: Posterior tibiotalar ligament; Tibiocalcaneal ligament; Tibionavicular ligament): Strong fan-shaped ligament on the inner side of the ankle. Stops the ankle rolling outward. Nursing: Rarely torn alone; tears go with fibular fractures.
- [ ] **Subtalar ligaments** (covers: Anterior talocalcaneal ligament; Posterior talocalcaneal ligament; Lateral talocalcaneal ligament; Medial talocalcaneal ligament; Talocalcaneal interosseous ligament): Ligaments joining the talus to the calcaneus. Allow the foot to turn in and out on uneven ground. Nursing: Stiffness after heel fractures limits walking on rough ground.
- [ ] **Ligaments of the arches** (covers: Calcaneonavicular ligament; Talonavicular ligament; Calcaneocuboid ligament; Plantar calcaneocuboid ligament; Long plantar ligament): Ligaments under and on top of the midfoot, including the spring and long plantar ligaments. Hold up the arches of the foot. Nursing: Stretching of these ligaments causes flat foot.
- [ ] **Midfoot ligaments** (covers: Dorsal cuneonavicular ligaments; Plantar cuneonavicular ligaments; Dorsal intercuneiform ligaments; Plantar intercuneiform ligaments; Intercuneiform interosseous ligaments; Cuneocuboid interosseous ligament; Plantar cuneocuboid ligament): Short ligaments joining the navicular, cuneiform and cuboid bones. Make the midfoot a firm lever. Nursing: Changes in midfoot shape in diabetic neuropathy (Charcot foot): a hot swollen foot needs urgent off-loading.
- [ ] **Tarsometatarsal and metatarsal ligaments** (covers: Dorsal tarsometatarsal ligaments; Plantar tarsometatarsal ligaments; Cuneometatarsal interosseous ligaments; Dorsal metatarsal ligaments; Plantar metatarsal ligaments; Metatarsal interosseous ligaments; Deep transverse metatarsal ligament): Ligaments joining the metatarsals to the midfoot and to each other. Keep the forefoot stable for push-off. Nursing: Midfoot (Lisfranc) injury is easily missed: bruising on the sole after a twist.
- [ ] **Toe base (MTP) joints** (covers: Articular capsules of metatarsophalangeal joints; Collateral metatarsophalangeal ligaments; Plantar metatarsophalangeal ligaments; Intersesamoid ligament): Capsules and ligaments of the joints at the bases of the toes, with sesamoids under the big toe. Let the toes bend for push-off. Nursing: The big toe joint is the classic site of gout: sudden red, hot, very painful swelling. Bunions form here.
- [ ] **Toe joints** (covers: Articular capsule of interphalangeal joint of great toe; Articular capsules of proximal interphalangeal joints of foot; Articular capsules of distal interphalangeal joints of foot; Collateral interphalangeal ligaments of foot; Plantar interphalangeal ligaments): Capsules and ligaments of the joints between the toe bones. Let the toes bend. Nursing: Claw and hammer toes form here and get pressure sores from shoes; check in diabetic foot care.
- [ ] **Rib joints** (covers: Costotransverse ligament; Radiate ligament of head of rib; Intra-articular ligament of head of rib): Ligaments joining the ribs to the vertebral bodies and transverse processes. Let the ribs swing up and out in breathing. Nursing: Stiffness of these joints in older adults and ankylosing spondylitis reduces chest expansion.
- [ ] **Intercostal membrane** (covers: External intercostal membrane; Internal intercostal membrane): Thin membranes continuing the intercostal muscles between the ribs. Close the gaps between the ribs. Nursing: Part of the chest wall crossed when inserting a chest drain.
- [ ] **Intervertebral disc $1** (pattern `^Intervertebral disc (C\d-C\d|C7-T1)$`): Cushion of fibrocartilage between two cervical vertebrae, with a tough outer ring and a soft centre. Absorbs shock and lets the neck bend and turn. Nursing: A herniated cervical disc presses on a nerve root: neck pain spreading down the arm with tingling. Keep the neck in line after injury.
- [ ] **Intervertebral disc $1** (pattern `^Intervertebral disc (T\d+-T\d+|T12-L1)$`): Thin cushion of fibrocartilage between two thoracic vertebrae. Absorbs shock; the ribs limit movement here. Nursing: Thoracic disc herniation is uncommon; back pain here also needs heart, lung and gut causes ruled out.
- [ ] **Intervertebral disc $1** (pattern `^Intervertebral disc (L\d-L\d|L5-S1)$`): Thick cushion of fibrocartilage between two lumbar vertebrae (or L5 and the sacrum). Absorbs the load of the upper body and lets the lower back bend. Nursing: L4-L5 and L5-S1 are the most common sites of slipped disc and sciatica. Teach lifting with bent knees and a straight back; new bladder or bowel trouble is an emergency.
- [ ] **Nucleus pulposus $1** (pattern `^Nucleus pulposus (.+)$`): Soft jelly-like centre of the intervertebral disc $1. Spreads pressure evenly across the disc. Nursing: It bulges out through a tear in the outer ring in a herniated disc, pressing on nerves. It dries out with age, so older adults lose height.

### lymphatic (`wwwroot/data/anatomy/notes/lymphatic.json`)

Draft content

- [ ] **Lymph nodes around the ear and back of the head** (covers: Occipital nodes; Mastoid nodes; Pre-auricular nodes; Infra-auricular nodes; Superficial parotid nodes; Intraglandular parotid nodes): Small nodes at the back of the head, behind and in front of the ear, and in the parotid gland. Drain the scalp, ear, eyelids and side of the face. Nursing: Enlarged occipital and behind-ear nodes occur with scalp infections, lice and rubella. Feel them as part of the head and neck lymph node exam.
- [ ] **Lymph nodes under the jaw and of the face** (covers: Submandibular nodes; Submental nodes; Mandibular node; Bucinator node; Nasolabial node): Nodes under the chin, under the jaw and along the facial vessels. Drain the lips, teeth, gums, tongue, floor of the mouth and face. Nursing: Tender enlarged nodes under the jaw follow dental and throat infections; hard fixed nodes suggest mouth cancer.
- [ ] **Cervical lymph nodes** (covers: Jugulodigastric node; Lateral superior jugular node; Anterior inferior jugular nodes; Inferior deep lateral cervical nodes; Superficial lateral cervical nodes; Superficial anterior cervical nodes; Paratracheal cervical nodes; Thyroid nodes; Retropharyngeal nodes; Pretracheal nodes): Chains of nodes along the internal jugular vein and in front of the neck. Collect lymph from the whole head and neck. Nursing: The jugulodigastric (tonsillar) node enlarges in tonsillitis. Painless, matted neck nodes may be TB (scrofula), common in the Philippines, or lymphoma.
- [ ] **Supraclavicular nodes**: Nodes above the collarbone where lymph joins the veins. Last nodes before lymph enters the blood. Nursing: An enlarged left supraclavicular node (Virchow's node) can signal stomach or abdominal cancer: always report it.
- [ ] **Palatine tonsil** (covers: Palatine tonsil): Mass of lymphoid tissue on each side of the throat between the palatal arches. Traps germs entering through the mouth. Nursing: Tonsillitis causes sore throat and fever; strep throat must be treated fully to prevent rheumatic fever. After tonsillectomy watch for frequent swallowing, which signals bleeding.
- [ ] **Axillary lymph nodes** (covers: Apical axillary nodes; Central axillary nodes; Lateral axillary nodes; Anterior axillary nodes; Posterior axillary nodes; Infraclavicular nodes; Interpectoral nodes; Brachial nodes): Groups of nodes in the armpit. Drain the arm, breast and chest wall. Nursing: Most breast lymph drains here: check the armpits during breast examination. After node removal avoid BP and injections on that arm to reduce lymphoedema.
- [ ] **Cubital lymph nodes** (covers: Cubital nodes; Supratrochlear nodes): Nodes above the inner elbow. Drain the hand and inner forearm. Nursing: Enlarged with hand infections; feel them above the medial epicondyle.
- [ ] **Lymph nodes of the chest wall and diaphragm** (covers: Parasternal nodes; Intercostal nodes; Prepericardial nodes; Lateral pericardial nodes; Superior diaphragmatic nodes; Inferior diaphragmatic nodes): Nodes beside the sternum, between the ribs and on the diaphragm. Drain the chest wall, inner breast, pericardium and diaphragm. Nursing: The inner part of the breast drains to the parasternal nodes, so breast cancer can spread inside the chest.
- [ ] **Mediastinal lymph nodes** (covers: Superior tracheobronchial nodes; Inferior tracheobronchial nodes; Paratracheal thoracic nodes; Intrapulmonary nodes; Brachiocephalic nodes; Juxta-oesophageal nodes; Node of arch of azygos vein; Node of ligamentum arteriosum; Prevertebral nodes): Nodes around the trachea, bronchi, oesophagus and great vessels in the chest. Drain the lungs, airways, oesophagus and heart. Nursing: Enlarge in TB, lung cancer and lymphoma and can compress the airway or superior vena cava (facial swelling, breathlessness).
- [ ] **Lymph nodes of the stomach, pancreas and liver** (covers: Coeliac nodes; Right gastric nodes; Right gastro-omental nodes; (Suprapyloric node); (Subpyloric nodes); (Retropyloric nodes); Splenic nodes; Superior pancreatic nodes; Inferior pancreatic nodes; Superior pancreaticoduodenal nodes; Cystic node): Nodes along the branches of the coeliac trunk. Drain the stomach, duodenum, pancreas, spleen and gallbladder. Nursing: Removed with the stomach in gastric cancer surgery; spread here makes cancer harder to cure.
- [ ] **Mesenteric lymph nodes** (covers: Central superior mesenteric nodes; Juxta-intestinal mesenteric nodes; Ileocolic nodes; Appendicular nodes; Precaecal nodes; Retrocaecal nodes; Right colic nodes; Middle colic nodes; Paracolic superior mesenteric nodes; Left colic nodes; Sigmoid nodes): Hundreds of nodes in the mesentery along the intestinal arteries. Drain the intestines and carry absorbed fat (chyle). Nursing: Swollen ileocolic nodes in children after a viral illness (mesenteric adenitis) can mimic appendicitis.
- [ ] **Lumbar (para-aortic) lymph nodes** (covers: Lateral aortic nodes; Pre-aortic nodes; Retro-aortic nodes; Lateral caval nodes; Precaval nodes; Retrocaval nodes; Intermediate lumbar nodes; Subaortic nodes): Nodes around the abdominal aorta and inferior vena cava. Drain the kidneys, adrenals, testes or ovaries and the lower limbs and pelvis. Nursing: Testicular cancer spreads to these nodes, not the groin, because the testes develop in the abdomen.
- [ ] **Iliac and pelvic lymph nodes** (covers: Lateral common iliac nodes; Medial common iliac nodes; Intermediate common iliac nodes; Medial external iliac nodes; Intermediate external iliac nodes; Obturator nodes; Inferior epigastric nodes; Superior gluteal nodes; Inferior gluteal nodes; Lateral sacral nodes): Nodes along the iliac vessels and pelvic walls. Drain the pelvic organs, perineum and lower limbs. Nursing: Removed in cervical, bladder and prostate cancer surgery; leg lymphoedema may follow, so teach skin care and leg elevation.
- [ ] **Lymph nodes of the bladder and rectum** (covers: Lateral vesical nodes; Prevesical nodes; Postvesical nodes; Pararectal nodes): Small nodes beside the bladder and rectum. Drain the bladder and rectum. Nursing: Part of the staging of bladder and rectal cancer.
- [ ] **Inguinal lymph nodes** (covers: Superomedial superficial inguinal nodes; Superolateral superficial inguinal nodes; Inferior superficial inguinal nodes; (Proximal deep inguinal node); (Intermediate deep inguinal node); (Lateral lacunar node)): Nodes in the groin below the inguinal ligament. Drain the leg, lower abdominal wall, buttock, lower anal canal and outer genitals. Nursing: Enlarged with leg infections and sexually transmitted infections; feel them in the groin. A groin lump may also be a hernia or femoral aneurysm.
- [ ] **Popliteal and leg lymph nodes** (covers: Superficial popliteal nodes; Deep popliteal nodes; (Anterior tibial node); (Posterior tibial node); (Fibular node)): Small nodes behind the knee and along the deep leg vessels. Drain the foot and calf. Nursing: Infected foot wounds can cause tender red streaks up the leg (lymphangitis): report fever and spreading redness.

### muscular (`wwwroot/data/anatomy/notes/muscular.json`)

Draft content

- [ ] **Frontalis (frontal belly of occipitofrontalis)** (covers: Frontalis muscle): Thin muscle of the forehead, joined to the occipitalis by the epicranial aponeurosis. Raises the eyebrows and wrinkles the forehead. Nursing: Ask the patient to raise both eyebrows: in Bell's palsy the forehead on the affected side does not wrinkle, while in a stroke the forehead is usually spared.
- [ ] **Occipitalis (occipital belly of occipitofrontalis)** (covers: Occipitalis muscle): Thin muscle at the back of the scalp. Pulls the scalp backward. Nursing: Tension in the scalp muscles contributes to tension-type headache, felt as a band around the head.
- [ ] **Epicranial aponeurosis (galea aponeurotica)** (covers: Epicranial aponeurosis): Tough sheet of tendon covering the top of the skull between the frontalis and occipitalis. Moves the scalp as one layer. Nursing: Scalp wounds that cut through it gape and bleed heavily; apply firm pressure. Blood under it in newborns (subgaleal haemorrhage) can cause shock.
- [ ] **Temporoparietalis muscle**: Thin muscle above the ear blending with the epicranial aponeurosis. Tightens the scalp and lifts the ear slightly. Nursing: Part of the scalp layers checked after head injury for swelling and lacerations.
- [ ] **Temporal fascia** (covers: Superficial layer of temporal fascia): Strong fascia covering the temporalis muscle at the side of the head. Encloses the temporalis and anchors the zygomatic arch. Nursing: Swelling over the temple after trauma may hide a skull fracture; the temporal artery runs nearby.
- [ ] **Temporalis muscle**: Fan-shaped chewing muscle filling the temple. Closes the jaw and pulls it back. Nursing: Palpate it while the patient clenches the teeth to test the motor part of the trigeminal nerve (CN V). Wasting at the temples is a sign of malnutrition.
- [ ] **Masseter** (covers: Superficial part of masseter; Deep part of masseter): Thick chewing muscle at the angle of the jaw, with superficial and deep parts. Closes the jaw with force for biting and chewing. Nursing: Lockjaw (trismus) from spasm of the masseter is an early sign of tetanus. Feel both masseters while the patient bites to test CN V.
- [ ] **Masseteric fascia**: Fascia covering the masseter, continuous with the parotid fascia. Encloses the masseter and part of the parotid gland. Nursing: Mumps swelling of the parotid lies over this area, in front of the ear and over the jaw angle.
- [ ] **Medial pterygoid muscle**: Deep chewing muscle on the inner side of the jaw. Closes the jaw and moves it side to side for grinding. Nursing: Pain and limited mouth opening after a dental nerve block can come from injection into this muscle.
- [ ] **Lateral pterygoid** (covers: Superior head of lateral pterygoid muscle; Inferior head of lateral pterygoid muscle): Chewing muscle running forward from the jaw joint to the sphenoid bone. Opens the jaw and pushes it forward and side to side. Nursing: Involved in temporomandibular joint disorders: clicking and pain when opening the mouth wide.
- [ ] **Orbicularis oculi** (covers: Orbital part of orbicularis oculi; Palpebral part of orbicularis oculi): Ring muscle around the eye: an outer orbital part and an inner part in the eyelids. Closes the eye gently (palpebral part) or tightly (orbital part) and helps tears drain. Nursing: In facial nerve palsy the eye cannot close: protect the cornea with lubricating drops and taping or an eye shield at night.
- [ ] **Levator palpebrae superioris**: Muscle in the upper eyelid running back into the orbit. Raises the upper eyelid. Nursing: Ptosis (drooping lid) with a dilated pupil suggests a third cranial nerve palsy, which can mean an aneurysm: report it at once. Lid drooping late in the day suggests myasthenia gravis.
- [ ] **Tarsal plate** (covers: Superior tarsus; Inferior tarsus): Plate of dense connective tissue that stiffens each eyelid. Gives the eyelid its shape and holds the meibomian glands. Nursing: When everting the upper lid to remove a foreign body, fold it over the upper edge of the tarsal plate with a cotton bud.
- [ ] **Corrugator supercilii**: Small muscle under the inner part of the eyebrow. Draws the eyebrows together and down, as in frowning. Nursing: Frowning is part of facial pain scales used for patients who cannot report pain, such as infants and people with dementia.
- [ ] **Procerus muscle**: Small muscle over the bridge of the nose. Pulls the inner eyebrows down, making horizontal lines across the nose. Nursing: Its contraction (brow lowering) is scored in neonatal and nonverbal pain tools.
- [ ] **Nasalis muscle**: Muscle over the side of the nose. Compresses the bridge and flares the nostrils. Nursing: Nasal flaring in an infant or child is a sign of increased work of breathing.
- [ ] **Depressor septi nasi**: Small muscle from the upper jaw to the nasal septum. Pulls the tip of the nose down and widens the nostrils. Nursing: Part of the face checked for symmetry in a cranial nerve VII assessment.
- [ ] **Levator labii superioris alaeque nasi** (covers: Levator nasolabialis): Strip of muscle beside the nose to the upper lip. Raises the upper lip and flares the nostril. Nursing: Flattening of the nasolabial fold on one side is an early sign of facial weakness in stroke or Bell's palsy.
- [ ] **Levator labii superioris**: Muscle from below the eye to the upper lip. Raises the upper lip. Nursing: Ask the patient to show the teeth: an uneven upper lip shows facial nerve weakness.
- [ ] **Levator anguli oris**: Muscle from the upper jaw to the corner of the mouth. Lifts the corner of the mouth. Nursing: Asymmetric smile is part of the FAST stroke check (Face drooping).
- [ ] **Zygomaticus major muscle**: Muscle from the cheekbone to the corner of the mouth. Pulls the mouth corner up and out: the main smiling muscle. Nursing: Ask the patient to smile: a drooping mouth corner on one side needs a stroke assessment straight away.
- [ ] **Zygomaticus minor muscle**: Small muscle from the cheekbone to the upper lip. Raises the upper lip and deepens the nasolabial fold. Nursing: Part of the facial expression assessed in cranial nerve VII testing.
- [ ] **Risorius muscle**: Thin muscle running sideways to the corner of the mouth. Pulls the mouth corner sideways, as in grimacing. Nursing: Grimacing is a sign of pain in patients who cannot speak; record it on the pain scale.
- [ ] **Orbicularis oris muscle**: Ring of muscle around the mouth. Closes and purses the lips; needed for speech, sucking and keeping food in the mouth. Nursing: Weakness lets food and drink spill from one side after a stroke: feed on the unaffected side and check for food pocketing. Pursed-lip breathing uses this muscle.
- [ ] **Depressor anguli oris**: Triangular muscle from the jaw to the corner of the mouth. Pulls the mouth corner down. Nursing: A newborn whose mouth corner does not turn down on crying may have a missing or weak muscle (asymmetric crying facies).
- [ ] **Depressor labii inferioris**: Muscle from the jaw to the lower lip. Pulls the lower lip down. Nursing: Its weakness after surgery near the jaw shows damage to the marginal mandibular branch of the facial nerve.
- [ ] **Mentalis muscle**: Muscle of the chin. Raises and wrinkles the chin and pushes the lower lip out (pouting). Nursing: Chin quivering can be seen in a distressed or crying child.
- [ ] **Buccinator** (covers: Bucinator): Thin muscle forming the wall of the cheek. Keeps food between the teeth when chewing and compresses the cheeks to blow. Nursing: When it is weak, food pockets in the cheek after a stroke: check and clear the mouth after meals to prevent aspiration.
- [ ] **Platysma**: Thin sheet of muscle in the skin of the front of the neck. Tenses the neck skin and pulls the mouth corners down. Nursing: Neck wounds that go through the platysma need surgical review because large vessels and the airway lie beneath.
- [ ] **Sternocleidomastoid muscle**: Strap muscle from the sternum and clavicle to the mastoid process behind the ear. Turns the head to the opposite side and bends the neck; helps lift the chest in hard breathing. Nursing: Visible use of the sternocleidomastoids during breathing is accessory muscle use, a sign of respiratory distress. Torticollis in infants comes from a tight sternocleidomastoid. Landmark for internal jugular lines.
- [ ] **Investing layer of cervical fascia** (covers: Superficial investing cervical fascia): Outer layer of deep fascia that wraps the neck and encloses the sternocleidomastoid and trapezius. Holds the neck structures together. Nursing: Neck infections can spread between the fascial layers toward the chest: neck swelling with fever and difficulty swallowing is urgent.
- [ ] **Digastric muscle** (covers: Anterior belly of digastric muscle; Posterior belly of digastric muscle; Intermediate tendon of digastric muscle): Two-bellied muscle under the jaw, joined by a tendon fixed to the hyoid. Opens the mouth and raises the hyoid in swallowing. Nursing: Part of the floor of the mouth involved in swallowing; swallowing problems (dysphagia) need a swallow screen before oral intake.
- [ ] **Mylohyoid muscle**: Sheet of muscle forming the floor of the mouth. Raises the floor of the mouth and the tongue in swallowing. Nursing: Infection spreading below it causes Ludwig's angina: swelling under the jaw that can block the airway.
- [ ] **Geniohyoid muscle**: Small muscle from the chin to the hyoid, above the mylohyoid. Pulls the hyoid forward, widening the throat in swallowing. Nursing: Swallowing exercises after a stroke strengthen the suprahyoid muscles including this one.
- [ ] **Stylohyoid muscle**: Thin muscle from the styloid process of the skull to the hyoid. Pulls the hyoid up and back during swallowing. Nursing: Part of the muscle chain that protects the airway when swallowing.
- [ ] **Genioglossus muscle**: Fan-shaped muscle of the tongue arising from the inside of the chin. Pushes the tongue forward (sticking out). Nursing: When it relaxes in an unconscious patient the tongue falls back and blocks the airway: use the head-tilt chin-lift or jaw thrust, or an oropharyngeal airway.
- [ ] **Hyoglossus muscle**: Square muscle on each side of the tongue, from the hyoid. Pulls the tongue down and back. Nursing: Ask the patient to stick out the tongue: deviation to one side shows hypoglossal (CN XII) weakness on that side.
- [ ] **Sternohyoid muscle**: Strap muscle from the sternum to the hyoid. Pulls the hyoid down after swallowing. Nursing: One of the infrahyoid strap muscles retracted during thyroid surgery.
- [ ] **Sternothyroid muscle**: Strap muscle from the sternum to the thyroid cartilage. Pulls the larynx down. Nursing: Lies right over the thyroid gland; neck swelling here after thyroidectomy may be a haematoma compressing the airway.
- [ ] **Thyrohyoid muscle**: Short strap muscle from the thyroid cartilage to the hyoid. Lowers the hyoid or raises the larynx during swallowing. Nursing: Elevation of the larynx felt with the fingers during a swallow screen shows these muscles working.
- [ ] **Omohyoid muscle**: Two-bellied strap muscle from the scapula to the hyoid, crossing the side of the neck. Pulls the hyoid down. Nursing: Crosses over the internal jugular vein; a landmark in neck surgery.
- [ ] **Scalenus anterior** (covers: Scalenus anterior muscle): Neck muscle from the cervical vertebrae to the first rib; the phrenic nerve lies on it. Raises the first rib in breathing and bends the neck. Nursing: Scalene use in breathing is accessory muscle use. The brachial plexus and subclavian artery pass between it and scalenus medius (thoracic outlet).
- [ ] **Scalenus medius** (covers: Scalenus medius muscle): Largest scalene, from the cervical vertebrae to the first rib. Raises the first rib and bends the neck to the side. Nursing: Tight scalenes can compress the brachial plexus, causing arm tingling (thoracic outlet syndrome).
- [ ] **Scalenus posterior** (covers: Scalenus posterior muscle): Smallest scalene, to the second rib. Raises the second rib in forced breathing. Nursing: Visible tensing of neck muscles on inspiration is accessory muscle use: count the RR and check SpO2.
- [ ] **Longus colli muscle**: Deep muscle along the front of the cervical spine. Bends the neck forward and steadies it. Nursing: Strained in whiplash injuries; pain on swallowing can follow.
- [ ] **Longus capitis muscle**: Deep muscle in front of the upper cervical spine to the skull base. Bends the head forward. Nursing: Part of the deep neck flexors strengthened in neck pain rehabilitation.
- [ ] **Rectus capitis anterior** (covers: Rectus anterior capitis muscle): Small muscle from the atlas to the skull base in front. Nods the head forward. Nursing: One of the small muscles stabilising the head on the spine.
- [ ] **Rectus capitis lateralis** (covers: Rectus lateralis capitis muscle): Small muscle from the atlas to the occipital bone at the side. Tilts the head to the side. Nursing: Part of the upper neck support; injured in neck trauma.
- [ ] **Rectus capitis posterior** (covers: Rectus posterior major capitis muscle; Rectus posterior minor capitis muscle): Small muscles at the back of the upper neck, from C1 and C2 to the skull. Extend and turn the head. Nursing: Tension here causes headache at the base of the skull (cervicogenic headache).
- [ ] **Obliquus capitis** (covers: Obliquus superior capitis muscle; Obliquus inferior capitis muscle): Small suboccipital muscles between the atlas, the axis and the skull. Turn and extend the head. Nursing: The suboccipital area is a pressure point in bedridden patients; reposition the head.
- [ ] **Splenius** (covers: Splenius capitis muscle; Splenius colli muscle): Broad strap muscles at the back of the neck. Extend the head and neck and turn the face to the same side. Nursing: Strained in neck sprains; good posture and heat help neck pain.
- [ ] **Levator scapulae**: Muscle from the upper cervical vertebrae to the top corner of the scapula. Raises the scapula (shrugging) and bends the neck. Nursing: A common source of neck and shoulder stiffness; teach nurses safe posture and lifting to avoid strain.
- [ ] **Trapezius** (covers: Descending part of trapezius muscle; Transverse part of trapezius muscle; Ascending part of trapezius muscle): Large diamond-shaped muscle of the upper back and neck: upper (descending), middle (transverse) and lower (ascending) parts. Moves and steadies the scapula: shrugs, braces back and rotates it so the arm can rise overhead. Nursing: Ask the patient to shrug against resistance to test the accessory nerve (CN XI).
- [ ] **Rhomboids** (covers: Rhomboid major muscle; Rhomboid minor muscle): Muscles from the upper thoracic spine to the inner edge of the scapula. Pull the scapulae together and back. Nursing: Weak rhomboids and rounded shoulders come from long hours bent over; posture affects breathing depth.
- [ ] **Latissimus dorsi muscle**: Broad flat muscle of the lower and middle back, to the humerus. Pulls the arm down and back and turns it inward; used in pushing up from a chair and crutch walking. Nursing: Patients on crutches and in wheelchairs depend on it; strengthen it before crutch training.
- [ ] **Serratus anterior muscle**: Muscle on the side of the chest with saw-tooth slips from the upper ribs to the scapula. Holds the scapula against the chest and rotates it to raise the arm. Nursing: Damage to the long thoracic nerve (for example in breast or axillary surgery) causes a winged scapula.
- [ ] **Serratus posterior** (covers: Serratus posterior superior muscle; Serratus posterior inferior muscle): Thin muscles over the upper and lower back ribs. Help raise (superior) or lower (inferior) the ribs in breathing. Nursing: Minor breathing muscles; back pain can limit deep breathing after injury.
- [ ] **Pectoralis major** (covers: (Abdominal part of pectoralis major muscle); Clavicular head of pectoralis major muscle; Sternocostal head of pectoralis major muscle): Large fan-shaped chest muscle from the clavicle, sternum, ribs and abdominal sheath to the humerus. Pulls the arm across the chest, turns it inward and helps lift the chest in forced breathing. Nursing: Lies over the chest where ECG leads and stethoscope go. After a mastectomy it is protected from heavy lifting while healing.
- [ ] **Pectoralis minor muscle**: Thin triangular muscle under the pectoralis major, from the ribs to the coracoid process. Pulls the scapula forward and down; lifts the ribs in forced breathing. Nursing: Leaning forward with arms braced (tripod position) lets the pectoral muscles help breathing in COPD.
- [ ] **Pectoral fascia**: Fascia covering the pectoralis major. Encloses the chest muscle and joins the fascia of the breast. Nursing: Breast cancer that is fixed to this fascia does not move when the patient tightens the chest muscle, a finding in breast examination.
- [ ] **Clavipectoral fascia**: Sheet of fascia between the clavicle and the pectoralis minor. Encloses the subclavius and pectoralis minor; vessels and nerves pass through it. Nursing: The cephalic vein passes through it to the axillary vein, relevant to pacemaker and port insertion.
- [ ] **Subclavius muscle**: Small muscle under the clavicle. Steadies the clavicle and cushions the vessels below it. Nursing: Protects the subclavian vessels when the clavicle breaks.
- [ ] **External intercostal muscles**: Muscles between the ribs, fibres running down and forward. Raise the ribs to expand the chest in inspiration. Nursing: Intercostal retractions (skin drawn in between the ribs) show increased work of breathing, especially in children.
- [ ] **Internal intercostal muscles**: Muscles between the ribs, under the external intercostals, fibres at right angles to them. Pull the ribs down in forced expiration. Nursing: Chest drains and thoracentesis needles go over the top of a rib to avoid the vessels and nerve under each rib.
- [ ] **Innermost intercostal muscles**: Deepest layer of intercostal muscle, separated from the internal layer by the intercostal nerve and vessels. Assist the internal intercostals in expiration. Nursing: An intercostal nerve block numbs the area under the rib for rib fractures and chest drains.
- [ ] **Transversus thoracis muscle**: Thin muscle on the inside of the front chest wall. Pulls the ribs down in expiration. Nursing: Lies behind the sternum near the internal thoracic arteries used in bypass grafting.
- [ ] **Levatores costarum** (covers: Levatores breves costarum; Levatores longi costarum): Small muscles from the transverse processes of the vertebrae to the ribs below. Raise the ribs and help bend the spine. Nursing: Minor breathing muscles; they act in deep inspiration.
- [ ] **Diaphragmatic fascia**: Fascia covering the abdominal surface of the diaphragm. Joins the diaphragm to the transversalis fascia of the abdominal wall. Nursing: Irritation under the diaphragm (blood, pus) is felt as pain at the shoulder tip, referred through the phrenic nerve.
- [ ] **Rectus abdominis muscle**: Long strap muscle down the front of the abdomen, divided by tendinous lines (the six-pack). Bends the trunk forward and raises pressure in the abdomen for coughing, vomiting and pushing in labour. Nursing: Diastasis recti, separation of the two halves, is common after pregnancy. Splint the abdomen with a pillow when coughing after abdominal surgery.
- [ ] **Pyramidalis muscle**: Small triangular muscle at the bottom of the rectus abdominis, above the pubis. Tenses the linea alba. Nursing: Sometimes absent; seen in caesarean section incisions.
- [ ] **Linea alba**: Band of tendon down the midline of the abdomen from the xiphoid to the pubis. Joins the abdominal muscles of the two sides. Nursing: A midline incision goes through it. Umbilical and epigastric hernias form through weak spots in it.
- [ ] **External abdominal oblique muscle**: Outermost flat abdominal muscle, fibres running down and forward. Bends and twists the trunk and compresses the abdomen. Nursing: Its lower edge forms the inguinal ligament; hernias come through the inguinal canal in its aponeurosis.
- [ ] **Internal abdominal oblique muscle**: Middle flat abdominal muscle, fibres at right angles to the external oblique. Twists the trunk and supports the abdominal wall. Nursing: Strong abdominal muscles support the spine; teach log-rolling to get out of bed after abdominal surgery to reduce strain.
- [ ] **Transversus abdominis muscle**: Deepest flat abdominal muscle with horizontal fibres, like a corset. Compresses the abdomen and steadies the lower back. Nursing: Block of the nerves in the plane above it (TAP block) gives pain relief after abdominal surgery and caesarean section.
- [ ] **Investing abdominal fascia**: Thin fascia covering the outer surface of the abdominal muscles. Encloses the external oblique muscle. Nursing: Layers are closed one by one after open surgery; wound dehiscence opens these layers and needs a sterile moist dressing and urgent review.
- [ ] **Transversalis fascia**: Fascia lining the inside of the abdominal wall muscles. Forms the inner layer of the abdominal wall. Nursing: The deep inguinal ring is an opening in it; indirect inguinal hernias pass through it.
- [ ] **Inguinal ligament**: Band from the anterior superior iliac spine to the pubic tubercle, the lower edge of the external oblique. Forms the floor of the inguinal canal and the boundary between the abdomen and thigh. Nursing: The femoral pulse is felt just below its midpoint; femoral lines and arterial punctures use this landmark (NAVEL from lateral to medial).
- [ ] **Quadratus lumborum muscle**: Square muscle of the back wall of the abdomen, from the iliac crest to the 12th rib. Bends the trunk sideways and steadies the 12th rib in breathing. Nursing: A common cause of low back pain; its nerve block is used after abdominal surgery.
- [ ] **Psoas major**: Long muscle from the lumbar vertebrae to the femur, joining the iliacus as the iliopsoas. Flexes the hip and bends the trunk forward. Nursing: Psoas sign: pain on extending the right hip suggests appendicitis next to the muscle. A psoas abscess can follow spinal TB.
- [ ] **Iliacus muscle**: Fan-shaped muscle filling the inner surface of the ilium. Flexes the hip with the psoas. Nursing: Bleeding into it in patients on anticoagulants can compress the femoral nerve and weaken the thigh.
- [ ] **Iliopsoas fascia**: Fascia covering the iliacus and psoas. Encloses the iliopsoas down into the thigh. Nursing: Pus from a spinal infection can track down inside it to the groin.
- [ ] **Iliopectineal arch**: Thickened band of the iliopsoas fascia between the inguinal ligament and the hip bone. Separates the muscle compartment (iliopsoas, femoral nerve) from the vessel compartment (femoral artery and vein). Nursing: Explains the order at the groin: femoral nerve outside, then artery, then vein.
- [ ] **Thoracolumbar fascia** (covers: Anterior layer of thoracolumbar fascia; Middle layer of thoracolumbar fascia; Posterior layer of thoracolumbar fascia): Strong layered fascia of the lower back enclosing the deep back muscles. Links the back, abdominal and gluteal muscles to support the spine during lifting. Nursing: Strained in lifting injuries; use good body mechanics: feet apart, knees bent, load close to the body.
- [ ] **Iliocostalis (erector spinae)** (covers: Iliocostalis lumborum muscle; Iliocostalis thoracis muscle; Iliocostalis colli muscle): Outer column of the erector spinae, along the ribs from the pelvis to the neck. Straightens and bends the spine sideways. Nursing: Erector spinae spasm is a common cause of back pain; the erector spinae plane block is used for rib fractures.
- [ ] **Longissimus (erector spinae)** (covers: Longissimus thoracis muscle; Longissimus colli muscle; Longissimus capitis muscle): Middle and longest column of the erector spinae, from the pelvis up to the skull. Straightens the spine and holds an upright posture. Nursing: Weak back extensors add to stooped posture in older adults; exercise and good posture lower fall risk.
- [ ] **Spinalis (erector spinae)** (covers: Spinalis thoracis muscle; Spinalis colli muscle; Spinalis capitis muscle): Inner column of the erector spinae, beside the spinous processes. Straightens the spine. Nursing: Part of the back muscles that guard the spine after injury with spasm.
- [ ] **Semispinalis** (covers: Semispinalis thoracis muscle; Semispinalis colli muscle): Deep back muscle spanning several vertebrae in the thoracic spine and neck. Extends and turns the spine. Nursing: Part of the deep muscles stabilising the spine; neck posture affects them.
- [ ] **Multifidus** (covers: Multifidus lumborum muscle; Multifidus thoracis muscle; Multifidus colli muscle): Short deep muscles filling the groove beside the spinous processes. Steady each vertebra during movement. Nursing: Wasting of multifidus is linked to chronic low back pain; core exercises help.
- [ ] **Rotatores**: Small deepest back muscles between neighbouring vertebrae. Steady and slightly rotate the spine. Nursing: Part of the deep stabilisers of the spine.
- [ ] **Interspinales** (covers: Interspinales colli muscles; Interspinales thoracis muscles; Interspinales lumborum muscles): Short muscles between neighbouring spinous processes. Help extend the spine. Nursing: Lie in the midline where a lumbar puncture needle passes between the spinous processes.
- [ ] **Intertransversarii** (covers: Dorsal parts of lateral intertransversarii lumborum muscles; Ventral parts of lateral intertransversarii lumborum muscles): Small muscles between the transverse processes of the lumbar vertebrae. Bend the spine to the side and steady it. Nursing: Part of the small postural muscles of the lower back.
- [ ] **Deltoid** (covers: Clavicular part of deltoid muscle; Acromial part of deltoid muscle; Scapular spinal part of deltoid muscle): Thick triangular muscle capping the shoulder, with front (clavicular), middle (acromial) and back (spinal) parts. Raises the arm forward, sideways and backward. Nursing: IM injection site for up to about 1 mL (vaccines): inject in the thickest part, 2 to 3 finger-breadths below the acromion, to avoid the axillary and radial nerves.
- [ ] **Deltoid fascia**: Fascia covering the deltoid. Encloses the deltoid and joins the fascia of the arm. Nursing: Lies just under the skin over the injection site; the needle goes through it into the muscle.
- [ ] **Supraspinatus muscle**: Rotator cuff muscle above the spine of the scapula. Starts raising the arm sideways and holds the humeral head in the socket. Nursing: The most commonly torn rotator cuff tendon. Never pull a patient up by the arms: it injures the rotator cuff.
- [ ] **Infraspinatus muscle**: Rotator cuff muscle below the spine of the scapula. Turns the arm outward and steadies the shoulder. Nursing: Part of the rotator cuff checked in shoulder pain; a hemiplegic shoulder needs support to prevent pain.
- [ ] **Teres minor muscle**: Small rotator cuff muscle along the outer edge of the scapula. Turns the arm outward. Nursing: Supplied by the axillary nerve, which can be injured in shoulder dislocation.
- [ ] **Subscapularis muscle**: Rotator cuff muscle on the front surface of the scapula. Turns the arm inward and holds the humeral head in place. Nursing: Helps prevent the shoulder dislocating forward.
- [ ] **Teres major muscle**: Thick muscle from the lower scapula to the humerus. Pulls the arm down and turns it inward. Nursing: Forms the lower edge of the armpit in the shoulder.
- [ ] **Coracobrachialis muscle**: Muscle from the coracoid process to the middle of the humerus. Flexes and pulls the arm toward the body. Nursing: The musculocutaneous nerve passes through it.
- [ ] **Biceps brachii** (covers: Long head of biceps brachii; Short head of biceps brachii): Two-headed muscle of the front of the upper arm. Bends the elbow and turns the palm up. Nursing: Tap its tendon at the elbow to test the biceps reflex (C5 to C6). The BP cuff bladder is centred over the brachial artery beside it.
- [ ] **Brachialis muscle**: Muscle under the biceps in front of the elbow. The main elbow flexor. Nursing: Lies over the elbow joint; the brachial artery and median nerve are close by in the antecubital fossa used for blood draws.
- [ ] **Triceps brachii** (covers: Long head of triceps brachii; Lateral head of triceps brachii; Medial head of triceps brachii): Three-headed muscle on the back of the upper arm. Straightens the elbow; used to push up from a bed or chair and to walk with crutches. Nursing: Tap its tendon above the elbow to test the triceps reflex (C7). Skinfold thickness over it estimates body fat.
- [ ] **Anconeus muscle**: Small muscle at the back of the elbow. Helps straighten the elbow and steadies it. Nursing: Lies over the back of the elbow, a pressure point in patients resting on their elbows.
- [ ] **Brachial fascia**: Fascia surrounding the muscles of the upper arm. Divides the arm into front and back compartments with the intermuscular septa. Nursing: Swelling inside these compartments after injury can cause compartment syndrome.
- [ ] **Intermuscular septum of the arm** (covers: Lateral intermuscular septum of arm; Medial intermuscular septum of arm): Sheets of fascia from the brachial fascia to the humerus. Separate the flexor and extensor compartments of the arm. Nursing: The radial nerve passes through the lateral septum: fractures of the humerus shaft can injure it (wrist drop).
- [ ] **Brachioradialis muscle**: Muscle along the thumb side of the forearm. Bends the elbow, especially with the thumb up. Nursing: Tapping its tendon above the wrist tests the brachioradialis reflex (C6).
- [ ] **Pronator teres** (covers: Superficial head of pronator teres; Deep head of pronator teres): Muscle crossing the front of the upper forearm; the median nerve passes between its two heads. Turns the palm down. Nursing: Can compress the median nerve, causing forearm pain and numbness in the thumb side of the hand.
- [ ] **Pronator quadratus**: Square muscle across the lower front of the forearm. Turns the palm down. Nursing: Lies deep near the wrist where radial arterial lines are placed.
- [ ] **Supinator**: Muscle wrapping the upper radius. Turns the palm up. Nursing: The deep branch of the radial nerve passes through it and can be trapped there.
- [ ] **Flexor carpi radialis**: Forearm muscle to the base of the second metacarpal. Bends the wrist and tilts it toward the thumb. Nursing: Its tendon is a landmark at the wrist: the radial artery lies just on the thumb side of it.
- [ ] **Palmaris longus muscle**: Small forearm muscle with a long tendon to the palmar aponeurosis; absent in some people. Tightens the palm and helps bend the wrist. Nursing: Its tendon is a landmark: the median nerve lies just under it at the wrist.
- [ ] **Flexor carpi ulnaris** (covers: Humeral head of flexor carpi ulnaris; Ulnar head of flexor carpi ulnaris): Forearm muscle on the little-finger side, to the pisiform. Bends the wrist and tilts it toward the little finger. Nursing: The ulnar nerve enters the forearm between its two heads, a site of ulnar nerve compression.
- [ ] **Flexor digitorum superficialis** (covers: Humero-ulnar head of flexor digitorum superficialis; Radial head of flexor digitorum superficialis): Forearm muscle with tendons to the middle phalanges of the four fingers. Bends the fingers at the middle joints. Nursing: Cut flexor tendons from glass or knife injuries to the palm need a check of each finger's bending.
- [ ] **Flexor digitorum profundus**: Deep forearm muscle with tendons to the fingertips. Bends the fingertips; the only muscle that does. Nursing: Grip strength depends on it; test grips in neurological assessment.
- [ ] **Flexor pollicis longus**: Deep forearm muscle with a tendon to the tip of the thumb. Bends the tip of the thumb. Nursing: Needed for the pinch grip, part of hand function after injury or stroke.
- [ ] **Subcutaneous prepatellar bursa** (covers: Subcutaneous prepatellar bursa; Subfacial prepatellar bursa; Subtendinous prepatellar bursa; Subcutaneous infrapatellar bursa; Subcutaneous bursa of tuberosity of tibia; Subcutaneous acromial bursa; Subcutaneous bursa of lateral malleolus; Subcutaneous bursa of medial malleolus; Subcutaneous calcaneal bursa; Subcutaneous trochanteric bursa): Small sac of fluid between the skin (or fascia) and a bony prominence. Lets the skin glide over the bone without friction. Nursing: These bony points are where pressure injuries form and where bursitis follows repeated kneeling or leaning: check them when repositioning, and pad them in prolonged positioning.
- [ ] **Subtendinous bursa of iliacus muscle** (covers: Subtendinous bursa of iliacus muscle; Subtendinous bursa of infraspinatus muscle; Subtendinous bursa of obturator internus; Subtendinous bursa of sartorius muscle; Subtendinous bursa of teres major muscle; Subtendinous bursa of tibialis anterior; Subtendinous bursa of trapezius muscle; Subtendinous bursa of triceps brachii muscle; Subtendinous calcaneal bursa; Inferior subtendinous bursa of biceps femoris muscle; Superior bursa of biceps femoris muscle; Lateral subtendinous bursa of gastrocnemius muscle; Medial subtendinous bursa of gastrocnemius muscle; Semimembranosus bursa; Sciatic bursa of gluteus maximus muscle; Sciatic bursa of obturator internus; Bursa of piriformis muscle; Intermuscular gluteal bursae; Trochanteric bursa of gluteus maximus muscle; Trochanteric bursa of gluteus medius muscle; Trochanteric bursa of gluteus minimus muscle; Coracobrachial bursa; Bicipitoradial bursa; Deep infrapatellar bursa; (Iliopectineal bursa)): Small sac of synovial fluid under a tendon where it passes over bone or another tendon. Reduces friction so the tendon can slide during movement. Nursing: Overuse or injury inflames a bursa (bursitis): local pain, swelling and warmth. Treat with rest, ice and anti-inflammatories as ordered; a hot, red bursa with fever may be infected.
- [ ] **Subacromial bursa** (covers: Subacromial bursa; Subdeltoid bursa): Large bursa between the acromion, the deltoid and the rotator cuff. Lets the rotator cuff glide under the acromion when the arm is raised. Nursing: Inflamed in shoulder impingement: pain when raising the arm between 60 and 120 degrees. Support a weak arm on pillows to prevent shoulder pain after stroke.
- [ ] **Suprapatellar bursa**: Bursa above the patella under the quadriceps tendon, usually open to the knee joint. Lets the quadriceps tendon glide over the femur. Nursing: Fluid in the knee fills it first: swelling above the kneecap and the bulge sign show a knee effusion.
- [ ] **Pes anserine bursa** (covers: Anserine bursa): Bursa on the inner side of the upper tibia under the tendons of sartorius, gracilis and semitendinosus. Reduces friction where these three tendons join the tibia. Nursing: Anserine bursitis causes pain on the inner knee in older adults with knee osteoarthritis and obesity.
- [ ] **Synovial tendon sheath** (covers: Tendon sheath of extensor digitorum and extensor indicis; Tendon sheath of extensors carpi radialis; Tendon sheath - abd. pollicis longus - ext. pollicis brevis; Common flexor tendon sheath; Synovial sheaths of digits of hand; Tendon sheath of extensor digitorum longus; Tendon sheath of flexor digitorum longus; Tendon sheath of flexor hallucis longus; Tendon sheath of tibialis anterior; Tendon sheath of tibialis posterior muscle; Common tendon sheath of fibularis muscles; Plantar tendon sheath of fibularis longus muscle): Tube of synovial membrane around tendons where they pass under a retinaculum or along the fingers and toes. Lets the tendons slide smoothly through tight tunnels. Nursing: Inflammation causes tenosynovitis (for example De Quervain's at the base of the thumb). Infection of a finger sheath after a puncture wound spreads fast: a swollen, bent, painful finger needs urgent review.
- [ ] **Fibrous sheath of the finger** (covers: Cruciform part of fibrous sheath of digit of hand): Bands of tough tissue holding the flexor tendons against the finger bones. Stop the tendons from bowing away from the bone when the finger bends. Nursing: Thickening here causes trigger finger, a finger that catches when it bends.
- [ ] **Retinaculum of the wrist** (covers: Extensor retinaculum of wrist; Flexor retinaculum of wrist): Strong band across the back (extensor) or front (flexor) of the wrist. Holds the tendons in place; the flexor retinaculum is the roof of the carpal tunnel. Nursing: Swelling under the flexor retinaculum compresses the median nerve (carpal tunnel syndrome): numbness of the thumb, index and middle fingers, worse at night; common in pregnancy and with repetitive work.
- [ ] **Retinaculum of the ankle** (covers: Superior extensor retinaculum of ankle; Inferior extensor retinaculum of ankle; Flexor retinaculum of ankle; Superior fibular retinaculum; Inferior fibular retinaculum): Band of tough tissue across the ankle holding the tendons in place. Keeps the tendons close to the ankle bones as the foot moves. Nursing: The tibial nerve runs under the flexor retinaculum behind the inner ankle (tarsal tunnel), and the posterior tibial pulse is felt there.
- [ ] **Fascia of the forearm** (covers: Antebrachial fascia): Fascia surrounding the forearm muscles. Encloses the forearm compartments. Nursing: Forearm compartment syndrome after fractures or tight casts: severe pain on moving the fingers, tight swelling. Loosen dressings and report at once.
- [ ] **Dorsal fascia of hand**: Thin fascia on the back of the hand over the extensor tendons. Covers the extensor tendons. Nursing: The back of the hand swells first with IV infiltration: check the site and compare with the other hand.
- [ ] **Palmar aponeurosis**: Tough triangular sheet in the palm. Protects the tendons and nerves of the palm and anchors the skin for grip. Nursing: Thickening and contracture of it (Dupuytren's) bends the ring and little fingers; more common with diabetes.
- [ ] **Superficial transverse ligament** (covers: Superficial transverse metacarpal ligament; Superficial transverse metatarsal ligament): Band across the palm or sole at the bases of the fingers or toes. Supports the skin of the web spaces. Nursing: Part of the fibrous tissue of the hand and foot; pressure areas on the sole in diabetic foot checks.
- [ ] **Extensor carpi radialis** (covers: Extensor carpi radialis longus; Extensor carpi radialis brevis): Forearm muscles on the thumb side, to the second and third metacarpals. Straighten the wrist and tilt it toward the thumb. Nursing: Overuse at their common origin causes tennis elbow (lateral epicondylitis).
- [ ] **Extensor carpi ulnaris** (covers: Humeral head of extensor carpi ulnaris; Ulnar head of extensor carpi ulnaris): Forearm muscle on the little-finger side to the fifth metacarpal. Straightens the wrist and tilts it toward the little finger. Nursing: Supplied by the radial nerve: radial nerve palsy causes wrist drop; splint the wrist in a neutral position.
- [ ] **Extensor digitorum**: Forearm muscle with tendons to the backs of the four fingers. Straightens the fingers and wrist. Nursing: Its tendons on the back of the hand are easily cut; check that each finger straightens after a hand wound.
- [ ] **Extensor digiti minimi**: Slender forearm muscle to the little finger. Straightens the little finger. Nursing: Part of the hand extensor test in radial nerve assessment.
- [ ] **Extensor indicis**: Deep forearm muscle to the index finger. Straightens the index finger, as in pointing. Nursing: Its tendon can be used to repair a ruptured thumb tendon.
- [ ] **Abductor pollicis longus**: Deep forearm muscle to the base of the thumb. Moves the thumb away from the palm and helps the wrist. Nursing: Shares a sheath with extensor pollicis brevis: De Quervain's tenosynovitis causes pain at the base of the thumb, common in new mothers lifting babies.
- [ ] **Extensor pollicis brevis**: Deep forearm muscle to the thumb's first phalanx. Straightens the base of the thumb. Nursing: Forms the front border of the anatomical snuffbox where scaphoid tenderness is checked.
- [ ] **Extensor pollicis longus**: Deep forearm muscle to the tip of the thumb. Straightens the thumb tip and pulls the thumb back. Nursing: Its tendon can rupture weeks after a distal radius fracture; report loss of thumb extension.
- [ ] **Abductor pollicis brevis**: Short muscle of the thenar eminence at the base of the thumb. Moves the thumb away from the palm. Nursing: Wasting of the thenar eminence is a late sign of carpal tunnel syndrome (median nerve).
- [ ] **Flexor pollicis brevis** (covers: Superficial head of flexor pollicis brevis; Deep head of flexor pollicis brevis): Short thenar muscle at the base of the thumb. Bends the thumb at its base. Nursing: Part of the thenar muscles needed for pinching and holding a pen or spoon.
- [ ] **Opponens pollicis muscle**: Deep thenar muscle to the first metacarpal. Brings the thumb across the palm to touch the fingertips (opposition). Nursing: Test median nerve function by asking the patient to touch thumb to little finger.
- [ ] **Adductor pollicis** (covers: Oblique head of adductor pollicis; Transverse head of adductor pollicis): Fan-shaped muscle deep in the palm to the thumb. Pulls the thumb toward the palm for a key grip. Nursing: Supplied by the ulnar nerve: Froment's sign (bending the thumb tip to hold paper) shows ulnar nerve weakness.
- [ ] **Abductor digiti minimi (hand)** (covers: Abductor digiti minimi of hand): Muscle of the hypothenar eminence on the little-finger side of the palm. Moves the little finger away from the others. Nursing: Hypothenar wasting suggests ulnar nerve damage.
- [ ] **Flexor digiti minimi brevis (hand)** (covers: Flexor digiti minimi of hand): Hypothenar muscle to the little finger. Bends the little finger at its base. Nursing: Part of the grip of the little-finger side of the hand.
- [ ] **Opponens digiti minimi (hand)** (covers: Opponens digiti minimi muscle of hand): Deep hypothenar muscle to the fifth metacarpal. Brings the little finger toward the thumb and cups the palm. Nursing: Needed to cup the hand; ulnar nerve palsy weakens it.
- [ ] **Lumbricals (hand)** (covers: Lumbrical muscles of hand): Four small worm-like muscles arising from the flexor tendons in the palm. Bend the knuckles while straightening the finger joints. Nursing: Loss of the lumbricals gives the claw hand of ulnar nerve injury.
- [ ] **Interossei (hand)** (covers: Dorsal interossei muscles of hand; Palmar interossei muscles): Small muscles between the metacarpals. Spread (dorsal) and close (palmar) the fingers. Nursing: Ask the patient to spread the fingers against resistance to test the ulnar nerve. Wasting shows as hollows between the metacarpals in older or malnourished patients.
- [ ] **External anal sphincter**: Ring of skeletal muscle around the anal canal. Keeps the anus closed under voluntary control. Nursing: Torn in severe perineal tears during birth (third and fourth degree): faecal incontinence follows if not repaired. Anal tone is tested in suspected spinal cord injury.
- [ ] **Levator ani** (covers: Pubococcygeus muscle; Pubo-analis muscle; Iliococcygeus muscle): Main muscle sheet of the pelvic floor, from the pubis and pelvic walls to the coccyx. Supports the pelvic organs and helps control urine and stool. Nursing: Kegel exercises strengthen it to prevent and treat stress incontinence and prolapse, especially after childbirth.
- [ ] **Tendinous arch of levator ani**: Thickened band of the obturator fascia from which the levator ani arises. Anchors the pelvic floor to the side wall of the pelvis. Nursing: Detachment during childbirth weakens pelvic floor support.
- [ ] **Coccygeus muscle**: Triangular muscle from the ischial spine to the coccyx, behind the levator ani. Completes the back of the pelvic floor and supports the coccyx. Nursing: Part of the pelvic floor; pain here causes coccydynia.
- [ ] **Piriformis muscle**: Muscle from the front of the sacrum to the greater trochanter, deep in the buttock. Turns the thigh outward. Nursing: The sciatic nerve passes below it (or through it in some people): piriformis spasm can cause sciatica. The dorsogluteal injection site is avoided because of the sciatic nerve.
- [ ] **Piriformis fascia**: Fascia covering the piriformis inside the pelvis. Encloses the piriformis. Nursing: The sacral plexus lies on it.
- [ ] **Gluteus maximus muscle**: Largest muscle of the body, forming the bulk of the buttock. Straightens the hip for standing up, climbing and running. Nursing: The dorsogluteal site over it is no longer preferred because of the sciatic nerve; use the ventrogluteal site. The buttocks are major pressure injury sites.
- [ ] **Gluteus medius muscle**: Fan-shaped muscle on the outer side of the hip under the gluteus maximus. Moves the thigh outward and keeps the pelvis level when standing on one leg. Nursing: The ventrogluteal injection site is in this muscle: heel of the hand on the greater trochanter, index finger on the anterior superior iliac spine, inject in the V. Weakness causes the Trendelenburg gait.
- [ ] **Gluteus minimus muscle**: Deepest gluteal muscle. Moves the thigh outward and turns it inward. Nursing: Lies under the ventrogluteal site; deep IM injections reach the gluteal muscles away from major nerves.
- [ ] **Tensor fasciae latae**: Muscle at the front of the hip inside the fascia lata. Tightens the iliotibial tract and helps flex and abduct the hip. Nursing: Its front edge is part of the ventrogluteal landmark.
- [ ] **Fascia lata and iliotibial tract** (covers: Fascia lata; Iliotibial tract): Deep fascia of the thigh, thickened on the outer side into the iliotibial band. Encloses the thigh muscles and steadies the knee from the outside. Nursing: Iliotibial band friction causes outer knee pain in runners. Thigh compartment syndrome after crush injury needs urgent release.
- [ ] **Intermuscular septum** (covers: Lateral femoral intermuscular septum; Medial femoral intermuscular septum; Anterior intermuscular septum of leg; Posterior intermuscular septum of leg; Transverse intermuscular septum of leg): Sheet of fascia between groups of muscles, attached to the bone. Divides the limb into closed compartments. Nursing: Because compartments cannot stretch, bleeding or swelling inside raises pressure (compartment syndrome): watch for pain out of proportion, pain on passive stretch, pallor and paraesthesia after fractures.
- [ ] **Fascia of the leg** (covers: Crural fascia): Deep fascia surrounding the muscles of the lower leg. Encloses the four compartments of the leg and helps the calf pump push blood back to the heart. Nursing: Tight fascia makes the leg prone to compartment syndrome after tibial fractures. Compression stockings work with it to prevent venous stasis.
- [ ] **Popliteal fascia**: Fascia roofing the popliteal fossa behind the knee. Covers the vessels and nerves behind the knee. Nursing: The popliteal pulse is felt deep behind the knee with the knee slightly bent. Avoid pillows that press here in bedridden patients (DVT risk).
- [ ] **Rectus femoris muscle**: Front quadriceps muscle that crosses both the hip and the knee. Straightens the knee and flexes the hip. Nursing: Alternative IM injection site in the middle third of the front thigh.
- [ ] **Vastus lateralis muscle**: Largest quadriceps muscle, on the outer thigh. Straightens the knee. Nursing: Preferred IM site for infants: middle third of the outer front thigh. Wasting of the quadriceps follows bed rest; quadriceps setting exercises prevent it.
- [ ] **Vastus medialis muscle**: Quadriceps muscle on the inner thigh above the knee. Straightens the knee and steadies the patella. Nursing: Weakens quickly after knee surgery; quadriceps exercises restore it.
- [ ] **Vastus intermedius muscle**: Deep quadriceps muscle on the front of the femur. Straightens the knee. Nursing: Part of the quadriceps tested in the knee-jerk reflex (femoral nerve, L2 to L4).
- [ ] **Patellar retinaculum** (covers: Lateral patellar retinaculum; Medial patellar retinaculum): Fibrous bands from the quadriceps to the sides of the patella and tibia. Hold the patella in its groove. Nursing: Torn when the kneecap dislocates sideways.
- [ ] **Sartorius muscle**: Longest muscle in the body, running diagonally across the front of the thigh. Flexes, abducts and turns the hip outward and bends the knee (sitting cross-legged). Nursing: Forms the outer edge of the femoral triangle, where the femoral pulse is felt.
- [ ] **Pectineus muscle**: Flat muscle at the top of the inner thigh. Flexes and adducts the hip. Nursing: Forms part of the floor of the femoral triangle under the femoral vessels.
- [ ] **Adductor muscles** (covers: Adductor longus; Adductor brevis; Adductor magnus; (Adductor minimus)): Muscles of the inner thigh from the pubis and ischium to the femur. Pull the thighs together and help stabilise the pelvis. Nursing: Hip precautions after hip replacement include avoiding crossing the legs (adduction); keep an abduction pillow between the legs.
- [ ] **Gracilis muscle**: Long thin muscle on the inner side of the thigh. Pulls the thigh in and bends the knee. Nursing: Its tendon joins the pes anserinus on the inner knee; used in tendon and reconstructive grafts.
- [ ] **Obturator muscles** (covers: Obturator externus; Obturator internus): Muscles covering the obturator foramen of the pelvis, on its outer and inner surfaces. Turn the thigh outward. Nursing: Obturator sign: pain on turning the flexed right hip inward suggests a pelvic appendix.
- [ ] **Gemelli** (covers: Superior gemellus muscle; Inferior gemellus muscle): Two small muscles above and below the obturator internus tendon. Turn the thigh outward. Nursing: Part of the short external rotators cut in the posterior approach to hip replacement, which is why hip flexion and internal rotation are limited afterwards.
- [ ] **Quadratus femoris muscle**: Flat square muscle at the back of the hip. Turns the thigh outward. Nursing: Short external rotator of the hip, near the sciatic nerve.
- [ ] **Biceps femoris (hamstring)** (covers: Long head of biceps femoris; Short head of biceps femoris): Outer hamstring at the back of the thigh, to the head of the fibula. Bends the knee and straightens the hip. Nursing: Hamstring strains happen in sprinting. Tight hamstrings limit straight-leg raising; pain on raising may be sciatica.
- [ ] **Semitendinosus muscle**: Inner hamstring with a long tendon to the inner tibia. Bends the knee and straightens the hip. Nursing: Its tendon is used as a graft for anterior cruciate ligament repair.
- [ ] **Semimembranosus muscle**: Deep inner hamstring with a broad flat tendon. Bends the knee and straightens the hip. Nursing: A Baker's cyst behind the knee often comes from the bursa beside it; a ruptured cyst can mimic DVT.
- [ ] **Popliteus muscle**: Small muscle behind the knee. Unlocks the straight knee by turning the tibia inward. Nursing: Lies in the floor of the popliteal fossa near the popliteal artery.
- [ ] **Gastrocnemius** (covers: Medial head of gastrocnemius; Lateral head of gastrocnemius): Two-headed calf muscle forming the bulge of the calf. Points the foot and bends the knee; its pumping returns blood from the leg. Nursing: Calf pain, swelling and warmth may mean deep vein thrombosis. Ankle pumps and early walking keep the calf pump working after surgery.
- [ ] **Soleus muscle**: Broad flat calf muscle under the gastrocnemius. Points the foot and keeps the body from falling forward when standing. Nursing: Its veins are a common start point for DVT in immobile patients; prevent with movement, compression and anticoagulants as ordered.
- [ ] **Plantaris muscle**: Small calf muscle with a very long thin tendon. Weakly helps point the foot. Nursing: Its tendon is sometimes used for grafts; a sudden calf pain during sport may be a plantaris rupture.
- [ ] **Achilles (calcaneal) tendon** (covers: Calcaneal tendon): Strongest tendon of the body, joining the calf muscles to the heel. Points the foot for walking, running and jumping. Nursing: Tap it to test the ankle reflex (S1). A rupture causes a gap and the calf squeeze (Thompson) test fails. Some antibiotics (fluoroquinolones) raise the risk of rupture.
- [ ] **Tibialis anterior muscle**: Muscle along the outer side of the shin. Lifts the foot (dorsiflexion) and turns the sole inward. Nursing: Weakness gives foot drop: check after knee surgery and with tight casts (common fibular nerve). Pain in it after running is shin splints.
- [ ] **Extensor hallucis longus**: Muscle of the front of the leg to the big toe. Lifts the big toe and the foot. Nursing: Its tendon is a landmark for the dorsalis pedis pulse, just beside it on the top of the foot.
- [ ] **Extensor digitorum longus** (covers: Extensor digitorum longus; Tendon of extensor digitorum longus): Muscle on the front of the leg with tendons to the four lesser toes. Lifts the toes and the foot. Nursing: Part of the anterior compartment, the most common site of compartment syndrome in the leg.
- [ ] **Fibularis tertius muscle**: Small muscle from the lower fibula to the fifth metatarsal. Lifts the foot and turns the sole outward. Nursing: Part of the front compartment of the leg.
- [ ] **Fibularis longus muscle**: Muscle on the outer side of the leg whose tendon crosses under the sole. Points the foot and turns the sole outward; supports the arches. Nursing: Supplied by the superficial fibular nerve; the common fibular nerve can be compressed at the fibular neck by casts or side-lying.
- [ ] **Fibularis brevis muscle**: Muscle on the outer side of the leg to the base of the fifth metatarsal. Turns the sole outward and steadies the ankle. Nursing: An ankle sprain can pull off the bone where it attaches (fifth metatarsal base fracture).
- [ ] **Tibialis posterior muscle**: Deep calf muscle with a tendon behind the inner ankle. Points the foot, turns the sole inward and holds up the arch. Nursing: Dysfunction of its tendon causes adult flat foot.
- [ ] **Flexor digitorum longus**: Deep calf muscle with tendons to the tips of the four lesser toes. Bends the toes for push-off. Nursing: Runs behind the inner ankle with the posterior tibial artery, where its pulse is felt.
- [ ] **Flexor hallucis longus**: Deep calf muscle with a tendon to the tip of the big toe. Bends the big toe for push-off when walking. Nursing: Strong push-off matters for gait; weakness raises fall risk.
- [ ] **Short extensors of the toes** (covers: Extensor hallucis brevis; Extensor digitorum brevis): Small muscle bellies on the top of the foot. Help lift the toes. Nursing: The soft bulge on the outer top of the foot; swelling here can hide the dorsalis pedis pulse.
- [ ] **Abductor hallucis**: Muscle along the inner edge of the sole to the big toe. Moves the big toe away from the others and supports the arch. Nursing: Weakened in bunions (hallux valgus).
- [ ] **Flexor digitorum brevis**: Muscle in the middle of the sole to the lesser toes. Bends the toes. Nursing: Lies over the plantar arch; foot care in diabetes protects the sole.
- [ ] **Muscles of the little toe** (covers: Abductor digiti minimi of foot; (Opponens digiti minimi muscle of foot)): Muscles along the outer edge of the sole to the little toe. Move the little toe and support the outer arch. Nursing: The outer edge of the foot is a pressure point in side-lying and in tight shoes.
- [ ] **Flexor digiti minimi brevis (foot)** (covers: Flexor digiti minimi of foot): Small muscle under the fifth metatarsal. Bends the little toe. Nursing: Part of the sole examined in diabetic foot assessment.
- [ ] **Quadratus plantae muscle**: Square muscle in the sole joining the long toe flexor tendons. Straightens the pull of the long toe flexors. Nursing: Part of the layered sole muscles that cushion the foot.
- [ ] **Flexor hallucis brevis** (covers: Medial head of flexor hallucis brevis; Lateral head of flexor hallucis brevis): Short muscle under the first metatarsal, containing the sesamoid bones. Bends the big toe at its base. Nursing: Pressure under the big toe joint is a common ulcer site in diabetes.
- [ ] **Adductor hallucis** (covers: Oblique head of adductor hallucis; Transverse head of adductor hallucis): Deep muscle of the sole to the big toe. Pulls the big toe toward the others and supports the transverse arch. Nursing: Tightness adds to bunion deformity.
- [ ] **Lumbricals (foot)** (covers: Lumbrical muscles of foot): Four small muscles from the long flexor tendons to the toes. Bend the toes at the base while straightening them. Nursing: Weakness from neuropathy causes claw toes, which raise pressure points in diabetes.
- [ ] **Interossei (foot)** (covers: Dorsal interossei muscles of foot; Plantar interossei muscles): Small muscles between the metatarsals. Spread (dorsal) and close (plantar) the toes. Nursing: Wasting from diabetic neuropathy changes foot shape: inspect feet daily.
- [ ] **Plantar fascia** (covers: Plantar aponeurosis): Thick band of fibrous tissue along the sole from the heel to the toes. Supports the arch and acts as a spring when walking. Nursing: Plantar fasciitis causes sharp heel pain with the first steps in the morning.
- [ ] **Rectus muscles of the eye** (covers: Superior rectus muscle; Inferior rectus muscle; Medial rectus muscle; Lateral rectus muscle): Four straight muscles from the back of the orbit to the eyeball. Move the eye up, down, in and out. Nursing: Test the eye movements in the H pattern. The lateral rectus is supplied by CN VI and the others by CN III: a raised intracranial pressure often first affects CN VI (eye cannot turn out).
- [ ] **Superior oblique** (covers: Superior oblique muscle; Trochlea of superior oblique muscle): Eye muscle whose tendon runs through a pulley (trochlea) at the inner upper orbit. Turns the eye down and in. Nursing: Supplied by CN IV: weakness causes double vision on looking down, as when going downstairs.
- [ ] **Inferior oblique muscle**: Eye muscle from the floor of the orbit to the back of the eyeball. Turns the eye up and out. Nursing: Supplied by CN III; part of the extraocular movement test.
- [ ] **Common tendinous ring (annulus of Zinn)** (covers: Common tendinous ring): Ring of tendon at the back of the orbit from which the four rectus muscles arise. Anchors the rectus muscles around the optic nerve. Nursing: The optic nerve and nerves to the eye muscles pass through it; swelling here affects vision and eye movement.
- [ ] **Pharyngeal constrictors** (covers: Superior pharyngeal constrictor; Middle pharyngeal constrictor; Inferior pharyngeal constrictor): Overlapping curved muscles forming the back wall of the throat. Squeeze food down the pharynx in swallowing. Nursing: Weak after a stroke: food stays in the throat and can be aspirated. Check the swallow, sit the patient upright to eat and use thickened fluids as advised.
- [ ] **Palatopharyngeus muscle**: Muscle from the soft palate down the side wall of the throat. Raises the pharynx and narrows the path to the nose during swallowing. Nursing: Forms the back pillar of the tonsil; seen when assessing the throat.
- [ ] **Stylopharyngeus muscle**: Muscle from the styloid process into the side of the pharynx. Raises and widens the pharynx in swallowing. Nursing: The only muscle supplied by the glossopharyngeal nerve (CN IX), tested with the gag reflex.
- [ ] **Cricothyroid** (covers: Straight part of cricothyroid muscle; Oblique part of cricothyroid muscle): Muscle on the front of the larynx between the thyroid and cricoid cartilages. Tightens the vocal cords to raise the pitch of the voice. Nursing: Supplied by the external branch of the superior laryngeal nerve, which can be injured in thyroid surgery (weak, low voice).
- [ ] **Posterior crico-arytenoid muscle**: Muscle on the back of the cricoid. The only muscle that opens the vocal cords. Nursing: If the recurrent laryngeal nerves on both sides are injured (thyroid surgery), the cords cannot open: stridor and an airway emergency.
- [ ] **Muscles that close the glottis** (covers: Lateral crico-arytenoid muscle; Transverse arytenoid muscle; Ary-epiglottic part of oblique arytenoid muscle): Small laryngeal muscles between the arytenoid cartilages and the cricoid. Close the vocal cords and narrow the laryngeal opening to protect the airway when swallowing. Nursing: Weakness lets food and drink enter the airway; a wet, gurgly voice after swallowing suggests aspiration.
- [ ] **Thyro-arytenoid** (covers: External part of thyro-arytenoid muscle; Thyro-epiglottic part of thyro-arytenoid muscle): Muscle beside the vocal cord, from the thyroid cartilage to the arytenoid. Relaxes and shortens the vocal cords and narrows the laryngeal inlet. Nursing: Hoarseness after intubation or neck surgery is assessed and reported if it lasts.

### nervous (`wwwroot/data/anatomy/notes/nervous.json`)

Draft content

- [ ] **Olfactory nerve (I)**: First cranial nerve: fine fibres from the roof of the nose through the cribriform plate to the olfactory bulb. Carries the sense of smell to the brain. Nursing: Test each nostril with a familiar smell (coffee, soap). Loss follows head injury, viral infections and early Parkinson's; clear nasal leak after a head injury may be CSF.
- [ ] **Optic nerve (II)**: Second cranial nerve, from the retina to the optic chiasm. Carries vision from the eye. Nursing: Test visual acuity, fields and the pupil light reflex. Swelling of the optic disc (papilloedema) is a sign of raised intracranial pressure.
- [ ] **Optic chiasm**: X-shaped crossing of the optic nerves above the pituitary gland. Fibres from the nasal halves of each retina cross here so each side of the brain sees the opposite visual field. Nursing: A pituitary tumour pressing on it causes loss of both outer visual fields (bitemporal hemianopia).
- [ ] **Optic tract**: Visual pathway from the chiasm around the brainstem to the lateral geniculate body. Carries vision of the opposite visual field. Nursing: Damage causes loss of the same half of the visual field in both eyes (homonymous hemianopia), as after some strokes: approach and place items on the seeing side.
- [ ] **Oculomotor nerve (III)**: Third cranial nerve from the midbrain to most eye muscles, the upper eyelid lifter and the pupil. Moves the eye up, down and in, lifts the eyelid and constricts the pupil. Nursing: A dilated, non-reacting pupil on one side can mean brain herniation pressing on CN III: report at once during neuro checks.
- [ ] **Trochlear nerve (IV)**: Fourth cranial nerve, the thinnest, leaving the back of the midbrain. Supplies the superior oblique muscle (eye down and in). Nursing: Damage gives double vision when looking down, for example reading or going downstairs.
- [ ] **Trigeminal nerve (V)** (covers: Trigeminal nerve (V); Sensory root of trigeminal nerve; Motor root of trigeminal nerve): Fifth cranial nerve, the largest, with a large sensory root and a small motor root at the pons. Sensation of the face, eye, mouth and teeth; moves the chewing muscles. Nursing: Test light touch on the forehead, cheek and jaw and the corneal reflex; ask the patient to clench the teeth. Trigeminal neuralgia causes stabbing facial pain.
- [ ] **Ophthalmic nerve (V1)** (covers: Ophthalmic nerve): First division of the trigeminal nerve, through the orbit. Sensation of the forehead, upper eyelid, cornea and nose. Nursing: Carries the corneal reflex (blink when the cornea is touched). Shingles here can affect the eye: a rash on the tip of the nose warns of eye involvement.
- [ ] **Maxillary nerve (V2)** (covers: Maxillary nerve; Meningeal branch of maxillary nerve): Second division of the trigeminal nerve, through the upper jaw. Sensation of the cheek, upper lip, upper teeth, palate and nasal cavity. Nursing: Blocked for upper dental work; pain here can come from sinusitis.
- [ ] **Mandibular nerve (V3)** (covers: Anterior division of mandibular nerve; Posterior division of mandibular nerve): Third division of the trigeminal nerve, through the foramen ovale, dividing into a front motor and a back mainly sensory division. Moves the chewing muscles; sensation of the lower face, lower teeth and tongue. Nursing: Check jaw clench and lower-face sensation in cranial nerve assessment.
- [ ] **Inferior alveolar nerve**: Branch of the mandibular nerve running in a canal inside the lower jaw. Sensation of the lower teeth; ends as the mental nerve. Nursing: Blocked for lower dental work: the lip and tongue stay numb for hours, so warn about biting them and hot drinks.
- [ ] **Mental nerve**: End branch of the inferior alveolar nerve leaving through the mental foramen of the jaw. Sensation of the chin and lower lip. Nursing: Numb chin can follow jaw fractures or dental work.
- [ ] **Lingual nerve**: Branch of the mandibular nerve to the tongue, joined by the chorda tympani. General sensation of the front two-thirds of the tongue and floor of the mouth. Nursing: Can be injured in wisdom tooth removal: numb tongue.
- [ ] **Buccal nerve**: Sensory branch of the mandibular nerve to the cheek. Sensation of the cheek skin and lining. Nursing: Part of facial sensation testing; distinct from the facial nerve's buccal branch that moves the cheek.
- [ ] **Nerve to mylohyoid muscle**: Small motor branch of the inferior alveolar nerve. Supplies the mylohyoid and the front belly of the digastric (floor of the mouth). Nursing: Helps raise the floor of the mouth in swallowing.
- [ ] **Abducens nerve (VI)**: Sixth cranial nerve with a long path from the pons to the eye. Supplies the lateral rectus (moves the eye outward). Nursing: Because its path is long, raised intracranial pressure often affects it first: the eye cannot turn out and the patient sees double.
- [ ] **Facial nerve (VII)**: Seventh cranial nerve, through the ear and parotid gland to the face. Moves the muscles of facial expression; taste from the front of the tongue; tears and saliva. Nursing: Ask the patient to raise the brows, close the eyes tightly, smile and puff the cheeks. Bell's palsy weakens the whole side including the forehead; a stroke spares the forehead. Protect the eye that cannot close.
- [ ] **Chorda tympani**: Branch of the facial nerve crossing the middle ear to join the lingual nerve. Taste from the front two-thirds of the tongue and secretion of the submandibular and sublingual glands. Nursing: Can be damaged in ear surgery or infection: altered taste.
- [ ] **Vestibulocochlear nerve (VIII)**: Eighth cranial nerve from the inner ear to the brainstem, with a hearing and a balance part. Hearing and balance. Nursing: Test hearing with a whisper or Weber and Rinne tuning fork tests. Ototoxic drugs (gentamicin, high-dose furosemide) can damage hearing: monitor and report tinnitus.
- [ ] **Cochlear nerve**: Hearing part of the vestibulocochlear nerve. Carries sound signals from the cochlea to the brainstem. Nursing: Sensorineural hearing loss involves the cochlea or this nerve; a tumour (acoustic neuroma) causes one-sided hearing loss.
- [ ] **Vestibular nerve**: Balance part of the vestibulocochlear nerve. Carries signals about head position and movement. Nursing: Inflammation (vestibular neuritis) causes severe vertigo and vomiting: keep the patient safe from falls.
- [ ] **Glossopharyngeal nerve (IX)**: Ninth cranial nerve from the medulla to the tongue and throat. Taste and sensation from the back third of the tongue and the throat; the sensory side of the gag reflex; carotid sinus signals. Nursing: Test the gag reflex and swallow, especially after stroke, before giving anything by mouth.
- [ ] **Vagus nerve (X)**: Tenth cranial nerve, the longest, from the medulla through the neck, chest and abdomen. Parasympathetic supply to the heart, lungs and gut; moves the palate, throat and larynx. Nursing: Vagal stimulation (straining, suctioning, a full bladder) slows the heart: watch for bradycardia. Check that the uvula stays central on saying 'ah'.
- [ ] **Accessory nerve (XI)**: Eleventh cranial nerve to the neck and shoulder. Supplies the sternocleidomastoid and trapezius. Nursing: Test by shrugging the shoulders and turning the head against resistance. Can be injured in neck lymph node surgery.
- [ ] **Hypoglossal nerve (XII)**: Twelfth cranial nerve from the medulla to the tongue. Moves the tongue. Nursing: Ask the patient to stick out the tongue: it deviates toward the weak side. Needed for chewing, swallowing and speech.
- [ ] **Thalamus**: Paired oval mass of grey matter in the centre of the brain. Relay station for almost all sensation going to the cortex; also involved in alertness and movement. Nursing: A thalamic stroke causes loss of sensation on the opposite side and sometimes severe pain later.
- [ ] **Hypothalamus**: Small area below the thalamus, above the pituitary. Controls temperature, hunger, thirst, water balance, sleep and the pituitary hormones. Nursing: Damage causes fever without infection, diabetes insipidus (large volumes of dilute urine) or SIADH; monitor intake and output and sodium after brain injury.
- [ ] **Mamillary body**: Pair of small round bodies under the hypothalamus. Part of the memory circuit (Papez circuit). Nursing: Damaged in thiamine deficiency (Wernicke-Korsakoff) in alcohol use: give thiamine before glucose as ordered.
- [ ] **Habenula** (covers: Habenula; Stria medullaris thalami): Small structure at the back of the thalamus near the pineal gland, with the stria medullaris leading to it. Links the forebrain with the brainstem in reward and mood. Nursing: Studied in depression and addiction; no routine bedside test.
- [ ] **Lateral geniculate body**: Small swelling at the back of the thalamus. Relays vision from the optic tract to the visual cortex. Nursing: Part of the visual pathway; lesions cause visual field loss.
- [ ] **Medial geniculate body**: Small swelling at the back of the thalamus. Relays hearing to the auditory cortex. Nursing: Part of the hearing pathway.
- [ ] **Superior colliculus**: Upper pair of bumps on the back of the midbrain. Reflex turning of the eyes and head toward what is seen. Nursing: Part of the midbrain; pressure here from a pineal tumour affects upward gaze.
- [ ] **Inferior colliculus**: Lower pair of bumps on the back of the midbrain. Relay in the hearing pathway; startle to sound. Nursing: Part of the hearing pathway in the brainstem.
- [ ] **Cerebral peduncle** (covers: Base of peduncle; Interpeduncular fossa): Thick stalks on the front of the midbrain, with a hollow between them. Carry the motor fibres from the cortex down to the brainstem and spinal cord. Nursing: Squeezed against the tentorium in brain herniation: weakness, then abnormal posturing.
- [ ] **Red nucleus**: Reddish oval nucleus in the midbrain. Coordinates movement, mainly of the arms. Nursing: Brain injury above it can cause decorticate (flexor) posturing; damage below it causes decerebrate (extensor) posturing, a worse sign.
- [ ] **Olive**: Oval bulge on the side of the medulla. Relays signals to the cerebellum for coordination. Nursing: A landmark of the medulla, where the centres for breathing and heart rate lie.
- [ ] **Cerebral aqueduct** (covers: Aqueduct of midbrain): Narrow channel through the midbrain joining the third and fourth ventricles. Carries cerebrospinal fluid. Nursing: Narrowing (aqueductal stenosis) causes hydrocephalus in infants: measure head circumference and check the fontanelle.
- [ ] **Lateral ventricle**: Large C-shaped fluid-filled cavity in each cerebral hemisphere. Makes and holds cerebrospinal fluid. Nursing: An external ventricular drain is placed here to measure pressure and drain CSF: keep the drain at the level ordered and watch the colour and amount.
- [ ] **Third ventricle**: Narrow fluid-filled cavity between the two halves of the thalamus. Carries cerebrospinal fluid from the lateral ventricles to the aqueduct. Nursing: Blockage causes hydrocephalus with headache, vomiting and drowsiness.
- [ ] **Fourth ventricle**: Diamond-shaped cavity between the pons, medulla and cerebellum. Lets cerebrospinal fluid out into the space around the brain and spinal cord. Nursing: Tumours of the cerebellum in children often block it: morning headache and vomiting.
- [ ] **Choroid plexus**: Fringes of capillaries and lining cells inside the ventricles. Produce cerebrospinal fluid (about 500 mL a day). Nursing: Because CSF is made continuously, a blockage quickly raises intracranial pressure.
- [ ] **Septum pellucidum**: Thin membrane between the front horns of the two lateral ventricles. Separates the lateral ventricles. Nursing: A midline landmark on brain scans; a shift shows a mass effect.
- [ ] **Corpus callosum**: Large band of white matter joining the two cerebral hemispheres. Lets the two halves of the brain share information. Nursing: Absent or thin in some developmental conditions; seen on scans.
- [ ] **Commissure** (covers: Anterior commissure; Posterior commissure; Hippocampal commissure): Small bundle of fibres crossing the midline between the two sides of the brain. Joins matching areas of the two hemispheres. Nursing: A landmark used in brain imaging and surgery.
- [ ] **Fornix**: Arched band of fibres from the hippocampus to the mamillary bodies. Main output of the hippocampus in memory. Nursing: Damage impairs forming new memories.
- [ ] **Hippocampus**: Curved ridge of grey matter in the inner part of the temporal lobe. Forms new memories and helps with spatial memory. Nursing: One of the first areas to shrink in Alzheimer's disease; very sensitive to lack of oxygen. A common site of seizure onset.
- [ ] **Amygdala** (covers: Amygdaloid body): Almond-shaped nucleus deep in the temporal lobe in front of the hippocampus. Processes fear and emotion and links them to memory. Nursing: Involved in anxiety and post-traumatic stress; a calm approach reduces fear in confused patients.
- [ ] **Stria terminalis**: Thin band of fibres along the edge of the caudate nucleus. Main output of the amygdala to the hypothalamus. Nursing: Part of the stress response pathway.
- [ ] **Septal nuclei**: Grey matter below the front of the corpus callosum. Part of the limbic system for emotion and reward. Nursing: Part of the limbic system; no routine bedside test.
- [ ] **Caudate nucleus**: C-shaped nucleus curving beside the lateral ventricle; part of the basal ganglia. Plans and controls movement and helps learning. Nursing: Shrinks in Huntington's disease: involuntary jerky movements (chorea).
- [ ] **Putamen**: Outer part of the lentiform nucleus of the basal ganglia. Regulates movement. Nursing: The most common site of bleeding in hypertensive stroke: control blood pressure as ordered.
- [ ] **Globus pallidus**: Inner pale part of the lentiform nucleus. Main output of the basal ganglia that smooths movement. Nursing: A target of deep brain stimulation in Parkinson's disease.
- [ ] **Lentiform nucleus**: Lens-shaped mass made of the putamen and globus pallidus. Part of the basal ganglia controlling movement. Nursing: Basal ganglia disease (Parkinson's) causes tremor, rigidity, slow movement and falls: assist walking and give medicines on time.
- [ ] **White matter of the cerebrum** (covers: White matter of telencephalon): Fibre bundles under the cortex joining areas of the brain with each other and the spinal cord. Carries signals between brain areas. Nursing: Small vessel disease damages it in long-standing hypertension and diabetes, causing slow thinking and gait problems.
- [ ] **Falx cerebri**: Sickle-shaped fold of dura between the two cerebral hemispheres. Steadies the brain inside the skull. Nursing: A mass can push the brain under it (subfalcine herniation); shift of the midline on CT shows raised pressure.
- [ ] **Tentorium cerebelli**: Tent-like fold of dura between the cerebrum and the cerebellum. Supports the back of the cerebrum. Nursing: Raised pressure pushes the temporal lobe through its opening (uncal herniation): a fixed dilated pupil, falling GCS and changes in vital signs (Cushing's triad). Emergency.
- [ ] **Peduncle of flocculus**: Stalk joining the flocculus to the cerebellum. Links the flocculus, which keeps the eyes steady, with the cerebellum. Nursing: Lesions cause nystagmus and imbalance.
- [ ] **Superior cerebellar peduncle**: Fibre bundle joining the cerebellum to the midbrain. Main output of the cerebellum to the thalamus and motor cortex. Nursing: Lesions cause intention tremor and clumsiness of the same side.
- [ ] **Lateral sulcus (Sylvian fissure)** (covers: Lat_Fis-ant-Horizont; Lat_Fis-ant-Vertical; Lat_Fis-post): Deep groove on the side of the brain separating the temporal lobe from the frontal and parietal lobes; it has a front horizontal, a front vertical and a back branch. A landmark around the speech areas; the middle cerebral artery runs in it. Nursing: Middle cerebral artery strokes damage the cortex around it: weakness of the face and arm on the opposite side and, on the left, loss of speech.
- [ ] **Anterior chamber of eyeball**: Space between the cornea and the iris, filled with aqueous humour. Holds aqueous humour that feeds the cornea and lens. Nursing: Poor drainage raises eye pressure (glaucoma). Acute angle-closure glaucoma causes a red painful eye, halos and vomiting: an emergency.
- [ ] **Segment of the eyeball** (covers: Anterior segment of eyeball; Posterior segment of eyeball): Front part (cornea to lens) or back part (vitreous and retina) of the eyeball. The front focuses light; the back holds the retina that senses it. Nursing: Eye drops treat the front segment; diseases of the back segment (diabetic retinopathy) need dilated eye checks yearly in diabetes.
- [ ] **Cornea**: Clear dome at the front of the eye. Lets light in and does most of the focusing. Nursing: Unconscious or sedated patients cannot blink: keep the eyes moist and closed to prevent corneal ulcers. Test the corneal reflex with care.
- [ ] **Sclera**: Tough white outer coat of the eyeball. Protects and shapes the eye. Nursing: Check for yellow sclera (jaundice) in natural light; a blue tint occurs in some bone disorders.
- [ ] **Iris**: Coloured muscular ring in front of the lens with the pupil in the centre. Changes pupil size to control the light entering. Nursing: Check pupils for size, equality and reaction (PERRLA). Opioids give pinpoint pupils; atropine dilates them.
- [ ] **Lens** (covers: Lens; Zonular fibres): Clear flexible disc behind the iris held by fine zonular fibres. Fine-tunes focus for near and far vision. Nursing: Clouding of the lens (cataract) is common in older adults and diabetes. After cataract surgery avoid bending, lifting and rubbing the eye.
- [ ] **Vitreous body**: Clear gel filling the back of the eyeball. Keeps the eyeball's shape and holds the retina in place. Nursing: New floaters with flashes may mean retinal detachment: urgent eye review.
- [ ] **Retina**: Thin light-sensitive layer lining the back of the eye. Turns light into nerve signals. Nursing: Damaged by diabetes and high blood pressure. Retinal detachment feels like a curtain over the vision: emergency. Premature babies on oxygen are screened for retinopathy.
- [ ] **Suspensory ligament of eyeball**: Hammock of fascia under the eyeball. Supports the eyeball in the orbit. Nursing: Keeps the eye level after orbital floor fractures.
- [ ] **Lacrimal gland**: Almond-sized gland in the upper outer corner of the orbit. Makes tears. Nursing: Dry eyes occur in older adults and Sjögren's syndrome; artificial tears help.
- [ ] **Lacrimal canaliculus** (covers: Lacrimal canaliculus; Ampulla of lacrimal canaliculus): Tiny channel from the opening at the inner eyelid edge to the lacrimal sac. Drains tears from the eye. Nursing: Press on the inner corner of the eye for a minute after eye drops to reduce absorption into the body (punctal occlusion).
- [ ] **Lacrimal sac**: Upper widened end of the tear drainage system beside the nose. Collects tears before they drain to the nose. Nursing: Infection (dacryocystitis) causes a red swelling at the inner corner of the eye.
- [ ] **Nasolacrimal duct**: Duct from the lacrimal sac to the nose. Drains tears into the nasal cavity, which is why crying makes the nose run. Nursing: Often blocked in newborns, causing watery sticky eyes; massage as taught usually clears it.
- [ ] **Eardrum (tympanic membrane)** (covers: Tympanic membrane): Thin membrane between the ear canal and the middle ear. Vibrates with sound and passes it to the ossicles. Nursing: Pull the ear up and back in adults (down and back in young children) to see it with an otoscope. A red bulging drum shows otitis media.
- [ ] **Auditory (Eustachian) tube** (covers: Auditory tube): Tube from the middle ear to the nasopharynx. Equalises air pressure in the middle ear and drains it. Nursing: Shorter and flatter in children, so infections spread easily to the ear. Do not prop bottles for babies lying flat.
- [ ] **Cochlea**: Snail-shaped spiral of the inner ear. Turns sound vibrations into nerve signals. Nursing: Damaged by loud noise, ageing and ototoxic drugs; cochlear implants can restore hearing.
- [ ] **Vestibule of the inner ear** (covers: Vestibule): Central chamber of the inner ear between the cochlea and the semicircular canals. Senses head position and straight-line movement. Nursing: Loose crystals here cause benign positional vertigo, treated with repositioning manoeuvres; protect against falls.
- [ ] **Anterior (ventral) root** (covers: Anterior root of spinal nerve): Root leaving the front of the spinal cord. Carries motor signals out to the muscles. Nursing: Damage causes weakness and loss of reflexes in that root's muscles.
- [ ] **Posterior (dorsal) root** (covers: Posterior root of spinal nerve): Root entering the back of the spinal cord. Carries sensation into the cord. Nursing: A slipped disc pressing on a root causes pain and numbness along its dermatome.
- [ ] **Dorsal root ganglion** (covers: Spinal ganglion): Swelling on the posterior root holding the cell bodies of sensory nerves. Contains the sensory neurones. Nursing: The chickenpox virus hides here and returns as shingles along one dermatome; early antivirals reduce pain.
- [ ] **Spinal dura mater** (covers: Spinal dura): Tough outer covering of the spinal cord, ending at about S2. Protects the cord and holds cerebrospinal fluid. Nursing: A spinal anaesthetic or lumbar puncture pierces it; a leak can cause a headache worse on sitting up. Epidurals stay outside it.
- [ ] **Cauda equina**: Bundle of nerve roots below the end of the spinal cord (about L1 to L2). Supplies the legs, bladder, bowel and perineum. Nursing: Lumbar puncture is done below L2 to avoid the cord. Cauda equina syndrome (saddle numbness, urinary retention, leg weakness) is a surgical emergency.
- [ ] **Central canal of the spinal cord** (covers: Central canal'): Tiny channel in the centre of the spinal cord. Continuous with the fourth ventricle; holds cerebrospinal fluid. Nursing: Widening (syringomyelia) causes loss of pain and temperature sensation in a cape over the shoulders.
- [ ] **Dorsal columns** (covers: Gracile fasciculus; Cuneate fasciculus): Tracts in the back of the spinal cord (gracile from the legs, cuneate from the arms). Carry fine touch, vibration and joint position sense to the brain. Nursing: Lost in vitamin B12 deficiency and tabes: unsteady gait, worse in the dark (positive Romberg test). Test with a tuning fork and toe position.
- [ ] **Lateral corticospinal tract**: Main motor tract in the side of the spinal cord, crossed at the medulla. Carries voluntary movement commands to the muscles. Nursing: Damage causes weakness, spasticity, brisk reflexes and an upgoing big toe (Babinski) below the level.
- [ ] **Anterior corticospinal tract**: Smaller uncrossed motor tract at the front of the spinal cord. Controls the trunk muscles. Nursing: Part of the motor pathway affected in cord injuries.
- [ ] **Lateral spinothalamic tract**: Tract in the side of the spinal cord, crossing near where fibres enter. Carries pain and temperature from the opposite side of the body. Nursing: When it is damaged the patient cannot feel heat or injury: test water temperature for them and check the skin for burns.
- [ ] **Anterior spinothalamic tract**: Tract at the front of the spinal cord. Carries crude touch and pressure. Nursing: Damaged with the anterior cord in anterior cord syndrome.
- [ ] **Spinocerebellar tract** (covers: Anterior spinocerebellar tract; Posterior spinocerebellar tract): Tract in the outer edge of the spinal cord to the cerebellum. Tells the cerebellum where the limbs are, without conscious awareness. Nursing: Lost in hereditary ataxias (Friedreich's): unsteady gait.
- [ ] **Descending brainstem tract** (covers: Rubrospinal tract; Tectospinal tract; Medial reticulospinal tract; Lateral reticulospinal tract; Medial vestibulospinal tract; Lateral vestibulospinal tract): Tract from a brainstem nucleus down the spinal cord. Controls posture, balance, muscle tone and reflex head and limb movements. Nursing: Their unopposed action after severe brain injury causes abnormal posturing; record it in the GCS motor score.
- [ ] **Spinotectal tract**: Tract from the spinal cord to the midbrain. Turns the eyes and head toward a touch. Nursing: Part of the ascending pathways of the cord.
- [ ] **Fasciculus proprius** (covers: Anterior fasciculus proprius; Lateral fasciculus proprius; Posterior fasciculus proprius): Short fibres next to the grey matter of the spinal cord. Link levels of the spinal cord for reflexes. Nursing: Spinal reflexes can return below a cord injury after spinal shock ends.
- [ ] **Posterolateral tract (Lissauer)** (covers: Posterolateral tract): Thin tract at the tip of the posterior horn. Carries incoming pain fibres up or down a few segments before they enter the grey matter. Nursing: Part of the pain pathway.
- [ ] **Nucleus proprius**: Main sensory nucleus in the posterior horn. Processes pain, temperature and touch. Nursing: Part of the pain gate where touch and medicines change pain signals.
- [ ] **Intermediolateral nucleus**: Small side horn of grey matter from T1 to L2. Holds the sympathetic neurones. Nursing: Cord injury above T6 cuts its control: autonomic dysreflexia (pounding headache, very high BP) from a full bladder. Sit the patient up and find the cause.
- [ ] **Intermediate grey matter** (covers: Intermediomedial nucleus; Lateral intermediate substance): Grey matter between the anterior and posterior horns. Links sensory input to motor output and carries autonomic neurones. Nursing: Part of the spinal reflex arc.
- [ ] **Reticular formation of the spinal cord** (covers: Spinal reticular process): Network of grey and white matter at the side of the posterior horn. Part of the network that connects with the brainstem reticular formation. Nursing: Part of the cord's grey matter.
- [ ] **Midbrain cranial nerve nucleus** (covers: Nucleus of oculomotor nerve; Accessory nucleus of oculomotor nerve; Nucleus of trochlear nerve): Nucleus in the midbrain for the nerves of eye movement; the accessory nucleus (Edinger-Westphal) controls the pupil. Controls eye movement and pupil constriction. Nursing: Pupil and eye movement checks test the midbrain during neuro observations.
- [ ] **Pontine cranial nerve nucleus** (covers: Nucleus of abducens nerve; Motor nucleus of facial nerve; Superior salivatory nucleus): Nucleus in the pons for the abducens or facial nerve, or for tear and saliva secretion. Controls outward eye movement, facial expression, tears and saliva. Nursing: A pontine stroke can affect these nerves together with limb weakness on the other side.
- [ ] **Medulla cranial nerve nucleus** (covers: Nucleus ambiguus; Posterior nucleus of vagus nerve; Inferior salivatory nucleus; Nucleus of hypoglossal nerve; Nucleus of accessory nerve): Nucleus in the medulla (or upper cervical cord) for cranial nerves IX to XII. Controls swallowing, the voice, heart and gut (vagus), saliva, tongue and neck muscles. Nursing: Medulla strokes cause difficulty swallowing and speaking: keep nil by mouth until the swallow is screened.
- [ ] **Cochlear nucleus** (covers: Anterior cochlear nucleus; Posterior cochlear nucleus): Nucleus where the cochlear nerve enters the brainstem. First relay in the hearing pathway. Nursing: Tested in babies by brainstem hearing response screening.
- [ ] **Vestibular nuclei**: Group of nuclei in the brainstem receiving the vestibular nerve. Control balance and eye movements with head motion. Nursing: Involved in vertigo and nystagmus; the doll's-eye reflex tests them in coma.
- [ ] **Sympathetic trunk** (covers: Sympathetic trunk; Ganglia of sympathetic trunk; Sympathetic nerves): Chain of ganglia along each side of the spine from the neck to the coccyx. Fight-or-flight: raises heart rate and BP, widens airways and pupils, slows the gut. Nursing: Beta-blockers and many drugs act on this system. Damage in the neck causes Horner's syndrome (small pupil, droopy eyelid).
- [ ] **Roots of the brachial plexus** (covers: Roots of brachial plexus): The front branches of spinal nerves C5 to T1 in the neck. Form the brachial plexus supplying the arm. Nursing: Pulling a baby's head during a difficult birth can stretch the upper roots (Erb's palsy, arm hangs turned in).
- [ ] **Trunk of the brachial plexus** (covers: Superior trunk of brachial plexus; Middle trunk of brachial plexus; Inferior trunk of brachial plexus): Upper (C5 to C6), middle (C7) or lower (C8 to T1) trunk of the brachial plexus above the collarbone. Carry nerve fibres to the arm. Nursing: A lower trunk injury (Klumpke) weakens the small hand muscles. Avoid pulling on the arms when moving patients.
- [ ] **Division of the brachial plexus** (covers: Anterior division of superior trunk of brachial plexus; Anterior division of middle trunk of brachial plexus; Anterior division of inferior trunk of brachial plexus; Posterior division of superior trunk of brachial plexus; Posterior division of middle trunk of brachial plexus; Posterior division of inferior trunk of brachial plexus): Front or back division of a trunk of the brachial plexus behind the collarbone. Front divisions supply the bending muscles of the arm; back divisions the straightening muscles. Nursing: Collarbone fractures can injure the plexus here: check hand movement and feeling.
- [ ] **Posterior cord of brachial plexus**: Cord of the brachial plexus behind the axillary artery. Gives the axillary and radial nerves to the muscles that straighten the arm. Nursing: Crutches pressing in the armpit can injure it: weight goes on the hands, with a gap of two to three fingers below the armpit.
- [ ] **Dorsal scapular nerve**: Nerve from C5 to the muscles between the shoulder blade and spine. Supplies the rhomboids and levator scapulae. Nursing: Part of shoulder blade control.
- [ ] **Long thoracic nerve**: Nerve from C5 to C7 running down the side of the chest wall. Supplies serratus anterior. Nursing: Can be injured in breast and axillary surgery: winged scapula.
- [ ] **Suprascapular nerve**: Nerve over the top of the shoulder blade. Supplies supraspinatus and infraspinatus. Nursing: Blocked for shoulder pain relief.
- [ ] **Subclavian nerve**: Small nerve to the muscle under the collarbone. Supplies subclavius. Nursing: Part of the upper trunk.
- [ ] **Pectoral nerve** (covers: Lateral pectoral nerve; Medial pectoral nerve): Nerve from the brachial plexus to the chest muscles. Supply pectoralis major and minor. Nursing: Preserved in breast cancer surgery to keep chest muscle strength.
- [ ] **Subscapular nerve** (covers: Superior subscapular nerve; Inferior subscapular nerve): Nerve from the posterior cord to the front of the shoulder blade. Supply subscapularis (and teres major). Nursing: Part of the posterior cord.
- [ ] **Thoracodorsal nerve**: Nerve from the posterior cord down the back of the armpit. Supplies latissimus dorsi. Nursing: Preserved in axillary surgery; the muscle is used in breast reconstruction.
- [ ] **Axillary nerve** (covers: Axillary nerve; Muscular branches of axillary nerve): Nerve winding around the surgical neck of the humerus. Supplies the deltoid and teres minor and the skin over the shoulder. Nursing: Injured in shoulder dislocation and humeral neck fracture: check feeling over the outer shoulder (regimental badge area).
- [ ] **Superior lateral brachial cutaneous nerve**: Skin branch of the axillary nerve. Sensation of the skin over the deltoid. Nursing: The 'regimental badge' area tested after shoulder injury.
- [ ] **Musculocutaneous nerve**: Nerve through coracobrachialis to the front of the arm. Supplies biceps, brachialis and coracobrachialis; sensation of the outer forearm. Nursing: Tested with the biceps reflex (C5 to C6).
- [ ] **Lateral antebrachial cutaneous nerve**: End skin branch of the musculocutaneous nerve. Sensation of the outer forearm. Nursing: Lies near the cephalic vein at the elbow: venepuncture can irritate it.
- [ ] **Medial brachial cutaneous nerve**: Skin nerve from the medial cord. Sensation of the inner upper arm. Nursing: Part of the T1 dermatome area.
- [ ] **Medial antebrachial cutaneous nerve** (covers: Medial antebrachial cutaneous nerve; Anterior branch of medial antebrachial cutaneous nerve; Posterior branch of medial antebrachial cutaneous nerve): Skin nerve from the medial cord to the inner forearm. Sensation of the inner forearm. Nursing: Runs near the basilic vein: tingling during cannulation means stop and reposition.
- [ ] **Radial nerve** (covers: Radial nerve; Muscular branches of radial nerve): Large nerve from the posterior cord spiralling around the back of the humerus. Supplies the muscles that straighten the elbow, wrist and fingers. Nursing: Injured in humeral shaft fractures and by crutches or a draped arm (Saturday night palsy): wrist drop.
- [ ] **Skin branch of the radial nerve** (covers: Inferior lateral brachial cutaneous nerve; Posterior antebrachial cutaneous nerve): Skin branch of the radial nerve to the arm or forearm. Sensation of the back of the arm or forearm. Nursing: Part of the radial nerve's skin area.
- [ ] **Posterior interosseous nerve** (covers: Deep branch of radial nerve; Posterior interosseous nerve of forearm): Deep motor branch of the radial nerve through the supinator. Supplies the extensors of the fingers and thumb. Nursing: Injury causes finger drop with a working wrist.
- [ ] **Superficial branch of the radial nerve** (covers: Superficial branch of radial nerve; Dorsal digital branches of radial nerve): Sensory branch of the radial nerve over the back of the thumb side of the hand. Sensation of the back of the thumb, index and middle fingers. Nursing: Runs near the cephalic vein at the wrist: tight cast or watch straps and IV sites here can cause numbness.
- [ ] **Median nerve** (covers: Median nerve; Muscular branches of median nerve): Nerve from the lateral and medial cords down the middle of the arm, through the carpal tunnel. Supplies most forearm flexors and the thenar muscles; sensation of the thumb, index, middle and half the ring finger. Nursing: Compressed in carpal tunnel syndrome. Check thumb opposition and feeling after wrist injuries and in casts.
- [ ] **Anterior interosseous nerve of forearm**: Deep branch of the median nerve in the front of the forearm. Supplies the deep flexors of the thumb and index finger. Nursing: Injury makes it impossible to make an 'OK' sign.
- [ ] **Palmar branches of the median nerve** (covers: Palmar branch of median nerve; Common palmar digital branches of median nerve; Proper palmar digital branches of median nerve): Branches of the median nerve to the palm and the thumb, index, middle and half the ring finger. Sensation of the palm and the palmar sides of these fingers. Nursing: Digital nerves run on the sides of the fingers: digital blocks are given there, without adrenaline.
- [ ] **(Communicating branch of median nerve with ulnar nerve)**: Small link between the median and ulnar nerves in the palm or forearm. Shares fibres between the two nerves. Nursing: Explains why nerve injury patterns vary between people.
- [ ] **Ulnar nerve** (covers: Ulnar nerve; Muscular branches of ulnar nerve; Deep branch of ulnar nerve): Nerve from the medial cord behind the medial epicondyle (funny bone) to the hand. Supplies most small hand muscles; sensation of the little finger and half the ring finger. Nursing: Pressure at the elbow from resting on bed rails or armboards causes numbness of the little finger and claw hand: pad elbows in theatre and when positioning.
- [ ] **Skin branches of the ulnar nerve** (covers: Superficial branch of ulnar nerve; Palmar branch of ulnar nerve; Dorsal branch of ulnar nerve; Common palmar digital branches of ulnar nerve; Proper palmar digital branches of ulnar nerve; Dorsal digital branches of ulnar nerve): Branches of the ulnar nerve to the little-finger side of the palm and back of the hand and fingers. Sensation of the little finger and half the ring finger. Nursing: Test the tip of the little finger for ulnar nerve function.
- [ ] **Intercostal nerves**: Front branches of spinal nerves T1 to T11 running under each rib. Supply the intercostal muscles, the chest and abdominal wall skin and muscles. Nursing: Insert chest drains above the rib to avoid the nerve and vessels. Shingles often follows one intercostal nerve; intercostal blocks relieve rib fracture pain.
- [ ] **Iliohypogastric and ilio-inguinal nerves** (covers: Iliohypogastric nerve; Ilio-inguinal nerve): Nerves from L1 through the lower abdominal wall. Supply the lower abdominal muscles and skin of the groin and the front of the genitals. Nursing: Can be caught in hernia repair or Caesarean incisions: burning groin pain.
- [ ] **Genitofemoral nerve** (covers: Genitofemoral nerve; Genital branch of genitofemoral nerve; Femoral branch of genitofemoral nerve): Nerve from L1 to L2 on the front of the psoas, with a genital and a femoral branch. Supplies the cremaster muscle and skin of the genitals and the upper front thigh. Nursing: Carries the cremasteric reflex (stroking the inner thigh lifts the testis), absent in testicular torsion.
- [ ] **Lateral femoral cutaneous nerve**: Nerve from L2 to L3 passing under the inguinal ligament near the hip bone. Sensation of the outer thigh. Nursing: Tight belts, obesity and pregnancy can compress it (meralgia paraesthetica): burning outer thigh.
- [ ] **Femoral nerve** (covers: Femoral nerve; Anterior cutaneous branches of femoral nerve): Largest nerve of the lumbar plexus (L2 to L4), under the inguinal ligament outside the femoral artery. Supplies the quadriceps, sartorius and skin of the front thigh. Nursing: Lateral to the femoral artery (NAVEL order): femoral nerve blocks relieve hip fracture pain. Tested by the knee-jerk reflex.
- [ ] **Saphenous nerve** (covers: Saphenous nerve; Infrapatellar branch of saphenous nerve; Medial crural cutaneous branches of saphenous nerve): Longest skin branch of the femoral nerve, beside the great saphenous vein. Sensation of the inner leg and foot. Nursing: Can be injured when veins are harvested for bypass grafts: numb inner leg.
- [ ] **Obturator nerve** (covers: Obturator nerve; Anterior branch of obturator nerve; Posterior branch of obturator nerve): Nerve from L2 to L4 through the obturator foramen to the inner thigh. Supplies the adductors and skin of the inner thigh. Nursing: Ovarian or pelvic disease can irritate it: pain referred to the inner thigh or knee.
- [ ] **Superior gluteal nerve**: Nerve leaving the pelvis above the piriformis. Supplies gluteus medius, minimus and tensor fasciae latae. Nursing: Injury from a poorly placed injection causes a waddling Trendelenburg gait: use the ventrogluteal site with correct landmarks.
- [ ] **Nerve to a hip rotator** (covers: Nerve to piriformis muscle; Nerve to quadratus femoris muscle): Small nerve from the sacral plexus to the short rotators of the hip. Supplies the muscles that turn the hip outward. Nursing: Part of the sacral plexus.
- [ ] **Posterior femoral cutaneous nerve** (covers: Posterior femoral cutaneous nerve; Anterior root of posterior femoral cutaneous nerve; Posterior root of posterior femoral cutaneous nerve): Skin nerve from S1 to S3 under the gluteus maximus. Sensation of the back of the thigh and the lower buttock. Nursing: Prolonged sitting on hard surfaces can irritate it.
- [ ] **Sciatic nerve**: Thickest nerve of the body (L4 to S3), leaving the pelvis below the piriformis and running down the back of the thigh. Supplies the hamstrings and all muscles below the knee, and most of the skin of the leg and foot. Nursing: Avoid the dorsogluteal injection site: sciatic injury causes foot drop and numbness. Sciatica is pain along it from a pressed nerve root.
- [ ] **Tibial nerve**: Larger branch of the sciatic nerve through the back of the knee and calf to behind the inner ankle. Supplies the calf muscles and sole; sensation of the sole. Nursing: Tested by the ankle reflex and pointing the foot. Compressed in tarsal tunnel syndrome.
- [ ] **Sural nerve** (covers: Medial sural cutaneous nerve; Sural nerve; Sural communicating branch of common fibular nerve): Skin nerve formed by branches of the tibial and common fibular nerves down the back of the calf. Sensation of the outer side of the foot and ankle. Nursing: Used for nerve biopsy and grafts; an early site of diabetic neuropathy.
- [ ] **Plantar nerves** (covers: Medial plantar nerve; Lateral plantar nerve; Common plantar digital branches of medial plantar nerve; Common plantar digital branches of lateral plantar nerve; Proper plantar digital branches of medial plantar nerve; Proper plantar digital branches of lateral plantar nerve): End branches of the tibial nerve in the sole, with branches to the toes. Supply the small muscles of the sole and the skin of the sole and toes. Nursing: Lost sensation of the sole in diabetes leads to unnoticed injuries: test with a 10 g monofilament, inspect feet daily and never walk barefoot.
- [ ] **Common fibular (peroneal) nerve** (covers: Common fibular nerve): Branch of the sciatic nerve winding around the neck of the fibula just below the knee. Supplies the muscles that lift the foot and turn it out, and the skin of the outer leg and top of the foot. Nursing: Very exposed at the fibular neck: tight casts, bandages, stirrups or lying on the side cause foot drop. Pad the outer knee and check foot lift.
- [ ] **Deep fibular nerve** (covers: Deep fibular nerve; Muscular branches of deep fibular nerve; Dorsal digital branches of deep fibular nerve): Branch of the common fibular nerve in the front compartment of the leg. Supplies the muscles that lift the foot and toes; sensation of the web between the first two toes. Nursing: Numbness in the first web space is an early sign of anterior compartment syndrome.
- [ ] **Superficial fibular nerve** (covers: Superficial fibular nerve; Medial dorsal cutaneous nerve of foot; Intermediate dorsal cutaneous nerve of foot; Dorsal digital branches of superficial fibular nerve): Branch of the common fibular nerve in the outer compartment, ending in skin branches on the top of the foot. Supplies the fibularis muscles; sensation of most of the top of the foot. Nursing: Can be injured in ankle sprains and surgery: numb top of the foot.
- [ ] **Pudendal nerve**: Nerve from S2 to S4 around the ischial spine to the perineum. Supplies the external sphincters and skin of the perineum and genitals. Nursing: A pudendal block relieves pain in the second stage of labour and for episiotomy repair. Needed for urinary and faecal continence.
- [ ] **Precentral gyrus (primary motor cortex)** (covers: Precentral gyrus): Ridge of the frontal lobe just in front of the central sulcus. Starts voluntary movement of the opposite side of the body, with the leg at the top and the face low on the side. Nursing: A stroke here causes weakness of the opposite side. Check grip and limb strength in neuro observations.
- [ ] **Postcentral gyrus (primary sensory cortex)** (covers: Postcentral gyrus): Ridge of the parietal lobe just behind the central sulcus. Receives touch, pain, temperature and position sense from the opposite side of the body. Nursing: Damage causes numbness and loss of position sense on the opposite side: protect the limb from injury.
- [ ] **Central sulcus**: Deep groove running down the side of each hemisphere. Separates the frontal lobe (movement) from the parietal lobe (sensation). Nursing: A landmark in brain surgery; the motor and sensory strips lie on either side.
- [ ] **Precentral or postcentral sulcus** (covers: Precentral sulcus (Superior part)*; Precentral sulcus (inferior part)*; Postcentral sulcus): Groove in front of the precentral gyrus or behind the postcentral gyrus. Borders the motor and sensory strips. Nursing: A surface landmark around the motor and sensory cortex.
- [ ] **Paracentral lobule** (covers: Paracentral gyrus and sulcus*; Paracentral sulcus): Area on the inner surface of the hemisphere where the motor and sensory strips continue. Controls movement and sensation of the opposite leg and foot, and helps control the bladder. Nursing: An anterior cerebral artery stroke affects it: leg weaker than arm, and sometimes incontinence.
- [ ] **Frontal gyrus** (covers: Superior frontal gyrus; Middle frontal gyrus; Superior frontal sulcus; Inferior frontal sulcus; Transverse frontopolar gyrus and sulcus*): Ridge or groove of the front of the frontal lobe. Planning, judgement, attention, working memory and control of behaviour; the middle frontal gyrus also turns the eyes to the opposite side. Nursing: Frontal lobe injury changes personality and judgement: patients may be impulsive and unsafe. A frontal stroke can make the eyes look toward the side of the lesion.
- [ ] **Broca's area** (covers: Opercular part of inferior frontal gyrus; Triangular part of inferior frontal gyrus): Back parts of the inferior frontal gyrus, usually on the left. Produces speech: forms words and sentences. Nursing: Damage causes expressive aphasia: the patient understands but speaks slowly with effort. Ask yes/no questions, give time and use picture boards.
- [ ] **Orbital surface of the frontal lobe** (covers: Orbital part of  inferior frontal gyrus; Orbital gyri; Orbital gyri (Frontomarginal gyrus and sulcus*); Orbital sulci (H-shaped orbital sulci*); Orbital sulci (Lateral Orbital sulcus*); Straight gyrus (Gyrus rectus); Olfactory sulcus): Under-surface of the frontal lobe resting on the roof of the orbits; the olfactory tract lies in the olfactory sulcus. Decision-making, impulse control, social behaviour and smell. Nursing: Often bruised in falls and blows to the head: disinhibition and loss of smell. Watch for unsafe behaviour after head injury.
- [ ] **Insula** (covers: Insula (Subcentral gyrus and ant. and post. sulci*); Circular sulcus of insula): Lobe hidden deep inside the lateral sulcus. Body awareness, taste, pain, emotion and control of the heart and gut. Nursing: Part of the middle cerebral artery territory; insular strokes can cause heart rhythm problems: monitor the ECG.
- [ ] **Superior temporal gyrus (Wernicke's area)** (covers: Superior temporal gyrus (Lateral part); Temporal plane): Upper ridge of the temporal lobe; its back part on the left, with the temporal plane, is Wernicke's area. Understanding spoken language. Nursing: Damage causes receptive aphasia: fluent speech that makes little sense and poor understanding. Use simple words, gestures and demonstrations.
- [ ] **Transverse temporal gyri (primary auditory cortex)** (covers: Transverse temporal gyri): Short ridges on the upper surface of the temporal lobe inside the lateral sulcus. First area of the cortex to receive hearing. Nursing: Each side hears from both ears, so one-sided damage rarely causes deafness.
- [ ] **Temporal gyrus** (covers: Middle temporal gyrus; Inferior temporal gyrus; Superior temporal sulcus; Inferior temporal sulcus; Temporal pole): Ridge or groove of the side and tip of the temporal lobe. Recognising objects, faces and word meanings; memory. Nursing: Temporal lobe seizures can begin with a strange smell, déjà vu or a rising feeling in the stomach: record the aura.
- [ ] **Occipitotemporal (fusiform) region** (covers: Lateral occipitotemporal gyrus; Occipitotemporal sulcus (Lateral part*); Collateral sulcus;  Posterior transverse collateral sulcus): Ridges and grooves on the under-surface of the temporal and occipital lobes. Recognising faces, words and colours. Nursing: Damage can cause inability to recognise faces (prosopagnosia): introduce yourself each time.
- [ ] **Parahippocampal gyrus** (covers: Medial occipitotemporal gyrus (Parahippocampal*)): Ridge on the inner under-surface of the temporal lobe next to the hippocampus; its front hook is the uncus. Memory and recognising places. Nursing: The uncus herniates through the tentorium when pressure rises, pressing on CN III: a dilated pupil on the same side.
- [ ] **Cingulate gyrus** (covers: Cingulate gyrus and sulcus (Middle anterior part); Cingulate gyrus and sulcus (Middle posterior part); Cingulate gyrus and sulcus (Posterior dorsal part); Cingulate gyrus (Posteroventral part*); Cingulate sulcus (Marginal part*)): Curved ridge on the inner surface of each hemisphere above the corpus callosum. Part of the limbic system: emotion, motivation, pain and attention. Nursing: Involved in how pain feels unpleasant; relevant to chronic pain and mood.
- [ ] **Parietal lobule** (covers: Superior parietal lobule; Intraparietal sulcus; Subparietal sulcus; Precuneus): Upper part of the parietal lobe and its inner surface (precuneus). Combines sensation with vision to know where the body is in space. Nursing: Right parietal damage can cause neglect of the left side: patients may ignore food on the left of the tray or their left arm. Approach from the affected side to retrain.
- [ ] **Inferior parietal lobule** (covers: Supramarginal gyrus; Angular gyrus; Sulcus interm_prim-Jensen): Supramarginal and angular gyri at the end of the lateral and superior temporal sulci. Language, reading, writing and calculation (on the left); attention to space (on the right). Nursing: Damage on the left can cause difficulty reading, writing and doing sums; assess before discharge teaching that relies on reading.
- [ ] **Parieto-occipital sulcus**: Groove on the inner surface separating the parietal and occipital lobes. Landmark between the parietal and occipital lobes. Nursing: A landmark on brain imaging.
- [ ] **Primary visual cortex** (covers: Calcarine sulcus; Cuneus; Lingual gyrus; Occipital pole): Cortex on both banks of the calcarine sulcus at the back of the occipital lobe. Receives vision from the opposite half of the visual field. Nursing: A posterior cerebral artery stroke here causes a hemianopia; damage on both sides causes cortical blindness. Place items in the seeing field.
- [ ] **Occipital gyrus** (covers: Superior occipital gyri; Lateral occipital gyrus (Middle occipital gyrus*); Inferior occipital gyrus and sulcus*; Transverse occipital sulcus; Lunate sulcus; Anterior occipital sulcus*): Ridge or groove on the outer surface of the occipital lobe. Visual association areas: recognising shapes, colours and movement. Nursing: Damage causes visual problems despite healthy eyes; falls risk rises.
- [ ] **Pons**: Bulging front part of the brainstem between the midbrain and medulla. Relays signals between the cerebrum and cerebellum; holds nuclei for cranial nerves V to VIII and helps regulate breathing. Nursing: Pontine bleeds cause pinpoint pupils and coma. Too-rapid correction of low sodium can damage it (osmotic demyelination): correct sodium slowly as ordered.
- [ ] **Midbrain**: Upper part of the brainstem. Controls eye movement and pupil reflexes and carries motor and sensory tracts; holds the substantia nigra. Nursing: Pupil reactions test the midbrain. Loss of dopamine cells in the substantia nigra causes Parkinson's disease.
- [ ] **Medulla oblongata**: Lowest part of the brainstem, continuous with the spinal cord. Vital centres for breathing, heart rate and blood pressure; swallowing, coughing and vomiting reflexes. Nursing: Pressure on it from herniation causes Cushing's triad (high BP with wide pulse pressure, slow pulse, irregular breathing): a late sign of raised ICP.
- [ ] **Pyramid of medulla oblongata**: Ridge on the front of the medulla formed by the corticospinal tract. Most motor fibres cross to the other side here. Nursing: Explains why a stroke on one side of the brain weakens the opposite side of the body.
- [ ] **Tonsil of cerebellum**: Rounded lobule on the under-surface of the cerebellum, just above the foramen magnum. Part of the cerebellum controlling coordination. Nursing: In severe raised pressure the tonsils are pushed into the foramen magnum (coning), compressing the medulla: breathing stops. Avoid lumbar puncture when raised ICP is suspected.
- [ ] **Flocculonodular lobe** (covers: Flocculus; Nodule of vermis): Oldest part of the cerebellum on its under-surface. Balance and keeping the eyes steady during head movement. Nursing: Damage causes unsteady trunk and nystagmus: high falls risk.
- [ ] **Vermis of the cerebellum** (covers: Lingula of cerebellum; Central lobule; Wing of central lobule; Culmen; Declive; Folium of vermis; Tuber of vermis; Pyramis of vermis; Uvula of vermis): Middle worm-like part of the cerebellum, divided into small lobules. Coordinates the trunk and posture and walking. Nursing: Damaged by long-term alcohol use: wide unsteady gait. Assist walking and use a walker as advised.
- [ ] **Hemisphere of the cerebellum** (covers: Anterior quadrangular lobule; Posterior quadrangular lobule; Superior semilunar lobule; Inferior semilunar lobule; Gracile lobule; Biventral lobule): Lobule of the side part of the cerebellum. Coordinates movement of the limbs on the same side. Nursing: Damage causes clumsiness, intention tremor and past-pointing on the same side: test with finger-to-nose and heel-to-shin.
- [ ] **Anterior horn of spinal cord**: Front part of the grey matter of the spinal cord. Holds the motor neurones that move the skeletal muscles. Nursing: Destroyed in polio and ALS: floppy weakness and muscle wasting. Polio vaccination prevents it.
- [ ] **Posterior horn of spinal cord**: Back part of the grey matter of the spinal cord. Receives sensory signals, including pain. Nursing: The site where spinal opioids and the pain gate act.
- [ ] **White matter of spinal cord**: Outer part of the spinal cord made of ascending and descending tracts. Carries signals between the brain and body. Nursing: Cord injury cuts these tracts: assess motor and sensory level and log-roll until the spine is cleared.
- [ ] **Central canal of the spinal cord** (covers: Central canal): Tiny channel in the centre of the spinal cord. Continuous with the fourth ventricle; holds cerebrospinal fluid. Nursing: Widening (syringomyelia) causes loss of pain and temperature sensation in a cape over the shoulders.

### skeletal (`wwwroot/data/anatomy/notes/skeletal.json`)

Draft content

- [ ] **Frontal bone**: Flat bone of the forehead that forms the roof of the orbits and the front of the cranial vault. Protects the frontal lobes and gives the forehead and brow ridges their shape. Nursing: Forehead swelling or a depressed area after a fall needs a neuro check (GCS, pupils). The forehead is a reliable site to assess skin turgor in older adults and a site for temporal-artery thermometers nearby.
- [ ] **Frontal sinus** (covers: Sinus of frontal bone): Air-filled cavity inside the frontal bone above the eyes, draining into the middle meatus of the nose. Lightens the skull, warms and humidifies air and adds resonance to the voice. Nursing: Sinusitis causes pain and tenderness over the forehead that worsens when bending forward. Steam inhalation and fluids help drainage.
- [ ] **Parietal bone**: Paired flat bone forming most of the roof and sides of the cranium, joined at the sagittal and coronal sutures. Protects the parietal lobes of the brain. Nursing: In infants the anterior fontanelle lies between the two parietal and frontal bones: a bulging fontanelle suggests raised intracranial pressure, a sunken one suggests dehydration.
- [ ] **Occipital bone**: Bone at the back and base of the skull, with the foramen magnum through which the spinal cord passes. Protects the cerebellum and occipital lobes and forms the joint with the atlas (atlanto-occipital joint). Nursing: Bedridden patients get pressure injuries over the occiput, especially infants and patients with cervical collars: check the back of the head when repositioning.
- [ ] **Temporal bone**: Paired bone at the side and base of the skull that holds the middle and inner ear and the mastoid process. Houses the organs of hearing and balance and forms the jaw joint with the mandible. Nursing: Bruising behind the ear (Battle's sign) or fluid from the ear after head injury suggests a basal skull fracture: do not pack the ear, report it. Mastoiditis can follow untreated otitis media.
- [ ] **Sphenoid bone**: Butterfly-shaped bone in the middle of the skull base, with the sella turcica that cradles the pituitary gland. Links the bones of the cranial floor and forms part of the orbits. Nursing: The pituitary is reached through the sphenoid in transsphenoidal surgery: after it, the patient avoids blowing the nose, sneezing with the mouth closed and bending over, and clear nasal drip is checked for glucose (CSF leak).
- [ ] **Sphenoid sinus** (covers: Sinus of sphenoid bone): Air cavity inside the body of the sphenoid bone, behind the nasal cavity. Lightens the skull and drains into the back of the nasal cavity. Nursing: Close to the optic nerves and pituitary, so sphenoid sinusitis can cause deep headache; it is the route of transsphenoidal pituitary surgery.
- [ ] **Ethmoid bone**: Light, spongy bone between the orbits that forms the roof of the nasal cavity, with the cribriform plate for the olfactory nerves. Separates the nasal cavity from the brain and carries the nerves of smell. Nursing: A fracture of the cribriform plate can leak cerebrospinal fluid from the nose: never insert a nasogastric tube through the nose after a suspected basal skull fracture.
- [ ] **Ethmoid air cells** (covers: Anterior cells of ethmoid bone; Middle cells of ethmoid bone; Posterior cells of ethmoid bone): Groups of small air cells in the ethmoid bone between the nose and the orbit. Make up the ethmoid sinuses, which drain into the nasal cavity. Nursing: Ethmoid sinusitis can spread to the orbit: swelling and redness around the eye with fever (periorbital cellulitis) in a child needs urgent review.
- [ ] **Nasal bone** (Filipino: buto ng ilong): Small paired bones forming the bridge of the nose. Support the upper part of the external nose. Nursing: A broken nose bleeds easily: sit the patient up, lean forward and pinch the soft part of the nose for 10 minutes; watch for a septal haematoma.
- [ ] **Lacrimal bone**: Smallest facial bone, in the inner wall of the orbit. Holds the lacrimal sac and the canal that drains tears into the nose. Nursing: Explains why eye drops can be tasted: pressing the inner corner of the eye for a minute after drops reduces drainage into the nose and body.
- [ ] **Inferior nasal concha** (covers: Inferior nasal concha bone): Curved bone on each side wall of the nasal cavity. Increases the surface area of the nasal mucosa to warm and humidify inspired air. Nursing: Swollen conchae block the nose in rhinitis. When inserting a nasal tube, direct it straight back along the floor of the nose, under the concha, not upwards.
- [ ] **Vomer**: Thin flat bone forming the lower back part of the nasal septum. Divides the nasal cavity into left and right. Nursing: A deviated septum can make one nostril unsuitable for a nasogastric tube or nasal cannula; check which side breathes more easily.
- [ ] **Septal cartilage** (covers: Nasal septal cartilage): Cartilage forming the front part of the nasal septum. Supports the nose and divides the nostrils. Nursing: Kiesselbach's area on the front of the septum is the usual source of nosebleeds. Long use of nasal cannula or tubes can cause pressure sores here.
- [ ] **Lateral nasal cartilage** (covers: Lateral process of nasal septal cartilage): Wing of cartilage extending from the septal cartilage to the side of the nose. Shapes and supports the middle part of the external nose. Nursing: Pressure from oxygen masks and NIV interfaces often damages the skin over the nasal bridge: use padding and check the skin regularly.
- [ ] **Alar cartilage** (covers: Major alar cartilage): Curved cartilage forming the shape of each nostril. Keeps the nostril open during breathing. Nursing: Nasal flaring, the alae moving out with each breath, is a sign of respiratory distress, especially in infants and children.
- [ ] **Maxilla**: Paired upper jaw bone that holds the upper teeth and forms the floor of the orbit and most of the hard palate. Supports the upper teeth, the cheeks and the nose and contains the maxillary sinus. Nursing: Facial fractures through the maxilla can compromise the airway. Upper tooth abscesses can spread into the maxillary sinus.
- [ ] **Palatine bone**: L-shaped bone forming the back of the hard palate and part of the nasal cavity. Separates the mouth from the nose at the back of the hard palate. Nursing: A cleft palate is a failure of the palate to fuse: feed upright with special nipples and watch for aspiration and ear infections.
- [ ] **Zygomatic bone**: Cheekbone, forming the prominence of the cheek and the outer wall of the orbit. Gives the face its width and protects the eye from the side. Nursing: Cheek fractures can trap eye muscles and cause double vision. Prone positioning causes pressure injuries over the cheekbones.
- [ ] **Mandible** (Filipino: panga): The lower jaw, the only movable bone of the skull, holding the lower teeth. Moves at the temporomandibular joint for chewing and speech. Nursing: The jaw thrust opens the airway without moving the neck in suspected spinal injury. After jaw wiring, keep wire cutters at the bedside in case of vomiting.
- [ ] **Hyoid bone**: U-shaped bone in the front of the neck, not joined to any other bone, above the larynx. Anchors the tongue and muscles of swallowing and lifts the larynx during swallowing. Nursing: A fractured hyoid suggests strangulation. Watching the larynx rise when the patient swallows is part of a bedside swallow screen.
- [ ] **Malleus (hammer)** (covers: Malleus): First of the three ear ossicles, attached to the eardrum. Passes eardrum vibrations to the incus. Nursing: Its handle shows on otoscopy as a line on the eardrum; a bulging red drum that hides it suggests acute otitis media.
- [ ] **Incus (anvil)** (covers: Incus): Middle ear ossicle between the malleus and the stapes. Transmits and amplifies sound vibrations. Nursing: Chronic middle ear infection can erode the ossicles and cause conductive hearing loss.
- [ ] **Stapes (stirrup)** (covers: Stapes): Smallest bone in the body, fitting into the oval window of the inner ear. Transfers vibrations into the fluid of the cochlea. Nursing: In otosclerosis the stapes fixes in place and hearing falls. After stapedectomy the patient avoids nose blowing and sudden head movement.
- [ ] **Atlas (C1 vertebra)** (covers: Atlas (C1)): First cervical vertebra, a ring without a body that supports the skull. Allows nodding of the head at the atlanto-occipital joint. Nursing: Injury at C1 to C2 can stop breathing: keep the neck in line with manual stabilisation or a collar after head and neck trauma until cleared.
- [ ] **Axis (C2 vertebra)** (covers: Axis (C2)): Second cervical vertebra, with the dens (odontoid process) that projects up into the atlas. Lets the head turn from side to side around the dens. Nursing: A dens fracture is a common neck injury in older adults after a fall; it can be missed if neck pain is not reported. Log-roll and keep spinal precautions.
- [ ] **Sacrum**: Triangular bone of five fused vertebrae between the hip bones, forming the back of the pelvis. Transfers the weight of the upper body to the pelvis through the sacroiliac joints. Nursing: The sacrum is the most common site of pressure injuries: turn bedridden patients at least every 2 hours and keep the skin clean and dry.
- [ ] **Coccyx**: Tailbone, three to five small fused vertebrae at the bottom of the spine. Attachment for pelvic floor muscles and ligaments; bears weight when sitting leaning back. Nursing: Pressure injuries form over the coccyx in patients sitting up in bed for long periods. A pilonidal sinus can form in the skin over it.
- [ ] **Manubrium of sternum**: Upper part of the breastbone, joined to the clavicles and the first ribs. Anchors the shoulder girdle to the trunk. Nursing: The sternal angle where the manubrium meets the body marks the second rib: use it to count ribs and intercostal spaces when auscultating or placing ECG leads.
- [ ] **Body of sternum**: Long middle part of the breastbone, joined to the costal cartilages of ribs 2 to 7. Protects the heart and forms the front of the chest wall. Nursing: Chest compressions are done on the lower half of the sternum, 5 to 6 cm deep in adults. Sternal wound care follows cardiac surgery: no lifting or pushing up with the arms.
- [ ] **Xiphoid process**: Small pointed tip at the bottom of the sternum. Attachment for the diaphragm and abdominal muscles. Nursing: Keep the hands above it during CPR: pressing on the xiphoid can injure the liver.
- [ ] **First rib** (Filipino: tadyang): Shortest and most curved rib, lying under the clavicle. Protects the apex of the lung and the vessels to the arm. Nursing: A first-rib fracture means high-energy trauma; watch for injury to the subclavian vessels and the lung apex.
- [ ] **Second rib** (Filipino: tadyang): Rib that joins the sternum at the sternal angle. Part of the upper chest wall cage. Nursing: Find the second rib next to the sternal angle; the second intercostal space is used for needle decompression of a tension pneumothorax (midclavicular line) and to hear the aortic and pulmonic areas.
- [ ] **Eleventh rib** (Filipino: tadyang) (covers: Eleventh rib; Twelfth rib): Floating ribs: short ribs whose front ends do not reach the sternum. Protect the back of the kidneys. Nursing: Pain and tenderness at the costovertebral angle below the 12th rib suggests pyelonephritis; a kidney biopsy is done just below it.
- [ ] **Clavicle**: Collarbone, an S-shaped bone between the sternum and the scapula. Holds the shoulder away from the trunk so the arm can move freely. Nursing: The most commonly broken bone in newborns (shoulder dystocia) and after falls on the outstretched hand. Subclavian central lines are placed below its middle third.
- [ ] **Scapula**: Shoulder blade, a flat triangular bone on the upper back. Forms the shoulder joint with the humerus and anchors the rotator cuff muscles. Nursing: Lower edge (inferior angle) is about at the 7th rib: a landmark for posterior lung auscultation and thoracentesis below it.
- [ ] **Humerus**: Long bone of the upper arm, from the shoulder to the elbow. Lever for the shoulder and elbow movements; attachment of the deltoid, biceps and triceps. Nursing: A fracture of its shaft can injure the radial nerve (wrist drop). The deltoid over the upper humerus is an IM injection site for small volumes.
- [ ] **Radius**: Forearm bone on the thumb side. Rotates around the ulna to turn the palm up and down; forms most of the wrist joint. Nursing: The radial pulse is felt over its lower end. A distal radius (Colles') fracture after a fall on the outstretched hand is common in older women with osteoporosis: check circulation, movement and sensation below a cast.
- [ ] **Ulna**: Forearm bone on the little-finger side, forming the point of the elbow (olecranon). Forms the hinge of the elbow with the humerus. Nursing: The ulnar nerve passes behind its upper end (the funny bone). In an arm cast check for tingling in the little finger.
- [ ] **Scaphoid bone**: Boat-shaped carpal bone at the base of the thumb. Links the two rows of carpal bones. Nursing: Tenderness in the anatomical snuffbox after a fall needs an X-ray: a missed scaphoid fracture can lose its blood supply (avascular necrosis).
- [ ] **Lunate bone**: Crescent-shaped carpal bone in the middle of the proximal row. Articulates with the radius in wrist movement. Nursing: The most commonly dislocated carpal bone; a dislocation can press on the median nerve.
- [ ] **Triquetrum bone**: Pyramid-shaped carpal bone on the little-finger side. Part of the wrist joint, with the pisiform in front of it. Nursing: Can chip off in falls on the back of the hand; pain on the ulnar side of the wrist.
- [ ] **Pisiform bone**: Small pea-shaped bone in the tendon of flexor carpi ulnaris, on the palm side of the wrist. Improves the pull of the tendon that flexes the wrist. Nursing: Landmark for the ulnar artery and nerve at the wrist; the ulnar artery is checked in the Allen test before radial artery puncture.
- [ ] **Trapezium bone**: Carpal bone at the base of the thumb. Forms the saddle joint that lets the thumb oppose. Nursing: Osteoarthritis of this joint causes thumb pain in older adults; adapted tools help with gripping.
- [ ] **Trapezoid bone**: Small carpal bone at the base of the index finger. Supports the second metacarpal. Nursing: Part of the carpal arch through which the median nerve runs (carpal tunnel).
- [ ] **Capitate bone**: Largest carpal bone, in the centre of the wrist. Keystone of the wrist; supports the third metacarpal. Nursing: Forms the floor of the carpal tunnel; swelling here can compress the median nerve.
- [ ] **Hamate bone**: Wedge-shaped carpal bone with a hook on the little-finger side. Its hook anchors the flexor retinaculum of the carpal tunnel. Nursing: The hook can break in golfers and batters; the ulnar nerve passes beside it (Guyon's canal).
- [ ] **Hip bone** (Filipino: balakang): Large flat bone made of the ilium, ischium and pubis, fused at the acetabulum. Forms the pelvis with the sacrum, carries the weight of the trunk to the legs and protects the pelvic organs. Nursing: The iliac crest and anterior superior iliac spine are landmarks for the ventrogluteal injection site. Pelvic fractures can bleed heavily: watch for shock.
- [ ] **Femur** (Filipino: buto ng hita): Thigh bone, the longest and strongest bone in the body. Carries body weight from the hip to the knee. Nursing: A hip (femoral neck) fracture in an older adult shows a shortened, externally rotated leg. A femoral shaft fracture can lose over a litre of blood; watch for fat embolism in the first days.
- [ ] **Patella**: Kneecap, a sesamoid bone in the quadriceps tendon. Improves the leverage of the quadriceps in straightening the knee. Nursing: Tapping the patellar tendon below it tests the knee-jerk reflex (L3 to L4). Kneeling patients get pressure injuries over it.
- [ ] **Tibia**: Shinbone, the larger bone of the lower leg. Carries body weight from the knee to the ankle. Nursing: Its front edge lies just under the skin, so open fractures are common. Watch for compartment syndrome after tibial fractures: pain out of proportion and pain on stretching the toes. The proximal tibia is an intraosseous access site in emergencies.
- [ ] **Fibula**: Thin bone on the outer side of the lower leg. Anchors muscles and forms the outer ankle (lateral malleolus). Nursing: The common fibular nerve winds around its neck below the knee: tight casts, splints or lying on the side can cause foot drop. Pad the outer knee.
- [ ] **Talus**: Ankle bone that sits between the tibia and fibula and the heel bone. Transfers body weight from the leg to the foot and forms the ankle joint. Nursing: Its blood supply is poor, so fractures may heal slowly or not at all; keep weight off as ordered.
- [ ] **Calcaneus**: Heel bone, the largest bone of the foot. Takes the weight of the body when standing and anchors the Achilles tendon. Nursing: The heel is a common site of pressure injuries: float the heels off the bed with a pillow under the calves. Heel-prick blood tests in newborns use its sides.
- [ ] **Navicular bone**: Boat-shaped tarsal bone on the inner side of the foot. Keystone of the medial arch of the foot. Nursing: Stress fractures happen in runners; midfoot pain on weight bearing needs review.
- [ ] **Cuboid bone**: Cube-shaped tarsal bone on the outer side of the foot. Supports the lateral arch of the foot. Nursing: Part of the foot assessed in diabetic foot checks for deformity and pressure points.
- [ ] **Cuneiform bones** (covers: Medial cuneiform bone; Intermediate cuneiform bone; Lateral cuneiform bone): Three wedge-shaped tarsal bones in front of the navicular. Form the transverse arch of the foot and support the first three metatarsals. Nursing: Midfoot (Lisfranc) injuries here are easy to miss; diabetic neuropathy can collapse the midfoot (Charcot foot).
- [ ] **Sesamoid bones of foot**: Two small bones in the tendon under the head of the first metatarsal. Protect the tendon and help the big toe push off. Nursing: A common site of pressure and ulcers in diabetic feet: inspect the sole under the big toe daily.
- [ ] **Thyroid cartilage**: Largest cartilage of the larynx, forming the Adam's apple. Protects the vocal cords and anchors them in front. Nursing: Landmark for the neck: the cricothyroid membrane just below it is the site of an emergency cricothyroidotomy.
- [ ] **Cricoid cartilage**: Complete ring of cartilage at the bottom of the larynx, above the trachea. Holds the airway open and anchors the arytenoids. Nursing: The narrowest part of a young child's airway; a tracheostomy is made two rings below it.
- [ ] **Arytenoid cartilage**: Paired small pyramid-shaped cartilages on top of the cricoid at the back of the larynx. Move the vocal cords to open and close the glottis. Nursing: Can be dislocated by intubation: hoarseness after extubation that does not settle needs review.
- [ ] **Corniculate cartilage**: Small cone of cartilage on top of each arytenoid. Supports the folds at the back of the laryngeal opening. Nursing: Seen during laryngoscopy as small bumps behind the vocal cords, a landmark when intubating.
- [ ] **Cervical vertebra C$1** (pattern `^Vertebra C([3-6])$`): Typical cervical vertebra of the neck, with a small body, a split spinous process and holes in the transverse processes for the vertebral artery. Supports and moves the head and protects the cervical spinal cord. Nursing: Cervical cord injury at C$1 can affect breathing (the phrenic nerve comes from C3 to C5) and all four limbs: keep the spine in line and log-roll until cleared.
- [ ] **Cervical vertebra C7 (vertebra prominens)** (pattern `^Vertebra C7$`): Last cervical vertebra, with the long spinous process felt at the base of the neck. Joins the neck to the thoracic spine. Nursing: Its spinous process is the easiest landmark for counting down the spine, for example to find the posterior lung zones.
- [ ] **Thoracic vertebra T$1** (pattern `^Vertebra T(\d+)$`): Thoracic vertebra with facets for the ribs and a long spinous process pointing down. Supports the trunk, joins the ribs at the back and protects the thoracic spinal cord. Nursing: Osteoporotic compression fractures of the thoracic spine cause height loss and kyphosis in older adults. A cord injury at T$1 spares the arms but affects the trunk and legs.
- [ ] **Lumbar vertebra L$1** (pattern `^Vertebra L(\d)$`): Large lumbar vertebra of the lower back, with a thick body to carry body weight. Carries the weight of the upper body and allows bending of the lower back. Nursing: Lumbar puncture is done between L3 and L4 or L4 and L5, below the end of the spinal cord. Lift with bent knees and a straight back to protect the lumbar spine.
- [ ] **Costal cartilage of the $1 rib** (pattern `^Costal cartilage of (first|second|third|fourth|fifth|sixth|seventh) rib$`): Bar of hyaline cartilage joining the front of the $1 rib directly to the sternum. Gives the chest wall the flexibility it needs for breathing. Nursing: Inflammation where the cartilages meet the sternum (costochondritis) causes chest pain that hurts on pressing; it still needs cardiac causes ruled out first.
- [ ] **Costal cartilage of the $1 rib** (pattern `^Costal cartilage of (eighth|ninth|tenth) rib$`): Cartilage of a false rib that joins the cartilage of the rib above instead of the sternum, forming the costal margin. Forms the lower edge of the chest wall and lets it expand. Nursing: The costal margin is a landmark for the liver and spleen: a palpable spleen below the left costal margin is enlarged.
- [ ] **$1 rib** (Filipino: tadyang) (pattern `^(Third|Fourth|Fifth|Sixth|Seventh) rib$`): True rib: joined to the spine at the back and to the sternum in front by its own costal cartilage. Protects the heart and lungs and rises with each breath. Nursing: Rib fractures make breathing painful, so patients breathe shallowly and risk pneumonia: give analgesia and encourage deep breathing and coughing with a pillow splint.
- [ ] **$1 rib** (Filipino: tadyang) (pattern `^(Eighth|Ninth|Tenth) rib$`): False rib: its cartilage joins the cartilage above rather than the sternum. Protects the liver on the right and the spleen on the left. Nursing: A fracture of the lower ribs can injure the liver or spleen: watch for abdominal pain and signs of bleeding.
- [ ] **$1 metacarpal** (pattern `^(First|Second|Third|Fourth|Fifth) metacarpal bone$`): One of the five long bones of the palm; the first belongs to the thumb and the fifth to the little finger. Forms the palm and the knuckles with the fingers. Nursing: A broken fifth metacarpal (boxer's fracture) follows punching. The back of the hand over the metacarpals is a common IV site.
- [ ] **$1 metatarsal** (pattern `^(First|Second|Third|Fourth|Fifth) metatarsal bone$`): One of the five long bones of the forefoot. Forms the forefoot and carries weight during push-off. Nursing: The heads of the metatarsals on the sole are pressure points where diabetic foot ulcers form: inspect them daily and wear proper footwear.
- [ ] **$1 phalanx of the $2 finger** (pattern `^(Proximal|Middle|Distal) phalanx of (first|second|third|fourth|fifth) finger of hand$`): One of the small long bones of the fingers ($1 row); the thumb has only a proximal and a distal phalanx. Lets the fingers bend for grip and fine movement. Nursing: Fingertips are used for capillary refill, pulse oximetry and glucose checks. Clubbing over the distal phalanx suggests chronic hypoxia.
- [ ] **$1 phalanx of the $2 toe** (pattern `^(Proximal|Middle|Distal) phalanx of (first|second|third|fourth|fifth) finger of foot$`): One of the small bones of the toes ($1 row); the big toe has only two phalanges. Helps balance and push-off when walking. Nursing: Toes are checked for colour, warmth and capillary refill below a leg cast and in peripheral vascular disease; trim nails straight across in diabetes.
- [ ] **$1 $2 incisor** (Filipino: ngipin) (pattern `^(Upper|Lower) (medial|lateral) incisor$`): Chisel-shaped front tooth with one root. Bites and cuts food. Nursing: Check for loose front teeth before intubation and in oral care; they can be knocked out by a laryngoscope and inhaled.
- [ ] **$1 canine** (Filipino: pangil) (pattern `^(Upper|Lower) canine$`): Pointed tooth with the longest root, at the corner of the mouth. Grips and tears food. Nursing: Part of the oral assessment: dental pain and caries affect nutrition, especially in children and older adults.
- [ ] **$1 $2 premolar** (Filipino: ngipin) (pattern `^(Upper|Lower) (first|second) premolar$`): Tooth with two cusps between the canine and the molars. Crushes and grinds food. Nursing: Daily oral care with a soft toothbrush prevents caries and gum disease; poor oral hygiene raises the risk of aspiration pneumonia in ventilated patients.
- [ ] **$1 $2 molar** (Filipino: bagang) (pattern `^(Upper|Lower) (first|second) molar tooth$`): Large back tooth with several cusps and roots. Grinds food before swallowing. Nursing: A lower molar abscess can spread into the floor of the mouth (Ludwig's angina) and threaten the airway; swelling under the jaw with drooling is urgent.

### visceral (`wwwroot/data/anatomy/notes/visceral.json`)

Draft content

- [ ] **Parotid gland** (covers: Parotid gland; (Accessory parotid gland)): Largest salivary gland, in front of and below the ear; the facial nerve passes through it. Makes watery saliva that starts digestion of starch. Nursing: Swollen in mumps. Dehydrated, NPO and older patients with poor mouth care can get bacterial parotitis: give regular oral care and fluids.
- [ ] **Parotid duct**: Duct from the parotid gland across the cheek, opening opposite the upper second molar. Carries saliva into the mouth. Nursing: Its opening on the inner cheek swells and reddens in parotitis.
- [ ] **Submandibular gland**: Salivary gland under the jaw. Makes most of the saliva at rest. Nursing: Stones block it, causing painful swelling at mealtimes.
- [ ] **Submandibular duct**: Duct from the submandibular gland opening under the tongue. Carries saliva to the floor of the mouth. Nursing: The most common site of salivary stones.
- [ ] **Sublingual gland**: Smallest major salivary gland, under the tongue. Makes thick mucous saliva. Nursing: The rich blood supply under the tongue is why sublingual drugs (nitroglycerin) act fast: the tablet must dissolve, not be swallowed.
- [ ] **Tongue** (Filipino: dila): Muscular organ on the floor of the mouth covered with taste buds. Taste, chewing, swallowing and speech. Nursing: In an unconscious patient it falls back and blocks the airway: head tilt-chin lift or jaw thrust. Check it for dryness (dehydration), pallor and cyanosis.
- [ ] **Gingiva (gums)** (Filipino: gilagid) (covers: Gingiva): Soft tissue around the necks of the teeth. Protects the roots of the teeth and the bone. Nursing: Bleeding gums occur with gingivitis, scurvy, leukaemia and low platelets; phenytoin causes gum overgrowth. Use a soft toothbrush when platelets are low.
- [ ] **Soft palate and uvula** (covers: Soft palate; Uvula of palate): Muscular back part of the roof of the mouth with the uvula hanging from it. Rises during swallowing and speech to close off the nose. Nursing: Check that the uvula rises in the middle on saying 'ah' (CN IX and X). Weak palate lets fluid come out of the nose when swallowing.
- [ ] **Nasal mucosa** (covers: Mucosa of nasal cavity): Moist lining of the nose, rich in blood vessels. Warms, moistens and filters the air we breathe. Nursing: Nosebleeds usually come from the front of the septum: sit forward and pinch the soft nose for 10 minutes. Humidify oxygen at high flow to prevent drying.
- [ ] **Epiglottis**: Leaf-shaped flap of cartilage above the larynx. Covers the airway when swallowing so food goes into the oesophagus. Nursing: Epiglottitis in a child (drooling, tripod position, muffled voice): do not examine the throat or lie the child down; call for airway help.
- [ ] **Pleura**: Thin double membrane around each lung (visceral) and lining the chest wall (parietal), with a little fluid between. Lets the lungs glide as they move with breathing. Nursing: Air between the layers is a pneumothorax and fluid is a pleural effusion; both may need a chest drain. Pleurisy causes sharp pain on breathing in.
- [ ] **Greater omentum**: Apron of fatty peritoneum hanging from the stomach over the intestines. Stores fat and walls off infection in the abdomen. Nursing: It can wrap around an inflamed appendix to limit peritonitis.
- [ ] **Lesser omentum**: Fold of peritoneum between the liver and the small curve of the stomach. Carries the bile duct, hepatic artery and portal vein at its free edge. Nursing: A landmark in gallbladder and stomach surgery.
- [ ] **Mesocolon**: Fold of peritoneum attaching parts of the colon to the back of the abdomen. Holds the colon and carries its blood vessels. Nursing: A long sigmoid mesocolon allows twisting (volvulus): abdominal distension and no stool.
- [ ] **Meso-appendix**: Small fold of peritoneum holding the appendix. Carries the appendicular artery. Nursing: Tied off during appendicectomy.
- [ ] **Taenia coli** (covers: Free taenia; Mesocolic taenia; Omental taenia): Three bands of longitudinal muscle running along the colon. Bunch the colon into pouches (haustra). Nursing: They meet at the base of the appendix, which helps surgeons find it.
- [ ] **Common bile duct** (covers: Bile duct): Duct from the junction of the hepatic and cystic ducts to the duodenum. Carries bile from the liver and gallbladder to the gut. Nursing: A stone here causes jaundice, dark urine and pale stools; with fever and pain (Charcot's triad) it is cholangitis, an emergency. A T-tube may drain it after surgery.
- [ ] **Renal pelvis**: Funnel inside the kidney collecting urine and leading into the ureter. Collects urine from the kidney. Nursing: Blockage makes it swell (hydronephrosis). Kidney infection (pyelonephritis) causes flank pain, fever and costovertebral angle tenderness.
- [ ] **Urethra**: Tube carrying urine from the bladder to outside (about 4 cm in women, 20 cm in men). Drains urine; in men it also carries semen. Nursing: The short female urethra is why women get more UTIs: wipe front to back. Insert catheters with strict aseptic technique.
- [ ] **Epididymis**: Coiled tube along the back of each testis. Stores sperm while they mature. Nursing: Epididymitis causes a painful swollen scrotum, often with a UTI or STI; elevating the scrotum relieves pain (unlike torsion).
- [ ] **Ductus (vas) deferens** (covers: Ductus deferens): Muscular tube from the epididymis through the inguinal canal to the prostate. Carries sperm to the urethra. Nursing: Cut and tied in vasectomy; sperm remain for some weeks so other contraception is needed until a test is clear.
- [ ] **Seminal vesicle** (covers: Seminal gland): Paired gland behind the bladder. Adds fructose-rich fluid to semen. Nursing: Makes most of the volume of semen.
- [ ] **Ejaculatory duct**: Short duct through the prostate formed by the ductus deferens and seminal vesicle. Carries semen into the urethra. Nursing: Passes through the prostate, which an enlarged prostate can squeeze.
- [ ] **Erectile tissue of the penis** (covers: Corpus cavernosum of penis; Corpus spongiosum of penis): Spongy tissue in the penis: two corpora cavernosa on top and the corpus spongiosum around the urethra. Fills with blood for erection. Nursing: Priapism (erection lasting more than 4 hours, as in sickle cell disease) is an emergency.
- [ ] **Glans penis**: Rounded tip of the penis with the urethral opening. Sensitive tip; ends the urethra. Nursing: Clean under the foreskin during catheter care and return the foreskin afterwards to prevent paraphimosis.
- [ ] **Anterior pituitary** (covers: Adenohypophysis): Front lobe of the pituitary gland in the sella turcica. Makes GH, ACTH, TSH, FSH, LH and prolactin, which control other glands. Nursing: Severe bleeding after birth can damage it (Sheehan's syndrome: no milk, tiredness). After pituitary surgery watch for CSF leak from the nose.
- [ ] **Posterior pituitary** (covers: Neurohypophysis): Back lobe of the pituitary, an extension of the hypothalamus. Releases ADH (water balance) and oxytocin (labour and milk let-down). Nursing: Too little ADH causes diabetes insipidus (lots of dilute urine); too much causes SIADH (low sodium). Monitor intake, output and sodium after head injury.
- [ ] **Pineal gland**: Small pine-cone shaped gland at the back of the third ventricle. Makes melatonin, which regulates the sleep-wake cycle. Nursing: Keeping lights low at night and daylight in the day supports sleep and reduces delirium in hospital.

## PNLE practice questions

`wwwroot/data/pnle/questions.json`: 60 original questions, not taken from review books. Draft content. The bank is reviewed as a whole; tick each question whose stem, key and rationale are correct.

- [ ] **pnle-01** (NP3, Care of Clients with Oxygenation Problems): Nurse Maria is assessing a 58-year-old male with chronic COPD presenting with severe tachypnea (RR 30/min), pursed-lip breathing, and SpO₂ 88% on room air. The physician writes an order for oxygen therapy. Which of the following delivery methods should the nurse prepare first?
  - A. Nasal cannula delivering oxygen at 6 L/min
  - B. Venturi mask set precisely at 28% FiO₂
  - C. Non-rebreather mask at 15 L/min with fully inflated reservoir bag **(key)**
  - D. Simple face mask at 4 L/min
  - E. Mechanical ventilator with 100% FiO₂ endotracheal intubation
  - Rationale: In acute severe hypoxemia (SpO₂ < 90%) with respiratory exhaustion, the immediate priority is reversing tissue hypoxia via high-flow oxygen (Non-rebreather mask at 10–15 L/min). Although CO₂ retention is a concern in COPD, oxygenation takes absolute precedence over hypoventilation fears during acute emergencies.
- [ ] **pnle-02** (NP1, Infectious & Communicable Disease Nursing): During a dengue outbreak in a rural barangay, a 9-year-old child presents on the 4th day of illness with temperature dropping from 39.5°C to 37.1°C. The mother is relieved that the fever has subsided. How should the community health nurse accurately respond?
  - A. Discharge the patient with advice to increase oral fluids and return if fever recurs
  - B. Reassure the mother that defervescence marks the beginning of the recovery phase
  - C. Advise immediate admission because the critical phase of plasma leakage begins upon defervescence **(key)**
  - D. Administer oral aspirin 300 mg to prevent platelet aggregation
  - E. Prescribe broad-spectrum oral amoxicillin to treat secondary bacterial infections
  - Rationale: Per DOH Dengue Guidelines, the Critical Phase begins at the time of defervescence (Day 3–7 of illness). This is the window where vascular permeability and plasma leakage peak, precipitating dengue shock and severe hemorrhage. Discharging or reassuring the mother at this stage is a catastrophic clinical omission.
- [ ] **pnle-03** (NP2, Maternal & Child Nursing (NCM 107)): A primiparous client delivers a 3.8 kg infant 20 minutes ago. While assessing the perineum, the nurse notes continuous bright red trickle of vaginal bleeding. Fundal palpation reveals a firm, contracted uterus located at the level of the umbilicus. What is the nurse's priority action?
  - A. Perform vigorous bimanual fundal massage
  - B. Notify the physician and prepare for inspection of cervical and vaginal lacerations **(key)**
  - C. Increase the rate of the Oxytocin IV infusion
  - D. Apply warm compress to the suprapubic area
  - E. Administer Methylergonovine 0.2 mg IM immediately
  - Rationale: When continuous vaginal bleeding occurs in the presence of a firm, contracted uterus, the source is NOT uterine atony. It is almost certainly a cervical, vaginal, or perineal laceration requiring direct visual speculum inspection and surgical repair.
- [ ] **pnle-04** (NP3, Pharmacological & Parenteral Therapy): Nurse Carlo is administering intravenous potassium chloride (KCl) 20 mEq in 500 mL D5W to a patient with severe hypokalemia (serum K⁺ 2.8 mEq/L). Which nursing intervention is mandatory to ensure patient safety?
  - A. Administer the solution via rapid IV push over 3 to 5 minutes
  - B. Verify urine output is at least 30 mL/hr before and during infusion **(key)**
  - C. Restrict cardiac monitoring because hypokalemia causes no dysrhythmias
  - D. Administer the IV infusion concurrently with oral spironolactone
  - E. Use a gravity IV line without an infusion pump
  - Rationale: Potassium is primarily excreted by the kidneys. If oliguria (< 30 mL/hr) or renal impairment exists, potassium will rapidly accumulate, inducing lethal hyperkalemic cardiac arrest. Furthermore, IV KCl must NEVER be given IV push or bolus.
- [ ] **pnle-05** (NP3, Infection Prevention & Control): A 45-year-old male with active pulmonary tuberculosis is admitted to the hospital. Which personal protective equipment (PPE) must the nurse don prior to entering the client's negative-pressure isolation room?
  - A. Standard three-ply surgical mask and clean non-sterile gloves
  - B. N95 particulate respirator mask fitted with a seal check **(key)**
  - C. Full sterile gown, face shield, and sterile surgical gloves
  - D. Powered air-purifying respirator (PAPR) with chemical suit
  - E. Double pair of surgical masks and shoe covers
  - Rationale: Mycobacterium tuberculosis is transmitted via droplet nuclei (< 5 microns) that remain suspended in the air. Standard surgical masks do NOT filter airborne particles. An N95 particulate respirator with a verified seal check is required under Airborne Precautions.
- [ ] **pnle-06** (NP1, Community Health Nursing: Expanded Program on Immunization): A mother brings her 6-week-old infant to the barangay health station for the first scheduled immunization. The baby received BCG and hepatitis B at birth. Which vaccines should the nurse give today?
  - A. Measles, mumps and rubella only
  - B. Pentavalent vaccine, oral polio vaccine and pneumococcal conjugate vaccine **(key)**
  - C. BCG booster and hepatitis B second dose
  - D. Inactivated polio vaccine alone
  - E. No vaccine until the infant is 3 months old
  - Rationale: Under the national immunization schedule the first doses of pentavalent (DPT-HepB-Hib), OPV and PCV are given at 6 weeks, then repeated at 10 and 14 weeks. MMR is given later, and BCG has no booster.
- [ ] **pnle-07** (NP1, Community Health Nursing: Cold chain): While checking the health centre refrigerator, the nurse finds the thermometer reading 12°C. Which action is most appropriate?
  - A. Continue using the vaccines because they are stable up to 15°C
  - B. Discard all vaccines immediately without recording
  - C. Move the vaccines to a working cold box at +2 to +8°C, record the temperature and report it before using them **(key)**
  - D. Freeze all vaccines to restore their potency
  - E. Give the vaccines quickly before the end of the day
  - Rationale: Most vaccines must be kept at +2 to +8°C. When the cold chain breaks, protect the vaccines in a proper cold box, document the exposure and report it so the supervisor can decide which vaccines are still usable (for example by the vaccine vial monitor and shake test). Freezing damages vaccines such as pentavalent and hepatitis B.
- [ ] **pnle-08** (NP1, Community Health Nursing: Family nursing): During a home visit the public health nurse notes that the family stores drinking water in an uncovered drum next to the toilet. In the typology of nursing problems in family nursing practice, this finding is classified as:
  - A. A health deficit
  - B. A health threat **(key)**
  - C. A foreseeable crisis
  - D. A stress point
  - E. A wellness state
  - Rationale: A health threat is a condition that favours disease or injury, such as unsafe water storage. A health deficit is an existing illness or failure in health, and a foreseeable crisis or stress point is an anticipated period of unusual demand on the family, such as a new baby or a death.
- [ ] **pnle-09** (NP1, Community Health Nursing: Bag technique): During a home visit, where should the nurse place the public health bag?
  - A. On the floor beside the patient's bed
  - B. On a clean, flat surface lined with the paper lining from the bag, away from children **(key)**
  - C. On the patient's bed so supplies are within reach
  - D. Inside the kitchen sink
  - E. On any chair the family offers
  - Rationale: Bag technique keeps the bag clean and prevents spreading infection between homes: it is placed on a clean, flat surface, protected by its paper lining, out of reach of children and pets, and never on the floor or the patient's bed.
- [ ] **pnle-10** (NP1, Community Health Nursing: Epidemiology): In a barangay of 5,000 people, 50 new cases of leptospirosis were reported in the month after a typhoon. This figure is best described as:
  - A. Prevalence rate
  - B. Incidence rate **(key)**
  - C. Case fatality rate
  - D. Crude death rate
  - E. Attack rate among the dead
  - Rationale: Incidence counts new cases in a population at risk over a period (here 50 per 5,000, or 10 per 1,000, in a month). Prevalence counts all existing cases, old and new, at a point in time.
- [ ] **pnle-11** (NP1, Community Health Nursing: Environmental sanitation): After a flood, a farmer asks how to avoid leptospirosis while clearing his rice field. Which advice is most important?
  - A. Drink boiled water only
  - B. Wear boots and gloves and avoid wading with open wounds; see a health worker about prophylaxis after exposure **(key)**
  - C. Sleep under an insecticide-treated net
  - D. Wash vegetables before eating
  - E. Avoid eating pork during the rainy season
  - Rationale: Leptospira enter through broken skin and mucous membranes in contact with water or soil contaminated with animal (rat) urine. Protective footwear and gloves, covering wounds and doxycycline prophylaxis after high-risk exposure as advised by DOH reduce infection.
- [ ] **pnle-12** (NP1, Community Health Nursing: Communicable disease): A 3-year-old has had watery diarrhoea for two days. He is restless and irritable, has sunken eyes, drinks eagerly, and a skin pinch goes back slowly. Using IMCI, the nurse classifies the dehydration as:
  - A. No dehydration
  - B. Some dehydration **(key)**
  - C. Severe dehydration
  - D. Persistent diarrhoea
  - E. Dysentery
  - Rationale: Two or more of restless or irritable, sunken eyes, drinks eagerly or thirsty, and slow skin pinch classify as some dehydration, managed with ORS in the clinic (Plan B) and zinc. Severe dehydration needs lethargy or unconsciousness, not able to drink, or a very slow skin pinch.
- [ ] **pnle-13** (NP1, Community Health Nursing: Health education): A mother asks how to prepare oral rehydration solution from a standard ORS sachet. The correct instruction is:
  - A. Mix the sachet in one glass of water
  - B. Mix the whole sachet in the amount of clean water stated on the packet (usually 1 litre), and make a fresh batch every 24 hours **(key)**
  - C. Add sugar and salt to taste
  - D. Dissolve the sachet in fruit juice for better taste
  - E. Boil the solution after mixing
  - Rationale: Too little water makes the solution hypertonic and can worsen diarrhoea. Use the full volume of clean water stated on the sachet and discard unused solution after 24 hours.
- [ ] **pnle-14** (NP1, Community Health Nursing: Tuberculosis programme): A patient on treatment for drug-susceptible pulmonary TB tells the barangay health worker that his urine is orange-red. The nurse should explain that:
  - A. He must stop rifampicin immediately
  - B. This is an expected, harmless effect of rifampicin **(key)**
  - C. He has developed kidney failure
  - D. The tablets are expired
  - E. He needs a higher dose of isoniazid
  - Rationale: Rifampicin colours urine, sweat and tears orange-red. It is harmless but can stain soft contact lenses. Stopping treatment risks relapse and drug resistance; report jaundice, vomiting or vision changes instead.
- [ ] **pnle-15** (NP1, Community Health Nursing: Levels of prevention): Which activity of the rural health unit is an example of primary prevention?
  - A. Sputum microscopy for people with a two-week cough
  - B. Rehabilitation exercises after a stroke
  - C. Tetanus-diphtheria immunization of pregnant women **(key)**
  - D. Blood sugar screening at a barangay fair
  - E. Treatment of hypertension with amlodipine
  - Rationale: Primary prevention stops disease before it starts (immunization, health education). Screening and early treatment are secondary prevention, and rehabilitation is tertiary prevention.
- [ ] **pnle-16** (NP2, Maternal Nursing: Antenatal care): A woman at 32 weeks of gestation has a BP of 150/100 mmHg on two readings, a headache and 2+ proteinuria. Which finding should the nurse report immediately as a sign of worsening pre-eclampsia?
  - A. Mild ankle oedema at the end of the day
  - B. Epigastric pain and blurred vision **(key)**
  - C. Fetal heart rate of 140 beats per minute
  - D. Increased urinary frequency
  - E. Linea nigra
  - Rationale: Epigastric or right upper quadrant pain (liver swelling) and visual disturbances signal severe pre-eclampsia and impending eclampsia or HELLP syndrome. Mild ankle oedema is common in pregnancy, and an FHR of 110-160 is normal.
- [ ] **pnle-17** (NP2, Maternal Nursing: Medication safety): A client with severe pre-eclampsia is receiving magnesium sulfate. Which finding requires the nurse to stop the infusion and notify the physician?
  - A. Respiratory rate 18 per minute
  - B. Urine output 40 mL per hour
  - C. Absent patellar reflexes and respiratory rate 10 per minute **(key)**
  - D. Feeling of warmth and flushing
  - E. BP 140/90 mmHg
  - Rationale: Loss of deep tendon reflexes, respiratory depression (RR below 12) and low urine output (below 30 mL/h) are signs of magnesium toxicity. Stop the infusion and prepare calcium gluconate, the antidote. Warmth and flushing are expected side effects.
- [ ] **pnle-18** (NP2, Maternal Nursing: Labour): During the first stage of labour, the fetal monitor shows a gradual slowing of the fetal heart rate that begins after the peak of each contraction and returns to baseline after the contraction ends. The nurse's first action is to:
  - A. Document it as a normal finding
  - B. Turn the woman to her left side, stop oxytocin if running, give oxygen as per protocol and notify the physician **(key)**
  - C. Encourage pushing to speed up delivery
  - D. Increase the oxytocin infusion
  - E. Perform vaginal examination to rupture the membranes
  - Rationale: Late decelerations suggest uteroplacental insufficiency. Improve placental blood flow (left lateral position, stop oxytocin, IV fluids, oxygen per local protocol) and report at once. Early decelerations, which mirror the contraction, are from head compression and are benign.
- [ ] **pnle-19** (NP2, Maternal Nursing: Essential Intrapartum and Newborn Care): Under the Essential Intrapartum and Newborn Care (EINC) protocol, which is the correct sequence immediately after a term baby is born crying?
  - A. Suction the mouth and nose, then clamp the cord immediately
  - B. Thoroughly dry the baby, place skin-to-skin on the mother, then clamp the cord after pulsations stop (about 1 to 3 minutes) **(key)**
  - C. Bathe the baby, weigh, then give to the mother
  - D. Clamp the cord at once and give the baby to the paediatrician
  - E. Hold the baby upside down and slap the soles
  - Rationale: EINC time-bound steps: immediate thorough drying, early skin-to-skin contact, properly timed cord clamping after pulsations stop, and non-separation for early breastfeeding. Routine suctioning and early bathing are not recommended.
- [ ] **pnle-20** (NP2, Maternal Nursing: Postpartum care): Two hours after delivery, the nurse finds the fundus boggy, 2 cm above the umbilicus and deviated to the right. The first action is to:
  - A. Massage the fundus and help the mother empty her bladder **(key)**
  - B. Give methylergonovine IV push
  - C. Prepare for hysterectomy
  - D. Apply an ice pack to the perineum
  - E. Document it as a normal finding
  - Rationale: A high fundus deviated to one side usually means a full bladder, which stops the uterus contracting and leads to atony and bleeding. Massage the fundus until firm and empty the bladder (void or catheterise), then reassess.
- [ ] **pnle-21** (NP2, Maternal Nursing: Breastfeeding): A first-time mother on day 3 says her nipples are sore and cracked. The most helpful nursing action is to:
  - A. Advise her to stop breastfeeding until the nipples heal
  - B. Observe a feed and correct the baby's latch and positioning **(key)**
  - C. Recommend formula feeding at night
  - D. Tell her to wash the nipples with soap before every feed
  - E. Limit each feed to 5 minutes
  - Rationale: Poor latch is the most common cause of sore nipples. Observe a feed and teach correct attachment (mouth wide open, more areola below the lip, chin touching the breast). Soap dries the skin and limiting feeds reduces milk supply.
- [ ] **pnle-22** (NP2, Child Nursing: Growth and development): At which age would the nurse expect a healthy infant to sit without support?
  - A. 2 months
  - B. 4 months
  - C. 6 to 8 months **(key)**
  - D. 12 months
  - E. 15 months
  - Rationale: Most infants sit without support at about 6 to 8 months. Head control comes at about 3 to 4 months, and walking alone at about 12 to 15 months.
- [ ] **pnle-23** (NP2, Child Nursing: Respiratory problems): A 3-year-old with a barking cough, hoarse voice and inspiratory stridor at rest is brought to the emergency room at night. Which action should the nurse avoid?
  - A. Keeping the child calm on the parent's lap
  - B. Giving humidified oxygen if saturation is low
  - C. Examining the throat with a tongue depressor **(key)**
  - D. Monitoring respiratory rate and oxygen saturation
  - E. Preparing nebulised epinephrine as ordered
  - Rationale: Stridor at rest means significant airway narrowing. Agitating the child or examining the throat can worsen the obstruction (and if the cause is epiglottitis, can trigger complete obstruction). Keep the child calm and upright and prepare the ordered treatment.
- [ ] **pnle-24** (NP2, Child Nursing: Fluid and electrolytes): A 10 kg child needs maintenance IV fluid. Using the Holliday-Segar method, the daily maintenance volume is:
  - A. 500 mL
  - B. 1,000 mL **(key)**
  - C. 1,500 mL
  - D. 2,000 mL
  - E. 100 mL
  - Rationale: Holliday-Segar: 100 mL/kg/day for the first 10 kg, 50 mL/kg/day for the next 10 kg, and 20 mL/kg/day for each kg above 20. A 10 kg child needs 10 × 100 = 1,000 mL a day.
- [ ] **pnle-25** (NP2, Child Nursing: Newborn care): A term newborn becomes jaundiced on the first day of life. The nurse knows that this is:
  - A. Normal physiological jaundice that needs no action
  - B. Pathological until proven otherwise and must be reported at once **(key)**
  - C. Caused by breast milk and needs formula
  - D. Expected in all babies of Filipino mothers
  - E. Treated by placing the baby in direct midday sunlight
  - Rationale: Physiological jaundice appears after 24 hours. Jaundice in the first 24 hours suggests haemolysis (for example ABO or Rh incompatibility, or G6PD deficiency, which is common in the Philippines) and needs bilirubin measurement and medical review.
- [ ] **pnle-26** (NP2, Child Nursing: Newborn screening): A mother asks why her baby's heel was pricked before discharge. The nurse explains that expanded newborn screening:
  - A. Diagnoses dengue in newborns
  - B. Detects congenital disorders such as congenital hypothyroidism, G6PD deficiency and phenylketonuria early, before signs appear, so treatment can prevent disability **(key)**
  - C. Measures the baby's blood type for future transfusions
  - D. Is only needed for premature babies
  - E. Replaces the need for immunization
  - Rationale: Newborn screening (RA 9288) is ideally done 24 to 72 hours after birth. Early treatment of conditions such as congenital hypothyroidism prevents intellectual disability, and G6PD-deficient babies avoid triggers such as certain drugs and mothballs.
- [ ] **pnle-27** (NP3, Perioperative Nursing): Before a patient signs the consent for surgery, the nurse's role is to:
  - A. Explain the risks and benefits of the operation
  - B. Witness the signature and confirm the patient understood the surgeon's explanation and is not sedated **(key)**
  - C. Sign the consent for the patient if the family agrees
  - D. Tell the patient the surgery has no risks
  - E. Give the preoperative sedative first so the patient is calm
  - Rationale: The surgeon explains the procedure, risks and alternatives. The nurse witnesses the signature and checks that the patient is competent, informed and not under the influence of sedatives; if the patient does not understand, the nurse informs the surgeon.
- [ ] **pnle-28** (NP3, Perioperative Nursing: Postoperative care): On the second day after abdominal surgery, the patient says 'something gave way' after coughing, and the nurse sees loops of bowel through the incision. The immediate action is to:
  - A. Push the bowel back into the abdomen
  - B. Cover the wound with sterile gauze soaked in warm sterile saline, place the patient in low Fowler's with knees bent, and call the surgeon **(key)**
  - C. Apply a dry dressing and tape tightly
  - D. Ask the patient to walk to reduce pressure
  - E. Give oral fluids to keep the patient hydrated
  - Rationale: Wound evisceration is a surgical emergency. Keep the organs moist with sterile saline-soaked dressings, reduce abdominal tension (low Fowler's, knees flexed), keep the patient NPO, monitor for shock and notify the surgeon. Never try to replace the organs.
- [ ] **pnle-29** (NP3, Care of Clients with Oxygenation Problems): A patient has a chest drain connected to a water-seal system. The nurse notes continuous bubbling in the water-seal chamber. This suggests:
  - A. The system is working normally
  - B. An air leak in the system or from the patient **(key)**
  - C. The lung has fully re-expanded
  - D. The suction is turned off
  - E. The tube is blocked
  - Rationale: Intermittent bubbling with breathing can be expected while a pneumothorax is draining, but continuous bubbling in the water-seal chamber means an air leak. Check the tubing and connections from the patient toward the drain and report. Tidalling stops when the lung re-expands or the tube is blocked.
- [ ] **pnle-30** (NP3, Fluid and Electrolyte Balance): A patient with chronic kidney disease has a serum potassium of 6.8 mEq/L and peaked T waves on the ECG. Which medication will the nurse prepare first to protect the heart?
  - A. Potassium chloride IV
  - B. Calcium gluconate IV **(key)**
  - C. Furosemide oral
  - D. Sodium polystyrene sulfonate enema
  - E. Spironolactone oral
  - Rationale: IV calcium gluconate stabilises the heart membrane within minutes but does not lower potassium. Insulin with dextrose and salbutamol shift potassium into cells, and binders, diuretics or dialysis remove it.
- [ ] **pnle-31** (NP3, Fluid and Electrolyte Balance): Which assessment best indicates that a patient receiving IV fluids for dehydration is improving?
  - A. Urine output of 0.5 mL/kg/hour or more and a falling heart rate **(key)**
  - B. Increased thirst
  - C. Dark concentrated urine
  - D. Rising haematocrit
  - E. Weight loss of 1 kg overnight
  - Rationale: Adequate urine output (at least 0.5 mL/kg/h in adults) and normalising heart rate and BP show improved perfusion. Daily weight is the most accurate measure of fluid balance; overnight weight loss would suggest ongoing fluid loss.
- [ ] **pnle-32** (NP3, Infection Prevention & Control): Which is the most effective single measure to prevent healthcare-associated infections?
  - A. Routine antibiotics for all admitted patients
  - B. Hand hygiene at the WHO five moments **(key)**
  - C. Wearing gloves for all patient contact instead of washing hands
  - D. Daily room fumigation
  - E. Wearing an N95 mask at all times
  - Rationale: Hand hygiene before touching a patient, before a clean or aseptic procedure, after body fluid exposure, after touching a patient and after touching patient surroundings is the most effective way to prevent cross-infection. Gloves do not replace hand hygiene.
- [ ] **pnle-33** (NP3, Immunologic Response): Ten minutes after the start of IV ceftriaxone, the patient develops wheezing, hives, and a BP of 80/50 mmHg. After stopping the infusion, the nurse should prepare to give:
  - A. Diphenhydramine orally
  - B. Epinephrine 1 mg/mL (1:1000) intramuscularly into the anterolateral thigh **(key)**
  - C. Hydrocortisone cream
  - D. Paracetamol IV
  - E. Furosemide IV
  - Rationale: Anaphylaxis is treated first with IM epinephrine (0.5 mg in adults, 0.01 mg/kg in children) into the mid anterolateral thigh, repeated after 5 minutes if needed, with oxygen, IV fluids and lying flat with legs raised. Antihistamines and steroids are only add-ons.
- [ ] **pnle-34** (NP3, Cellular Aberrations): A patient receiving chemotherapy has an absolute neutrophil count of 400 cells/mm³. Which nursing action is most appropriate?
  - A. Encourage visits from family members with colds to lift mood
  - B. Place fresh flowers in the room
  - C. Teach strict hand hygiene, avoid people with infections and report a temperature of 38°C or higher at once **(key)**
  - D. Take rectal temperatures every 4 hours
  - E. Give live vaccines to boost immunity
  - Rationale: An ANC below 500 is severe neutropenia with a high infection risk. Use protective measures, avoid rectal procedures and live vaccines, and treat fever as an emergency (neutropenic sepsis) needing cultures and antibiotics quickly.
- [ ] **pnle-35** (NP3, Care of Clients with Oxygenation Problems): A patient with pneumonia has thick secretions. Which nursing measure best helps clear them?
  - A. Restricting fluids to 500 mL a day
  - B. Keeping the patient flat in bed
  - C. Encouraging adequate fluid intake, deep breathing and coughing, and frequent position changes **(key)**
  - D. Giving cough suppressants every 4 hours
  - E. Avoiding ambulation
  - Rationale: Hydration thins secretions, and deep breathing, effective coughing, repositioning and early mobilisation move them. Cough suppressants keep secretions in the lungs.
- [ ] **pnle-36** (NP3, Perioperative Nursing: Blood transfusion): Fifteen minutes into a blood transfusion, the patient complains of back pain and chills, and has a temperature of 38.6°C. The nurse's first action is to:
  - A. Slow the transfusion and give paracetamol
  - B. Stop the transfusion, keep the IV line open with normal saline using new tubing, and notify the physician and blood bank **(key)**
  - C. Continue the transfusion and recheck in 30 minutes
  - D. Flush the blood through quickly to finish it
  - E. Add dextrose to the blood bag
  - Rationale: Back pain, fever and chills early in a transfusion suggest an acute haemolytic reaction. Stop the blood, keep the vein open with saline through new tubing, monitor vital signs and urine, and send the bag and samples to the blood bank. Only normal saline is used with blood.
- [ ] **pnle-37** (NP4, Metabolism and Endocrine: Diabetes): A patient with type 2 diabetes is sweating, shaky and confused. A capillary blood glucose is 50 mg/dL and she can still swallow. The nurse should first give:
  - A. Her usual dose of insulin
  - B. 15 to 20 g of fast-acting carbohydrate, such as 150 mL of regular soft drink or juice, and recheck after 15 minutes **(key)**
  - C. A large meal of rice and meat
  - D. Glucagon IV push
  - E. Nothing until the doctor arrives
  - Rationale: The rule of 15: give 15 to 20 g of fast-acting carbohydrate, recheck in 15 minutes and repeat if still low, then give a snack with complex carbohydrate. If she cannot swallow, give IV dextrose or IM glucagon.
- [ ] **pnle-38** (NP4, Metabolism and Endocrine: Insulin): A patient is due for regular insulin and NPH insulin at the same time. When mixing them in one syringe, the nurse should:
  - A. Draw up NPH first, then regular
  - B. Inject air into the NPH vial, then into the regular vial, draw up the regular (clear) insulin first, then the NPH (cloudy) **(key)**
  - C. Shake the NPH vial vigorously
  - D. Mix them in a medicine cup
  - E. Give them in two separate syringes into the same site without checking doses
  - Rationale: 'Clear before cloudy' keeps the intermediate-acting NPH from contaminating the regular insulin vial. Roll, do not shake, the NPH vial to mix it.
- [ ] **pnle-39** (NP4, Metabolism and Endocrine: Thyroid): After a total thyroidectomy, the patient reports tingling around the mouth and in the fingers. The nurse should check for:
  - A. Hypokalaemia
  - B. Hypocalcaemia, by checking Chvostek's and Trousseau's signs, and have calcium gluconate available **(key)**
  - C. Hyperglycaemia
  - D. Thyroid storm only
  - E. Hypernatraemia
  - Rationale: The parathyroid glands may be injured or removed in thyroid surgery, causing low calcium: perioral tingling, muscle cramps, positive Chvostek's and Trousseau's signs, and possibly laryngospasm. IV calcium gluconate is the treatment.
- [ ] **pnle-40** (NP4, Gastro-Intestinal: Liver): A patient with liver cirrhosis becomes confused and has a flapping tremor of the hands. Which medication does the nurse expect to give?
  - A. Lactulose **(key)**
  - B. Paracetamol
  - C. Diazepam
  - D. Iron sulfate
  - E. A high-protein supplement
  - Rationale: Confusion with asterixis suggests hepatic encephalopathy from ammonia build-up. Lactulose traps ammonia in the bowel and causes soft stools (aim for 2 to 3 a day). Sedatives can worsen encephalopathy.
- [ ] **pnle-41** (NP4, Gastro-Intestinal: Tube feeding): Before giving a feed through a newly inserted nasogastric tube, the best way to confirm its position is:
  - A. Placing the end of the tube in water to look for bubbles
  - B. Listening over the stomach while injecting air
  - C. A chest X-ray, or aspirate with a pH of 5.5 or less, according to hospital policy **(key)**
  - D. Asking the patient to hum
  - E. Checking that the patient is not coughing
  - Rationale: X-ray confirmation is the most reliable method, and testing aspirate pH is the accepted bedside check. The air 'whoosh' test is unreliable and no longer recommended. Recheck the position before every feed and medication.
- [ ] **pnle-42** (NP4, Gastro-Intestinal: Stoma care): A patient with a new colostomy asks about the stoma. Which finding should the nurse report?
  - A. A moist, beefy-red stoma
  - B. A stoma that is dark purple or black **(key)**
  - C. Mild swelling in the first weeks
  - D. A small amount of bleeding when cleaning
  - E. Stool that is semi-formed from a descending colostomy
  - Rationale: A healthy stoma is moist and red to pink. A dusky, purple or black stoma means poor blood supply (necrosis) and must be reported at once. Mild swelling and slight bleeding when cleaned are expected.
- [ ] **pnle-43** (NP4, Perception and Coordination: Stroke): A patient arrives with right-sided weakness and slurred speech that began 90 minutes ago. Which is the nurse's priority?
  - A. Give aspirin by mouth immediately
  - B. Note the exact time last known well and send the patient for an urgent brain CT **(key)**
  - C. Feed the patient to prevent hypoglycaemia
  - D. Lower the blood pressure quickly to normal
  - E. Wait 24 hours to see whether symptoms resolve
  - Rationale: Thrombolysis is time-dependent (generally within 4.5 hours of onset) and needs a CT first to exclude bleeding. Keep the patient nil by mouth until the swallow is screened, check blood glucose, and avoid lowering BP sharply before treatment decisions.
- [ ] **pnle-44** (NP4, Perception and Coordination: Head injury): A patient with a head injury has a GCS that falls from 14 to 9, a slowing pulse, a widening pulse pressure and irregular breathing. These signs suggest:
  - A. Hypovolaemic shock
  - B. Rising intracranial pressure (Cushing's triad) **(key)**
  - C. Normal recovery
  - D. Hypoglycaemia
  - E. Spinal shock
  - Rationale: A falling GCS with bradycardia, rising systolic pressure with a widening pulse pressure and irregular respirations is a late sign of raised ICP and brain herniation. Notify immediately; keep the head of the bed at 30 degrees with the neck in line.
- [ ] **pnle-45** (NP4, Perception and Coordination: Eye care): After cataract surgery, which instruction should the nurse give?
  - A. Bend down to tie shoes as usual
  - B. Avoid bending, lifting heavy objects and rubbing the eye, and wear the eye shield at night **(key)**
  - C. Sleep on the operated side
  - D. Remove the eye shield to rub away itching
  - E. Strain at stool to avoid constipation
  - Rationale: Activities that raise intraocular pressure (bending, lifting, straining, coughing) and rubbing the eye risk damaging the wound. Report sudden pain or loss of vision.
- [ ] **pnle-46** (NP4, Nutrition): A patient with chronic kidney disease not yet on dialysis asks what foods to limit. The nurse advises limiting foods high in:
  - A. Potassium, phosphorus and sodium, such as bananas, processed meats and instant noodles **(key)**
  - B. Vitamin C
  - C. Fibre
  - D. Carbohydrates from rice
  - E. Water-soluble vitamins
  - Rationale: Failing kidneys cannot excrete potassium, phosphorus, sodium and fluid well. Common Filipino high-potassium foods include bananas, and processed foods and instant noodles are high in sodium and phosphate. Protein is usually moderated, not stopped.
- [ ] **pnle-47** (NP5, Psychiatric Nursing: Therapeutic communication): A patient says, 'Nobody cares whether I live or die.' Which response by the nurse is most therapeutic?
  - A. 'Of course your family cares about you.'
  - B. 'You feel that nobody cares. Are you thinking of hurting yourself?' **(key)**
  - C. 'Let's talk about something more cheerful.'
  - D. 'Why would you say something like that?'
  - E. 'Everyone feels that way sometimes.'
  - Rationale: Reflecting the feeling shows understanding, and asking directly about suicide does not plant the idea; it opens the way to assess risk. Reassurance, changing the subject and 'why' questions block communication.
- [ ] **pnle-48** (NP5, Psychiatric Nursing: Suicide risk): A depressed patient who has been withdrawn suddenly appears calm and gives away her belongings. The nurse should:
  - A. Document improvement and reduce observation
  - B. Recognise a possible sign of a suicide plan, assess suicide risk directly and increase observation **(key)**
  - C. Praise her generosity
  - D. Arrange discharge since her mood has improved
  - E. Ignore it as a normal finding
  - Rationale: A sudden lift in mood and giving away possessions may mean the person has decided on a suicide plan. Suicide risk is also higher as energy returns early in antidepressant treatment.
- [ ] **pnle-49** (NP5, Psychiatric Nursing: Psychopharmacology): A patient taking lithium has diarrhoea, vomiting, coarse hand tremor and unsteady gait. The nurse should first:
  - A. Give the next dose with food
  - B. Withhold lithium and report for a serum lithium level **(key)**
  - C. Encourage a low-salt diet
  - D. Increase the dose to control mood
  - E. Give an antidiarrhoeal and continue
  - Rationale: These are signs of lithium toxicity. The therapeutic range is narrow (about 0.6 to 1.2 mEq/L). Dehydration and low sodium raise lithium levels, so steady fluid and salt intake are taught.
- [ ] **pnle-50** (NP5, Psychiatric Nursing: Schizophrenia): A patient with schizophrenia says the voices are telling him the nurse is poisoning his food. The best response is:
  - A. 'There are no voices. You're imagining it.'
  - B. 'I don't hear the voices, but I can see you are frightened. The food is from the hospital kitchen; you can watch me open it.' **(key)**
  - C. 'What else are the voices saying about me?' (to explore the delusion in detail)
  - D. 'If you don't eat, I'll have to give you an injection.'
  - E. 'Why do you think I would poison you?'
  - Rationale: Acknowledge the feeling, present reality without arguing about the hallucination, and build trust (sealed food, letting him watch). Do not reinforce the delusion by exploring its content or argue with it.
- [ ] **pnle-51** (NP5, Psychiatric Nursing: Substance use): A patient admitted after a road accident drank heavily every day for years. On the second hospital day he is tremulous, sweating, agitated and sees insects on the wall. The nurse expects:
  - A. Alcohol withdrawal (possible delirium tremens), managed with a benzodiazepine as ordered, thiamine, and a quiet, well-lit room **(key)**
  - B. Normal post-operative confusion needing no treatment
  - C. Opioid overdose needing naloxone
  - D. Hypoglycaemia only
  - E. Schizophrenia needing an antipsychotic
  - Rationale: Alcohol withdrawal starts 6 to 24 hours after the last drink and delirium tremens at about 48 to 72 hours. Treatment includes benzodiazepines, thiamine before glucose, fluids, seizure precautions and a calm, well-lit environment to reduce misperceptions.
- [ ] **pnle-52** (NP5, Psychiatric Nursing: Anxiety): A patient is having a panic attack: breathing rapidly, saying she is dying. The nurse's first action is to:
  - A. Leave her alone to calm down
  - B. Stay with her, speak in short calm sentences and guide slow breathing **(key)**
  - C. Teach her the theory of anxiety
  - D. Ask her to explain what caused the attack
  - E. Restrain her to prevent injury
  - Rationale: During severe anxiety the person cannot learn or reason. Stay, reduce stimuli, use simple instructions and help slow the breathing. Explore causes and teach coping once anxiety is lower.
- [ ] **pnle-53** (NP5, Critical Care: Shock): A patient with a post-operative bleed has BP 82/50 mmHg, HR 128, cool clammy skin and urine output 10 mL in the last hour. After calling for help, the nurse should:
  - A. Place the patient in high Fowler's position
  - B. Give oxygen, start large-bore IV access and give the ordered fluids rapidly, and lie the patient flat **(key)**
  - C. Give a sedative to reduce anxiety
  - D. Encourage oral fluids
  - E. Wait for the next scheduled vital signs
  - Rationale: These are signs of hypovolaemic shock. Restore circulating volume (large-bore IV, fluids and blood as ordered), give oxygen, lie the patient flat, and monitor vital signs and urine output closely while the bleeding is controlled.
- [ ] **pnle-54** (NP5, Emergency Care: Basic life support): An adult collapses in the hospital corridor, is unresponsive and not breathing normally. After calling for help and an AED, the nurse should:
  - A. Give 2 rescue breaths, then check the pulse for 1 minute
  - B. Start chest compressions at 100 to 120 per minute, at least 5 cm deep, with full recoil **(key)**
  - C. Wait for the doctor before starting
  - D. Give 5 back blows
  - E. Raise the legs and wait
  - Rationale: In adult cardiac arrest start high-quality compressions immediately (CAB): 100 to 120 per minute, 5 to 6 cm deep, full recoil, minimal pauses, 30:2 with breaths if trained, and use the AED as soon as it arrives.
- [ ] **pnle-55** (NP5, Emergency Care: Triage): In a mass casualty incident using START triage, a patient is breathing at 36 breaths per minute after repositioning the airway. This patient is tagged:
  - A. Green (minor)
  - B. Yellow (delayed)
  - C. Red (immediate) **(key)**
  - D. Black (expectant or dead)
  - E. No tag needed
  - Rationale: In START, a respiratory rate above 30, capillary refill over 2 seconds (or no radial pulse), or inability to follow commands puts an adult in the red, immediate category.
- [ ] **pnle-56** (NP5, Emergency Care: Burns): An adult has partial and full-thickness burns covering the front of both legs and the front of the trunk. Using the rule of nines, the burned area is about:
  - A. 18%
  - B. 27%
  - C. 36% **(key)**
  - D. 45%
  - E. 54%
  - Rationale: Rule of nines for adults: each leg is 18% (front 9%, back 9%) and the trunk is 36% (front 18%, back 18%). Front of both legs 9 + 9 = 18% plus front of trunk 18% = 36%.
- [ ] **pnle-57** (NP5, Emergency Care: Poisoning): A farmer is brought in after spraying an organophosphate pesticide. He has pinpoint pupils, heavy sweating, drooling and wheezing. The nurse prepares:
  - A. Naloxone
  - B. Atropine, after removing contaminated clothes and washing the skin while wearing protective equipment **(key)**
  - C. Flumazenil
  - D. Activated charcoal only
  - E. Vitamin K
  - Rationale: Organophosphates cause a cholinergic crisis (salivation, lacrimation, urination, diarrhoea, bronchorrhoea, bradycardia, miosis). Decontaminate while protecting staff and give atropine, titrated until secretions dry; pralidoxime may also be ordered.
- [ ] **pnle-58** (NP5, Critical Care: Sepsis): A patient with pneumonia has a temperature of 39°C, HR 118, RR 26, BP 88/54 mmHg and new confusion. Within the first hour, the nurse anticipates:
  - A. Antibiotics only after the culture results return
  - B. Blood cultures, lactate, IV broad-spectrum antibiotics and IV fluid as ordered, without delaying antibiotics **(key)**
  - C. Oral paracetamol and observation
  - D. Restricting IV fluids
  - E. Waiting for the morning rounds
  - Rationale: These findings suggest sepsis with hypotension. The hour-1 bundle includes lactate, blood cultures before antibiotics (if this causes no delay), broad-spectrum antibiotics, fluid for hypotension or high lactate, and vasopressors if hypotension persists.
- [ ] **pnle-59** (NP5, Psychiatric Nursing: Eating disorders): A severely underweight adolescent with anorexia nervosa begins nutritional rehabilitation. The nurse monitors closely for refeeding syndrome by checking:
  - A. Serum phosphate, potassium and magnesium **(key)**
  - B. Hair growth
  - C. Blood type
  - D. Visual acuity
  - E. Bone age
  - Rationale: When feeding restarts after starvation, insulin drives phosphate, potassium and magnesium into cells; very low phosphate can cause heart failure, arrhythmia and death. Start feeds slowly and check electrolytes daily.
- [ ] **pnle-60** (NP5, Psychiatric Nursing: Ethics and legal): A voluntarily admitted adult patient in a psychiatric unit asks to be discharged. The nurse knows that the patient:
  - A. Can never leave without the family's consent
  - B. Has the right to request discharge; the team must follow the hospital procedure, and can only keep the patient if criteria for involuntary admission under the law are met **(key)**
  - C. Must be restrained until the doctor arrives
  - D. Loses all rights after admission
  - E. Can be discharged only after one year
  - Rationale: Under the Philippine Mental Health Act (RA 11036) patients have the right to informed consent and to liberty. A voluntary patient may ask to leave; holding them requires the legal criteria and process for involuntary admission.

## Other clinical text in the app

Not covered by the per-case checklists above; please skim these too:

- [ ] Starter flashcard deck: `Services/SpacedRepetitionService.cs` (starter-1 to 4) and `Services/StarterCards.cs` (starter-5 to 40)
- [ ] Challenges (escape room, branching, triage): `Pages/GamifiedHub.razor`
- [ ] AI preceptor canned answers: `Services/CurriculumGroundedAiCompanion.cs`
- [ ] Shared case actions, reading templates and the right-patient check: `wwwroot/data/cases/actions.json`
- [ ] Debrief rubric levels and pass rule (Lasater; draft cut-offs): `Services/CaseScorer.cs`
- [ ] Physiology parameter ranges, rates and the GCS to AVPU mapping: `Models/CaseRun.cs`
- [ ] Synthesised lung sounds (teaching approximations): `wwwroot/js/auscultation.js`
- [ ] Monitor alarm thresholds (HR > 100, RR > 20, SpO₂ < 92): `Services/VitalStatus.cs`
