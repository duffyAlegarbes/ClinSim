using System.Text.Json.Serialization;

namespace ClinSim.Models;

/// <summary>Whole-body viewer settings from wwwroot/data/anatomy/body.json (Batch 2, Phase 20).</summary>
public class BodyConfig
{
    public StageBounds Bounds { get; set; } = new();
    public List<BodySystem> Systems { get; set; } = new();
    public List<BodyView> Regions { get; set; } = new();
    public List<BodyOrgan> Organs { get; set; } = new();
}

/// <summary>One body system file. Id is also the model role in the viewer and the system in the catalogue.</summary>
public class BodySystem
{
    public string Id { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public double SizeMb { get; set; }
    public bool DefaultOn { get; set; }

    public StageModel ToStageModel() => new() { Url = Url, Role = Id, Label = Label };
}

/// <summary>A named camera framing box (head, chest, ...) in model coordinates (metres, Y up, +Z anterior). Not the bedside BodyRegion.</summary>
public class BodyView
{
    public string Id { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public double[] Min { get; set; } = new double[3];
    public double[] Max { get; set; } = new double[3];

    public bool Contains(double[] p) =>
        p.Length == 3 && Enumerable.Range(0, 3).All(i => p[i] >= Min[i] && p[i] <= Max[i]);
}

/// <summary>Links a case's primaryOrganSystem to the body: which systems to show, what to highlight, where to look.</summary>
public class BodyOrgan
{
    public string Id { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public List<string> Systems { get; set; } = new();
    public string Region { get; set; } = string.Empty;
    public StageBounds? Focus { get; set; }
    public List<string> Structures { get; set; } = new();
    /// <summary>Every part of the organ's systems inside its region relates to it (the brain is many small gyri).</summary>
    public bool MatchRegion { get; set; }
}

/// <summary>A named structure in one of the body system files (wwwroot/data/anatomy/body-catalog.json).</summary>
public class BodyStructure
{
    /// <summary>Original node name in the system file, e.g. "Femur.l".</summary>
    [JsonPropertyName("n")] public string Name { get; set; } = string.Empty;
    /// <summary>System id (a <see cref="BodySystem.Id"/>).</summary>
    [JsonPropertyName("s")] public string System { get; set; } = string.Empty;
    /// <summary>Centre of the structure's bounding box, model coordinates.</summary>
    [JsonPropertyName("c")] public double[] Center { get; set; } = new double[3];

    private string? _label;
    /// <summary>Readable name: "Femur.l" becomes "Femur (left)"; stray markers are dropped.</summary>
    [JsonIgnore] public string Label => _label ??= BodyLabels.Pretty(Name);
}

public class BodyCatalog
{
    public List<BodyStructure> Structures { get; set; } = new();
}

public static class BodyLabels
{
    /// <summary>Same rule as prettyName() in wwwroot/js/viewer/interaction.js, plus cleanup of Z-Anatomy markers (*, ').</summary>
    public static string Pretty(string name)
    {
        var s = (name ?? string.Empty).Trim();
        var side = "";
        if (s.EndsWith(".l", StringComparison.OrdinalIgnoreCase)) { side = " (left)"; s = s[..^2]; }
        else if (s.EndsWith(".r", StringComparison.OrdinalIgnoreCase)) { side = " (right)"; s = s[..^2]; }
        s = s.Replace("*", "").Replace("'", "").Replace('_', ' ');
        s = System.Text.RegularExpressions.Regex.Replace(s, @"\s+", " ").Trim();
        return s + side;
    }
}
