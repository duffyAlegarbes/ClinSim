using ClinSim.Models;

namespace ClinSim.Services;

/// <summary>
/// Vital signs sent to the 3D viewer (heartbeat, breathing, hypoxemia tint).
/// Values are taken from the physiology engine; Effort is a 0-1 visual scale for
/// breathing depth, not a clinical measure.
/// </summary>
public sealed record ViewerPhysiology(int Hr, int Rr, int Spo2, double Effort)
{
    // Breathing depth scale: no extra effort at or below RestingRr, full effort at MaxEffortRr.
    private const double RestingRr = 16;
    private const double MaxEffortRr = 40;
    // Minimum effort shown when the engine reports abnormal work of breathing.
    private const double LaboredMinimumEffort = 0.5;

    public static ViewerPhysiology FromVitals(PatientVitals v)
    {
        var effort = Math.Clamp((v.RespiratoryRate - RestingRr) / (MaxEffortRr - RestingRr), 0, 1);
        var labored = !string.IsNullOrWhiteSpace(v.WorkOfBreathing)
                      && !string.Equals(v.WorkOfBreathing.Trim(), "Normal", StringComparison.OrdinalIgnoreCase);
        if (labored) effort = Math.Max(effort, LaboredMinimumEffort);
        return new ViewerPhysiology(v.HeartRate, v.RespiratoryRate, v.OxygenSaturation, Math.Round(effort, 3));
    }
}
