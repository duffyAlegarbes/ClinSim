using System.Net.Http.Json;
using ClinSim.Models;

namespace ClinSim.Services;

/// <summary>Loads the equipment tray, display rules and per-case bedside data from wwwroot/data/bedside/.</summary>
public class BedsideDataService
{
    public const string EquipmentPath = "data/bedside/equipment.json";
    public const string PresentationPath = "data/bedside/presentation.json";
    public static string CasePath(string scenarioId) => $"data/bedside/{scenarioId}.json";

    private readonly HttpClient _http;
    private EquipmentCatalog? _equipment;
    private PresentationRules? _rules;
    private readonly Dictionary<string, BedsideCase?> _cases = new();

    public BedsideDataService(HttpClient http) => _http = http;

    public async Task<EquipmentCatalog> GetEquipmentAsync() =>
        _equipment ??= await LoadAsync<EquipmentCatalog>(EquipmentPath) ?? new EquipmentCatalog();

    public async Task<PresentationRules> GetPresentationRulesAsync() =>
        _rules ??= await LoadAsync<PresentationRules>(PresentationPath) ?? new PresentationRules();

    /// <summary>Bedside data for a scenario, or null when the case has none.</summary>
    public async Task<BedsideCase?> GetCaseAsync(string scenarioId)
    {
        if (!_cases.TryGetValue(scenarioId, out var c))
        {
            c = await LoadAsync<BedsideCase>(CasePath(scenarioId));
            _cases[scenarioId] = c;
        }
        return c;
    }

    private async Task<T?> LoadAsync<T>(string path) where T : class
    {
        try
        {
            return await _http.GetFromJsonAsync<T>(path);
        }
        catch (Exception ex) when (ex is HttpRequestException or System.Text.Json.JsonException or NotSupportedException)
        {
            Console.WriteLine($"Bedside data not loaded ({path}): {ex.Message}");
            return null;
        }
    }
}
