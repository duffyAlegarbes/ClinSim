namespace ClinSim.Models;

public class InterviewQuestion
{
    public string Id { get; set; } = string.Empty;
    public string QuestionText { get; set; } = string.Empty;
    public string PatientResponse { get; set; } = string.Empty;
    public string ClinicalCueRevealed { get; set; } = string.Empty;
    public bool IsAsked { get; set; } = false;
}

public class ExamAction
{
    public string Id { get; set; } = string.Empty;
    public string ActionName { get; set; } = string.Empty;
    public string Technique { get; set; } = "Inspection"; // Inspection | Auscultation | Palpation
    public string FindingRevealed { get; set; } = string.Empty;
    public bool IsPerformed { get; set; } = false;
}

public class DiagnosticOrder
{
    public string Id { get; set; } = string.Empty;
    public string TestName { get; set; } = string.Empty;
    public string Category { get; set; } = "Laboratory"; // Laboratory | Imaging | Diagnostic
    public string ResultSummary { get; set; } = string.Empty;
    public string DetailedReport { get; set; } = string.Empty;
    public bool IsOrdered { get; set; } = false;
}

public class DifferentialDiagnosis
{
    public string Id { get; set; } = string.Empty;
    public string DiagnosisName { get; set; } = string.Empty;
    public bool IsPrimary { get; set; } = false;
    public string Rationale { get; set; } = string.Empty;
}

public class ClinicalScoreBreakdown
{
    public int RecognizeCuesScore { get; set; } = 20; // Max 20
    public int AnalyzeCuesScore { get; set; } = 20;    // Max 20
    public int PrioritizeHypothesesScore { get; set; } = 20; // Max 20
    public int TakeActionScore { get; set; } = 20;     // Max 20
    public int EvaluateOutcomesScore { get; set; } = 20; // Max 20

    public int TotalScore => RecognizeCuesScore + AnalyzeCuesScore + PrioritizeHypothesesScore + TakeActionScore + EvaluateOutcomesScore;
    public bool HasPassed => TotalScore >= 80;
}