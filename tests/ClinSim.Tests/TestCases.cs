using System.Text.Json;
using ClinSim.Models;
using ClinSim.Services;

namespace ClinSim.Tests;

/// <summary>Loads v2 case files from wwwroot/data/cases the same way CaseService does in the app.</summary>
internal static class TestCases
{
    public static string Dir => Path.Combine(TestPaths.Wwwroot, "data", "cases");
    private static readonly JsonSerializerOptions Json = ScenarioProvider.JsonOptions;

    public static ActionCatalog Catalog() =>
        JsonSerializer.Deserialize<ActionCatalog>(File.ReadAllText(Path.Combine(Dir, "actions.json")), Json)!;

    public static Scenario Scenario(string id) =>
        JsonSerializer.Deserialize<Scenario>(File.ReadAllText(Path.Combine(TestPaths.Wwwroot, "data", "scenarios", id + ".json")), Json)!;

    public static CaseDefinition Load(string id)
    {
        var raw = JsonSerializer.Deserialize<CaseDefinition>(File.ReadAllText(Path.Combine(Dir, id + ".json")), Json)!;
        return CaseService.Resolve(raw, Catalog(), Scenario(id).Patient);
    }

    /// <summary>Loads the case into the engine with the clock paused (tests drive ticks).</summary>
    public static CaseDefinition Start(PhysiologyEngine engine, string id = "respiratory-distress")
    {
        var def = Load(id);
        var scenario = Scenario(id);
        engine.LoadCase(def, scenario.Patient.Vitals, scenario.Title);
        engine.Pause();
        return def;
    }

    /// <summary>Correct answers for every question of an action.</summary>
    public static ChoiceAnswers Correct(CaseAction a)
    {
        var answers = new ChoiceAnswers();
        foreach (var c in a.Choices) answers[c.Id] = c.Options.FindIndex(o => o.Correct);
        return answers;
    }
}
