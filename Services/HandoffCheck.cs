using System.Globalization;
using System.Text.RegularExpressions;
using ClinSim.Models;

namespace ClinSim.Services;

public sealed record HandoffItem(string Part, string Text, bool Found);

/// <summary>
/// Looks for the facts a safe ISBAR handoff names (Phase 26): who and where the patient is, and the latest readings,
/// compared with the engine's values. It checks that they are there, not that the judgement is right: that part is
/// for the instructor.
/// </summary>
public static class HandoffCheck
{
    /// <summary>Readings that must appear in the assessment.</summary>
    public const int MinReadings = 2;

    public static IReadOnlyList<HandoffItem> Check(IsbarHandoff h, Patient patient, PatientVitals now)
    {
        var all = string.Join(" \n ", h.All);
        bool Has(string word) => word.Length > 0 && Regex.IsMatch(all, $@"(?<!\w){Regex.Escape(word)}(?!\w)", RegexOptions.IgnoreCase);
        var readings = Readings(now).Count(n => Regex.IsMatch(h.Assessment, $@"(?<![\d.]){Regex.Escape(n)}(?![\d]|\.\d)"));
        // Initials and particles do not identify a patient, unless the whole name is that short (Ng, Uy).
        var names = patient.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var longer = names.Where(w => w.Length > 2).ToArray();
        return new HandoffItem[]
        {
            new("Identify", "The patient's name", (longer.Length > 0 ? longer : names).Any(Has)),
            new("Identify", "The patient's age", Has(patient.Age.ToString(CultureInfo.InvariantCulture))),
            new("Identify", "Where the patient is", Has(patient.BedLocation)),
            new("Situation", "What is happening now", Words(h.Situation) >= 3),
            new("Background", "Why the patient is here, history or medicines", Words(h.Background) >= 3),
            new("Assessment", $"At least {MinReadings} of the latest readings", readings >= MinReadings),
            new("Recommendation", "What you ask for or suggest", Words(h.Recommendation) >= 3),
        };
    }

    /// <summary>The latest readings as the monitor shows them.</summary>
    public static IEnumerable<string> Readings(PatientVitals v) => new[]
    {
        Whole(v.HeartRate), Whole(v.BloodPressureSystolic), Whole(v.RespiratoryRate), Whole(v.OxygenSaturation),
        ((double)v.TemperatureCelsius).ToString("0.0", CultureInfo.InvariantCulture),
    }.Distinct();

    private static string Whole(double v) => Math.Round(v).ToString(CultureInfo.InvariantCulture);
    private static int Words(string s) => s.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;
}
