using System.Text.Json;
using ClinSim.Models;

namespace ClinSim.Tests;

/// <summary>
/// Enforces the CLAUDE.md rule that every shipped asset has a registry entry
/// (wwwroot/data/assets.json) with source, license and author.
/// </summary>
public class AssetRegistryTests
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    // Asset folders are scanned in place (not copied to test output) to avoid copying large binaries.
    private static readonly string[] AssetFolders = { "models", "hdri", "js/lib", "images", "audio" };

    private static string FindWwwroot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "ClinSim.csproj")))
            dir = dir.Parent;
        Assert.NotNull(dir);
        return Path.Combine(dir!.FullName, "wwwroot");
    }

    private static AssetRegistry LoadRegistry(string wwwroot)
    {
        var json = File.ReadAllText(Path.Combine(wwwroot, "data", "assets.json"));
        var registry = JsonSerializer.Deserialize<AssetRegistry>(json, Options);
        Assert.NotNull(registry);
        return registry!;
    }

    [Fact]
    public void Every_entry_has_source_license_and_author()
    {
        var registry = LoadRegistry(FindWwwroot());
        Assert.NotEmpty(registry.Assets);
        foreach (var a in registry.Assets)
        {
            Assert.False(string.IsNullOrWhiteSpace(a.Id), "entry without id");
            Assert.False(string.IsNullOrWhiteSpace(a.Title), $"{a.Id}: title");
            Assert.False(string.IsNullOrWhiteSpace(a.Source), $"{a.Id}: source");
            Assert.False(string.IsNullOrWhiteSpace(a.License), $"{a.Id}: license");
            Assert.False(string.IsNullOrWhiteSpace(a.Author), $"{a.Id}: author");
        }
        Assert.Equal(registry.Assets.Count, registry.Assets.Select(a => a.Id).Distinct().Count());
    }

    [Fact]
    public void Every_listed_file_exists()
    {
        var wwwroot = FindWwwroot();
        var missing = LoadRegistry(wwwroot).Assets
            .SelectMany(a => a.Files)
            .Where(f => !File.Exists(Path.Combine(wwwroot, f)))
            .ToList();
        Assert.Empty(missing);
    }

    [Fact]
    public void Every_asset_file_on_disk_is_registered()
    {
        var wwwroot = FindWwwroot();
        var listed = LoadRegistry(wwwroot).Assets
            .SelectMany(a => a.Files)
            .Select(f => f.Replace('\\', '/'))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var unregistered = AssetFolders
            .Select(f => Path.Combine(wwwroot, f))
            .Where(Directory.Exists)
            .SelectMany(d => Directory.GetFiles(d, "*", SearchOption.AllDirectories))
            .Select(p => Path.GetRelativePath(wwwroot, p).Replace('\\', '/'))
            .Where(p => !listed.Contains(p))
            .ToList();

        Assert.Empty(unregistered);
    }
}
