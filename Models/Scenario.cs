namespace ClinSim.Models;

public class Scenario
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public ScenarioCategory Category { get; set; }
    /// <summary>Organ system shown in the 3D viewer; matches a stage id in wwwroot/data/anatomy/stages.json.</summary>
    public string PrimaryOrganSystem { get; set; } = string.Empty;
    public DifficultyLevel Difficulty { get; set; }
    public string Description { get; set; } = string.Empty;
    public int EstimatedDurationMinutes { get; set; } = 10;
    public string Source { get; set; } = "Institutional Simulation Protocol";
    public string ReviewStatus { get; set; } = "draft"; // draft | reviewed
    public List<string> CurriculumTags { get; set; } = new();
    public Patient Patient { get; set; } = new();
    public List<string> Objectives { get; set; } = new();
    public List<ScenarioStep> Steps { get; set; } = new();
    public List<Equipment> AvailableEquipment { get; set; } = new();
}