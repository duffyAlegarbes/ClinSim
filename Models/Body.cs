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
    /// <summary>
    /// Display names for Z-Anatomy node names that are abbreviated or broken in the source model.
    /// Keep in step with DISPLAY_NAMES in wwwroot/js/viewer/interaction.js (checked by BodyTests).
    /// </summary>
    public static readonly IReadOnlyDictionary<string, string> DisplayNames = new Dictionary<string, string>
    {
        ["????????"] = "Unlabelled blood vessel",
        ["?x"] = "Unlabelled blood vessel",
        ["Lat_Fis-ant-Horizont"] = "Lateral sulcus, anterior horizontal ramus",
        ["Lat_Fis-ant-Vertical"] = "Lateral sulcus, anterior ascending ramus",
        ["Lat_Fis-post"] = "Lateral sulcus, posterior ramus",
        ["Sulcus interm_prim-Jensen"] = "Intermediate sulcus of Jensen",
        ["Allen_brain_Hemisphere"] = "Half of the brain",
        ["VH_M_optic_chiasm"] = "Optic chiasm",
        ["thairoid01:low_part01_Group6344:Group18522"] = "Larynx, trachea, bronchi and thyroid",
        ["thairoid01:low_part02_Group6344:Group24638"] = "Lungs",
        ["Tendon sheath - abd. pollicis longus - ext. pollicis brevis"] = "Tendon sheath of abductor pollicis longus and extensor pollicis brevis",
    };

    private static readonly System.Text.RegularExpressions.Regex ExportNode =
        new(@"^(Sketchfab_model|RootNode)$|\.fbx$|_(Material[.\d]*|thairoid01:lungh_part\d+)_\d+$");

    /// <summary>
    /// Name to show for a model node: same rule as prettyName() in wwwroot/js/viewer/interaction.js.
    /// Side marker (.l/.r) becomes "(left)"/"(right)"; known broken names are replaced; Z-Anatomy markers
    /// (*, ', "(//...)"), brackets around the whole name, underscores and a trailing full stop are removed.
    /// The Allen brain (NIH) marks sides as _L/_R and starts every name with Allen_. Wrapper nodes of the
    /// Sketchfab exports are not parts and give an empty name.
    /// </summary>
    public static string Pretty(string name)
    {
        var s = (name ?? string.Empty).Trim();
        if (ExportNode.IsMatch(s)) return "";
        var allen = s.StartsWith("Allen_", StringComparison.Ordinal);
        var side = "";
        if (s.EndsWith(".l", StringComparison.OrdinalIgnoreCase)) { side = " (left)"; s = s[..^2]; }
        else if (s.EndsWith(".r", StringComparison.OrdinalIgnoreCase)) { side = " (right)"; s = s[..^2]; }
        else if (allen && (s.EndsWith("_L", StringComparison.Ordinal) || s.EndsWith("_R", StringComparison.Ordinal))) { side = s[^1] == 'L' ? " (left)" : " (right)"; s = s[..^2]; }
        if (DisplayNames.TryGetValue(s.Trim(), out var known)) return known + side;
        if (allen)
        {
            s = s[6..].Replace('_', ' ').Replace("HTH", "hypothalamus").Replace("FuGt", "fusiform gyrus");
            if (s.StartsWith("ingulo", StringComparison.Ordinal)) s = "c" + s;
            s = char.ToUpperInvariant(s[0]) + s[1..];
        }
        s = System.Text.RegularExpressions.Regex.Replace(s, @"\s*\(//[^)]*\)", "");
        s = s.Replace("*", "").Replace("'", "").Replace('_', ' ');
        s = System.Text.RegularExpressions.Regex.Replace(s, @"\s+", " ").Trim();
        if (s.Length > 2 && s[0] == '(' && s[^1] == ')' && s.IndexOf(')') == s.Length - 1) s = s[1..^1].Trim();
        s = s.TrimEnd('.').Trim();
        return s + side;
    }
}
