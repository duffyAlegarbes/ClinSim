namespace ClinSim.Models;

public class WeakArea
{
    public string Id { get; set; } = string.Empty;
    public string CompetencyDomain { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ErrorPatternObserved { get; set; } = string.Empty;
    public string ClinicalRationale { get; set; } = string.Empty;
    public string Severity { get; set; } = "High"; // High | Moderate | Low
    public string SourceCase { get; set; } = string.Empty;
}

public class PrescribedAction
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string ActionType { get; set; } = "Simulation"; // Simulation | SpacedReview | Anatomy3D | PnleDrill
    public string TargetRoute { get; set; } = "simulation";
    public string PriorityBadge { get; set; } = "Urgent";
    public string EstimatedTime { get; set; } = "5 min";
    public string Justification { get; set; } = string.Empty;
}

public class CompetencyMastery
{
    public string DomainName { get; set; } = string.Empty;
    public int MasteryPercentage { get; set; } = 85;
    public string TrendStatus { get; set; } = "Improving"; // Improving | Stagnant | AttentionNeeded
    public string CmoStandard { get; set; } = "CMO 15 s. 2017";
}

public class LearnerProfile
{
    public string TraineeId { get; set; } = "Student #2401";
    public string FullName { get; set; } = "J. Doe, SN";
    public string AcademicYear { get; set; } = "BSN Level 3";
    public int TotalSimTimeMinutes { get; set; } = 48;
    public int CompletedSimulationsCount { get; set; } = 6;
    public double OverallClinicalGpa { get; set; } = 88.5;

    public List<CompetencyMastery> CompetencyDomains { get; set; } = new();
    public List<WeakArea> IdentifiedWeakAreas { get; set; } = new();
    public List<PrescribedAction> Prescriptions { get; set; } = new();
}