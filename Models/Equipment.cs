namespace ClinSim.Models;

public class Equipment
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public EquipmentType Type { get; set; }
    public string Description { get; set; } = string.Empty;
    public int FlowRateLpm { get; set; } = 0;
    public bool IsInUse { get; set; } = false;

    public void SetInUse(bool inUse)
    {
        IsInUse = inUse;
    }
}