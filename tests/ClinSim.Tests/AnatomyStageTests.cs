using System.Text.Json;
using ClinSim.Models;
using ClinSim.Services;

namespace ClinSim.Tests;

/// <summary>Validates wwwroot/data/anatomy/stages.json against the scenarios, models and manifest.</summary>
public class AnatomyStageTests
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    private static List<AnatomyStage> LoadStages()
    {
        var json = File.ReadAllText(Path.Combine(TestPaths.Wwwroot, "data", "anatomy", "stages.json"));
        var file = JsonSerializer.Deserialize<AnatomyStageFile>(json, Options);
        Assert.NotNull(file);
        return file!.Stages;
    }

    [Fact]
    public void Stage_ids_are_unique_and_every_stage_has_models()
    {
        var stages = LoadStages();
        Assert.NotEmpty(stages);
        Assert.Equal(stages.Count, stages.Select(s => s.Id).Distinct(StringComparer.OrdinalIgnoreCase).Count());
        Assert.All(stages, s => Assert.NotEmpty(s.Models));
    }

    [Fact]
    public void Every_stage_model_file_exists()
    {
        var missing = LoadStages()
            .SelectMany(s => s.Models)
            .Select(m => m.Url)
            .Where(u => !File.Exists(Path.Combine(TestPaths.Wwwroot, u)))
            .ToList();
        Assert.Empty(missing);
    }

    [Fact]
    public void Every_scenario_organ_system_has_a_stage()
    {
        var stageIds = LoadStages().Select(s => s.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var dir = Path.Combine(TestPaths.Wwwroot, "data", "scenarios");
        foreach (var path in Directory.GetFiles(dir, "*.json"))
        {
            var scenario = JsonSerializer.Deserialize<Scenario>(File.ReadAllText(path), ScenarioProvider.JsonOptions)!;
            Assert.False(string.IsNullOrWhiteSpace(scenario.PrimaryOrganSystem), $"{scenario.Id}: primaryOrganSystem");
            Assert.Contains(scenario.PrimaryOrganSystem, stageIds);
        }
    }

    [Fact]
    public void Mapped_structure_ids_exist_in_the_anatomy_manifest()
    {
        var json = File.ReadAllText(Path.Combine(TestPaths.Wwwroot, "data", "anatomy", "manifest.json"));
        var manifestIds = JsonSerializer.Deserialize<List<AnatomyStructure>>(json, Options)!.Select(s => s.Id).ToHashSet();
        foreach (var stage in LoadStages())
            Assert.All(stage.Structures.Keys, id => Assert.Contains(id, manifestIds));
    }

    [Fact]
    public void Anatomy_page_stage_maps_every_heart_structure()
    {
        // The organ close-up uses the "cardiovascular" stage for the heart notes.
        var heart = LoadManifest().Where(s => s.System == "Cardiovascular").Select(s => s.Id);
        var stage = LoadStages().Single(s => s.Id == "cardiovascular");
        Assert.All(heart, id => Assert.True(stage.Structures.ContainsKey(id), $"no node mapping for {id}"));
    }

    [Fact]
    public void Whole_body_stage_maps_every_manifest_structure_to_real_parts()
    {
        // tools/map-body-structures.mjs writes this map; every note must open from a part of the body.
        var catalog = JsonSerializer.Deserialize<BodyCatalog>(
            File.ReadAllText(Path.Combine(TestPaths.Wwwroot, "data", "anatomy", "body-catalog.json")), Options)!;
        var names = catalog.Structures.Select(c => c.Name).ToHashSet();
        var stage = LoadStages().Single(s => s.Id == "body");
        foreach (var s in LoadManifest())
        {
            Assert.True(stage.Structures.TryGetValue(s.Id, out var parts) && parts.Count > 0, $"no body parts for {s.Id}");
            Assert.All(parts!, n => Assert.Contains(n, names));
        }
        var all = stage.Structures.Values.SelectMany(v => v).ToList();
        Assert.Equal(all.Count, all.Distinct().Count());
    }

    [Fact]
    public void Organ_notes_are_complete_drafts()
    {
        foreach (var s in LoadManifest())
        {
            foreach (var (field, value) in new[] { ("name", s.Name), ("taName", s.TaName), ("filipinoName", s.FilipinoName),
                         ("description", s.Description), ("function", s.Function), ("clinicalNotes", s.ClinicalNotes) })
                Assert.False(string.IsNullOrWhiteSpace(value), $"{s.Id}: {field} is empty");
            if (!s.IsFacultyVerified()) Assert.Equal("draft", s.ReviewStatus);
        }
    }

    private static List<AnatomyStructure> LoadManifest() =>
        JsonSerializer.Deserialize<List<AnatomyStructure>>(
            File.ReadAllText(Path.Combine(TestPaths.Wwwroot, "data", "anatomy", "manifest.json")), Options)!;
}
