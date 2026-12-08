namespace ClinSim.Models;

public class SimulationResult
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string ScenarioId { get; set; } = string.Empty;
    public int Score { get; set; } = 100;
    public int CorrectActionsCount { get; set; } = 0;
    public int IncorrectActionsCount { get; set; } = 0;
    public int SafetyMistakesCount { get; set; } = 0;
    public int TimeElapsedSeconds { get; set; } = 0;
    public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
    public string StrengthsFeedback { get; set; } = string.Empty;
    public string RemediationFeedback { get; set; } = string.Empty;
    /// <summary>True for seeded demo records, shown with a "Sample data" label.</summary>
    public bool IsSample { get; set; }

    public double CalculatePercentage() => Math.Clamp(Score, 0, 100);
    public bool HasPassed(int passingScore = 80) => Score >= passingScore;
}