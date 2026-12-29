using ClinSim.Models;

namespace ClinSim.Services;

/// <summary>Message shown under the hands after an action.</summary>
public sealed record BedsideFeedback(string Kind, string Title, string Text, string? Sound = null)
{
    public const string Info = "info";
    public const string Warning = "warning";
    public const string Finding = "finding";
    public const string Success = "success";
}

/// <summary>
/// First-person bedside state: what each hand holds, which devices are on the patient, and what
/// applying equipment does. Interventions go through the physiology engine (so vitals respond),
/// and every action is written to the engine's event log. Readings come from the engine's
/// current vitals; this class owns no clinical numbers.
/// </summary>
public class BedsideController
{
    private readonly PhysiologyEngine _sim;
    private readonly Dictionary<string, EquipmentItem> _items;
    private readonly BedsideCase _case;
    private readonly Dictionary<string, string> _attached = new(); // item id → region

    public BedsideController(PhysiologyEngine sim, EquipmentCatalog catalog, BedsideCase? bedsideCase)
    {
        _sim = sim;
        _items = catalog.Items.ToDictionary(i => i.Id);
        _case = bedsideCase ?? new BedsideCase();

        // Pick up oxygen that is already running (e.g. after navigating back to the page).
        foreach (var (itemId, intervention) in _case.Interventions)
        {
            if (_sim.ActiveInterventions.Any(a => a.Id == intervention.Id)) _attached[itemId] = BodyRegion.Face;
        }
        SyncDevices();
    }

    /// <summary>
    /// Match the devices on the patient to the case actions that are running: the actions panel next to the bedside
    /// starts and stops the same oxygen. Call when the simulation changes.
    /// </summary>
    public void SyncDevices()
    {
        foreach (var a in _sim.Case?.Actions ?? new())
        {
            if (a.Equipment == null || !a.Continuous || !_items.TryGetValue(a.Equipment, out var item)) continue;
            if (!_sim.IsActive(a.Id)) _attached.Remove(a.Equipment);
            else if (!IsAttached(a.Equipment)) Attach(item, item.Targets.FirstOrDefault() ?? BodyRegion.Face);
        }
    }

    public IReadOnlyCollection<EquipmentItem> Items => _items.Values;
    public EquipmentItem? LeftHand { get; private set; }
    public EquipmentItem? RightHand { get; private set; }
    /// <summary>Item id → body region for devices on the patient.</summary>
    public IReadOnlyDictionary<string, string> Attached => _attached;
    public BedsideFeedback? Feedback { get; private set; }
    public IReadOnlyList<AuscultationPoint> AuscultationPoints => _case.Auscultation;
    public string? LastAuscultatedPoint { get; private set; }
    /// <summary>The most recent auscultation finding (kept while other actions happen).</summary>
    public BedsideFeedback? LastFinding { get; private set; }

    public EquipmentItem? Find(string id) => _items.GetValueOrDefault(id);

    /// <summary>The case action this equipment performs (case engine v2), if the case has one.</summary>
    private CaseAction? CaseActionFor(string itemId) =>
        _sim.Case?.Actions.FirstOrDefault(a => a.Equipment == itemId && !a.Id.StartsWith("auscultate", StringComparison.Ordinal));
    public string? UnavailableReason(string id) => _case.Unavailable.GetValueOrDefault(id);

    /// <summary>Every case action done with this item, interventions before assessments.</summary>
    private List<CaseAction> CaseActionsFor(string itemId) =>
        _sim.Case?.Actions.Where(a => a.Equipment == itemId).OrderBy(a => a.Category == "assess").ToList() ?? new();

    /// <summary>The case's own listening action: auscultate-lungs when it has one, otherwise any stethoscope action.</summary>
    private CaseAction? StethoscopeAction() =>
        _sim.Case?.Action("auscultate-lungs") ?? _sim.Case?.Actions.FirstOrDefault(a => a.Equipment == "stethoscope");
    public bool IsAttached(string id) => _attached.ContainsKey(id);
    public bool IsHeld(string id) => LeftHand?.Id == id || RightHand?.Id == id;
    public bool HoldsStethoscope => IsHeld("stethoscope");

    /// <summary>Regions the held items can be applied to (for highlighting targets).</summary>
    public IReadOnlySet<string> ActiveTargets =>
        new[] { LeftHand, RightHand }.Where(i => i != null).SelectMany(i => i!.Targets).ToHashSet();

    /// <summary>Put an item from the tray into its hand (left = diagnostic, right = intervention).</summary>
    public bool Equip(string id)
    {
        var item = Find(id);
        if (item == null) return false;
        if (UnavailableReason(id) is { } reason)
        {
            Feedback = new(BedsideFeedback.Warning, $"{item.Name} not available", reason);
            return false;
        }
        if (IsAttached(id))
        {
            Feedback = new(BedsideFeedback.Info, $"{item.Name} is on the patient", "Remove it from the patient first.");
            return false;
        }
        if (IsHeld(id)) return true;

        if (item.Hand == "right") RightHand = item;
        else LeftHand = item;
        _sim.LogEvent("Action", $"Picked up {item.Name.ToLowerInvariant()} ({item.Hand} hand).", "Trainee", "Normal");
        Feedback = new(BedsideFeedback.Info, $"{item.Name} in {item.Hand} hand", HintFor(item));
        return true;
    }

    /// <summary>Return what a hand holds to the tray.</summary>
    public void PutDown(string hand)
    {
        var item = hand == "right" ? RightHand : LeftHand;
        if (item == null) return;
        if (hand == "right") RightHand = null;
        else LeftHand = null;
        _sim.LogEvent("Action", $"Put down {item.Name.ToLowerInvariant()}.", "Trainee", "Normal");
        Feedback = null;
    }

    /// <summary>
    /// Apply equipment to a body region. With <paramref name="itemId"/> (drag from the tray) the item
    /// is picked up first; otherwise the held item that fits the region is used.
    /// </summary>
    public void ApplyTo(string region, string? itemId = null)
    {
        EquipmentItem? item;
        if (itemId != null)
        {
            if (!Equip(itemId)) return;
            item = Find(itemId);
        }
        else
        {
            item = new[] { RightHand, LeftHand }.FirstOrDefault(i => i != null && i.Targets.Contains(region));
        }

        if (item == null)
        {
            var held = new[] { LeftHand, RightHand }.Where(i => i != null).Select(i => i!.Name.ToLowerInvariant()).ToList();
            Feedback = held.Count == 0
                ? new(BedsideFeedback.Info, "Hands are empty", "Pick up equipment from the tray first.")
                : new(BedsideFeedback.Warning, "Wrong site", $"The {string.Join(" or ", held)} is not used on the {BodyRegion.Label(region)}.");
            return;
        }
        if (!item.Targets.Contains(region))
        {
            Feedback = new(BedsideFeedback.Warning, "Wrong site", $"The {item.Name.ToLowerInvariant()} goes on the {string.Join(" or ", item.Targets.Select(BodyRegion.Label))}.");
            return;
        }

        var v = _sim.CurrentVitals;
        switch (item.Action)
        {
            // A case with one general finding and no finding per zone: listening is the case's own stethoscope
            // action (lungs, or the heart in the hypertension case).
            case "auscultate" when _case.Auscultation.Count == 0 && StethoscopeAction() is { } listen:
                var listened = _sim.Perform(listen.Id);
                Feedback = !listened.Accepted
                    ? new(BedsideFeedback.Warning, item.Name, listened.Message)
                    : new(BedsideFeedback.Success, listen.Id.Contains("heart") ? "Heart sounds" : "Breath sounds", string.Join(" ", listened.Findings.Select(f => f.Text)));
                break;

            case "auscultate":
                Feedback = new(BedsideFeedback.Info, "Stethoscope ready", "Choose a lung field or cardiac area on the auscultation map.");
                break;

            case "measure-spo2":
                Attach(item, region);
                _sim.LogEvent("Action", $"Applied pulse oximeter to the {BodyRegion.Label(region)}: SpO₂ {v.OxygenSaturation}%, pulse {v.HeartRate}/min.", "Trainee", "Normal");
                Feedback = new(BedsideFeedback.Success, "Pulse oximeter on", $"SpO₂ {v.OxygenSaturation}%, pulse {v.HeartRate}/min. The probe keeps reading live values.");
                break;

            case "measure-bp":
                Attach(item, region);
                _sim.LogEvent("Action", $"Measured blood pressure on the {BodyRegion.Label(region)}: {v.BloodPressureSystolic}/{v.BloodPressureDiastolic} mmHg.", "Trainee", "Normal");
                Feedback = new(BedsideFeedback.Success, "Blood pressure", $"{v.BloodPressureSystolic}/{v.BloodPressureDiastolic} mmHg.");
                break;

            case "measure-temp":
                var temp = v.TemperatureCelsius.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);
                _sim.LogEvent("Action", $"Measured oral temperature: {temp} °C.", "Trainee", "Normal");
                Feedback = new(BedsideFeedback.Success, "Temperature", $"{temp} °C (oral).");
                break;

            case "measure-glucose" when CaseActionFor(item.Id) is { } glucoseAction && v.Glucose is { } glucose:
                var glucoseOutcome = _sim.Perform(glucoseAction.Id);
                Feedback = glucoseOutcome.Accepted
                    ? new(BedsideFeedback.Success, "Capillary blood glucose", $"{glucose} mg/dL.")
                    : new(BedsideFeedback.Warning, item.Name, glucoseOutcome.Message);
                break;

            case "oxygen":
                ApplyOxygen(item, region);
                break;

            // The case's own urine actions: inserting the catheter first (postpartum hemorrhage), then the hourly
            // reading, which is repeatable. The reading's text and numbers come from the engine.
            case "urine-output" when UnavailableReason(item.Id) == null && CaseActionsFor(item.Id) is { Count: > 0 } urineActions:
                var urineOutcomes = urineActions
                    .Where(a => a.Repeatable || !_sim.Done(a.Id))
                    .Select(a => _sim.Perform(a.Id))
                    .ToList();
                var accepted = urineOutcomes.Where(o => o.Accepted).ToList();
                if (accepted.Count == 0)
                {
                    Feedback = new(BedsideFeedback.Warning, item.Name, urineOutcomes.LastOrDefault()?.Message ?? "Nothing to measure yet.");
                    break;
                }
                Attach(item, region);
                var urineText = string.Join(" ", accepted.SelectMany(o => o.Findings).Select(f => f.Text));
                Feedback = new(BedsideFeedback.Success, "Urine output", urineText.Length > 0 ? urineText : accepted[^1].Message);
                break;

            case "urine-output":
                Feedback = new(BedsideFeedback.Warning, $"{item.Name} not available", UnavailableReason(item.Id) ?? "No urine output is recorded for this case.");
                break;

            case "iv-access" when CaseActionFor(item.Id) is { } ivAction:
                var ivOutcome = _sim.Perform(ivAction.Id);
                if (!ivOutcome.Accepted)
                {
                    Feedback = new(BedsideFeedback.Warning, item.Name, ivOutcome.Message);
                    break;
                }
                Attach(item, region);
                Feedback = new(BedsideFeedback.Success, "IV access placed", ivOutcome.Message);
                break;

            case "iv-access":
                Attach(item, region);
                _sim.LogEvent("Action", $"Peripheral IV access placed in the {BodyRegion.Label(region)} (no fluids ordered).", "Trainee", "Normal");
                Feedback = new(BedsideFeedback.Success, "IV access placed", "No fluids or medicines are running.");
                break;

            default:
                Feedback = new(BedsideFeedback.Warning, item.Name, "This item has no bedside action yet.");
                break;
        }
    }

    private void ApplyOxygen(EquipmentItem item, string region)
    {
        var reason = UnavailableReason(item.Id);
        if (reason == null && CaseActionFor(item.Id) is { } caseAction)
        {
            // Case engine v2: the case action owns the vitals response and the score.
            var outcome = _sim.Perform(caseAction.Id);
            if (!outcome.Accepted)
            {
                Feedback = new(BedsideFeedback.Warning, item.Name, outcome.Message);
                return;
            }
            // Taken off only once the new device is accepted, so the patient is never without oxygen in between.
            foreach (var other in _attached.Where(a => a.Value == BodyRegion.Face && a.Key != item.Id).Select(a => a.Key).ToList())
                Remove(other);
            Attach(item, region);
            Feedback = new(BedsideFeedback.Success, $"{item.Name} on", "Oxygen is flowing. Watch SpO₂, heart rate and work of breathing respond.");
            return;
        }
        if (reason != null || !_case.Interventions.TryGetValue(item.Id, out var intervention))
        {
            Feedback = new(BedsideFeedback.Warning, $"{item.Name} not available", reason ?? "No oxygen response is defined for this device in this case.");
            return;
        }

        // Only one face oxygen device at a time: take the other one off first.
        foreach (var other in _attached.Where(a => a.Value == BodyRegion.Face && a.Key != item.Id).Select(a => a.Key).ToList())
        {
            Remove(other);
        }

        Attach(item, region);
        _sim.ApplyIntervention(intervention); // logs the action and starts the vitals response
        Feedback = new(BedsideFeedback.Success, $"{item.Name} on", "Oxygen is flowing. Watch SpO₂, heart rate and work of breathing respond.");
    }

    /// <summary>Listen at an auscultation point; needs the stethoscope in hand.</summary>
    public void Auscultate(string pointId)
    {
        var point = _case.Auscultation.FirstOrDefault(p => p.Id == pointId);
        if (point == null) return;
        if (!HoldsStethoscope)
        {
            Feedback = new(BedsideFeedback.Info, "Stethoscope needed", "Pick up the stethoscope from the tray first.");
            return;
        }
        LastAuscultatedPoint = pointId;
        // Case engine v2: listening counts as the case's auscultation action (lungs or heart).
        var caseAction = point.View == "cardiac" ? "auscultate-heart" : "auscultate-lungs";
        if (_sim.Case?.Action(caseAction) != null) _sim.Perform(caseAction);
        _sim.LogEvent("Action", $"Auscultation, {point.Label}: {point.Finding}", "Trainee", "Success");
        Feedback = LastFinding = new(BedsideFeedback.Finding, point.Label, point.Finding, point.Sound);
    }

    /// <summary>Take a device off the patient. Oxygen devices stop their intervention.</summary>
    public void Remove(string itemId)
    {
        if (!_attached.Remove(itemId, out var region)) return;
        var item = Find(itemId);
        var name = item?.Name ?? itemId;
        if (CaseActionFor(itemId) is { Continuous: true } caseAction && _sim.IsActive(caseAction.Id))
        {
            _sim.Stop(caseAction.Id);
        }
        else if (item?.Action == "oxygen" && _case.Interventions.TryGetValue(itemId, out var intervention))
        {
            _sim.RemoveIntervention(intervention.Id); // logs and lets vitals drift back
        }
        else
        {
            _sim.LogEvent("Action", $"Removed {name.ToLowerInvariant()} from the {BodyRegion.Label(region)}.", "Trainee", "Normal");
        }
        Feedback = new(BedsideFeedback.Info, $"{name} removed", item?.Action == "oxygen" ? "Oxygen stopped; vitals will drift back." : string.Empty);
    }

    public void ClearFeedback() => Feedback = null;

    private void Attach(EquipmentItem item, string region)
    {
        _attached[item.Id] = region;
        if (RightHand?.Id == item.Id) RightHand = null;
        if (LeftHand?.Id == item.Id) LeftHand = null;
    }

    private static string HintFor(EquipmentItem item) => item.Action == "auscultate"
        ? "Choose a lung field or cardiac area on the auscultation map."
        : $"Click the {string.Join(" or ", item.Targets.Select(BodyRegion.Label))} on the patient, or drag the item there.";
}
