using ClinSim.Models;

namespace ClinSim.Services;

/// <summary>
/// Vital signs sent to the monitor waveforms (js/waveforms.js setVitals). Serialized as
/// { hr, rr, spo2, sbp, dbp }. Values come straight from the physiology engine.
/// </summary>
public sealed record WaveformVitals(int Hr, int Rr, int Spo2, int Sbp, int Dbp)
{
    public static WaveformVitals FromVitals(PatientVitals v) =>
        new(v.HeartRate, v.RespiratoryRate, v.OxygenSaturation, v.BloodPressureSystolic, v.BloodPressureDiastolic);

    /// <summary>Mean arterial pressure, (SBP + 2 x DBP) / 3, rounded to the nearest mmHg.</summary>
    public int Map => (int)Math.Round((Sbp + 2.0 * Dbp) / 3.0, MidpointRounding.AwayFromZero);
}
