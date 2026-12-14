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

    public async Task<AnatomyStructure?> GetStructureByIdAsync(string id)
    {
        var all = await GetStructuresAsync();
        return all.FirstOrDefault(s => string.Equals(s.Id, id, StringComparison.OrdinalIgnoreCase));
    }
}