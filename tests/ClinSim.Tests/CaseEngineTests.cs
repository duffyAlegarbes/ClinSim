using System.Text.Json;
using ClinSim.Models;
using ClinSim.Services;
using Json.Schema;

namespace ClinSim.Tests;

/// <summary>
/// Case engine v2 (Batch 2, Phase 21): every case file is valid against case.schema.json, every reference resolves,
/// every case meets the acceptance rules (3+ states, a wrong-path consequence, a critical action), and every
/// transition fires from its own trigger. The engine is driven with Tick() so results are deterministic.
/// </summary>
public class CaseEngineTests : IDisposable
{
    private static string CasesDir => Path.Combine(TestPaths.Wwwroot, "data", "cases");
    private static readonly JsonSerializerOptions Json = ScenarioProvider.JsonOptions;
    private static readonly Lazy<JsonSchema> Schema = new(() => JsonSchema.FromText(File.ReadAllText(Path.Combine(CasesDir, "case.schema.json"))));
    private readonly PhysiologyEngine _engine = new();

    public void Dispose() => _engine.Dispose();

    public static IEnumerable<object[]> CaseIds() =>
        Directory.GetFiles(CasesDir, "*.json")
            .Select(Path.GetFileNameWithoutExtension)
            .Where(n => n is not "actions" and not "case.schema")
            .Select(n => new object[] { n! });

    private static ActionCatalog Catalog() =>
        JsonSerializer.Deserialize<ActionCatalog>(File.ReadAllText(Path.Combine(CasesDir, "actions.json")), Json)!;

    private static Scenario ScenarioFor(string id) =>
        JsonSerializer.Deserialize<Scenario>(File.ReadAllText(Path.Combine(TestPaths.Wwwroot, "data", "scenarios", id + ".json")), Json)!;

    private static CaseDefinition Load(string id)
    {
        var raw = JsonSerializer.Deserialize<CaseDefinition>(File.ReadAllText(Path.Combine(CasesDir, id + ".json")), Json)!;
        return CaseService.Resolve(raw, Catalog(), ScenarioFor(id).Patient);
    }

    private CaseDefinition Start(string id)
    {
        var def = Load(id);
        var scenario = ScenarioFor(id);
        _engine.LoadCase(def, scenario.Patient.Vitals, scenario.Title);
        _engine.Pause();
        return def;
    }

    /// <summary>The correct option for every question of an action.</summary>
    private static ChoiceAnswers Correct(CaseAction a)
    {
        var answers = new ChoiceAnswers();
        foreach (var c in a.Choices) answers[c.Id] = c.Options.FindIndex(o => o.Correct);
        return answers;
    }

    /// <summary>Does an action correctly, after anything it requires.</summary>
    private ActionOutcome Do(CaseDefinition def, string actionId)
    {
        foreach (var r in def.Action(actionId)!.Requires.Where(r => !_engine.Done(r))) Do(def, r);
        return _engine.Perform(actionId, Correct(def.Action(actionId)!));
    }

    // ---------- files ----------

    [Fact]
    public void Every_scenario_has_a_case_file()
    {
        var missing = ScenarioProvider.ScenarioFiles.Where(f => !File.Exists(Path.Combine(CasesDir, f))).ToList();
        Assert.True(missing.Count == 0, "No case file for: " + string.Join(", ", missing));
    }

    [Theory]
    [MemberData(nameof(CaseIds))]
    public void Case_file_is_valid_against_the_schema(string id)
    {
        var schema = Schema.Value;
        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(CasesDir, id + ".json")));
        var result = schema.Evaluate(doc.RootElement, new EvaluationOptions { OutputFormat = OutputFormat.List });
        var errors = (result.Details ?? new List<EvaluationResults>())
            .Where(d => d.Errors != null).SelectMany(d => d.Errors!.Select(e => $"{d.InstanceLocation}: {e.Value}")).ToList();
        Assert.True(result.IsValid, $"{id}: " + string.Join(" | ", errors.Take(10)));
    }

    [Theory]
    [MemberData(nameof(CaseIds))]
    public void Every_reference_in_the_case_resolves(string id)
    {
        var def = Load(id);
        var raw = JsonSerializer.Deserialize<CaseDefinition>(File.ReadAllText(Path.Combine(CasesDir, id + ".json")), Json)!;
        var catalog = Catalog();
        var states = def.States.Select(s => s.Id).ToHashSet();
        var actions = def.Actions.Select(a => a.Id).ToHashSet();
        var findings = def.Findings.Select(f => f.Id).ToHashSet();
        var problems = new List<string>();

        Assert.Equal(id, def.ScenarioId);
        if (!states.Contains(def.InitialState)) problems.Add($"initial state {def.InitialState}");
        problems.AddRange(def.States.GroupBy(s => s.Id).Where(g => g.Count() > 1).Select(g => $"duplicate state {g.Key}"));
        problems.AddRange(def.Actions.GroupBy(a => a.Id).Where(g => g.Count() > 1).Select(g => $"duplicate action {g.Key}"));
        problems.AddRange(def.Findings.GroupBy(f => f.Id).Where(g => g.Count() > 1).Select(g => $"duplicate finding {g.Key}"));
        foreach (var t in def.Transitions)
        {
            if (t.From != "*" && !states.Contains(t.From)) problems.Add($"transition from {t.From}");
            if (!states.Contains(t.To)) problems.Add($"transition to {t.To}");
            foreach (var a in new[] { t.When.Action }.Concat(t.When.AllActions ?? new()).Concat(t.When.NoneActive ?? new()).Where(a => a != null))
                if (!actions.Contains(a!)) problems.Add($"transition trigger action {a}");
            foreach (var a in t.When.NoneActive ?? new())
                if (def.Action(a)?.Continuous != true) problems.Add($"noneActive needs a continuous action: {a}");
        }
        foreach (var a in raw.Actions.Where(a => a.Use != null))
            if (catalog.Actions.All(c => c.Id != a.Use)) problems.Add($"action {a.Id} uses unknown catalogue entry {a.Use}");
        foreach (var a in def.Actions)
        {
            if (string.IsNullOrWhiteSpace(a.Label) || string.IsNullOrWhiteSpace(a.Category)) problems.Add($"action {a.Id} has no label or category");
            foreach (var f in a.Reveals) if (!findings.Contains(f)) problems.Add($"action {a.Id} reveals unknown finding {f}");
            foreach (var r in a.Requires) if (!actions.Contains(r)) problems.Add($"action {a.Id} requires unknown action {r}");
            foreach (var c in a.Choices)
                if (c.Options.Count(o => o.Correct) != 1) problems.Add($"action {a.Id} question {c.Id} needs exactly one correct option");
            if (a.Category == "medicate" && !a.Distractor && a.Medication == null) problems.Add($"medication {a.Id} has no order");
            if (a.Category == "medicate" && !a.Distractor && a.Choices.All(c => c.Id != "right-patient")) problems.Add($"medication {a.Id} has no right-patient check");
            if (a.Category == "assess" && a.Reveals.Count == 0) problems.Add($"assessment {a.Id} reveals nothing");
        }
        foreach (var f in def.Findings)
            foreach (var s in f.ByState.Keys.Concat(f.Sound?.ByState.Keys ?? Enumerable.Empty<string>()))
                if (!states.Contains(s)) problems.Add($"finding {f.Id} text for unknown state {s}");
        foreach (var c in def.CriticalActions)
            foreach (var a in c.ActionIds) if (!actions.Contains(a)) problems.Add($"critical {c.Id} action {a}");
        foreach (var o in def.Objectives)
            foreach (var a in o.Evidence.Concat(o.AfterAny)) if (!actions.Contains(a)) problems.Add($"objective {o.Id} action {a}");

        Assert.True(problems.Count == 0, $"{id}: " + string.Join("; ", problems));
    }

    [Theory]
    [MemberData(nameof(CaseIds))]
    public void Case_meets_the_acceptance_rules(string id)
    {
        var def = Load(id);
        Assert.True(def.States.Count >= 3, $"{id}: needs at least 3 states");
        // A wrong path: inaction (time) or a distractor leads to a worse state.
        Assert.Contains(def.Transitions, t => def.State(t.To)!.IsWorse
            && (t.When.AfterSeconds != null || (t.When.Action != null && def.Action(t.When.Action)!.Distractor) || t.When.Param != null));
        Assert.NotEmpty(def.CriticalActions);
        Assert.Contains(def.Actions, a => a.Distractor);
        Assert.Contains(def.Actions, a => a.Category == "medicate" && !a.Distractor);
        Assert.Contains(def.Actions, a => a.Category == "communicate" && a.Choices.Count > 0);
        Assert.Contains(def.Actions, a => a.Category == "document");
        Assert.Equal("draft", def.ReviewStatus);
        Assert.False(string.IsNullOrWhiteSpace(def.ReviewNotes), $"{id}: new content needs a TODO(faculty) note");
        Assert.Contains("TODO(faculty)", def.ReviewNotes);
        foreach (var dim in new[] { "noticing", "interpreting", "responding" })
            Assert.True(def.Objectives.Any(o => o.Rubric == dim), $"{id}: no objective for {dim}");
    }

    [Theory]
    [MemberData(nameof(CaseIds))]
    public void Scenario_objectives_are_kept_word_for_word(string id)
    {
        var def = Load(id);
        foreach (var text in ScenarioFor(id).Objectives)
            Assert.Contains(def.Objectives, o => o.Text == text);
    }

    // ---------- transitions ----------

    public static IEnumerable<object[]> Transitions() =>
        CaseIds().SelectMany(c =>
        {
            var def = Load((string)c[0]);
            return def.Transitions.Select((t, i) => new object[] { c[0], i });
        });

    [Theory]
    [MemberData(nameof(Transitions))]
    public void Transition_fires_from_its_trigger(string id, int index)
    {
        var def = Start(id);
        var t = def.Transitions[index];
        var from = t.From == "*" ? def.States.First(s => s.Id != t.To && !s.Terminal).Id : t.From;
        _engine.ForceState(from);
        var w = t.When;

        switch (w.Kind)
        {
            case "action":
                Assert.True(Do(def, w.Action!).Accepted, $"{w.Action} was not accepted");
                break;
            case "allActions":
                foreach (var a in w.AllActions!) Do(def, a);
                break;
            case "noneActive":
                // Put one of the devices on first, then take everything off.
                Do(def, w.NoneActive![0]);
                _engine.ForceState(from);
                foreach (var a in w.NoneActive) _engine.Stop(a);
                break;
            case "time":
                for (var i = 0; i < w.AfterSeconds; i++) _engine.Tick();
                break;
            case "vital":
                _engine.Set(w.Param!, w.Below != null ? w.Below.Value - 1 : w.Above!.Value + 1);
                _engine.CheckTransitions();
                break;
        }

        Assert.True(_engine.CurrentState!.Id == t.To || _engine.StateHistory.Skip(1).Any(v => v.StateId == t.To),
            $"{id} #{index} {from} -> {t.To} ({w.Kind}) ended in {_engine.CurrentState.Id}");
    }

    // ---------- runs ----------

    [Theory]
    [MemberData(nameof(CaseIds))]
    public void Doing_every_expected_action_correctly_passes(string id)
    {
        var def = Start(id);
        // Objectives in order (those that need an earlier action last, after their anchor), then any must-do left.
        var evidence = def.Objectives.OrderBy(o => o.AfterAny.Count).SelectMany(o => o.AfterAny.Take(1).Concat(o.Evidence)).Distinct();
        foreach (var a in evidence.Concat(def.CriticalActions.Where(c => c.Kind == "must-do").Select(c => c.ActionIds.First())))
        {
            if (_engine.IsActive(a) || (_engine.Done(a) && def.Action(a)!.Repeatable == false)) continue;
            Assert.True(Do(def, a).Accepted, $"{id}: {a} not accepted");
            _engine.Tick();
        }
        // Reassessments after the intervention.
        foreach (var o in def.Objectives.Where(o => o.AfterAny.Count > 0))
            foreach (var a in o.Evidence) Do(def, a);
        _engine.EndCase();

        var report = CaseScorer.Score(_engine);
        var unmet = report.Objectives.Where(o => !o.Met).Select(o => $"{o.Objective.Id}: {string.Join(" ", o.Missing)}");
        Assert.True(report.Objectives.All(o => o.Met), $"{id}: " + string.Join(" | ", unmet));
        Assert.Empty(report.CriticalFailures);
        Assert.True(report.Passed);
        Assert.All(report.Rubric.Where(r => r.Total > 0), r => Assert.Equal("Exemplary", r.Level));
    }

    [Theory]
    [MemberData(nameof(CaseIds))]
    public void Doing_nothing_fails_on_a_critical_action(string id)
    {
        var def = Start(id);
        for (var i = 0; i < 900; i++) _engine.Tick();
        _engine.EndCase();

        var report = CaseScorer.Score(_engine);
        Assert.NotEmpty(report.CriticalFailures);
        Assert.False(report.Passed);
        Assert.Contains(_engine.StateHistory, v => def.State(v.StateId)!.IsWorse);
    }

    [Theory]
    [MemberData(nameof(CaseIds))]
    public void A_wrong_medication_answer_is_a_safety_error_and_is_not_given(string id)
    {
        var def = Start(id);
        var med = def.Actions.First(a => a.Category == "medicate" && !a.Distractor);
        var answers = Correct(med);
        var dose = med.Choices.First(c => c.Critical && c.Id != "right-patient");
        answers[dose.Id] = dose.Options.FindIndex(o => !o.Correct);
        foreach (var r in med.Requires) Do(def, r);

        var outcome = _engine.Perform(med.Id, answers);

        Assert.Contains(dose.Id, outcome.WrongChoices);
        Assert.Contains(_engine.CriticalFailures, f => f.Id == $"{med.Id}:{dose.Id}");
        Assert.False(_engine.Done(med.Id));
    }

    [Theory]
    [MemberData(nameof(CaseIds))]
    public void Readings_are_filled_from_the_engine(string id)
    {
        var def = Start(id);
        Do(def, "vitals");
        var vitals = _engine.RevealedFindings.Single(f => f.FindingId == "vitals");
        var v = ScenarioFor(id).Patient.Vitals;
        Assert.Contains($"BP {v.BloodPressureSystolic}/{v.BloodPressureDiastolic} mmHg", vitals.Text);
        Assert.Contains($"HR {v.HeartRate}/min", vitals.Text);
        var used = def.Actions.SelectMany(a => a.Reveals).ToHashSet();
        Assert.DoesNotContain("{", string.Join(" ", def.Findings.Where(f => used.Contains(f.Id)).Select(f => _engine.Fill(f.Text))));
    }

    // ---------- respiratory distress: values carried over unchanged ----------

    [Fact]
    public void Respiratory_oxygen_effects_match_the_bedside_data()
    {
        var def = Load("respiratory-distress");
        var bedside = JsonSerializer.Deserialize<BedsideCase>(File.ReadAllText(Path.Combine(TestPaths.Wwwroot, "data", "bedside", "respiratory-distress.json")), Json)!;
        foreach (var (item, actionId) in new[] { ("nrb-mask", "o2-nrb"), ("nasal-cannula", "o2-cannula") })
        {
            var iv = bedside.Interventions[item];
            var effects = def.Action(actionId)!.Effects.ToDictionary(e => e.Param, e => e.Target);
            Assert.Equal(iv.TargetSpO2, effects["spo2"]);
            Assert.Equal(iv.TargetHeartRate, effects["heartRate"]);
            Assert.Equal(iv.TargetRespRate, effects["respiratoryRate"]);
            Assert.Equal(iv.TargetSystolicBp, effects["systolic"]);
            Assert.Equal(item, def.Action(actionId)!.Equipment);
        }
    }

    [Fact]
    public void Respiratory_non_rebreather_behaves_as_before()
    {
        var def = Start("respiratory-distress");
        Assert.Equal(89, _engine.CurrentVitals.OxygenSaturation);
        Do(def, "o2-nrb");
        for (var i = 0; i < 60; i++) _engine.Tick();
        Assert.Equal(97, _engine.CurrentVitals.OxygenSaturation);
        Assert.Equal(86, _engine.CurrentVitals.HeartRate);
        Assert.Equal(18, _engine.CurrentVitals.RespiratoryRate);
        Assert.Equal(130, _engine.CurrentVitals.BloodPressureSystolic);
        Assert.Equal("on-oxygen", _engine.CurrentState!.Id);

        _engine.Stop("o2-nrb");
        Assert.Equal("baseline", _engine.CurrentState!.Id);
        for (var i = 0; i < 60; i++) _engine.Tick();
        Assert.Equal(89, _engine.CurrentVitals.OxygenSaturation);
    }

    [Fact]
    public void Respiratory_reassessment_counts_only_within_two_minutes_after_oxygen()
    {
        var def = Start("respiratory-distress");
        Do(def, "vitals"); // before oxygen: does not count
        _engine.Tick();
        Do(def, "o2-nrb");
        for (var i = 0; i < 130; i++) _engine.Tick();
        Do(def, "vitals"); // too late
        _engine.EndCase();

        var reassess = CaseScorer.Score(_engine).Objectives.Single(o => o.Objective.Id == "obj-reassess");
        Assert.False(reassess.Met);
        Assert.Contains("later than", string.Join(" ", reassess.Missing));
    }

    [Fact]
    public void Switching_oxygen_devices_keeps_only_one_on_the_face()
    {
        var def = Start("respiratory-distress");
        Do(def, "o2-cannula");
        Do(def, "o2-nrb");
        Assert.True(_engine.IsActive("o2-nrb"));
        Assert.False(_engine.IsActive("o2-cannula"));
    }

    [Fact]
    public void Sedating_the_retaining_patient_fails_the_case()
    {
        var def = Start("respiratory-distress");
        Do(def, "diazepam");
        Assert.Contains(_engine.CriticalFailures, f => f.Id == "no-sedation");
        Assert.Equal("tiring", _engine.CurrentState!.Id);
    }

    [Fact]
    public void The_right_patient_check_names_the_patient()
    {
        var def = Load("respiratory-distress");
        var check = def.Action("salbutamol")!.Choices[0];
        Assert.Equal("right-patient", check.Id);
        Assert.Contains(check.Options, o => o.Text.Contains("Are you Maria?"));
    }
}
