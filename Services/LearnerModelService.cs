using ClinSim.Models;

namespace ClinSim.Services;

public class LearnerModelService : ILearnerModel
{
    private readonly LearnerProfile _profile;

    public LearnerModelService()
    {
        _profile = InitializeDefaultProfile();
    }

    public LearnerProfile GetCurrentProfile() => _profile;

    public Task<List<WeakArea>> AnalyzeWeakAreasAsync()
    {
        return Task.FromResult(_profile.IdentifiedWeakAreas);
    }

    public Task<List<PrescribedAction>> GeneratePrescribedActionsAsync()
    {
        return Task.FromResult(_profile.Prescriptions);
    }

    public void IngestEventLog(IReadOnlyList<SimEvent> events, string caseTitle)
    {
        // Rule 1: Delayed oxygen therapy detection
        var oxygenAction = events.FirstOrDefault(e => e.Description.Contains("Non-Rebreather") || e.Description.Contains("Oxygen"));
        if (oxygenAction != null && oxygenAction.TimestampSeconds > 45)
        {
            if (!_profile.IdentifiedWeakAreas.Any(w => w.Id == "delayed-o2"))
            {
                _profile.IdentifiedWeakAreas.Insert(0, new WeakArea
                {
                    Id = "delayed-o2",
                    CompetencyDomain = "Oxygenation Alterations",
                    Description = "Delayed High-Flow Oxygen Administration",
                    ErrorPatternObserved = $"Oxygen delivery was initiated at {oxygenAction.FormattedTime} (> 45s benchmark).",
                    ClinicalRationale = "Severe room air hypoxemia (SpO₂ < 90%) requires immediate non-rebreather placement within 30 seconds to prevent myocardial ischemia.",
                    Severity = "High",
                    SourceCase = caseTitle
                });
            }
        }

        // Rule 2: Incorrect low-flow device selection
        if (events.Any(e => e.Description.Contains("Nasal Cannula") && e.Description.Contains("Insufficient")))
        {
            if (!_profile.IdentifiedWeakAreas.Any(w => w.Id == "wrong-device"))
            {
                _profile.IdentifiedWeakAreas.Insert(0, new WeakArea
                {
                    Id = "wrong-device",
                    CompetencyDomain = "Pharmacological & Device Titration",
                    Description = "Low-Flow Cannula in High Minute Ventilation",
                    ErrorPatternObserved = "Selected 2L Nasal Cannula during severe tachypnea (RR 28).",
                    ClinicalRationale = "Peak inspiratory flow in acute respiratory distress exceeds 30 L/min. Low-flow devices entrain excess room air, failing to elevate alveolar FiO₂.",
                    Severity = "Moderate",
                    SourceCase = caseTitle
                });
            }
        }
    }

    private LearnerProfile InitializeDefaultProfile()
    {
        return new LearnerProfile
        {
            TraineeId = "Student #2401",
            FullName = "J. Doe, SN",
            AcademicYear = "BSN Level 3",
            TotalSimTimeMinutes = 52,
            CompletedSimulationsCount = 6,
            OverallClinicalGpa = 88.5,
            CompetencyDomains = new List<CompetencyMastery>
            {
                new() { DomainName = "Oxygenation & Respiratory Care", MasteryPercentage = 92, TrendStatus = "Improving", CmoStandard = "NCM 112" },
                new() { DomainName = "Infectious & Communicable Disease", MasteryPercentage = 85, TrendStatus = "Improving", CmoStandard = "NCM 113" },
                new() { DomainName = "Maternal & Child Health Nursing", MasteryPercentage = 78, TrendStatus = "AttentionNeeded", CmoStandard = "NCM 107" },
                new() { DomainName = "Cardiovascular & Hemodynamic Care", MasteryPercentage = 88, TrendStatus = "Improving", CmoStandard = "NCM 112" }
            },
            IdentifiedWeakAreas = new List<WeakArea>
            {
                new() {
                    Id = "dengue-pp",
                    CompetencyDomain = "Infectious & Disaster Nursing",
                    Description = "Narrowed Pulse Pressure Recognition in Dengue",
                    ErrorPatternObserved = "Overlooked pulse pressure of 20 mmHg (95/75 mmHg) during defervescence.",
                    ClinicalRationale = "A narrowed pulse pressure (≤ 20 mmHg) during Day 4 of Dengue is the hallmark sign of plasma leakage and impending Dengue Shock Syndrome.",
                    Severity = "High",
                    SourceCase = "Dengue with Warning Signs"
                },
                new() {
                    Id = "abg-acidosis",
                    CompetencyDomain = "Diagnostic Reasoning",
                    Description = "Acute vs Chronic Acid-Base Interpretation",
                    ErrorPatternObserved = "Delayed classification of partially compensated respiratory acidosis (PaCO₂ 52, HCO₃ 28).",
                    ClinicalRationale = "Must promptly differentiate baseline renal metabolic compensation from acute CO₂ narcosis fatigue.",
                    Severity = "Moderate",
                    SourceCase = "Acute Respiratory Distress"
                }
            },
            Prescriptions = new List<PrescribedAction>
            {
                new() {
                    Id = "act-1",
                    Title = "Re-drill Dengue Fluid Resuscitation",
                    ActionType = "Simulation",
                    TargetRoute = "briefing/dengue-warning-signs",
                    PriorityBadge = "High Priority",
                    EstimatedTime = "12 min",
                    Justification = "Directly remediates recent pulse pressure recognition gap during defervescence."
                },
                new() {
                    Id = "act-2",
                    Title = "Review 4 Spaced Cards on Blood Gas & COPD",
                    ActionType = "SpacedReview",
                    TargetRoute = "review",
                    PriorityBadge = "Daily Retrieval",
                    EstimatedTime = "5 min",
                    Justification = "Reinforces PaCO₂ threshold formulas before clinical duty tomorrow."
                },
                new() {
                    Id = "act-3",
                    Title = "Inspect Left Ventricle in 3D Anatomy",
                    ActionType = "Anatomy3D",
                    TargetRoute = "anatomy",
                    PriorityBadge = "Recommended",
                    EstimatedTime = "4 min",
                    Justification = "Correlate ventricular contractility with stroke volume changes in tachycardia."
                }
            }
        };
    }
}