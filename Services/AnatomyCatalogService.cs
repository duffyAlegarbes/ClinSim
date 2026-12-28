using System.Net.Http.Json;
using ClinSim.Models;

namespace ClinSim.Services;

public class AnatomyCatalogService
{
    private readonly HttpClient _http;
    private List<AnatomyStructure>? _cachedStructures;

    private readonly ContentService? _content;

    public AnatomyCatalogService(HttpClient http, ContentService? content = null)
    {
        _http = http;
        _content = content;
    }

    /// <summary>Every note. An instructor's reviewed note takes the place of the built-in note with the same id.</summary>
    public async Task<List<AnatomyStructure>> GetStructuresAsync()
    {
        var builtIn = await GetBuiltInAsync();
        var notes = (await GetNotesAsync()).Select(n => n.Structure).ToList();
        return notes.Count == 0 ? builtIn : builtIn.Where(s => notes.All(n => n.Id != s.Id)).Concat(notes).ToList();
    }

    /// <summary>The instructors' reviewed notes with the body parts they cover.</summary>
    public async Task<IReadOnlyList<AuthoredNote>> GetNotesAsync() => _content == null ? Array.Empty<AuthoredNote>() : await _content.NotesAsync();

    public async Task<List<AnatomyStructure>> GetBuiltInAsync()
    {
        if (_cachedStructures != null) return _cachedStructures;

        try
        {
            _cachedStructures = await _http.GetFromJsonAsync<List<AnatomyStructure>>("data/anatomy/manifest.json") 
                                ?? new List<AnatomyStructure>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading anatomy manifest: {ex.Message}");
            return new List<AnatomyStructure>(); // not kept: the next call tries again
        }

        return _cachedStructures;
    }

    /// <summary>Study notes for the whole-body model, one file per system (data/anatomy/notes/&lt;system&gt;.json).</summary>
    public static string PartNotesPath(string system) => $"data/anatomy/notes/{system}.json";

    private readonly Dictionary<string, Task<PartNoteFile?>> _partNotes = new();

    /// <summary>The note for a part of the whole-body model, or null when none is written. Loads that system's file once.</summary>
    public async Task<AnatomyStructure?> GetPartNoteAsync(BodyStructure part, string systemLabel)
    {
        var file = await PartNotesAsync(part.System);
        if (file == null) return null;
        var name = PartNote.BaseName(part.Name);
        var note = file.Notes.FirstOrDefault(n => n.Parts.Contains(name)) ?? file.Patterns.Select(p => p.Expand(name)).FirstOrDefault(n => n != null);
        return note == null ? null : ToStructure(note, file, $"part:{part.System}:{name}", BodyLabels.Pretty(name).Trim('(', ')', ' '), SideOf(part.Label), systemLabel);
    }

    /// <summary>Notes for parts that exist only in the organ close-ups (the Allen brain, the lungs and heart overview).</summary>
    public const string CloseUpNotes = "closeups";

    private static readonly Dictionary<string, string> SystemLabels = new()
    {
        ["skeletal"] = "Bones", ["muscular"] = "Muscles", ["nervous"] = "Nervous system", ["cardiovascular"] = "Heart and vessels",
        ["visceral"] = "Organs", ["lymphatic"] = "Lymphatic system", ["joints"] = "Joints and ligaments",
    };

    private Task<(BodyCatalog? Catalog, AnatomyStageFile? Stages)>? _closeUpData;

    /// <summary>
    /// The note for a part picked in an organ close-up, found by its label ("Angular gyrus (left)"). Looks in the close-up
    /// notes, then in the whole-body notes (the Z-Anatomy close-ups use the same part names), then for the organ note the
    /// part is linked to in the whole body. Null when none is written.
    /// </summary>
    public async Task<AnatomyStructure?> GetCloseUpNoteAsync(string stageId, string label)
    {
        var side = SideOf(label);
        var name = label[..^side.Length];
        if (stageId is "neurological" or "respiratory")
        {
            if (await PartNotesAsync(CloseUpNotes) is { } file && file.Notes.FirstOrDefault(n => n.Parts.Any(p => BodyLabels.Pretty(p) == name)) is { } note)
                return ToStructure(note, file, $"part:{CloseUpNotes}:{name}", name, side, stageId == "neurological" ? "Brain" : "Lungs and heart",
                    stageId == "neurological" ? "NIH 3D mesh" : "Sketchfab model", "Mesh: CC BY 4.0; text: ClinSim");
        }

        var (catalog, stages) = await (_closeUpData ??= LoadCloseUpDataAsync());
        if (catalog == null || stages == null) _closeUpData = null; // failed download: try again next time
        var part = catalog?.Structures.FirstOrDefault(s => s.Label == label);
        if (part == null) return null;
        if (await GetPartNoteAsync(part, SystemLabels.GetValueOrDefault(part.System, part.System)) is { } own) return own;
        var organ = stages?.Stages.FirstOrDefault(s => s.Id == "body")?.Structures.FirstOrDefault(s => s.Value.Contains(part.Name)).Key;
        return organ == null ? null : (await GetStructuresAsync()).FirstOrDefault(s => s.Id == organ);
    }

    private async Task<(BodyCatalog?, AnatomyStageFile?)> LoadCloseUpDataAsync() =>
        (await ReadAsync<BodyCatalog>(BodyService.CatalogPath), await ReadAsync<AnatomyStageFile>(AnatomyStageService.StagesPath));

    private static string SideOf(string label) => label.EndsWith(" (left)") ? " (left)" : label.EndsWith(" (right)") ? " (right)" : "";

    private static AnatomyStructure ToStructure(PartNote note, PartNoteFile file, string id, string name, string side, string systemLabel,
        string provenance = "Z-Anatomy mesh", string license = "Mesh: CC BY-SA 4.0 (Z-Anatomy); text: ClinSim") =>
        new()
        {
            Id = id,
            Name = (note.Title ?? name) + side,
            FilipinoName = note.Filipino ?? string.Empty,
            System = systemLabel,
            Provenance = provenance,
            License = license,
            Description = note.Description,
            Function = note.Function,
            ClinicalNotes = note.Clinical,
            ReviewStatus = file.ReviewStatus,
            ReviewNotes = file.ReviewNotes,
        };

    /// <summary>A system's notes, downloaded once. A failed download is not kept, so the next pick tries again.</summary>
    private async Task<PartNoteFile?> PartNotesAsync(string system)
    {
        if (!_partNotes.TryGetValue(system, out var load)) _partNotes[system] = load = ReadAsync<PartNoteFile>(PartNotesPath(system));
        var file = await load;
        if (file == null) _partNotes.Remove(system);
        return file;
    }

    private async Task<T?> ReadAsync<T>(string path) where T : class
    {
        try
        {
            return await _http.GetFromJsonAsync<T>(path);
        }
        catch (Exception ex) when (ex is HttpRequestException or System.Text.Json.JsonException or NotSupportedException)
        {
            Console.WriteLine($"Not loaded ({path}): {ex.Message}");
            return null;
        }
    }

    public async Task<AnatomyStructure?> GetStructureByIdAsync(string id)
    {
        var all = await GetStructuresAsync();
        return all.FirstOrDefault(s => string.Equals(s.Id, id, StringComparison.OrdinalIgnoreCase));
    }
}