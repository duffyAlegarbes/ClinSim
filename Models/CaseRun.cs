namespace ClinSim.Models;

/// <summary>Parameter ids used in case files (targets, effects, thresholds, {placeholders}).</summary>
public static class CaseParams
{
    public const string HeartRate = "heartRate";
    public const string Systolic = "systolic";
    public const string Diastolic = "diastolic";
    public const string RespiratoryRate = "respiratoryRate";
    public const string SpO2 = "spo2";
    public const string Temperature = "temperature";
    public const string Glucose = "glucose";
    public const string BloodVolume = "bloodVolume";
    public const string BloodLoss = "bloodLoss";
    public const string UrineOutput = "urineOutput";
    public const string FluidBalance = "fluidBalance";
    public const string Gcs = "gcs";
    public const string Pain = "pain";

    /// <summary>
    /// Limits, default rates (units per second toward a target) and display. The rates of the first five are the
    /// pre-v2 engine's response curves (SpO2 1 %/s, heart rate 2 down and 1 up per second, respiratory rate 1 per
    /// 2 s, systolic 1 per 3 s), kept so the respiratory case behaves as before.
    /// </summary>
    public static readonly IReadOnlyDictionary<string, ParamSpec> Specs = new Dictionary<string, ParamSpec>
    {
        [HeartRate] = new("Heart rate", "/min", 20, 250, RateUp: 1, RateDown: 2),
        [Systolic] = new("Systolic BP", "mmHg", 30, 280, RateUp: 1.0 / 3, RateDown: 1.0 / 3),
        [Diastolic] = new("Diastolic BP", "mmHg", 15, 180, RateUp: 1.0 / 3, RateDown: 1.0 / 3),
        [RespiratoryRate] = new("Respiratory rate", "/min", 4, 70, RateUp: 0.5, RateDown: 0.5),
        [SpO2] = new("SpO₂", "%", 50, 100, RateUp: 1, RateDown: 1),
        [Temperature] = new("Temperature", "°C", 33, 42.5, RateUp: 0.01, RateDown: 0.01, Decimals: 1),
        [Glucose] = new("Capillary glucose", "mg/dL", 10, 600, RateUp: 1, RateDown: 1),
        [BloodVolume] = new("Circulating blood volume", "mL", 1000, 8000, RateUp: 5, RateDown: 5),
        [BloodLoss] = new("Measured blood loss", "mL", 0, 5000, RateUp: 5, RateDown: 5),
        [UrineOutput] = new("Urine output", "mL/hour", 0, 500, RateUp: 0.5, RateDown: 0.5),
        [FluidBalance] = new("Fluid balance", "mL", -10000, 10000, RateUp: 5, RateDown: 5),
        [Gcs] = new("GCS", "/15", 3, 15, RateUp: 0.05, RateDown: 0.05),
        [Pain] = new("Pain score", "/10", 0, 10, RateUp: 0.05, RateDown: 0.05),
    };

    public static ParamSpec Spec(string id) => Specs.TryGetValue(id, out var s) ? s : new ParamSpec(id, "", double.MinValue, double.MaxValue, 1, 1);

    /// <summary>
    /// AVPU from GCS, using the commonly taught approximation (A about 15, V about 13, P about 8, U about 3).
    /// TODO(faculty): confirm the cut-offs used to show AVPU from GCS.
    /// </summary>
    public static string AvpuFromGcs(double gcs) => gcs >= 15 ? "A" : gcs >= 12 ? "V" : gcs >= 6 ? "P" : "U";
}

public sealed record ParamSpec(string Label, string Unit, double Min, double Max, double RateUp, double RateDown, int Decimals = 0)
{
    public string Format(double value) => Decimals == 0
        ? Math.Round(value, MidpointRounding.AwayFromZero).ToString("0", System.Globalization.CultureInfo.InvariantCulture)
        : value.ToString("0." + new string('0', Decimals), System.Globalization.CultureInfo.InvariantCulture);
}

/// <summary>An action the student did, with when, and whether its questions were answered correctly.</summary>
public sealed record PerformedAction(string ActionId, string Label, string Category, int Seconds, bool Correct, IReadOnlyList<string> WrongChoices, bool Distractor);

/// <summary>A finding as the student saw it (text filled with the values at that moment).</summary>
public sealed record RevealedFinding(string FindingId, string Label, string Kind, string Text, string? Detail, int Seconds, string StateId);

public sealed record CriticalFailure(string Id, string Reason, int Seconds);

public sealed record StateVisit(string StateId, int EnteredAt);

/// <summary>Answers to an action's questions: choice id → option index.</summary>
public sealed class ChoiceAnswers : Dictionary<string, int>
{
}

/// <summary>What happened when the student tried an action.</summary>
public sealed record ActionOutcome(bool Accepted, string Message, IReadOnlyList<RevealedFinding> Findings, IReadOnlyList<string> WrongChoices)
{
    public static ActionOutcome Rejected(string message) => new(false, message, Array.Empty<RevealedFinding>(), Array.Empty<string>());
}
