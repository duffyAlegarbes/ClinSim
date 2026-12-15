using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace ClinSim.Models;

/// <summary>
/// Study notes for the parts of the whole-body model, one file per system: data/anatomy/notes/&lt;system&gt;.json.
/// A note covers parts by their node name without the side (".l"/".r"); a pattern covers a numbered series
/// (vertebrae, discs, ribs) and may use $1, $2 from its regular expression. Checked by tools/anatomy-notes.mjs.
/// </summary>
public class PartNoteFile
{
    public string System { get; set; } = string.Empty;
    public string ReviewStatus { get; set; } = "draft";
    public string ReviewNotes { get; set; } = string.Empty;
    public List<PartNote> Notes { get; set; } = new();
    public List<PartNote> Patterns { get; set; } = new();
}

public class PartNote
{
    /// <summary>Node names without the side (notes only).</summary>
    [JsonPropertyName("parts")] public List<string> Parts { get; set; } = new();
    /// <summary>Regular expression over the node name without the side (patterns only).</summary>
    [JsonPropertyName("re")] public string? Pattern { get; set; }
    /// <summary>Name to show when the model's own name is unclear.</summary>
    [JsonPropertyName("title")] public string? Title { get; set; }
    /// <summary>Filipino name, only where one is in common use.</summary>
    [JsonPropertyName("fil")] public string? Filipino { get; set; }
    [JsonPropertyName("d")] public string Description { get; set; } = string.Empty;
    [JsonPropertyName("f")] public string Function { get; set; } = string.Empty;
    /// <summary>Nursing relevance (PNLE).</summary>
    [JsonPropertyName("c")] public string Clinical { get; set; } = string.Empty;

    /// <summary>Node name without the side marker, as notes list it.</summary>
    public static string BaseName(string node)
    {
        var s = node ?? string.Empty;
        if (s.EndsWith(".l", StringComparison.OrdinalIgnoreCase) || s.EndsWith(".r", StringComparison.OrdinalIgnoreCase)) s = s[..^2];
        return s;
    }

    /// <summary>This pattern's text for a matched name ($1, $2 filled in), or null when it does not match.</summary>
    public PartNote? Expand(string baseName)
    {
        if (Pattern == null) return null;
        var m = Regex.Match(baseName, Pattern);
        if (!m.Success) return null;
        string Fill(string? t) => t == null ? "" : Regex.Replace(t, @"\$(\d)", g => m.Groups[int.Parse(g.Groups[1].Value)].Value);
        return new PartNote { Parts = new() { baseName }, Title = Title == null ? null : Fill(Title), Filipino = Filipino == null ? null : Fill(Filipino), Description = Fill(Description), Function = Fill(Function), Clinical = Fill(Clinical) };
    }
}
