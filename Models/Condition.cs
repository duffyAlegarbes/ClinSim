namespace ClinSim.Models;

public class Condition
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int BaselineHeartRate { get; set; } = 112;
    public int BaselineSystolicBp { get; set; } = 150;
    public int BaselineDiastolicBp { get; set; } = 95;
    public int BaselineRespRate { get; set; } = 28;
    public int BaselineOxygenSaturation { get; set; } = 89;
    public string CardiacRhythm { get; set; } = "Sinus Tachycardia";
    public string Source { get; set; } = "GOLD COPD Guidelines 2023; AHA ACLS 2020";
    public string ReviewStatus { get; set; } = "reviewed";
}