namespace ClinSim.Models;

public class PatientVitals
{
    public int BloodPressureSystolic { get; set; } = 120;
    public int BloodPressureDiastolic { get; set; } = 80;
    public int HeartRate { get; set; } = 75;
    public int RespiratoryRate { get; set; } = 16;
    public int OxygenSaturation { get; set; } = 98;
    public double TemperatureCelsius { get; set; } = 37.0;
    public string WorkOfBreathing { get; set; } = "Normal";

    // Case engine v2 (Phase 21): present only when the case models them.
    /// <summary>Capillary blood glucose, mg/dL.</summary>
    public int? Glucose { get; set; }
    public int? Gcs { get; set; }
    /// <summary>A, V, P or U, derived from GCS.</summary>
    public string? Avpu { get; set; }
    /// <summary>Pain score 0 to 10.</summary>
    public int? Pain { get; set; }
    /// <summary>mL per hour.</summary>
    public int? UrineOutput { get; set; }
    /// <summary>Intake minus output since the case started, mL.</summary>
    public int? FluidBalance { get; set; }
    /// <summary>Measured (visible) blood loss, mL.</summary>
    public int? BloodLoss { get; set; }

    public bool IsHypoxemic() => OxygenSaturation < 92;
    public bool IsTachypneic() => RespiratoryRate > 20;
    public string GetFormattedBloodPressure() => $"{BloodPressureSystolic}/{BloodPressureDiastolic}";
}
