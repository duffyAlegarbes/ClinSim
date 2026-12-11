namespace ClinSim.Models;

/// <summary>A 3D viewer stage from wwwroot/data/anatomy/stages.json.</summary>
public class AnatomyStage
{
    public string Id { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    /// <summary>Short organ name for the Simulation page title ("General indicators of the Lungs"). Falls back to Label.</summary>
    public string Organ { get; set; } = string.Empty;
    /// <summary>"overview" (hero look) or "dissect" (selectable structures).</summary>
    public string Mode { get; set; } = "overview";
    public List<StageModel> Models { get; set; } = new();
    /// <summary>Manifest structure id -> glTF node names (see docs/model-inventory.md).</summary>
    public Dictionary<string, List<string>> Structures { get; set; } = new();
    /// <summary>Clickable markers placed on mapped structures.</summary>
    public List<StageHotspot> Hotspots { get; set; } = new();
    /// <summary>Optional fixed camera frame in model coordinates (the whole body), so adding systems never moves the camera.</summary>
    public StageBounds? Bounds { get; set; }
}

public class StageBounds
{
    public double[] Min { get; set; } = new double[3];
    public double[] Max { get; set; } = new double[3];
}

public class StageHotspot
{
    public string Structure { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
}

public class StageModel
{
    public string Url { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    /// <summary>Name shown at the top level of the structure tree.</summary>
    public string Label { get; set; } = string.Empty;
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

/// <summary>A selectable part of a loaded model (a named glTF node), as shown in the structure tree.</summary>
public class PartNode
{
    public string Id { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    /// <summary>Manifest structure id when this part is mapped in stages.json.</summary>
    public string? Structure { get; set; }
    public bool IsModel { get; set; }
    public List<PartNode> Children { get; set; } = new();
}

/// <summary>A part picked in the 3D view, the structure tree or a hotspot.</summary>
public record PartSelection(string PartId, string Label, string? StructureId);

/// <summary>Result of a viewer load: status "ready", "missing", "error" or "cancelled", and missing model paths.</summary>
public record ViewerResult(string Status, string[] Missing);
