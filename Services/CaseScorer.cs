using ClinSim.Models;

namespace ClinSim.Services;

/// <summary>An objective in the debrief: met or not, and the evidence either way.</summary>
public sealed record ObjectiveResult(CaseObjective Objective, bool Met, IReadOnlyList<string> Evidence, IReadOnlyList<string> Missing);

/// <summary>One Lasater dimension: objectives met out of those mapped to it, and the level that gives.</summary>
public sealed record RubricDimension(string Id, string Label, string Question, int Met, int Total, string Level, string Explanation);

/// <summary>A row of the timeline: an expected action and when (or whether) the student did it, or an unexpected one.</summary>
public sealed record TimelineRow(string ActionId, string Label, string Category, int? Seconds, bool Expected, bool Distractor, bool Correct, string? Note);

public sealed record DebriefReport(
    string ScenarioId,
    string CaseTitle,
    int ElapsedSeconds,
    IReadOnlyList<ObjectiveResult> Objectives,
    IReadOnlyList<RubricDimension> Rubric,
    IReadOnlyList<CriticalFailure> CriticalFailures,
    IReadOnlyList<TimelineRow> Timeline,
    IReadOnlyList<StateVisit> States,
    IReadOnlyList<string> Takeaways,
    bool Passed)
{
    public int ObjectivesMet => Objectives.Count(o => o.Met);
}

/// <summary>
/// Scores a run against the case's objectives with the Lasater Clinical Judgment Rubric (Lasater 2007) dimensions
/// Noticing, Interpreting and Responding, plus the critical-action rule. Reflecting is the student's own written
/// reflection in the debrief; it is shown to the instructor, not scored automatically.
///
/// TODO(faculty): the level cut-offs (all met = Exemplary, at least 2/3 = Accomplished, at least 1/3 = Developing)
/// and the pass rule (no critical failure and at least 70% of objectives met) are placeholders for faculty review.
/// </summary>
public static class CaseScorer
{
    public const double PassFraction = 0.7;

    public static readonly IReadOnlyList<(string Id, string Label, string Question)> Dimensions = new[]
    {
        ("noticing", "Noticing", "Did you look for and recognise what mattered?"),
        ("interpreting", "Interpreting", "Did you make sense of the findings and set the priority?"),
        ("responding", "Responding", "Did you act safely and in time, communicate clearly and check the response?"),
        ("reflecting", "Reflecting", "What would you do differently? (your written reflection)"),
    };

    public static DebriefReport Score(PhysiologyEngine sim)
    {
        var def = sim.Case ?? new CaseDefinition();
        var objectives = def.Objectives.Select(o => Evaluate(o, sim)).ToList();

        var rubric = Dimensions.Select(d =>
        {
            if (d.Id == "reflecting")
                return new RubricDimension(d.Id, d.Label, d.Question, 0, 0, "Instructor review", "Written in your reflection below; your instructor reviews it.");
            var mapped = objectives.Where(o => o.Objective.Rubric == d.Id).ToList();
            var met = mapped.Count(o => o.Met);
            var level = Level(met, mapped.Count);
            var why = mapped.Count == 0
                ? "No objective in this case is mapped to this dimension."
                : $"{met} of {mapped.Count} objective{(mapped.Count == 1 ? "" : "s")} met.";
            return new RubricDimension(d.Id, d.Label, d.Question, met, mapped.Count, level, why);
        }).ToList();

        var passed = sim.CriticalFailures.Count == 0 && objectives.Count > 0 && objectives.Count(o => o.Met) >= Math.Ceiling(objectives.Count * PassFraction);
        return new DebriefReport(def.ScenarioId, sim.CaseTitle, sim.ElapsedSeconds, objectives, rubric, sim.CriticalFailures.ToList(),
            Timeline(def, sim), sim.StateHistory.ToList(), def.Debrief.Takeaways, passed);
    }

    /// <summary>The finished run as a saved attempt.</summary>
    public static SimulationResult ToResult(DebriefReport r, PhysiologyEngine sim) => new()
    {
        Id = sim.RunId,
        SubmissionId = sim.SubmissionId,
        ScenarioId = r.ScenarioId,
        Title = r.CaseTitle,
        ObjectivesMet = r.ObjectivesMet,
        ObjectivesTotal = r.Objectives.Count,
        Score = r.Objectives.Count == 0 ? 0 : (int)Math.Round(100.0 * r.ObjectivesMet / r.Objectives.Count),
        CriticalFailures = r.CriticalFailures.Count,
        Passed = r.Passed,
        TimeElapsedSeconds = r.ElapsedSeconds,
        Actions = sim.PerformedActions.Select(p => new LoggedAction(p.ActionId, p.Seconds, p.Correct, p.WrongChoices)).ToList(),
    };

    public static string Level(int met, int total)
    {
        if (total == 0) return "Not assessed";
        var f = (double)met / total;
        return f >= 1 ? "Exemplary" : f >= 2.0 / 3 ? "Accomplished" : f >= 1.0 / 3 ? "Developing" : "Beginning";
    }

    private static ObjectiveResult Evaluate(CaseObjective o, PhysiologyEngine sim)
    {
        var evidence = new List<string>();
        var missing = new List<string>();
        // With AfterAny, evidence must come after the first of those actions (in the order done) and within the limit.
        var performed = sim.PerformedActions.ToList();
        var anchorIndex = o.AfterAny.Count == 0 ? -1 : performed.FindIndex(p => o.AfterAny.Contains(p.ActionId) && p.Correct);
        int anchor = anchorIndex >= 0 ? performed[anchorIndex].Seconds : 0;
        var label = (string id) => sim.Case?.Action(id)?.Label ?? id;

        if (o.AfterAny.Count > 0 && anchorIndex < 0)
        {
            missing.Add($"Needs first: {string.Join(" or ", o.AfterAny.Select(label))}.");
            return new ObjectiveResult(o, false, evidence, missing);
        }

        foreach (var id in o.Evidence)
        {
            var done = performed.Skip(anchorIndex + 1).Where(p => p.ActionId == id).ToList();
            var good = done.FirstOrDefault(p => p.Correct && (o.WithinSeconds == null || p.Seconds - anchor <= o.WithinSeconds));
            if (good != null)
            {
                evidence.Add($"{good.Label} at {Clock(good.Seconds)}.");
            }
            else if (done.Count > 0 && done.All(p => !p.Correct))
            {
                missing.Add($"{label(id)}: done at {Clock(done[0].Seconds)}, but some answers need review.");
            }
            else if (done.Count > 0)
            {
                missing.Add($"{label(id)}: done at {Clock(done[0].Seconds)}, later than {Clock(o.WithinSeconds ?? 0)}{(o.AfterAny.Count > 0 ? " after the intervention" : "")}.");
            }
            else
            {
                missing.Add($"Not done: {label(id)}.");
            }
        }
        return new ObjectiveResult(o, missing.Count == 0 && o.Evidence.Count > 0, evidence, missing);
    }

    private static List<TimelineRow> Timeline(CaseDefinition def, PhysiologyEngine sim)
    {
        var expected = def.Objectives.SelectMany(o => o.Evidence)
            .Concat(def.CriticalActions.Where(c => c.Kind == "must-do").SelectMany(c => c.AnyOf.Count > 0 ? c.AnyOf.Take(1) : new[] { c.Action }))
            .Distinct().ToList();
        var rows = new List<TimelineRow>();
        foreach (var p in sim.PerformedActions)
        {
            var isExpected = expected.Contains(p.ActionId) || def.CriticalActions.Any(c => c.Kind == "must-do" && c.ActionIds.Contains(p.ActionId));
            var action = def.Action(p.ActionId);
            rows.Add(new TimelineRow(p.ActionId, p.Label, p.Category, p.Seconds, isExpected, p.Distractor, p.Correct,
                p.Distractor ? action?.Feedback : p.Correct ? null : "Some answers need review."));
        }
        foreach (var id in expected.Where(id => !sim.PerformedActions.Any(p => p.ActionId == id)))
        {
            var critical = def.CriticalActions.FirstOrDefault(c => c.Kind == "must-do" && c.ActionIds.Contains(id));
            if (critical != null && critical.ActionIds.Any(a => sim.PerformedActions.Any(p => p.ActionId == a))) continue; // another option was used
            var action = def.Action(id);
            rows.Add(new TimelineRow(id, action?.Label ?? id, action?.Category ?? "", null, true, false, false,
                critical != null ? critical.Reason : "Expected but not done."));
        }
        return rows.OrderBy(r => r.Seconds ?? int.MaxValue).ToList();
    }

    public static string Clock(int seconds) => $"{seconds / 60:D2}:{seconds % 60:D2}";
}
