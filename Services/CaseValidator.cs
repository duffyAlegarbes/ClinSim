using ClinSim.Models;

namespace ClinSim.Services;

/// <summary>
/// Checks an authored case before preview and review (Batch 2, Phase 24): everything the engine and the scorer need,
/// the rules the built-in cases follow, and dead ends such as a state nothing leads to.
/// </summary>
public static class CaseValidator
{
    public static List<ContentProblem> Check(AuthoredCase authored, ActionCatalog catalog)
    {
        var s = authored.Scenario;
        var def = CaseService.Resolve(authored.Case, catalog, s.Patient);
        var problems = new List<ContentProblem>();
        void Add(string where, string message, bool blocks = true) => problems.Add(new(where, message, blocks));

        // Patient
        if (string.IsNullOrWhiteSpace(s.Title)) Add("Patient", "Give the case a title.");
        if (string.IsNullOrWhiteSpace(s.Description)) Add("Patient", "Describe the situation for the briefing.");
        if (string.IsNullOrWhiteSpace(s.Patient.FullName)) Add("Patient", "Name the patient (a made-up name, never a real patient).");
        if (string.IsNullOrWhiteSpace(s.Patient.ChiefComplaint)) Add("Patient", "Write the chief complaint.");
        if (s.Patient.Age is < 0 or > 120) Add("Patient", "The age must be 0 to 120.");
        foreach (var (param, value) in Vitals(s.Patient.Vitals).Concat(def.Baseline.Select(b => (b.Key, b.Value))))
            Range("Patient", param, value, "starting value");
        if (s.Patient.Vitals.BloodPressureDiastolic >= s.Patient.Vitals.BloodPressureSystolic) Add("Patient", "Diastolic pressure must be below systolic.");

        // States
        Duplicates("States", def.States.Select(x => x.Id));
        if (def.States.Count < 3) Add("States", $"Add at least 3 states ({def.States.Count} now): the start, a worse one and a better one.");
        if (def.State(def.InitialState) == null) Add("States", "Choose the starting state.");
        if (!def.States.Any(x => x.IsWorse)) Add("States", "Add a state that is worse, for when the student waits or chooses wrongly.");
        if (!def.States.Any(x => x.Kind is "improving" or "resolved")) Add("States", "Add a state that is better, for when the student treats the patient.");
        foreach (var st in def.States)
        {
            if (string.IsNullOrWhiteSpace(st.Label)) Add("States", $"Name the state \"{st.Id}\".");
            foreach (var (param, t) in st.Targets)
            {
                Range("States", param, t.Value, $"target in \"{st.Label}\"");
                if (t.Rate is <= 0) Add("States", $"The speed of {CaseParams.Spec(param).Label} in \"{st.Label}\" must be more than 0.");
            }
            if (st.Id != def.InitialState && st.Targets.Count == 0 && st.Flows.Count == 0)
                Add("States", $"\"{st.Label}\" changes no vital sign. Set where the vitals go in it.", blocks: false);
        }
        foreach (var t in def.Transitions)
        {
            if (def.State(t.To) == null || (t.From != "*" && def.State(t.From) == null)) { Add("States", "A change of state points to a state that does not exist."); continue; }
            var named = new[] { t.When.Action }.Concat(t.When.AllActions ?? []).Concat(t.When.NoneActive ?? []).Where(a => a != null).ToList();
            if (t.When.Kind == "none" || named.Any(string.IsNullOrWhiteSpace)) Add("States", $"Say what makes the patient go to \"{def.State(t.To)!.Label}\".");
            foreach (var a in named.Where(a => !string.IsNullOrWhiteSpace(a) && def.Action(a!) == null)) Add("States", $"The change to \"{def.State(t.To)!.Label}\" waits for an action that does not exist ({a}).");
            if (t.When.Kind == "vital" && t.When.Below == null && t.When.Above == null) Add("States", $"Set the limit for the change to \"{def.State(t.To)!.Label}\".");
            if (t.When.AfterSeconds is <= 0) Add("States", $"The time before \"{def.State(t.To)!.Label}\" must be more than 0 seconds.");
        }
        foreach (var st in def.States.Where(x => !Reachable(def).Contains(x.Id)))
            Add("States", $"Nothing leads to \"{st.Label}\". Add a change of state that ends in it, or remove it.");
        if (!def.Transitions.Any(t => def.State(t.To)?.IsWorse == true && (t.When.AfterSeconds != null || t.When.Param != null || (t.When.Action is { } a && def.Action(a)?.Distractor == true))))
            Add("States", "Waiting too long, or a wrong action, should make the patient worse.");

        // Findings
        Duplicates("Findings", def.Findings.Select(x => x.Id));
        var revealed = def.Actions.SelectMany(a => a.Reveals).ToHashSet();
        foreach (var f in authored.Case.Findings)
        {
            if (string.IsNullOrWhiteSpace(f.Label) || string.IsNullOrWhiteSpace(f.Text)) Add("Findings", $"Complete the finding \"{(f.Label.Length > 0 ? f.Label : f.Id)}\".");
            if (!revealed.Contains(f.Id)) Add("Findings", $"No action shows the finding \"{f.Label}\".");
        }

        // Actions
        Duplicates("Actions", def.Actions.Select(x => x.Id));
        foreach (var a in def.Actions)
        {
            var name = a.Label.Length > 0 ? a.Label : a.Id;
            if (string.IsNullOrWhiteSpace(a.Label) || string.IsNullOrWhiteSpace(a.Category)) Add("Actions", $"\"{name}\" needs a name and a type.");
            foreach (var f in a.Reveals.Where(f => def.Finding(f) == null)) Add("Actions", $"\"{name}\" shows a finding that does not exist ({f}).");
            foreach (var r in a.Requires.Where(r => def.Action(r) == null)) Add("Actions", $"\"{name}\" needs an action that does not exist ({r}).");
            if (a.Category == "assess" && a.Reveals.Count == 0) Add("Actions", $"The assessment \"{name}\" shows nothing. Choose its findings.");
            if (a.Category is "intervene" or "medicate" && !a.Distractor && a.Effects.Count == 0 && !Triggers(def, a.Id) && !def.Actions.Any(x => x.Requires.Contains(a.Id)))
                Add("Actions", $"\"{name}\" has no effect: it changes no vital sign or state. That is right only if the effect comes after the case ends.", blocks: false);
            if (a.Distractor && string.IsNullOrWhiteSpace(a.Feedback)) Add("Actions", $"Say why \"{name}\" is not the right choice.");
            foreach (var e in a.Effects)
            {
                if (!CaseParams.Specs.ContainsKey(e.Param)) Add("Actions", $"Choose which vital sign \"{name}\" changes.");
                else if (e.Target == null && e.Change == null && e.Flow == null) Add("Actions", $"Set how much \"{name}\" changes {CaseParams.Spec(e.Param).Label}.");
                else if (e.Target is { } target) Range("Actions", e.Param, target, $"effect of \"{name}\"");
                if (e.Rate is <= 0) Add("Actions", $"The speed of an effect of \"{name}\" must be more than 0."); // 0 never gets there, below 0 runs away from the target
            }
            foreach (var c in a.Choices)
            {
                if (string.IsNullOrWhiteSpace(c.Prompt) || c.Options.Count < 2 || c.Options.Any(o => string.IsNullOrWhiteSpace(o.Text))) Add("Actions", $"A question in \"{name}\" needs a text and at least two options.");
                if (c.Options.Count(o => o.Correct) != 1) Add("Actions", $"The question \"{c.Prompt}\" in \"{name}\" needs exactly one right option.");
            }
            if (a.Category == "medicate" && !a.Distractor)
            {
                if (a.Medication is not { } m || new[] { m.Drug, m.Dose, m.Route, m.Frequency, m.Indication }.Any(string.IsNullOrWhiteSpace))
                    Add("Actions", $"Complete the order for \"{name}\": drug, dose, route, frequency and reason.");
                if (!a.Choices.Any(c => c.Critical && c.Id != "right-patient")) Add("Actions", $"Add a drug, dose or route check to \"{name}\".", blocks: false);
            }
        }

        // Objectives, critical actions, debrief
        Duplicates("Objectives", def.Objectives.Select(x => x.Id));
        if (def.Objectives.Count == 0) Add("Objectives", "Add the learning objectives.");
        foreach (var o in def.Objectives)
        {
            if (string.IsNullOrWhiteSpace(o.Text)) Add("Objectives", "Write the text of every objective.");
            if (o.Evidence.Count == 0) Add("Objectives", $"No action shows that this objective is met: \"{o.Text}\".");
            foreach (var id in o.Evidence.Concat(o.AfterAny))
            {
                if (def.Action(id) is not { } a) Add("Objectives", $"The objective \"{o.Text}\" uses an action that does not exist ({id}).");
                else if (a.Distractor) Add("Objectives", $"The objective \"{o.Text}\" is met by a wrong choice (\"{a.Label}\").");
            }
        }
        foreach (var (id, label, _) in CaseScorer.Dimensions.Where(d => d.Id != "reflecting"))
            if (!def.Objectives.Any(o => o.Rubric == id)) Add("Objectives", $"No objective is about {label} (Lasater rubric).", blocks: false);
        if (def.NpAreas.Count == 0 || def.Objectives.Any(o => o.Outcomes.Count == 0 || o.KeyAreas.Count == 0))
            Add("Objectives", "Tag the PNLE areas, and the program outcomes and key areas of every objective, so the case is complete in the curriculum map.", blocks: false);
        if (def.CriticalActions.Count == 0) Add("Objectives", "Add at least one critical action: what must, or must not, happen for the patient to be safe.");
        foreach (var c in def.CriticalActions)
        {
            if (!c.ActionIds.Any() || c.ActionIds.Any(a => def.Action(a) == null)) Add("Objectives", "Choose the action for every critical action.");
            if (c.WithinSeconds is <= 0) Add("Objectives", "The time limit of a critical action must be more than 0 seconds.");
            if (string.IsNullOrWhiteSpace(c.Reason)) Add("Objectives", "Say why each critical action matters.");
        }
        if (def.Debrief.Takeaways.All(string.IsNullOrWhiteSpace)) Add("Objectives", "Add at least one take-home point for the debrief.");
        if (!string.IsNullOrWhiteSpace(authored.Case.ReviewNotes)) Add("Copied from", authored.Case.ReviewNotes, blocks: false);
        if (s.Sources.All(string.IsNullOrWhiteSpace)) Add("Sources", "List the guidelines or books the case is based on.");
        return problems.Distinct().ToList();

        void Range(string where, string param, double value, string what)
        {
            if (!CaseParams.Specs.TryGetValue(param, out var spec)) { Add(where, $"Unknown measurement \"{param}\"."); return; }
            if (value < spec.Min || value > spec.Max) Add(where, $"{spec.Label}: the {what} must be {spec.Format(spec.Min)} to {spec.Format(spec.Max)} {spec.Unit}.");
        }

        void Duplicates(string where, IEnumerable<string> ids)
        {
            foreach (var g in ids.GroupBy(x => x).Where(g => g.Count() > 1)) Add(where, $"Two entries use the same id ({g.Key}).");
        }
    }

    private static IEnumerable<(string, double)> Vitals(PatientVitals v) => new (string, double)[]
    {
        (CaseParams.HeartRate, v.HeartRate), (CaseParams.Systolic, v.BloodPressureSystolic), (CaseParams.Diastolic, v.BloodPressureDiastolic),
        (CaseParams.RespiratoryRate, v.RespiratoryRate), (CaseParams.SpO2, v.OxygenSaturation), (CaseParams.Temperature, v.TemperatureCelsius),
    };

    private static bool Triggers(CaseDefinition def, string action) => def.Transitions.Any(t =>
        t.When.Action == action || t.When.AllActions?.Contains(action) == true || t.When.NoneActive?.Contains(action) == true);

    private static HashSet<string> Reachable(CaseDefinition def)
    {
        var seen = new HashSet<string> { def.InitialState };
        for (var grew = true; grew;)
        {
            grew = false;
            foreach (var t in def.Transitions)
            {
                var from = t.From == "*" ? seen.Any(x => def.State(x)?.Terminal != true) : seen.Contains(t.From) && def.State(t.From)?.Terminal != true;
                if (from && seen.Add(t.To)) grew = true;
            }
        }
        return seen;
    }
}

public static class QuizValidator
{
    public static List<ContentProblem> Check(Quiz quiz)
    {
        var problems = new List<ContentProblem>();
        if (quiz.Items.Count == 0) problems.Add(new("Quiz", "Add at least one question."));
        for (var i = 0; i < quiz.Items.Count; i++)
        {
            var q = quiz.Items[i];
            var where = $"Question {i + 1}";
            void Add(string message, bool blocks = true) => problems.Add(new(where, message, blocks));
            if (string.IsNullOrWhiteSpace(q.Stem)) Add("Write the question.");
            if (q.Options.Count < 2 || q.Options.Any(string.IsNullOrWhiteSpace)) Add("Give at least two options, none empty.");
            if (q.Options.Select(o => o.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).Count() < q.Options.Count) Add("Two options are the same.");
            if (q.Correct.Count == 0 || q.Correct.Any(c => c < 0 || c >= q.Options.Count)) Add("Mark the right answer.");
            if (q.Kind != "multiple" && q.Correct.Count > 1) Add("Mark only one right answer, or change it to multiple answers.");
            if (string.IsNullOrWhiteSpace(q.Rationale)) Add("Write the rationale: why the answer is right.");
            if (string.IsNullOrWhiteSpace(q.Reference)) Add("Name the reference (book or guideline).");
            if (string.IsNullOrWhiteSpace(q.NpArea)) Add("No PNLE area: it will not count in the mastery trend.", blocks: false);
        }
        foreach (var g in quiz.Items.GroupBy(q => q.Id).Where(g => g.Count() > 1)) problems.Add(new("Quiz", $"Two questions share an id ({g.Key})."));
        return problems;
    }
}
