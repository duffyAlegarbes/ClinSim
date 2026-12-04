namespace ClinSim.Models;

public class SimEvent
{
    public int TimestampSeconds { get; set; }
    public string EventType { get; set; } = "Action"; // Action | VitalChange | SafetyAlert | Milestone
    public string Description { get; set; } = string.Empty;
    public string SourceEntity { get; set; } = "Trainee";
    public string Severity { get; set; } = "Normal"; // Normal | Warning | Critical | Success

    public string FormattedTime => $"{TimestampSeconds / 60:D2}:{TimestampSeconds % 60:D2}";
}