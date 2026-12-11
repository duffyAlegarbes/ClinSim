using System.Net.Http.Json;
using System.Text.Json;
using ClinSim.Models;

namespace ClinSim.Services;

/// <summary>
/// Loads case engine v2 files (wwwroot/data/cases/&lt;scenarioId&gt;.json) and the shared action catalogue, and
/// resolves them into a ready-to-run <see cref="CaseDefinition"/>: catalogue entries copied into actions that
/// "use" them, catalogue findings added, the right-patient check put first in every medication, and the
/// patient's first name filled in.
/// </summary>
public class CaseService
{
    /// <summary>Scenarios that have a case file (all of them since Phase 21).</summary>
    public static readonly IReadOnlyList<string> CaseIds = ScenarioProvider.ScenarioFiles.Select(f => f[..^".json".Length]).ToList();

    public static bool HasCase(string? scenarioId) => scenarioId != null && CaseIds.Contains(scenarioId, StringComparer.OrdinalIgnoreCase);

    private readonly HttpClient _http;
    private ActionCatalog? _catalog;
    private readonly Dictionary<string, CaseDefinition> _raw = new(StringComparer.OrdinalIgnoreCase);

    public CaseService(HttpClient http) => _http = http;

    public async Task<ActionCatalog> GetCatalogAsync() =>
        _catalog ??= await _http.GetFromJsonAsync<ActionCatalog>("data/cases/actions.json", ScenarioProvider.JsonOptions) ?? new ActionCatalog();

    /// <summary>The case for a scenario, resolved for this patient. Each call returns a fresh copy.</summary>
    public async Task<CaseDefinition?> GetCaseAsync(string scenarioId, Patient? patient = null)
    {
        if (!HasCase(scenarioId)) return null;
        if (!_raw.TryGetValue(scenarioId, out var raw))
        {
            raw = await _http.GetFromJsonAsync<CaseDefinition>($"data/cases/{scenarioId}.json", ScenarioProvider.JsonOptions);
            if (raw == null) return null;
            _raw[scenarioId] = raw;
        }
        return Resolve(raw, await GetCatalogAsync(), patient);
    }

    /// <summary>Copies catalogue data into the case (pure; the tests use it on files read from disk).</summary>
    public static CaseDefinition Resolve(CaseDefinition raw, ActionCatalog catalog, Patient? patient)
    {
        // Deep copy so a run never changes the cached file.
        var json = JsonSerializer.Serialize(raw, ScenarioProvider.JsonOptions);
        var firstName = patient?.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "the patient";
        json = json.Replace("{firstName}", firstName);
        var def = JsonSerializer.Deserialize<CaseDefinition>(json, ScenarioProvider.JsonOptions)!;

        foreach (var action in def.Actions)
        {
            var from = action.Use is { } use ? catalog.Actions.FirstOrDefault(a => a.Id == use) : null;
            if (from != null)
            {
                if (string.IsNullOrEmpty(action.Category)) action.Category = from.Category;
                action.Group ??= from.Group;
                if (string.IsNullOrEmpty(action.Label)) action.Label = from.Label;
                action.Description ??= from.Description;
                if (action.Reveals.Count == 0) action.Reveals = new(from.Reveals);
                action.Continuous |= from.Continuous;
                action.Exclusive ??= from.Exclusive;
                action.Repeatable |= from.Repeatable;
                action.Distractor |= from.Distractor;
                action.Equipment ??= from.Equipment;
                action.Feedback ??= from.Feedback;
            }
            if (action.Category == "medicate" && !action.Distractor)
            {
                var shared = JsonSerializer.Deserialize<List<ActionChoice>>(
                    JsonSerializer.Serialize(catalog.MedicationChoices, ScenarioProvider.JsonOptions).Replace("{firstName}", firstName),
                    ScenarioProvider.JsonOptions)!;
                action.Choices.InsertRange(0, shared.Where(s => action.Choices.All(c => c.Id != s.Id)));
            }
        }
        foreach (var f in catalog.Findings.Where(f => def.Findings.All(d => d.Id != f.Id)))
            def.Findings.Add(f);
        return def;
    }
}
