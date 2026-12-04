using ClinSim.Models;

namespace ClinSim.Services;

public class PnleService
{
    private readonly List<PnleQuestion> _questions = new()
    {
        new() {
            Id = "pnle-01",
            TopicCategory = "Physiological Integrity",
            ScenarioText = "Nurse Maria is assessing a 58-year-old male with chronic COPD presenting with severe tachypnea (RR 30/min), pursed-lip breathing, and SpO₂ 88% on room air. The physician writes an order for oxygen therapy. Which of the following delivery methods should the nurse prepare first?",
            Options = new() {
                "A. Nasal cannula delivering oxygen at 6 L/min",
                "B. Venturi mask set precisely at 28% FiO₂",
                "C. Non-rebreather mask at 15 L/min with fully inflated reservoir bag",
                "D. Simple face mask at 4 L/min",
                "E. Mechanical ventilator with 100% FiO₂ endotracheal intubation"
            },
            CorrectOptionIndex = 2,
            Rationale = "In acute severe hypoxemia (SpO₂ < 90%) with respiratory exhaustion, the immediate priority is reversing tissue hypoxia via high-flow oxygen (Non-rebreather mask at 10–15 L/min). Although CO₂ retention is a concern in COPD, oxygenation takes absolute precedence over hypoventilation fears during acute emergencies.",
            CompetencyStandard = "Care of Clients with Oxygenation Problems"
        },
        new() {
            Id = "pnle-02",
            TopicCategory = "Community Health",
            ScenarioText = "During a dengue outbreak in a rural barangay, a 9-year-old child presents on the 4th day of illness with temperature dropping from 39.5°C to 37.1°C. The mother is relieved that the fever has subsided. How should the community health nurse accurately respond?",
            Options = new() {
                "A. Discharge the patient with advice to increase oral fluids and return if fever recurs",
                "B. Reassure the mother that defervescence marks the beginning of the recovery phase",
                "C. Advise immediate admission because the critical phase of plasma leakage begins upon defervescence",
                "D. Administer oral aspirin 300 mg to prevent platelet aggregation",
                "E. Prescribe broad-spectrum oral amoxicillin to treat secondary bacterial infections"
            },
            CorrectOptionIndex = 2,
            Rationale = "Per DOH Dengue Guidelines, the Critical Phase begins at the time of defervescence (Day 3–7 of illness). This is the window where vascular permeability and plasma leakage peak, precipitating dengue shock and severe hemorrhage. Discharging or reassuring the mother at this stage is a catastrophic clinical omission.",
            CompetencyStandard = "Infectious & Communicable Disease Nursing"
        },
        new() {
            Id = "pnle-03",
            TopicCategory = "Maternal & Child",
            ScenarioText = "A primiparous client delivers a 3.8 kg infant 20 minutes ago. While assessing the perineum, the nurse notes continuous bright red trickle of vaginal bleeding. Fundal palpation reveals a firm, contracted uterus located at the level of the umbilicus. What is the nurse's priority action?",
            Options = new() {
                "A. Perform vigorous bimanual fundal massage",
                "B. Notify the physician and prepare for inspection of cervical and vaginal lacerations",
                "C. Increase the rate of the Oxytocin IV infusion",
                "D. Apply warm compress to the suprapubic area",
                "E. Administer Methylergonovine 0.2 mg IM immediately"
            },
            CorrectOptionIndex = 1,
            Rationale = "When continuous vaginal bleeding occurs in the presence of a firm, contracted uterus, the source is NOT uterine atony. It is almost certainly a cervical, vaginal, or perineal laceration requiring direct visual speculum inspection and surgical repair.",
            CompetencyStandard = "Maternal & Child Nursing (NCM 107)"
        },
        new() {
            Id = "pnle-04",
            TopicCategory = "Safe & Quality Care",
            ScenarioText = "Nurse Carlo is administering intravenous potassium chloride (KCl) 20 mEq in 500 mL D5W to a patient with severe hypokalemia (serum K⁺ 2.8 mEq/L). Which nursing intervention is mandatory to ensure patient safety?",
            Options = new() {
                "A. Administer the solution via rapid IV push over 3 to 5 minutes",
                "B. Verify urine output is at least 30 mL/hr before and during infusion",
                "C. Restrict cardiac monitoring because hypokalemia causes no dysrhythmias",
                "D. Administer the IV infusion concurrently with oral spironolactone",
                "E. Use a gravity IV line without an infusion pump"
            },
            CorrectOptionIndex = 1,
            Rationale = "Potassium is primarily excreted by the kidneys. If oliguria (< 30 mL/hr) or renal impairment exists, potassium will rapidly accumulate, inducing lethal hyperkalemic cardiac arrest. Furthermore, IV KCl must NEVER be given IV push or bolus.",
            CompetencyStandard = "Pharmacological & Parenteral Therapy"
        },
        new() {
            Id = "pnle-05",
            TopicCategory = "Infection Control",
            ScenarioText = "A 45-year-old male with active pulmonary tuberculosis is admitted to the hospital. Which personal protective equipment (PPE) must the nurse don prior to entering the client's negative-pressure isolation room?",
            Options = new() {
                "A. Standard three-ply surgical mask and clean non-sterile gloves",
                "B. N95 particulate respirator mask fitted with a seal check",
                "C. Full sterile gown, face shield, and sterile surgical gloves",
                "D. Powered air-purifying respirator (PAPR) with chemical suit",
                "E. Double pair of surgical masks and shoe covers"
            },
            CorrectOptionIndex = 1,
            Rationale = "Mycobacterium tuberculosis is transmitted via droplet nuclei (< 5 microns) that remain suspended in the air. Standard surgical masks do NOT filter airborne particles. An N95 particulate respirator with a verified seal check is required under Airborne Precautions.",
            CompetencyStandard = "Infection Prevention & Control"
        }
    };

    public List<PnleQuestion> GetQuestions() => _questions;
}