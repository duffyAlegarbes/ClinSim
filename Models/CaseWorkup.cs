namespace ClinSim.Models;

/// <summary>
/// The interview, exam, orders and differentials for one simulation run. The Simulation page
/// owns one instance and passes it to the work-up tabs and the condition cards, so ordering a
/// test in either place shows its result in both.
/// </summary>
public sealed class CaseWorkup
{
    public List<InterviewQuestion> InterviewQuestions { get; init; } = new();
    public List<ExamAction> ExamActions { get; init; } = new();
    public List<DiagnosticOrder> Orders { get; init; } = new();
    public List<DifferentialDiagnosis> Differentials { get; init; } = new();

    public DiagnosticOrder? Order(string id) => Orders.FirstOrDefault(o => o.Id == id);

    /// <summary>
    /// Work-up for the respiratory distress (COPD exacerbation) case. Moved unchanged from
    /// PatientContextPanel.razor; clinical content awaits faculty review (Phase 17).
    /// </summary>
    public static CaseWorkup RespiratoryDistress() => new()
    {
        InterviewQuestions = new()
        {
            new() {
                Id = "q1",
                QuestionText = "Kailan po nagsimula ang matinding hirap sa paghinga?",
                PatientResponse = "Kaninang umaga lang po pagkatapos magwalis sa labas na maraming usok... biglang sumikip ang dibdib ko.",
                ClinicalCueRevealed = "Acute onset triggered by biomass smoke exposure; rapidly worsening over 2 hours."
            },
            new() {
                Id = "q2",
                QuestionText = "May iniinom po ba kayong maintenance na gamot sa baga?",
                PatientResponse = "May Salbutamol inhaler po ako kaso naubos na noong isang linggo pa... hindi ko na nabili ulit.",
                ClinicalCueRevealed = "Medication non-adherence due to depleted Salbutamol inhaler."
            },
            new() {
                Id = "q3",
                QuestionText = "May lagnat, panginginig, o plema po ba kayong napansin?",
                PatientResponse = "Walang lagnat dok, pero may makapal na madilaw-dilaw na plema na mahirap ilabas.",
                ClinicalCueRevealed = "Purulent sputum without fever (Anthonisen Type 1 COPD exacerbation)."
            }
        },
        ExamActions = new()
        {
            new() {
                Id = "e1",
                ActionName = "Auscultate Anterior & Posterior Lung Fields",
                Technique = "Auscultation",
                FindingRevealed = "Diffuse bilateral polyphonic expiratory wheezing; markedly prolonged expiratory phase; diminished breath sounds at bases."
            },
            new() {
                Id = "e2",
                ActionName = "Inspect Work of Breathing & Posture",
                Technique = "Inspection",
                FindingRevealed = "Orthopneic tripod position; prominent sternocleidomastoid & scalene accessory muscle retractions; pursed-lip breathing."
            },
            new() {
                Id = "e3",
                ActionName = "Palpate Lower Extremities for Edema",
                Technique = "Palpation",
                FindingRevealed = "No bilateral pitting pedal edema; calf compartments soft, non-tender, negative Homan's sign."
            }
        },
        Orders = new()
        {
            new() {
                Id = "o1",
                TestName = "Arterial Blood Gas (ABG) on Room Air",
                Category = "Laboratory",
                ResultSummary = "pH 7.31 • PaCO₂ 52 mmHg • PaO₂ 58 mmHg • HCO₃ 28 mEq/L",
                DetailedReport = "Acute on chronic respiratory acidosis with moderate-to-severe hypoxemia (PaO₂ 58 mmHg corresponds to SpO₂ 89%)."
            },
            new() {
                Id = "o2",
                TestName = "Portable Chest Radiograph (AP View)",
                Category = "Imaging",
                ResultSummary = "Hyperinflated lung fields, flattened bilateral diaphragms.",
                DetailedReport = "Increased retrosternal clear space; no focal consolidation, no pneumothorax, no acute pulmonary vascular congestion."
            },
            new() {
                Id = "o3",
                TestName = "12-Lead Electrocardiogram (ECG)",
                Category = "Diagnostic",
                ResultSummary = "Sinus Tachycardia at 112 bpm • P-pulmonale in lead II",
                DetailedReport = "No ischemic ST-segment elevation or T-wave inversion. P-pulmonale reflects chronic right atrial strain."
            }
        },
        Differentials = new()
        {
            new() {
                Id = "copd",
                DiagnosisName = "Acute Exacerbation of COPD with Hypoxemic Respiratory Failure",
                IsPrimary = true,
                Rationale = "Fits the clinical triad: smoking history, acute bronchospasm with wheezing, respiratory acidosis (PaCO₂ 52), and prompt response to oxygen therapy."
            },
            new() {
                Id = "pe",
                DiagnosisName = "Acute Massive Pulmonary Embolism (PE)",
                IsPrimary = false,
                Rationale = "Unlikely: patient has bilateral polyphonic wheezes rather than clear lungs, no calf DVT signs, and classic COPD hyperinflation on CXR."
            },
            new() {
                Id = "hf",
                DiagnosisName = "Cardiogenic Pulmonary Edema / Acute Heart Failure",
                IsPrimary = false,
                Rationale = "Unlikely: chest X-ray shows hyperinflation without Kerley B lines or cardiomegaly; no bilateral pedal edema or elevated JVP."
            },
            new() {
                Id = "pneumothorax",
                DiagnosisName = "Tension Pneumothorax",
                IsPrimary = false,
                Rationale = "Contraindicated: breath sounds and wheezes are bilateral and symmetrical; no tracheal deviation or unilateral hyperresonance."
            }
        }
    };
}
