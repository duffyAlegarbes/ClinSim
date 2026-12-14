using System.Globalization;
using ClinSim.Models;

namespace ClinSim.Services;

/// <summary>
/// What the patient illustration shows for the current vitals: cyanosis, accessory muscle use,
/// diaphoresis, facial distress and breathing speed. Thresholds come from presentation.json
/// (draft, awaiting faculty review); vitals come from the physiology engine.
/// </summary>
public sealed record PatientPresentation(
    double Cyanosis,
    bool AccessoryMuscles,
    bool Distress,
    bool Diaphoresis,
    double BreathSeconds,
    string SkinColor,
    string SkinShadow,
    string LipColor,
    string NailColor,
    string MucosaColor,
    double SkinCyanosisOpacity)
{
    // Grey-blue that lips, nail beds and mucosa shift toward as saturation falls.
    public const string CyanoticLip = "#5F6690";
    // How far the lips and nail beds move toward the cyanotic colour at full cyanosis.
    private const double LipShift = 0.85;
    private const string CyanoticMucosa = "#7C83B4";
    private const string CyanoticNail = "#8A90B8";
    private const string HealthyMucosa = "#D9797F";

    public static PatientPresentation From(PatientVitals v, PresentationRules rules, SkinTone tone, bool sweating = false)
    {
        var span = Math.Max(1, rules.CyanosisStartSpo2 - rules.CyanosisFullSpo2);
        var cyanosis = Math.Clamp((rules.CyanosisStartSpo2 - v.OxygenSaturation) / (double)span, 0, 1);

        // Bluish skin is visible on light skin but much less on dark skin, where the lips,
        // mucosa and nail beds are the reliable places to look.
        var skinVisibility = 0.05 + 0.3 * Luminance(tone.Skin);

        return new PatientPresentation(
            Cyanosis: Math.Round(cyanosis, 3),
            AccessoryMuscles: v.RespiratoryRate >= rules.AccessoryMuscleRr,
            Distress: v.RespiratoryRate >= rules.DistressRr || v.OxygenSaturation < rules.DistressSpo2,
            Diaphoresis: sweating || v.OxygenSaturation < rules.DiaphoresisSpo2,
            BreathSeconds: v.RespiratoryRate > 0 ? Math.Round(60.0 / v.RespiratoryRate, 3) : 0,
            SkinColor: tone.Skin,
            SkinShadow: tone.Shadow,
            LipColor: Mix(tone.Lip, CyanoticLip, cyanosis * LipShift),
            NailColor: Mix(tone.Nail, CyanoticNail, cyanosis * LipShift),
            MucosaColor: Mix(HealthyMucosa, CyanoticMucosa, cyanosis * 0.9),
            SkinCyanosisOpacity: Math.Round(cyanosis * skinVisibility, 3));
    }

    /// <summary>Blend toward <see cref="CyanoticLip"/> for the lips and nail beds of the 3D patient (0-1).</summary>
    public double LipCyanosisMix => Math.Round(Cyanosis * LipShift, 3);

    /// <summary>Linear blend of two #RRGGBB colours.</summary>
    public static string Mix(string a, string b, double t)
    {
        t = Math.Clamp(t, 0, 1);
        var (r1, g1, b1) = Parse(a);
        var (r2, g2, b2) = Parse(b);
        int L(int x, int y) => (int)Math.Round(x + (y - x) * t);
        return $"#{L(r1, r2):X2}{L(g1, g2):X2}{L(b1, b2):X2}";
    }

    /// <summary>Relative lightness 0 (black) to 1 (white).</summary>
    public static double Luminance(string hex)
    {
        var (r, g, b) = Parse(hex);
        return (0.2126 * r + 0.7152 * g + 0.0722 * b) / 255.0;
    }

    private static (int R, int G, int B) Parse(string hex)
    {
        var h = hex.TrimStart('#');
        if (h.Length != 6) return (128, 128, 128);
        return (int.Parse(h[..2], NumberStyles.HexNumber), int.Parse(h[2..4], NumberStyles.HexNumber), int.Parse(h[4..], NumberStyles.HexNumber));
    }
}
