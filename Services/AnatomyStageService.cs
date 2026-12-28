using System.Net.Http.Json;
using ClinSim.Models;

namespace ClinSim.Services;

/// <summary>Loads 3D viewer stages (which models to show for an organ system) from data.</summary>
public class AnatomyStageService
{
    public const string StagesPath = "data/anatomy/stages.json";

    private readonly HttpClient _http;
    private List<AnatomyStage>? _cache;

    public AnatomyStageService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<AnatomyStage>> GetStagesAsync()
    {
        if (_cache != null) return _cache;
        try
        {
            var file = await _http.GetFromJsonAsync<AnatomyStageFile>(StagesPath);
            return _cache = file?.Stages ?? new List<AnatomyStage>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading anatomy stages: {ex.Message}");
            return new List<AnatomyStage>(); // not kept: the next call tries again
        }
    }

    /// <summary>Returns the stage with this id, or null if none is configured.</summary>
    public async Task<AnatomyStage?> GetStageAsync(string id)
    {
        var all = await GetStagesAsync();
        return all.FirstOrDefault(s => string.Equals(s.Id, id, StringComparison.OrdinalIgnoreCase));
    }
}
