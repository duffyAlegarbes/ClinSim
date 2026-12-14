# ClinSim clinical content review

Generated 2026-12-14 by `node tools/clinical-review.mjs` from the app data. Do not edit by hand; re-run after content changes.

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

Glossary: 0 of 5 entries verified. Anatomy: 0 of 34 entries verified.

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
21. **Bedside responses, community-acquired-pneumonia** (`wwwroot/data/bedside/community-acquired-pneumonia.json`): confirm whether the patient should look sweaty in the sepsis state, whether findings per lung zone are wanted, whether a fingertip glucose reading should be added (the case has diabetes and a laboratory glucose), and whether mask oxygen belongs in this case.
22. **Bedside responses, hypoglycemia-t2dm** (`wwwroot/data/bedside/hypoglycemia-t2dm.json`): confirm in which states the patient looks sweaty (taken from the case's own state texts), that the fingertip is the taught site, and whether auscultation and oxygen should be available in this case.
23. **Bedside responses, pediatric-asthma** (`wwwroot/data/bedside/pediatric-asthma.json`): confirm that the tray may stay without a nebuliser (salbutamol is given from the actions panel), whether the child should look sweaty in any state, whether findings per lung zone are wanted, and whether mask oxygen and IV access belong in this case. The patient model is about 7 years old; sitting upright in bed is a display pose.
24. **Bedside responses, respiratory-distress** (`wwwroot/data/bedside/respiratory-distress.json`): The case gives a non-rebreather at 15 L/min a target of SpO2 97%. For COPD with CO2 retention, GOLD/BTS guidance targets SpO2 88-92% with controlled oxygen (Venturi or nasal cannula). Confirm the intended teaching point, add a Venturi response, and confirm the per-zone auscultation split before marking reviewed.
25. **Patient appearance** (`wwwroot/data/bedside/presentation.json`): confirm the SpO2 range over which cyanosis is drawn, and the RR/SpO2 cut-offs for accessory muscle use, diaphoresis and facial distress.
26. **Glossary: Non-Rebreather Mask** (`wwwroot/data/glossary.json`): The AI preceptor quotes this entry for the COPD case. For COPD with CO2 retention, GOLD/BTS target SpO2 88-92% with controlled oxygen rather than a non-rebreather; confirm how this entry should be worded for that case.
27. `Models/AuthoredContent.cs:131` confirm the school tags items with these, and not with the 2012 National Nursing Core Competency Standards.
28. `Models/CaseRun.cs:46` confirm the cut-offs used to show AVPU from GCS.
29. `Models/Curriculum.cs:7` check the wording and numbering against the order.
30. `Models/Flashcard.cs:112` confirm the titles against the Enhanced Table of Specifications (Board Resolution No. 10, s. 2025) when it is available; tags stay draft until then.
31. `Models/WrittenWork.cs:62` confirm the criteria and their points.
32. `Services/Analytics.cs:14` confirm the cut-offs the school uses.
33. `Services/CaseScorer.cs:34` the level cut-offs (all met = Exemplary, at least 2/3 = Accomplished, at least 1/3 = Developing) and the pass rule (no critical failure and at least 70% of objectives met) are placeholders for faculty review.
34. `Services/CurriculumGroundedAiCompanion.cs:54` this answer recommends a non-rebreather for the COPD case; GOLD/BTS target SpO2 88-92% with controlled oxygen when CO2 retention is a risk. Left unchanged pending review (docs/CLINICAL_REVIEW.md).
35. `Services/VitalStatus.cs:9` confirm these display thresholds (Phase 17 review).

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

## Other clinical text in the app

Not covered by the per-case checklists above; please skim these too:

- [ ] PNLE practice questions and rationales: `Services/PnleService.cs` (original questions, not taken from review books)
- [ ] Challenges (escape room, branching, triage): `Pages/GamifiedHub.razor`
- [ ] AI preceptor canned answers: `Services/CurriculumGroundedAiCompanion.cs`
- [ ] Shared case actions, reading templates and the right-patient check: `wwwroot/data/cases/actions.json`
- [ ] Debrief rubric levels and pass rule (Lasater; draft cut-offs): `Services/CaseScorer.cs`
- [ ] Physiology parameter ranges, rates and the GCS to AVPU mapping: `Models/CaseRun.cs`
- [ ] Synthesised lung sounds (teaching approximations): `wwwroot/js/auscultation.js`
- [ ] Monitor alarm thresholds (HR > 100, RR > 20, SpO₂ < 92): `Services/VitalStatus.cs`
