using ClinSim.Models;

namespace ClinSim.Services;

/// <summary>
/// Status words for live vitals, shared by the bedside monitor, the organ status list and the
/// patient summary flags so every panel agrees. The thresholds are the ones the Simulation page
/// has always used; they are not new clinical values.
/// TODO(faculty): confirm these display thresholds (Phase 17 review).
/// </summary>
public static class VitalStatus
{
    public const int TachycardiaAboveHr = 100;
    public const int TachypneaAboveRr = 20;
    public const int HypoxemiaBelowSpo2 = 92;

    public static bool IsTachycardic(int hr) => hr > TachycardiaAboveHr;
    public static bool IsTachypneic(int rr) => rr > TachypneaAboveRr;
    public static bool IsHypoxemic(int spo2) => spo2 < HypoxemiaBelowSpo2;

    public static string Rhythm(int hr) => IsTachycardic(hr) ? "Sinus Tachy" : "Normal Sinus";
    public static string Breathing(int rr) => IsTachypneic(rr) ? "Tachypneic" : "Eupneic";
    public static string Oxygenation(int spo2) => IsHypoxemic(spo2) ? "Hypoxemic" : "Acceptable";

    /// <summary>Live flags for the patient summary card, in the monitor's wording.</summary>
    public static IEnumerable<string> Flags(PatientVitals v)
    {
        if (IsHypoxemic(v.OxygenSaturation)) yield return Oxygenation(v.OxygenSaturation);
        if (IsTachypneic(v.RespiratoryRate)) yield return Breathing(v.RespiratoryRate);
        if (IsTachycardic(v.HeartRate)) yield return "Tachycardic";
    }
}
