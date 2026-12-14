using System.Text.Json;
using System.Text.Json.Serialization;

namespace ClinSim.Models;

/// <summary>
/// Case schema v2 (Batch 2, Phase 21): one file per case in wwwroot/data/cases/&lt;scenarioId&gt;.json,
/// validated by wwwroot/data/cases/case.schema.json and the tests. The scenario file keeps the briefing
/// (patient, vitals, objectives text); this file holds what the engine runs: states, transitions,
/// findings, actions and their effects, critical actions, and the objectives' evidence.
/// </summary>
public sealed class CaseDefinition
{
    public int SchemaVersion { get; set; } = 2;
    public string ScenarioId { get; set; } = "";
    public string ReviewStatus { get; set; } = "draft";
    public string? ReviewNotes { get; set; }

    /// <summary>
    /// Starting values for parameters the scenario vitals do not hold (glucose, GCS, pain, blood volume...).
    /// Heart rate, blood pressure, respiratory rate, SpO2 and temperature come from the scenario's patient vitals.
    /// </summary>
    public Dictionary<string, double> Baseline { get; set; } = new();
    /// <summary>Parameters the bedside monitor and readings show for this case (others drive the engine only).</summary>
    public List<string> Shown { get; set; } = new();

    public string InitialState { get; set; } = "baseline";
    public List<CaseState> States { get; set; } = new();
    public List<CaseTransition> Transitions { get; set; } = new();
    public List<CaseFinding> Findings { get; set; } = new();
    public List<CaseAction> Actions { get; set; } = new();
    public List<CriticalAction> CriticalActions { get; set; } = new();
    public List<CaseObjective> Objectives { get; set; } = new();
    public CaseDebrief Debrief { get; set; } = new();
    /// <summary>PNLE areas (<see cref="PnleArea"/>) for the curriculum map. Proposals until the case is signed off.</summary>
    public List<string> NpAreas { get; set; } = new();

    public CaseState? State(string id) => States.FirstOrDefault(s => s.Id == id);
    public CaseAction? Action(string id) => Actions.FirstOrDefault(a => a.Id == id);
    public CaseFinding? Finding(string id) => Findings.FirstOrDefault(f => f.Id == id);
}

public sealed class CaseState
{
    public string Id { get; set; } = "";
    public string Label { get; set; } = "";
    public string Description { get; set; } = "";
    /// <summary>baseline | worsening | improving | critical | resolved. Worse kinds count as wrong-path consequences.</summary>
    public string Kind { get; set; } = "baseline";
    /// <summary>Where each parameter heads while in this state (no entry: it holds).</summary>
    public Dictionary<string, TargetSpec> Targets { get; set; } = new();
    /// <summary>Continuous change per second (blood loss, urine, fluid balance).</summary>
    public Dictionary<string, double> Flows { get; set; } = new();
    /// <summary>Seconds in this state before the "timeout" transitions may fire (they also need afterSeconds).</summary>
    public int? TimeLimitSeconds { get; set; }
    /// <summary>Text for the monitor's work-of-breathing line and the patient summary.</summary>
    public string? Presentation { get; set; }
    /// <summary>Terminal states end the case's clinical course (the student can still debrief).</summary>
    public bool Terminal { get; set; }

    [JsonIgnore] public bool IsWorse => Kind is "worsening" or "critical";
}

/// <summary>A target value with an optional rate (units per second); a bare number in JSON means default rate.</summary>
[JsonConverter(typeof(TargetSpecConverter))]
public sealed record TargetSpec(double Value, double? Rate = null);

public sealed class TargetSpecConverter : JsonConverter<TargetSpec>
{
    public override TargetSpec Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Number) return new TargetSpec(reader.GetDouble());
        using var doc = JsonDocument.ParseValue(ref reader);
        var o = doc.RootElement;
        double? rate = o.TryGetProperty("rate", out var r) ? r.GetDouble() : null;
        return new TargetSpec(o.GetProperty("value").GetDouble(), rate);
    }

    public override void Write(Utf8JsonWriter writer, TargetSpec value, JsonSerializerOptions options)
    {
        if (value.Rate == null) { writer.WriteNumberValue(value.Value); return; }
        writer.WriteStartObject();
        writer.WriteNumber("value", value.Value);
        writer.WriteNumber("rate", value.Rate.Value);
        writer.WriteEndObject();
    }
}

public sealed class CaseTransition
{
    /// <summary>State id, or "*" for any state that is not terminal.</summary>
    public string From { get; set; } = "*";
    public string To { get; set; } = "";
    public TransitionTrigger When { get; set; } = new();
    /// <summary>Logged when the transition fires.</summary>
    public string Message { get; set; } = "";
}

/// <summary>
/// Exactly one kind of trigger: an action, all of a set of actions, none of a set of continuous actions on (oxygen
/// taken off), time in the state, or a parameter threshold.
/// </summary>
public sealed class TransitionTrigger
{
    public string? Action { get; set; }
    public List<string>? AllActions { get; set; }
    public List<string>? NoneActive { get; set; }
    public int? AfterSeconds { get; set; }
    public string? Param { get; set; }
    public double? Below { get; set; }
    public double? Above { get; set; }

    [JsonIgnore] public string Kind =>
        Action != null ? "action" : AllActions != null ? "allActions" : NoneActive != null ? "noneActive"
        : AfterSeconds != null ? "time" : Param != null ? "vital" : "none";
}

public sealed class CaseFinding
{
    public string Id { get; set; } = "";
    /// <summary>interview | inspection | palpation | percussion | auscultation | measurement | lab | abg | imaging | ecg</summary>
    public string Kind { get; set; } = "";
    public string Label { get; set; } = "";
    /// <summary>Finding text; {param} placeholders are filled with the engine's current value when revealed.</summary>
    public string Text { get; set; } = "";
    /// <summary>Text that replaces <see cref="Text"/> while the case is in the given state.</summary>
    public Dictionary<string, string> ByState { get; set; } = new();
    /// <summary>Longer explanation (lab interpretation).</summary>
    public string? Detail { get; set; }
    /// <summary>Auscultation sound: lung patterns are synthesised from the engine's respiratory rate, heart sounds are recordings.</summary>
    public FindingSound? Sound { get; set; }
}

public sealed class FindingSound
{
    /// <summary>lung | heart</summary>
    public string Type { get; set; } = "lung";
    /// <summary>Lung: vesicular | bronchial | diminished | wheeze | crackles | absent. Heart: normal.</summary>
    public string Pattern { get; set; } = "vesicular";
    /// <summary>Lung patterns per state (wheeze settling as the patient improves).</summary>
    public Dictionary<string, string> ByState { get; set; } = new();
    /// <summary>Heart: base | apex.</summary>
    public string? Area { get; set; }
}

public sealed class CaseAction
{
    public string Id { get; set; } = "";
    /// <summary>Id in data/cases/actions.json to copy the label, category and description from.</summary>
    public string? Use { get; set; }
    /// <summary>assess | interpret | intervene | medicate | communicate | document</summary>
    public string Category { get; set; } = "";
    /// <summary>Sub-heading within the category (Interview, Examination, Diagnostics, Oxygen...).</summary>
    public string? Group { get; set; }
    public string Label { get; set; } = "";
    public string? Description { get; set; }
    public List<string> Reveals { get; set; } = new();
    public List<ActionEffect> Effects { get; set; } = new();
    /// <summary>Stays on until stopped (oxygen, an infusion); its effects last while it is on.</summary>
    public bool Continuous { get; set; }
    /// <summary>Only one continuous action of a group at a time (one oxygen device on the face).</summary>
    public string? Exclusive { get; set; }
    /// <summary>Higher wins when two active actions target the same parameter (the stronger oxygen device).</summary>
    public int Priority { get; set; }
    /// <summary>Can be done again (reassessment). Others count once.</summary>
    public bool Repeatable { get; set; }
    /// <summary>Plausible but not indicated; the feedback explains why.</summary>
    public bool Distractor { get; set; }
    /// <summary>Shown after the action (rationale, especially for distractors).</summary>
    public string? Feedback { get; set; }
    /// <summary>Questions answered before the action counts (priority problem, ISBAR, the medication check).</summary>
    public List<ActionChoice> Choices { get; set; } = new();
    public MedicationOrder? Medication { get; set; }
    /// <summary>Actions that must be done first (an infusion needs an IV line).</summary>
    public List<string> Requires { get; set; } = new();
    /// <summary>Equipment item id (data/bedside/equipment.json) that performs this action at the bedside.</summary>
    public string? Equipment { get; set; }
}

public sealed class ActionEffect
{
    public string Param { get; set; } = "";
    public double? Target { get; set; }
    public double? Rate { get; set; }
    /// <summary>Continuous change per second while active (an infusion into fluid balance).</summary>
    public double? Flow { get; set; }
    /// <summary>One-off change when the action is done (a D50W push raising glucose).</summary>
    public double? Change { get; set; }
}

public sealed class ActionChoice
{
    public string Id { get; set; } = "";
    public string Prompt { get; set; } = "";
    public List<ChoiceOption> Options { get; set; } = new();
    /// <summary>A wrong answer is a safety error that fails the case (wrong drug, dose, route or patient).</summary>
    public bool Critical { get; set; }
}

public sealed class ChoiceOption
{
    public string Text { get; set; } = "";
    public bool Correct { get; set; }
    public string? Why { get; set; }
}

public sealed class MedicationOrder
{
    public string Drug { get; set; } = "";
    public string Dose { get; set; } = "";
    public string Route { get; set; } = "";
    public string Frequency { get; set; } = "";
    public string Indication { get; set; } = "";
}

public sealed class CriticalAction
{
    public string Id { get; set; } = "";
    /// <summary>must-do (within <see cref="WithinSeconds"/>) | must-not</summary>
    public string Kind { get; set; } = "must-do";
    public string Action { get; set; } = "";
    /// <summary>Instead of <see cref="Action"/>: any one of these counts (either oxygen device).</summary>
    public List<string> AnyOf { get; set; } = new();

    [JsonIgnore] public IEnumerable<string> ActionIds => AnyOf.Count > 0 ? AnyOf : new[] { Action };
    public int? WithinSeconds { get; set; }
    public string Reason { get; set; } = "";
}

public sealed class CaseObjective
{
    public string Id { get; set; } = "";
    /// <summary>The objective text from the scenario file, unchanged.</summary>
    public string Text { get; set; } = "";
    /// <summary>Lasater Clinical Judgment Rubric dimension: noticing | interpreting | responding | reflecting.</summary>
    public string Rubric { get; set; } = "";
    /// <summary>Met when all of these actions were done (and answered correctly, for actions with choices).</summary>
    public List<string> Evidence { get; set; } = new();
    /// <summary>
    /// Optional time limit: from the start of the case, or, with <see cref="AfterAny"/>, from the first of those
    /// actions (and the evidence must come after it: reassess after the intervention).
    /// </summary>
    public int? WithinSeconds { get; set; }
    public List<string> AfterAny { get; set; } = new();
    /// <summary>Curriculum map: BSN program outcomes (<see cref="ProgramOutcome"/>) and Key Areas of Responsibility.</summary>
    public List<string> Outcomes { get; set; } = new();
    public List<string> KeyAreas { get; set; } = new();
}

public sealed class CaseDebrief
{
    /// <summary>PEARLS summary: the take-home points for this case.</summary>
    public List<string> Takeaways { get; set; } = new();
}

/// <summary>Shared action catalogue (data/cases/actions.json).</summary>
public sealed class ActionCatalog
{
    public List<CaseAction> Actions { get; set; } = new();
    /// <summary>Readings every case can use (vital signs, glucose...).</summary>
    public List<CaseFinding> Findings { get; set; } = new();
    /// <summary>Questions put first in every medication check (right patient).</summary>
    public List<ActionChoice> MedicationChoices { get; set; } = new();
}
