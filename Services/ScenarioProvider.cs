using System.Net.Http.Json;
using ClinSim.Models;

namespace ClinSim.Services;

public class ScenarioProvider
{
    private readonly HttpClient _http;
    private List<Scenario>? _cachedScenarios;

    private static readonly string[] ScenarioFiles = new[]
    {
        "respiratory-distress.json",
        "dengue-warning-signs.json",
        "pulmonary-tuberculosis.json",
        "postpartum-hemorrhage.json",
        "leptospirosis-flood.json",
        "hypertensive-urgency.json",
        "hypoglycemia-t2dm.json",
        "acute-gastroenteritis.json",
        "pediatric-asthma.json",
        "community-acquired-pneumonia.json"
    };

    public ScenarioProvider(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Scenario>> GetScenariosAsync()
    {
        if (_cachedScenarios != null)
            return _cachedScenarios;

        var list = new List<Scenario>();
        foreach (var file in ScenarioFiles)
        {
            try
            {
                var scenario = await _http.GetFromJsonAsync<Scenario>($"data/scenarios/{file}");
                if (scenario != null)
                {
                    list.Add(scenario);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading scenario {file}: {ex.Message}");
            }
        }

        _cachedScenarios = list;
        return _cachedScenarios;
    }

    public async Task<Scenario?> GetScenarioByIdAsync(string id)
    {
        var all = await GetScenariosAsync();
        return all.FirstOrDefault(s => string.Equals(s.Id, id, StringComparison.OrdinalIgnoreCase))
               ?? all.FirstOrDefault();
    }
}