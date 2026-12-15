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
}
