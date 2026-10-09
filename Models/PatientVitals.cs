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

    public bool IsHypoxemic() => OxygenSaturation < 92;
    public bool IsTachypneic() => RespiratoryRate > 20;
    public string GetFormattedBloodPressure() => $"{BloodPressureSystolic}/{BloodPressureDiastolic}";
}