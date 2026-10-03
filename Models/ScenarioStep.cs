namespace ClinSim.Models;

public class ScenarioStep
{
    public int StepNumber { get; set; }
    public string ObjectivePrompt { get; set; } = string.Empty;
    public string TargetEntity { get; set; } = string.Empty;
    public string RequiredEquipmentId { get; set; } = string.Empty;
    public bool IsCompleted { get; set; } = false;

    public void MarkCompleted()
    {
        IsCompleted = true;
    }

    public bool ValidateAction(string actionTarget)
    {
        return string.Equals(TargetEntity, actionTarget, StringComparison.OrdinalIgnoreCase);
    }
}