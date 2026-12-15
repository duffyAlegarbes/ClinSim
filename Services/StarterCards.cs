using ClinSim.Models;

namespace ClinSim.Services;

/// <summary>
/// Built-in starter deck cards after the first four (which stay in <see cref="SpacedRepetitionService"/> with
/// their original ids). Written for ClinSim; draft until a faculty member checks them (docs/CLINICAL_REVIEW.md).
/// Ids are stable: a student's schedule for each card is saved by id, so never renumber them.
/// </summary>
public static class StarterCards
{
    private static Flashcard Card(int n, string np, string category, string front, string back, string? caseId = null, string caseTitle = "") => new()
    {
        Id = $"starter-{n}", NpArea = np, Category = category, Front = front, Back = back, CaseId = caseId, SourceCaseLink = caseTitle,
    };

    private static Flashcard Mcq(int n, string np, string category, string front, string[] options, int correct, string back) => new()
    {
        Id = $"starter-{n}", Kind = CardKind.Mcq, NpArea = np, Category = category, Front = front, Options = options.ToList(), CorrectOption = correct, Back = back,
    };

    public static IEnumerable<Flashcard> All() => new[]
    {
        // Oxygenation and respiratory
        Card(5, "NP3", "Oxygenation", "What SpO₂ target is used for a patient with COPD at risk of CO₂ retention, and which device gives controlled oxygen?",
            "88-92%. A Venturi mask (24% or 28%) gives a fixed FiO₂; a low-flow nasal cannula is an alternative. Recheck an ABG for rising PaCO₂.", "respiratory-distress", "Acute Respiratory Distress"),
        Card(6, "NP3", "Oxygenation", "Name three life-threatening signs in an acute asthma attack.",
            "Any of: SpO₂ below 92%, silent chest, cyanosis, poor respiratory effort, exhaustion, confusion or drowsiness, hypotension or arrhythmia, a normal or rising PaCO₂.", "pediatric-asthma", "Pediatric Bronchial Asthma Exacerbation"),
        Card(7, "NP3", "Oxygenation", "What are the parts of CURB-65 for pneumonia?",
            "Confusion, Urea above 7 mmol/L, Respiratory rate 30 or more, Blood pressure (systolic below 90 or diastolic 60 or less), age 65 or more. Each scores 1; higher scores need hospital or ICU care.", "community-acquired-pneumonia", "Community-Acquired Pneumonia — Moderate Risk"),
        Card(8, "NP3", "Oxygenation", "Continuous bubbling in the water-seal chamber of a chest drain means what?",
            "An air leak, in the system or from the patient. Check the connections from the patient toward the drain and report. Tidalling (rise and fall with breathing) is expected."),
        Card(9, "NP3", "Infectious Disease", "How long is the intensive phase of treatment for drug-susceptible pulmonary TB, and with which drugs?",
            "2 months of HRZE (isoniazid, rifampicin, pyrazinamide, ethambutol), then 4 months of HR in the continuation phase, under directly observed treatment.", "pulmonary-tuberculosis", "Pulmonary Tuberculosis (PTB) with Hemoptysis"),
        // Fluids, electrolytes and shock
        Card(10, "NP3", "Fluid & Electrolyte", "Why must urine output be checked before giving IV potassium?",
            "Potassium is excreted by the kidneys. With low urine output (below about 30 mL/h in adults) it accumulates and can cause fatal hyperkalaemia. IV potassium is never given IV push."),
        Card(11, "NP3", "Fluid & Electrolyte", "First drug to protect the heart in hyperkalaemia with ECG changes?",
            "IV calcium gluconate (stabilises the heart membrane). It does not lower potassium: insulin with dextrose and salbutamol shift it into cells, binders or dialysis remove it."),
        Card(12, "NP5", "Critical Care", "What are early versus late signs of hypovolaemic shock?",
            "Early: tachycardia, cool pale skin, delayed capillary refill, anxiety, falling urine output. Late: hypotension, confusion, very low urine output. Children keep their BP until late."),
        Card(13, "NP5", "Critical Care", "What is in the sepsis hour-1 bundle?",
            "Measure lactate, take blood cultures before antibiotics (without delaying them), give broad-spectrum antibiotics, give 30 mL/kg crystalloid for hypotension or lactate 4 or more, and start vasopressors if hypotension persists to keep MAP 65 or more."),
        Card(14, "NP1", "Fluid & Electrolyte", "In IMCI, which signs classify 'some dehydration'?",
            "Two or more of: restless or irritable, sunken eyes, drinks eagerly or thirsty, skin pinch goes back slowly. Treat with ORS in the clinic (Plan B) and zinc.", "acute-gastroenteritis", "Acute Gastroenteritis with Moderate Dehydration"),
        Card(15, "NP1", "Infectious Disease", "When does the critical phase of dengue start, and what is the main danger?",
            "Around defervescence (usually days 3 to 7). Plasma leakage can cause shock; watch for warning signs such as abdominal pain, persistent vomiting, mucosal bleeding, lethargy and rising haematocrit with falling platelets.", "dengue-warning-signs", "Dengue with Warning Signs"),
        Card(16, "NP1", "Infectious Disease", "How do people get leptospirosis, and how can it be prevented after a flood?",
            "Through skin cuts or mucous membranes in contact with water or soil contaminated by animal (rat) urine. Wear boots and gloves, avoid wading with wounds, and take doxycycline prophylaxis after high-risk exposure as advised by DOH.", "leptospirosis-flood", "Leptospirosis following Typhoon Inundation"),
        // Endocrine
        Card(17, "NP4", "Endocrine", "The 'rule of 15' for hypoglycaemia?",
            "Give 15 to 20 g fast-acting carbohydrate, recheck glucose after 15 minutes, repeat if still below 70 mg/dL, then give a snack. If unable to swallow, give IV dextrose or IM glucagon.", "hypoglycemia-t2dm", "Acute Hypoglycemia in Type 2 Diabetes"),
        Card(18, "NP4", "Endocrine", "Mixing regular and NPH insulin in one syringe: which is drawn up first?",
            "Clear before cloudy: regular (clear) first, then NPH (cloudy). Inject air into NPH first, then regular. Roll, don't shake, the NPH vial."),
        Card(19, "NP4", "Endocrine", "Tingling around the mouth after thyroidectomy suggests what?",
            "Hypocalcaemia from parathyroid injury. Check Chvostek's and Trousseau's signs and keep IV calcium gluconate ready; watch for laryngospasm."),
        // Cardiovascular and neuro
        Card(20, "NP5", "Cardiovascular", "How fast should BP be lowered in a hypertensive emergency?",
            "By no more than 20-25% of the MAP in the first hour, then gradually toward 160/100 over the next 2 to 6 hours. Lowering too fast can cause stroke or heart attack.", "hypertensive-urgency", "Hypertensive Crisis with Impending Target Organ Damage"),
        Card(21, "NP4", "Neurology", "What does BE-FAST stand for?",
            "Balance loss, Eyes (vision loss), Face drooping, Arm weakness, Speech difficulty, Time to call for help. Note the time last known well."),
        Card(22, "NP4", "Neurology", "What is Cushing's triad?",
            "High systolic BP with widening pulse pressure, bradycardia and irregular breathing: a late sign of raised intracranial pressure."),
        Card(23, "NP5", "Emergency", "Adult CPR compression rate and depth?",
            "100 to 120 per minute, 5 to 6 cm deep, full recoil, minimal pauses; 30 compressions to 2 breaths without an advanced airway."),
        Card(24, "NP5", "Emergency", "First drug and route for anaphylaxis in an adult?",
            "Epinephrine 1 mg/mL, 0.5 mg IM into the mid anterolateral thigh, repeated after 5 minutes if needed."),
        Card(25, "NP3", "Safety", "A transfusion reaction starts. What do you do first?",
            "Stop the transfusion, keep the vein open with normal saline through new tubing, check vital signs, and notify the doctor and blood bank; send the bag and samples."),
        // Maternal and child
        Card(26, "NP2", "Maternal", "The 4 Ts of postpartum haemorrhage?",
            "Tone (uterine atony, the most common), Trauma (lacerations), Tissue (retained placenta), Thrombin (clotting problems).", "postpartum-hemorrhage", "Postpartum Hemorrhage (PPH) — Uterine Atony"),
        Card(27, "NP2", "Maternal", "Bleeding with a firm, contracted uterus points to what cause?",
            "Trauma: a cervical, vaginal or perineal laceration. Inspect and repair; massage will not help."),
        Card(28, "NP2", "Maternal", "Signs of magnesium sulfate toxicity and the antidote?",
            "Loss of patellar reflexes, RR below 12, urine output below 30 mL/h. Stop the infusion; antidote is calcium gluconate."),
        Card(29, "NP2", "Maternal", "What are the EINC (Unang Yakap) steps right after birth?",
            "Immediate thorough drying, early skin-to-skin contact, properly timed cord clamping (after pulsations stop, about 1-3 minutes), and non-separation for breastfeeding within the first hour."),
        Card(30, "NP2", "Maternal", "Late decelerations on the fetal monitor mean what, and what do you do?",
            "Uteroplacental insufficiency. Turn the mother to her left side, stop oxytocin, give IV fluids and oxygen per protocol, and notify the doctor."),
        Card(31, "NP2", "Child", "Jaundice in the first 24 hours of life is…?",
            "Pathological until proven otherwise (haemolysis, for example ABO incompatibility or G6PD deficiency). Measure bilirubin and report at once."),
        Card(32, "NP2", "Child", "Holliday-Segar maintenance fluid for a 25 kg child?",
            "100 mL/kg for the first 10 kg (1,000) + 50 mL/kg for the next 10 kg (500) + 20 mL/kg for the remaining 5 kg (100) = 1,600 mL a day."),
        Card(33, "NP1", "Community Health", "Routine EPI vaccines at 6, 10 and 14 weeks?",
            "Pentavalent (DPT-HepB-Hib), oral polio vaccine and pneumococcal conjugate vaccine. Inactivated polio vaccine is added in the schedule. Keep vaccines at +2 to +8°C."),
        Card(34, "NP1", "Community Health", "Primary, secondary or tertiary prevention: screening for hypertension?",
            "Secondary prevention (early detection). Primary prevents disease (immunization, health teaching); tertiary limits disability (rehabilitation)."),
        // Behaviour
        Card(35, "NP5", "Mental Health", "Sudden calm and giving away belongings in a depressed patient suggests what?",
            "A possible suicide plan. Ask directly about suicidal thoughts and increase observation."),
        Card(36, "NP5", "Mental Health", "Signs of lithium toxicity?",
            "Vomiting, diarrhoea, coarse tremor, unsteady gait, confusion. Hold the dose and check the level (therapeutic about 0.6-1.2 mEq/L); keep fluid and salt intake steady."),
        Card(37, "NP5", "Mental Health", "When does alcohol withdrawal delirium (DTs) usually begin?",
            "About 48 to 72 hours after the last drink. Treat with benzodiazepines as ordered, thiamine before glucose, fluids, seizure precautions and a calm, well-lit room."),
        // Multiple choice
        Mcq(38, "NP3", "Infection Control", "Which PPE is needed before entering the room of a patient with active pulmonary TB?",
            new[] { "Surgical mask", "Fit-checked N95 respirator", "Sterile gown and gloves only", "Face shield only" }, 1,
            "TB spreads by droplet nuclei that stay in the air; surgical masks do not filter them. Use an N95 with a seal check and a negative-pressure room."),
        Mcq(39, "NP4", "Gastro-Intestinal", "Best bedside check of a new nasogastric tube's position before feeding?",
            new[] { "Air insufflation and listening", "Bubbles in a cup of water", "Aspirate pH of 5.5 or less, or X-ray as per policy", "Ask the patient to swallow" }, 2,
            "The 'whoosh' test is unreliable. X-ray is the most reliable; aspirate pH is the accepted bedside test."),
        Mcq(40, "NP5", "Emergency", "In START triage, an adult breathing 34 times a minute is tagged:",
            new[] { "Green", "Yellow", "Red", "Black" }, 2,
            "A respiratory rate above 30 puts an adult in the red (immediate) category."),
    };
}
