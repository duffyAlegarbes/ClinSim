using System.Text.Json.Serialization;

namespace ClinSim.Models;

/// <summary>The PNLE practice bank, wwwroot/data/pnle/questions.json. Reviewed as a whole by faculty.</summary>
public class PnleBank : IReviewable
{
    public string ReviewStatus { get; set; } = "draft";
    public string? ReviewedBy { get; set; }
    public string? ReviewedOn { get; set; }
    public List<string> Sources { get; set; } = new();
    public string? ReviewNotes { get; set; }
    public List<PnleQuestion> Questions { get; set; } = new();
}

public class PnleQuestion
{
    public string Id { get; set; } = string.Empty;
    /// <summary>PNLE nursing practice area, NP1 to NP5 (<see cref="PnleArea"/>).</summary>
    public string Area { get; set; } = "NP3";
    public string Competency { get; set; } = string.Empty;
    [JsonPropertyName("stem")] public string ScenarioText { get; set; } = string.Empty;
    /// <summary>Five options, shown with the letters A to E.</summary>
    public List<string> Options { get; set; } = new();
    /// <summary>Index of the correct option (0 to 4).</summary>
    [JsonPropertyName("answer")] public int CorrectOptionIndex { get; set; }
    public string Rationale { get; set; } = string.Empty;
    /// <summary>Open question for the faculty reviewer about this item, if any.</summary>
    public string? ReviewNotes { get; set; }

    public string AreaLabel => PnleArea.Short(Area) ?? Area;
    public static string Letter(int index) => ((char)('A' + index)).ToString();
}
