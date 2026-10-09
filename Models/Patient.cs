namespace ClinSim.Models;

public class Patient
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string FullName { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Gender { get; set; } = "Unknown";
    public string BedLocation { get; set; } = "ED Bed 01";
    public string ChiefComplaint { get; set; } = string.Empty;
    public string MedicalHistory { get; set; } = string.Empty;
    public PatientVitals Vitals { get; set; } = new();

    public void UpdateVitals(PatientVitals newVitals)
    {
        Vitals = newVitals;
    }
}