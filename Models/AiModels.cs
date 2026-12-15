namespace ClinSim.Models;

public class AiGlossaryEntry : IReviewable
{
    public string Term { get; set; } = string.Empty;
    public string Definition { get; set; } = string.Empty;
    public string ClinicalRationale { get; set; } = string.Empty;
    /// <summary>Words that make the AI preceptor answer from this entry (matched at the start of a word).</summary>
    public List<string> Keywords { get; set; } = new();
    public List<string> Sources { get; set; } = new();
    /// <summary>All sources as one line; setting it (legacy "source" field) splits on ";".</summary>
    public string Source
    {
        get => string.Join("; ", Sources);
        set => Sources = ContentReview.SplitSources(value);
    }
    public string ReviewStatus { get; set; } = "draft";
    public string? ReviewedBy { get; set; }
    public string? ReviewedOn { get; set; }
    public string? ReviewNotes { get; set; }
}

public class AiResponse
{
    public string AnswerText { get; set; } = string.Empty;
    public List<string> Citations { get; set; } = new();
    public bool GuardrailTriggered { get; set; } = false;
    public bool IsGrounded { get; set; } = true;
    /// <summary>True when the answer rests on content no faculty member has verified yet.</summary>
    public bool IsDraftContent { get; set; }
    public string SocraticHint { get; set; } = string.Empty;
    /// <summary>The glossary entry the answer rests on (offered as a flashcard), if any.</summary>
    public AiGlossaryEntry? Glossary { get; set; }
}

public class SimulationAiContext
{
    public string ScenarioTitle { get; set; } = "Acute Respiratory Distress";
    public string PatientName { get; set; } = "Maria Santos (58 F)";
    public int CurrentSpO2 { get; set; } = 89;
    public int CurrentHr { get; set; } = 112;
    public int CurrentRr { get; set; } = 28;
    public string ActiveIntervention { get; set; } = "None";
}