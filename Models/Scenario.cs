namespace ClinSim.Models;

public class Scenario : IReviewable
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public ScenarioCategory Category { get; set; }
    /// <summary>Organ system shown in the 3D viewer; matches a stage id in wwwroot/data/anatomy/stages.json.</summary>
    public string PrimaryOrganSystem { get; set; } = string.Empty;
    public DifficultyLevel Difficulty { get; set; }
    public string Description { get; set; } = string.Empty;
    public int EstimatedDurationMinutes { get; set; } = 10;
    /// <summary>References (the "sources" array in the scenario file).</summary>
    public List<string> Sources { get; set; } = new();
    /// <summary>All sources as one line; setting it (legacy "source" field) splits on ";".</summary>
    public string Source
    {
        get => Sources.Count == 0 ? "Institutional Simulation Protocol" : string.Join("; ", Sources);
        set => Sources = ContentReview.SplitSources(value);
    }
    public string ReviewStatus { get; set; } = "draft"; // draft | reviewed
    public string? ReviewedBy { get; set; }
    public string? ReviewedOn { get; set; }
    public string? ReviewNotes { get; set; }
    public List<string> CurriculumTags { get; set; } = new();
    public Patient Patient { get; set; } = new();
    public List<string> Objectives { get; set; } = new();
    public List<ScenarioStep> Steps { get; set; } = new();
    public List<Equipment> AvailableEquipment { get; set; } = new();
}