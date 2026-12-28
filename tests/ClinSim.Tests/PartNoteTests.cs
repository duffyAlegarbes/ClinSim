using System.Text.Json;
using ClinSim.Models;
using ClinSim.Services;

namespace ClinSim.Tests;

/// <summary>Study notes for the whole-body model (data/anatomy/notes); tools/anatomy-notes.mjs lists any gaps.</summary>
public class PartNoteTests
{
    private static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true };
    private static IReadOnlyList<BodyStructure> Catalog() =>
        JsonSerializer.Deserialize<BodyCatalog>(File.ReadAllText(Path.Combine(TestPaths.Wwwroot, BodyService.CatalogPath)), Json)!.Structures;

    public static IEnumerable<object[]> Systems() => Catalog().Select(c => c.System).Distinct().Select(s => new object[] { s });

    private static PartNoteFile NotesFile(string system) =>
        JsonSerializer.Deserialize<PartNoteFile>(System.IO.File.ReadAllText(Path.Combine(TestPaths.Wwwroot, AnatomyCatalogService.PartNotesPath(system))), Json)!;

    [Theory]
    [MemberData(nameof(Systems))]
    public void Every_system_has_a_draft_notes_file_naming_only_real_parts(string system)
    {
        var file = NotesFile(system);
        Assert.Equal(system, file.System);
        Assert.Contains("TODO(faculty)", file.ReviewNotes);
        var parts = Catalog().Where(c => c.System == system).Select(c => PartNote.BaseName(c.Name)).ToHashSet();
        foreach (var n in file.Notes) Assert.All(n.Parts, p => Assert.Contains(p, parts));
        foreach (var p in file.Patterns) Assert.Contains(parts, x => p.Expand(x) != null);
    }

    [Fact]
    public void Every_part_of_the_body_model_has_a_note()
    {
        // A part is covered by its own note or pattern, or by one of the organ notes it is linked to in stages.json.
        using var stages = JsonDocument.Parse(File.ReadAllText(Path.Combine(TestPaths.Wwwroot, "data", "anatomy", "stages.json")));
        var root = stages.RootElement.ValueKind == JsonValueKind.Array ? stages.RootElement : stages.RootElement.GetProperty("stages");
        var body = root.EnumerateArray().First(s => s.GetProperty("id").GetString() == "body");
        var organNotes = body.GetProperty("structures").EnumerateObject()
            .SelectMany(p => p.Value.EnumerateArray()).Select(n => PartNote.BaseName(n.GetString()!)).ToHashSet();
        var missing = new List<string>();
        foreach (var group in Catalog().GroupBy(c => c.System))
        {
            var file = NotesFile(group.Key);
            var named = file.Notes.SelectMany(n => n.Parts).ToHashSet();
            foreach (var part in group.Select(c => PartNote.BaseName(c.Name)).Distinct())
                if (!named.Contains(part) && !organNotes.Contains(part) && !file.Patterns.Any(p => p.Expand(part) != null))
                    missing.Add($"{group.Key}: {part}");
        }
        Assert.True(missing.Count == 0, "Parts without a note (run node tools/anatomy-notes.mjs --missing):\n" + string.Join("\n", missing.Take(20)));
    }

    [Fact]
    public async Task A_part_gets_its_own_note_with_its_side()
    {
        var catalog = new AnatomyCatalogService(TestHttp.Wwwroot());
        var femur = Catalog().First(c => c.Name == "Femur.l");
        var note = await catalog.GetPartNoteAsync(femur, "Bones");
        Assert.Equal("Femur (left)", note!.Name);
        Assert.Equal("draft", note.ReviewStatus);
        Assert.Contains("thigh", note.Description, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task A_brain_gyrus_has_its_own_note()
    {
        var catalog = new AnatomyCatalogService(TestHttp.Wwwroot());
        var gyrus = Catalog().First(c => PartNote.BaseName(c.Name) == "Precentral gyrus");
        var note = await catalog.GetPartNoteAsync(gyrus, "Nerves");
        Assert.StartsWith("Precentral gyrus (primary motor cortex)", note!.Name);
    }

    [Fact]
    public async Task A_pattern_fills_in_the_number()
    {
        var catalog = new AnatomyCatalogService(TestHttp.Wwwroot());
        var note = await catalog.GetPartNoteAsync(Catalog().First(c => c.Name == "Vertebra L4"), "Bones");
        Assert.Equal("Lumbar vertebra L4", note!.Name);
    }

    /// <summary>Names of the nodes that hold geometry, read from the GLB's JSON chunk.</summary>
    private static IEnumerable<string> PartNames(string url)
    {
        var bytes = File.ReadAllBytes(Path.Combine(TestPaths.Wwwroot, url));
        using var doc = JsonDocument.Parse(bytes.AsMemory(20, BitConverter.ToInt32(bytes, 12)));
        var nodes = doc.RootElement.GetProperty("nodes").Clone();
        bool HasMesh(int i) => nodes[i].TryGetProperty("mesh", out _)
            || (nodes[i].TryGetProperty("children", out var kids) && kids.EnumerateArray().Any(k => HasMesh(k.GetInt32())));
        return Enumerable.Range(0, nodes.GetArrayLength())
            .Where(i => nodes[i].TryGetProperty("name", out _) && HasMesh(i))
            .Select(i => nodes[i].GetProperty("name").GetString()!).ToList();
    }

    [Theory]
    [InlineData("respiratory")]
    [InlineData("cardiovascular")]
    [InlineData("thorax")]
    [InlineData("neurological")]
    [InlineData("renal")]
    [InlineData("gastrointestinal")]
    public async Task Every_part_of_an_organ_close_up_has_a_note(string stageId)
    {
        var http = TestHttp.Wwwroot();
        var catalog = new AnatomyCatalogService(http);
        var stage = await new AnatomyStageService(http).GetStageAsync(stageId);
        var labels = stage!.Models.SelectMany(m => PartNames(m.Url)).Select(BodyLabels.Pretty).Where(l => l != "").Distinct().ToList();
        Assert.NotEmpty(labels);
        var missing = new List<string>();
        foreach (var label in labels)
            if (await catalog.GetCloseUpNoteAsync(stageId, label) is not { Description.Length: > 0, ClinicalNotes.Length: > 0 }) missing.Add(label);
        Assert.True(missing.Count == 0, "Close-up parts without a note:\n" + string.Join("\n", missing));
    }

    [Theory]
    [InlineData("Allen_angular_gyrus_L", "Angular gyrus (left)")]
    [InlineData("Allen_preoptic_region_of_HTH_R", "Preoptic region of hypothalamus (right)")]
    [InlineData("Allen_brain", "Brain")]
    [InlineData("VH_M_optic_chiasm", "Optic chiasm")]
    [InlineData("Sketchfab_model", "")]
    [InlineData("Heart_Material.001_0", "")]
    [InlineData("Heart", "Heart")]
    public void Close_up_node_names_are_readable(string node, string label) => Assert.Equal(label, BodyLabels.Pretty(node));

    [Fact]
    public async Task A_close_up_part_keeps_its_side_and_credits_its_own_model()
    {
        var note = await new AnatomyCatalogService(TestHttp.Wwwroot()).GetCloseUpNoteAsync("neurological", "Hypothalamus (right)");
        Assert.Equal("Hypothalamus (right)", note!.Name);
        Assert.Equal("NIH 3D mesh", note.Provenance);
        Assert.Equal("draft", note.ReviewStatus);
    }
}
