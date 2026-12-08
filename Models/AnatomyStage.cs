namespace ClinSim.Models;

/// <summary>A 3D viewer stage from wwwroot/data/anatomy/stages.json.</summary>
public class AnatomyStage
{
    public string Id { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    /// <summary>"overview" (hero look) or "dissect" (selectable structures).</summary>
    public string Mode { get; set; } = "overview";
    public List<StageModel> Models { get; set; } = new();
    /// <summary>Manifest structure id -> glTF node names (see docs/model-inventory.md).</summary>
    public Dictionary<string, List<string>> Structures { get; set; } = new();
}

public class StageModel
{
    public string Url { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public StagePlacement? Placement { get; set; }
}

public class StagePlacement
{
    public double? Height { get; set; }
    public double[]? Center { get; set; }
    public double[]? RotationDeg { get; set; }
}

public class AnatomyStageFile
{
    public List<AnatomyStage> Stages { get; set; } = new();
}
