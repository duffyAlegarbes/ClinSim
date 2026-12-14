using System.Text.Json.Serialization;

namespace ClinSim.Models;

/// <summary>
/// What the student writes in and after a case (Phase 26): the debrief answers, FDAR notes charted during the case,
/// nursing care plans and the ISBAR handoff. Saved with the attempt; graded by the instructor when it was assigned.
/// </summary>
public sealed class WrittenWork
{
    public string Reactions { get; set; } = "";
    public string Reflection { get; set; } = "";
    public List<FdarNote> Charts { get; set; } = new();
    public List<CarePlan> Plans { get; set; } = new();
    public IsbarHandoff Handoff { get; set; } = new();
}

/// <summary>One focus charting entry: Focus, Data, Action, Response.</summary>
public sealed class FdarNote
{
    /// <summary>Case seconds when it was charted.</summary>
    public int Seconds { get; set; }
    public string Focus { get; set; } = "";
    public string Data { get; set; } = "";
    public string Action { get; set; } = "";
    public string Response { get; set; } = "";
}

/// <summary>
/// A nursing care plan. The diagnosis is typed by the student: the NANDA-I label list is copyrighted and is not
/// shipped with ClinSim.
/// </summary>
public sealed class CarePlan
{
    public string Subjective { get; set; } = "";
    public string Objective { get; set; } = "";
    public string Diagnosis { get; set; } = "";
    public string RelatedTo { get; set; } = "";
    public string Goal { get; set; } = "";
    public List<CareIntervention> Interventions { get; set; } = new() { new() };
    public string Evaluation { get; set; } = "";
}

public sealed class CareIntervention
{
    public string Text { get; set; } = "";
    public string Rationale { get; set; } = "";
}

public sealed class IsbarHandoff
{
    public string Identify { get; set; } = "";
    public string Situation { get; set; } = "";
    public string Background { get; set; } = "";
    public string Assessment { get; set; } = "";
    public string Recommendation { get; set; } = "";

    [JsonIgnore] public bool IsEmpty => All.All(string.IsNullOrWhiteSpace);
    [JsonIgnore] public IEnumerable<string> All => new[] { Identify, Situation, Background, Assessment, Recommendation };
}

/// <summary>Ready-made grading criteria for an assignment. TODO(faculty): confirm the criteria and their points.</summary>
public static class WrittenCriteria
{
    public static readonly IReadOnlyList<(string Label, (string Text, double Points)[] Rows)> Presets = new[]
    {
        ("Reflection", new[] { ("Reflection on the case", 10d) }),
        ("FDAR charting", new[] { ("FDAR notes: focused, factual, with the patient's response", 10d) }),
        ("Care plan", new[]
        {
            ("Care plan: cues support the nursing diagnosis", 5d),
            ("Care plan: goal is measurable and has a time frame", 5d),
            ("Care plan: interventions fit the goal and have rationales", 5d),
            ("Care plan: evaluation says whether the goal was met", 5d),
        }),
        ("ISBAR handoff", new[] { ("ISBAR handoff: complete, correct and in order", 10d) }),
    };
}
