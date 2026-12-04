namespace ClinSim.Models;

public class PnleQuestion
{
    public string Id { get; set; } = string.Empty;
    public string TopicCategory { get; set; } = "Physiological Integrity"; // Physiological Integrity | Safe & Quality Care | Maternal & Child | Community Health
    public string ScenarioText { get; set; } = string.Empty;
    public List<string> Options { get; set; } = new(); // 5 options: A, B, C, D, E
    public int CorrectOptionIndex { get; set; } // 0 to 4
    public string Rationale { get; set; } = string.Empty;
    public string CompetencyStandard { get; set; } = "CMO 15 s. 2017: Core Competency Standards of Nursing Practice";
    public string ReviewStatus { get; set; } = "reviewed";
}