using System.Text.RegularExpressions;
using System.Timers;
using ClinSim.Models;

namespace ClinSim.Services;

/// <summary>
/// Physiology and case engine v2 (Batch 2, Phase 21). Runs a <see cref="CaseDefinition"/>: parameters move toward
/// targets at set rates, states change on actions, time or thresholds, actions reveal findings and declare their
/// effects in data. Every number the simulation shows comes from here.
///
/// Target rule: for each parameter, the active action with the highest priority (then the latest) that targets it
/// wins; otherwise the current state's target applies; otherwise the value holds. Flows add up.
///
/// The pre-v2 API (<see cref="InitializeScenario"/> with a <see cref="Condition"/>, and
/// <see cref="ApplyIntervention"/>) still works: a condition becomes a one-state case and an intervention an
/// action whose priority is its SpO2 target, so the strongest oxygen device still wins.
/// </summary>
public partial class PhysiologyEngine : IDisposable
{
    private readonly System.Timers.Timer _timer;
    private readonly List<SimEvent> _eventLog = new();
    private readonly Dictionary<string, double> _values = new();
    private readonly List<ActiveAction> _active = new();
    private readonly List<Intervention> _legacyInterventions = new();
    private readonly List<PerformedAction> _performed = new();
    private readonly List<RevealedFinding> _revealed = new();
    private readonly List<CriticalFailure> _critical = new();
    private readonly List<StateVisit> _states = new();
    private int _order;
    private bool _legacyMilestoneLogged;

    public PatientVitals CurrentVitals { get; private set; } = new();
    public int ElapsedSeconds { get; private set; }
    public bool IsRunning { get; private set; }
    public IReadOnlyList<SimEvent> EventLog => _eventLog.AsReadOnly();
    public IReadOnlyList<Intervention> ActiveInterventions => _legacyInterventions.AsReadOnly();

    /// <summary>The case being run (null before a case is loaded).</summary>
    public CaseDefinition? Case { get; private set; }
    public string CaseTitle { get; private set; } = "";
    /// <summary>A new id for each run, so its attempt is saved and uploaded once.</summary>
    public string RunId { get; private set; } = Guid.NewGuid().ToString();
    public string ScenarioId => Case?.ScenarioId ?? "";
    public CaseState? CurrentState { get; private set; }
    public int StateEnteredAt { get; private set; }
    public bool Ended { get; private set; }
    public IReadOnlyList<PerformedAction> PerformedActions => _performed;
    public IReadOnlyList<RevealedFinding> RevealedFindings => _revealed;
    private readonly List<FdarNote> _charts = new();
    /// <summary>FDAR notes charted in this run (Phase 26).</summary>
    public IReadOnlyList<FdarNote> ChartNotes => _charts;
    public IReadOnlyList<CriticalFailure> CriticalFailures => _critical;
    public IReadOnlyList<StateVisit> StateHistory => _states;
    /// <summary>Ids of continuous actions that are on now (oxygen, infusions).</summary>
    public IEnumerable<string> ActiveActionIds => _active.Where(a => a.ActionId != null).Select(a => a.ActionId!);

    public event Action<PatientVitals>? OnVitalsUpdated;
    public event Action<SimEvent>? OnSimEventLogged;
    public event Action<int>? OnTick;
    /// <summary>State changes, findings, critical failures: anything the action panel shows.</summary>
    public event Action? OnCaseChanged;

    public PhysiologyEngine()
    {
        _timer = new System.Timers.Timer(1000);
        _timer.Elapsed += HandleTimerTick;
    }

    // ---------- loading ----------

    /// <summary>Starts a v2 case. Vitals start from the scenario's patient vitals; other parameters from the case baseline.</summary>
    public void LoadCase(CaseDefinition definition, PatientVitals start, string title)
    {
        RunId = Guid.NewGuid().ToString();
        SubmissionId = null;
        Reset();
        Case = definition;
        CaseTitle = title;
        _values[CaseParams.HeartRate] = start.HeartRate;
        _values[CaseParams.Systolic] = start.BloodPressureSystolic;
        _values[CaseParams.Diastolic] = start.BloodPressureDiastolic;
        _values[CaseParams.RespiratoryRate] = start.RespiratoryRate;
        _values[CaseParams.SpO2] = start.OxygenSaturation;
        _values[CaseParams.Temperature] = start.TemperatureCelsius;
        foreach (var (param, value) in definition.Baseline) _values[param] = value;
        EnterState(definition.InitialState, initial: true);
        CurrentVitals = Project(start.WorkOfBreathing);
        LogEvent("Milestone", $"Case started: {title}. {CurrentState?.Label}.", "System", "Warning");
        Start();
    }

    /// <summary>Pre-v2 entry point: a one-state case at the condition's baseline (used by tests and old callers).</summary>
    public void InitializeScenario(Condition condition)
    {
        Reset();
        Case = new CaseDefinition
        {
            ScenarioId = condition.Id,
            InitialState = "baseline",
            States = new() { new CaseState { Id = "baseline", Label = condition.Name, Kind = "baseline" } },
        };
        CaseTitle = condition.Name;
        _values[CaseParams.HeartRate] = condition.BaselineHeartRate;
        _values[CaseParams.Systolic] = condition.BaselineSystolicBp;
        _values[CaseParams.Diastolic] = condition.BaselineDiastolicBp;
        _values[CaseParams.RespiratoryRate] = condition.BaselineRespRate;
        _values[CaseParams.SpO2] = condition.BaselineOxygenSaturation;
        _values[CaseParams.Temperature] = 37.4;
        var baseline = Case.States[0];
        foreach (var p in new[] { CaseParams.HeartRate, CaseParams.Systolic, CaseParams.RespiratoryRate, CaseParams.SpO2 })
            baseline.Targets[p] = new TargetSpec(_values[p]);
        EnterState("baseline", initial: true);
        CurrentVitals = Project("Tachypneic, severe accessory muscle use");
        LogEvent("Milestone", $"Scenario initialized: {condition.Name}. Baseline SpO₂: {condition.BaselineOxygenSaturation}%, HR: {condition.BaselineHeartRate} bpm", "System", "Warning");
        Start();
    }

    private void Reset()
    {
        _timer.Stop();
        IsRunning = false;
        ElapsedSeconds = 0;
        Ended = false;
        _values.Clear();
        _active.Clear();
        _legacyInterventions.Clear();
        _performed.Clear();
        _charts.Clear();
        _revealed.Clear();
        _critical.Clear();
        _states.Clear();
        _eventLog.Clear();
        _order = 0;
        _legacyMilestoneLogged = false;
        CurrentState = null;
    }

    public void Start()
    {
        if (!IsRunning && !Ended)
        {
            IsRunning = true;
            _timer.Start();
        }
    }

    public void Pause()
    {
        if (IsRunning)
        {
            IsRunning = false;
            _timer.Stop();
        }
    }

    /// <summary>Stops the clock and checks the must-do actions that had no time limit.</summary>
    public void EndCase()
    {
        if (Ended) return;
        foreach (var c in Case?.CriticalActions ?? new())
        {
            if (c.Kind == "must-do" && c.WithinSeconds == null && !c.ActionIds.Any(Done)) Fail(c, $"Not done: {ActionLabels(c)}. {c.Reason}");
        }
        Pause();
        Ended = true;
        LogEvent("Milestone", "Case ended by the student.", "Trainee", "Normal");
        OnCaseChanged?.Invoke();
    }

    /// <summary>Charts an FDAR note at the current case time, by doing the case's document action.</summary>
    public ActionOutcome Chart(string actionId, FdarNote note)
    {
        var outcome = Perform(actionId);
        if (!outcome.Accepted) return outcome;
        note.Seconds = ElapsedSeconds;
        _charts.Add(note);
        return outcome;
    }

    // ---------- actions ----------

    public bool Done(string actionId) => _performed.Any(p => p.ActionId == actionId && p.Correct) || IsActive(actionId);
    public bool IsActive(string actionId) => _active.Any(a => a.ActionId == actionId);
    public PerformedAction? LastPerformed(string actionId) => _performed.LastOrDefault(p => p.ActionId == actionId);

    /// <summary>The assigned attempt this run is for (Phase 25), or null for practice. Set after <see cref="LoadCase"/>.</summary>
    public string? SubmissionId { get; set; }

    /// <summary>Do an action from the case. Answers are needed for actions with questions.</summary>
    public ActionOutcome Perform(string actionId, ChoiceAnswers? answers = null)
    {
        var action = Case?.Action(actionId);
        if (action == null) return ActionOutcome.Rejected("This action is not part of the case.");
        if (Ended) return ActionOutcome.Rejected("The case has ended.");
        if (action.Continuous && IsActive(actionId)) return ActionOutcome.Rejected($"{action.Label} is already on.");
        var missing = action.Requires.Where(r => !Done(r)).ToList();
        if (missing.Count > 0) return ActionOutcome.Rejected($"First: {string.Join(", ", missing.Select(ActionLabel))}.");
        if (!action.Repeatable && !action.Continuous && _performed.Any(p => p.ActionId == actionId))
            return new ActionOutcome(true, $"Already done: {action.Label}.", _revealed.Where(r => action.Reveals.Contains(r.FindingId)).ToList(), Array.Empty<string>());

        // Questions (priority problem, ISBAR, the medication check)
        var wrong = new List<string>();
        foreach (var choice in action.Choices)
        {
            var picked = answers != null && answers.TryGetValue(choice.Id, out var i) && i >= 0 && i < choice.Options.Count ? choice.Options[i] : null;
            if (picked == null || !picked.Correct) wrong.Add(choice.Id);
        }
        var criticalWrong = action.Choices.Where(c => c.Critical && wrong.Contains(c.Id)).ToList();
        var correct = wrong.Count == 0;
        // The answers are shown after the first try, so stopping an infusion and starting it again with the right ones
        // does not count as right. A try stopped by the safety check was never given, so a correct one after it does count.
        var firstTry = correct
            ? _performed.FirstOrDefault(p => p.ActionId == actionId && !p.Correct && !action.Choices.Any(c => c.Critical && p.WrongChoices.Contains(c.Id)))
            : null;
        _performed.Add(new PerformedAction(action.Id, action.Label, action.Category, ElapsedSeconds, firstTry == null && correct, firstTry?.WrongChoices ?? wrong, action.Distractor));

        if (criticalWrong.Count > 0)
        {
            // A wrong drug, dose, route or patient: stop before it reaches the patient and fail the case.
            foreach (var c in criticalWrong)
            {
                var picked = answers != null && answers.TryGetValue(c.Id, out var i) && i >= 0 && i < c.Options.Count ? c.Options[i].Text : "no answer";
                AddCritical($"{action.Id}:{c.Id}", $"{action.Label}: {c.Prompt} You chose \"{picked}\".");
            }
            LogEvent("SafetyAlert", $"Medication check failed: {action.Label}. Not given.", "Trainee", "Critical");
            OnCaseChanged?.Invoke();
            return new ActionOutcome(true, "Safety error: the check found a mistake, so this was not given.", Array.Empty<RevealedFinding>(), wrong);
        }

        if (action.Exclusive != null)
        {
            foreach (var other in _active.Where(a => a.Exclusive == action.Exclusive && a.ActionId != actionId).Select(a => a.ActionId!).ToList())
                TakeOff(other); // no state check until the new device is on: a swap is not a gap in treatment
        }

        foreach (var e in action.Effects.Where(e => e.Change != null))
            Set(e.Param, Value(e.Param) + e.Change!.Value);
        var lasting = action.Effects.Where(e => e.Target != null || e.Flow != null).ToList();
        // Continuous actions are tracked while on even without numeric effects (an infusion the states react to).
        if (lasting.Count > 0 || action.Continuous)
            _active.Add(new ActiveAction(action.Id, action.Label, action.Priority, ++_order, action.Exclusive, lasting));

        var findings = action.Reveals.Select(Reveal).Where(f => f != null).Select(f => f!).ToList();
        LogEvent("Action", Describe(action, findings, correct), "Trainee", action.Distractor ? "Warning" : correct ? "Success" : "Warning");

        foreach (var c in Case!.CriticalActions.Where(c => c.Kind == "must-not" && c.ActionIds.Contains(actionId)))
            Fail(c, $"{action.Label}: {c.Reason}");

        CheckTransitions();
        CurrentVitals = Project();
        OnVitalsUpdated?.Invoke(CurrentVitals);
        OnCaseChanged?.Invoke();
        var message = firstTry != null ? "Done. Your first answers are the ones that count." : action.Feedback ?? (correct ? "Done." : "Done, with mistakes to review in the debrief.");
        return new ActionOutcome(true, message, findings, wrong);
    }

    /// <summary>Stop a continuous action (oxygen off, infusion stopped); its effects end.</summary>
    public void Stop(string actionId)
    {
        if (Ended || !TakeOff(actionId)) return;
        CheckTransitions();
        OnCaseChanged?.Invoke();
    }

    private bool TakeOff(string actionId)
    {
        var active = _active.FirstOrDefault(a => a.ActionId == actionId);
        if (active == null) return false;
        _active.Remove(active);
        LogEvent("Action", $"Discontinued: {active.Name}. Its effect is wearing off.", "Trainee", "Warning");
        return true;
    }

    private RevealedFinding? Reveal(string findingId)
    {
        var f = Case?.Finding(findingId);
        if (f == null) return null;
        var stateId = CurrentState?.Id ?? "";
        var text = Fill(f.ByState.TryGetValue(stateId, out var t) ? t : f.Text);
        var r = new RevealedFinding(f.Id, f.Label, f.Kind, text, f.Detail is null ? null : Fill(f.Detail), ElapsedSeconds, stateId);
        _revealed.Add(r);
        return r;
    }

    /// <summary>The lung sound pattern for a finding in the current state.</summary>
    public string? SoundPattern(CaseFinding f) =>
        f.Sound == null ? null : CurrentState != null && f.Sound.ByState.TryGetValue(CurrentState.Id, out var p) ? p : f.Sound.Pattern;

    [GeneratedRegex(@"\{(\w+)\}")]
    private static partial Regex Placeholder();

    /// <summary>Replaces {param} with the engine's current value (and {avpu}).</summary>
    public string Fill(string text) => Placeholder().Replace(text, m =>
    {
        var key = m.Groups[1].Value;
        if (key == "avpu") return CaseParams.AvpuFromGcs(Value(CaseParams.Gcs));
        return _values.ContainsKey(key) ? CaseParams.Spec(key).Format(_values[key]) : m.Value;
    });

    private static string Describe(CaseAction action, List<RevealedFinding> findings, bool correct)
    {
        var verb = action.Category switch
        {
            "intervene" when action.Continuous => "Applied intervention",
            "medicate" => "Medication given",
            "communicate" => "Communicated",
            "document" => "Documented",
            "interpret" => "Clinical judgement",
            _ => "Assessed",
        };
        var text = $"{verb}: {action.Label}.";
        if (findings.Count > 0) text += " " + string.Join(" ", findings.Select(f => $"{f.Label}: {f.Text}"));
        if (!correct) text += " (answers to review)";
        if (action.Distractor) text += " Not indicated for this patient.";
        return text;
    }

    // ---------- legacy interventions (pre-v2 API) ----------

    public void ApplyIntervention(Intervention intervention)
    {
        if (_legacyInterventions.Any(i => i.Id == intervention.Id)) return;
        _legacyInterventions.Add(intervention);
        _active.Add(new ActiveAction(null, intervention.Name, intervention.TargetSpO2, ++_order, null, new()
        {
            new() { Param = CaseParams.SpO2, Target = intervention.TargetSpO2 },
            new() { Param = CaseParams.HeartRate, Target = intervention.TargetHeartRate },
            new() { Param = CaseParams.RespiratoryRate, Target = intervention.TargetRespRate },
            new() { Param = CaseParams.Systolic, Target = intervention.TargetSystolicBp },
        }) { LegacyId = intervention.Id });
        LogEvent("Action", $"Applied intervention: {intervention.Name}. Therapeutic onset curve initiated.", "Trainee", "Success");
    }

    public void RemoveIntervention(string interventionId)
    {
        var item = _legacyInterventions.FirstOrDefault(i => i.Id == interventionId);
        if (item == null) return;
        _legacyInterventions.Remove(item);
        _active.RemoveAll(a => a.LegacyId == interventionId);
        LogEvent("Action", $"Discontinued intervention: {item.Name}. Physiological decay active.", "Trainee", "Warning");
    }

    // ---------- clock ----------

    private void HandleTimerTick(object? sender, ElapsedEventArgs e) => Tick();

    /// <summary>Advances the simulation by one second. Called by the 1 Hz timer; tests call it directly.</summary>
    internal void Tick()
    {
        if (Ended) return;
        ElapsedSeconds++;
        var before = CurrentVitals;

        foreach (var param in _values.Keys.ToList())
        {
            var (target, rate) = TargetFor(param);
            if (target == null) continue;
            var spec = CaseParams.Spec(param);
            var v = _values[param];
            if (v < target) v = Math.Min(target.Value, v + (rate ?? spec.RateUp));
            else if (v > target) v = Math.Max(target.Value, v - (rate ?? spec.RateDown));
            _values[param] = v;
        }
        foreach (var (param, flow) in Flows()) Set(param, Value(param) + flow);

        // Must-do actions with a time limit
        foreach (var c in Case?.CriticalActions ?? new())
        {
            if (c.Kind == "must-do" && c.WithinSeconds is { } limit && ElapsedSeconds > limit && !c.ActionIds.Any(Done))
                Fail(c, $"Not done within {FormatTime(limit)}: {ActionLabels(c)}. {c.Reason}");
        }

        CheckTransitions();
        CurrentVitals = Project();

        // Pre-v2 milestone for the oxygen curve (logged once).
        if (_legacyInterventions.Count > 0 && !_legacyMilestoneLogged && CurrentVitals.OxygenSaturation >= 95)
        {
            _legacyMilestoneLogged = true;
            LogEvent("Milestone", $"Target saturation achieved: SpO₂ {CurrentVitals.OxygenSaturation}%. Patient work of breathing easing.", "PhysiologyEngine", "Success");
        }

        OnTick?.Invoke(ElapsedSeconds);
        if (!SameReadings(before, CurrentVitals)) OnVitalsUpdated?.Invoke(CurrentVitals);
    }

    private (double? Target, double? Rate) TargetFor(string param)
    {
        var effect = _active
            .OrderByDescending(a => a.Priority).ThenByDescending(a => a.Order)
            .SelectMany(a => a.Effects.Where(e => e.Param == param && e.Target != null))
            .FirstOrDefault();
        if (effect != null) return (effect.Target, effect.Rate);
        if (CurrentState != null && CurrentState.Targets.TryGetValue(param, out var t)) return (t.Value, t.Rate);
        return (null, null);
    }

    private Dictionary<string, double> Flows()
    {
        var flows = new Dictionary<string, double>();
        foreach (var (p, f) in CurrentState?.Flows ?? new()) flows[p] = flows.GetValueOrDefault(p) + f;
        foreach (var e in _active.SelectMany(a => a.Effects).Where(e => e.Flow != null))
            flows[e.Param] = flows.GetValueOrDefault(e.Param) + e.Flow!.Value;
        return flows;
    }

    // ---------- states ----------

    /// <summary>Fires the first matching transition (and any that follow from it, up to a few steps).</summary>
    internal void CheckTransitions()
    {
        if (Case == null || CurrentState == null) return;
        for (var step = 0; step < 4; step++)
        {
            var next = Case.Transitions.FirstOrDefault(t =>
                t.To != CurrentState.Id
                && (t.From == CurrentState.Id || (t.From == "*" && !CurrentState.Terminal))
                && Triggered(t.When));
            if (next == null) return;
            var to = Case.State(next.To);
            if (to == null) return;
            EnterState(to.Id);
            LogEvent(to.IsWorse ? "SafetyAlert" : "Milestone",
                string.IsNullOrWhiteSpace(next.Message) ? $"The patient's condition changed: {to.Label}." : next.Message,
                "PhysiologyEngine", to.IsWorse ? "Critical" : to.Kind is "improving" or "resolved" ? "Success" : "Warning");
        }
    }

    /// <summary>
    /// Continuous actions count while they are on; other actions count once done (correctly). Time counts from
    /// entering the current state.
    /// </summary>
    private bool Triggered(TransitionTrigger w) => w.Kind switch
    {
        "action" => ActionCounts(w.Action!),
        "allActions" => w.AllActions!.All(ActionCounts),
        "noneActive" => !w.NoneActive!.Any(IsActive),
        "time" => ElapsedSeconds - StateEnteredAt >= w.AfterSeconds,
        "vital" => _values.TryGetValue(w.Param!, out var v) && (w.Below == null || v < w.Below) && (w.Above == null || v > w.Above),
        _ => false,
    };

    private bool ActionCounts(string actionId)
    {
        var action = Case?.Action(actionId);
        if (action?.Continuous == true) return IsActive(actionId);
        return _performed.Any(p => p.ActionId == actionId && p.Correct);
    }

    private void EnterState(string id, bool initial = false)
    {
        var state = Case?.State(id);
        if (state == null) return;
        CurrentState = state;
        StateEnteredAt = ElapsedSeconds;
        _states.Add(new StateVisit(id, ElapsedSeconds));
        if (!initial) OnCaseChanged?.Invoke();
    }

    /// <summary>Tests: put the case in a state without its trigger.</summary>
    internal void ForceState(string id) => EnterState(id);

    // ---------- values ----------

    public double Value(string param) => _values.GetValueOrDefault(param);
    public bool Has(string param) => _values.ContainsKey(param);

    /// <summary>Tests: set a parameter directly.</summary>
    internal void Set(string param, double value)
    {
        var spec = CaseParams.Spec(param);
        _values[param] = Math.Clamp(value, spec.Min, spec.Max);
    }

    private PatientVitals Project(string? arrivalBreathing = null)
    {
        int? Opt(string p) => _values.TryGetValue(p, out var v) ? (int)Math.Round(v, MidpointRounding.AwayFromZero) : null;
        int Int(string p) => (int)Math.Round(Value(p), MidpointRounding.AwayFromZero);
        var gcs = Opt(CaseParams.Gcs);
        return new PatientVitals
        {
            HeartRate = Int(CaseParams.HeartRate),
            BloodPressureSystolic = Int(CaseParams.Systolic),
            BloodPressureDiastolic = Int(CaseParams.Diastolic),
            RespiratoryRate = Int(CaseParams.RespiratoryRate),
            OxygenSaturation = Int(CaseParams.SpO2),
            TemperatureCelsius = Math.Round(Value(CaseParams.Temperature), 1),
            WorkOfBreathing = CurrentState?.Presentation ?? arrivalBreathing ?? CurrentVitals.WorkOfBreathing,
            Glucose = Opt(CaseParams.Glucose),
            Gcs = gcs,
            Avpu = gcs is { } g ? CaseParams.AvpuFromGcs(g) : null,
            Pain = Opt(CaseParams.Pain),
            UrineOutput = Opt(CaseParams.UrineOutput),
            FluidBalance = Opt(CaseParams.FluidBalance),
            BloodLoss = Opt(CaseParams.BloodLoss),
        };
    }

    private static bool SameReadings(PatientVitals a, PatientVitals b) =>
        a.HeartRate == b.HeartRate && a.BloodPressureSystolic == b.BloodPressureSystolic && a.BloodPressureDiastolic == b.BloodPressureDiastolic
        && a.RespiratoryRate == b.RespiratoryRate && a.OxygenSaturation == b.OxygenSaturation && a.TemperatureCelsius == b.TemperatureCelsius
        && a.Glucose == b.Glucose && a.Gcs == b.Gcs && a.Pain == b.Pain && a.UrineOutput == b.UrineOutput
        && a.FluidBalance == b.FluidBalance && a.BloodLoss == b.BloodLoss && a.WorkOfBreathing == b.WorkOfBreathing;

    // ---------- critical actions ----------

    private void Fail(CriticalAction c, string reason) => AddCritical(c.Id, reason);

    private void AddCritical(string id, string reason)
    {
        if (_critical.Any(f => f.Id == id)) return;
        _critical.Add(new CriticalFailure(id, reason, ElapsedSeconds));
        LogEvent("SafetyAlert", $"Critical: {reason}", "PhysiologyEngine", "Critical");
        OnCaseChanged?.Invoke();
    }

    private string ActionLabel(string id) => Case?.Action(id)?.Label ?? id;
    private string ActionLabels(CriticalAction c) => string.Join(" or ", c.ActionIds.Select(ActionLabel));

    private static string FormatTime(int seconds) => $"{seconds / 60}:{seconds % 60:D2}";

    // ---------- log ----------

    public void LogEvent(string type, string description, string source, string severity)
    {
        var simEvent = new SimEvent
        {
            TimestampSeconds = ElapsedSeconds,
            EventType = type,
            Description = description,
            SourceEntity = source,
            Severity = severity
        };
        _eventLog.Insert(0, simEvent); // Newest at top
        OnSimEventLogged?.Invoke(simEvent);
    }

    public void Dispose()
    {
        _timer.Stop();
        _timer.Dispose();
    }

    private sealed record ActiveAction(string? ActionId, string Name, int Priority, int Order, string? Exclusive, List<ActionEffect> Effects)
    {
        public string? LegacyId { get; init; }
    }
}
