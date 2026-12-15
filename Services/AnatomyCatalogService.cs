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
            _cachedStructures = new List<AnatomyStructure>();
        }

        return _cachedStructures;
    }

    /// <summary>Study notes for the whole-body model, one file per system (data/anatomy/notes/&lt;system&gt;.json).</summary>
    public static string PartNotesPath(string system) => $"data/anatomy/notes/{system}.json";

    private readonly Dictionary<string, Task<PartNoteFile?>> _partNotes = new();

    /// <summary>The note for a part of the whole-body model, or null when none is written. Loads that system's file once.</summary>
    public async Task<AnatomyStructure?> GetPartNoteAsync(BodyStructure part, string systemLabel)
    {
        if (!_partNotes.TryGetValue(part.System, out var load)) _partNotes[part.System] = load = LoadPartNotesAsync(part.System);
        var file = await load;
        if (file == null) return null;
        var name = PartNote.BaseName(part.Name);
        var note = file.Notes.FirstOrDefault(n => n.Parts.Contains(name)) ?? file.Patterns.Select(p => p.Expand(name)).FirstOrDefault(n => n != null);
        if (note == null) return null;
        var side = part.Label.EndsWith(" (left)") ? " (left)" : part.Label.EndsWith(" (right)") ? " (right)" : "";
        return new AnatomyStructure
        {
            Id = $"part:{part.System}:{name}",
            Name = (note.Title ?? BodyLabels.Pretty(name).Trim('(', ')', ' ')) + side,
            FilipinoName = note.Filipino ?? string.Empty,
            System = systemLabel,
            Provenance = "Z-Anatomy mesh",
            License = "Mesh: CC BY-SA 4.0 (Z-Anatomy); text: ClinSim",
            Description = note.Description,
            Function = note.Function,
            ClinicalNotes = note.Clinical,
            ReviewStatus = file.ReviewStatus,
            ReviewNotes = file.ReviewNotes,
        };
    }

    private async Task<PartNoteFile?> LoadPartNotesAsync(string system)
    {
        try
        {
            return await _http.GetFromJsonAsync<PartNoteFile>(PartNotesPath(system));
        }
        catch (Exception ex) when (ex is HttpRequestException or System.Text.Json.JsonException or NotSupportedException)
        {
            Console.WriteLine($"Part notes not loaded ({system}): {ex.Message}");
            return null;
        }
    }

    public async Task<AnatomyStructure?> GetStructureByIdAsync(string id)
    {
        var all = await GetStructuresAsync();
        return all.FirstOrDefault(s => string.Equals(s.Id, id, StringComparison.OrdinalIgnoreCase));
    }
}