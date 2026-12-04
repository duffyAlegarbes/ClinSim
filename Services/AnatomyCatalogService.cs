using System.Net.Http.Json;
using ClinSim.Models;

namespace ClinSim.Services;

public class AnatomyCatalogService
{
    private readonly HttpClient _http;
    private List<AnatomyStructure>? _cachedStructures;

    public AnatomyCatalogService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<AnatomyStructure>> GetStructuresAsync()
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