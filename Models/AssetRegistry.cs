namespace ClinSim.Models;

/// <summary>Third-party asset registry loaded from wwwroot/data/assets.json (rendered on the Credits page).</summary>
public class AssetRegistry
{
    public int Version { get; set; }
    public string UpdatedOn { get; set; } = string.Empty;
    public List<AssetEntry> Assets { get; set; } = new();
}

public class AssetEntry
{
    public string Id { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public List<string> Files { get; set; } = new();
    public string Source { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string License { get; set; } = string.Empty;
    public string LicenseUrl { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public List<string> Attribution { get; set; } = new();
    public string RetrievedOn { get; set; } = string.Empty;
    public string Modified { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
}
