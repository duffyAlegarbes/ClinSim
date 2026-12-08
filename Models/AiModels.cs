namespace ClinSim.Models;

public class AiGlossaryEntry
{
    public string Term { get; set; } = string.Empty;
    public string Definition { get; set; } = string.Empty;
    public string ClinicalRationale { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public string ReviewStatus { get; set; } = "reviewed";
}

public class AiResponse
{
    public string AnswerText { get; set; } = string.Empty;
    public List<string> Citations { get; set; } = new();
    public bool GuardrailTriggered { get; set; } = false;
    public bool IsGrounded { get; set; } = true;
    public string SocraticHint { get; set; } = string.Empty;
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