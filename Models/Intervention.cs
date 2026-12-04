namespace ClinSim.Models;

public class Intervention
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = "OxygenTherapy"; // OxygenTherapy | Positioning | Pharmacologic
    public int TargetSpO2 { get; set; } = 97;
    public int TargetHeartRate { get; set; } = 86;
    public int TargetRespRate { get; set; } = 18;
    public int TargetSystolicBp { get; set; } = 128;
    public int OnsetDelaySeconds { get; set; } = 2;
    public double DeltaSpO2PerSecond { get; set; } = 1.0;
    public double DeltaHrPerSecond { get; set; } = 1.5;
    public string Source { get; set; } = "British Thoracic Society Guideline for Oxygen Use 2017";
    public string ReviewStatus { get; set; } = "reviewed";
}