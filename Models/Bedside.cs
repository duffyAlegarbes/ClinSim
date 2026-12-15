namespace ClinSim.Models;

/// <summary>Patient regions that equipment can be applied to.</summary>
public static class BodyRegion
{
    public const string Face = "face";
    public const string Chest = "chest";
    public const string UpperArm = "upper-arm";
    public const string Finger = "finger";
    public const string Forearm = "forearm";
    public const string Groin = "groin";

    public static readonly IReadOnlyList<string> All = new[] { Face, Chest, UpperArm, Finger, Forearm, Groin };

    public static string Label(string region) => region switch
    {
        Face => "face",
        Chest => "chest",
        UpperArm => "left upper arm",
        Finger => "right index finger",
        Forearm => "right forearm",
        Groin => "groin",
        _ => region,
    };
}

/// <summary>An item in the bedside equipment tray (wwwroot/data/bedside/equipment.json).</summary>
public class EquipmentItem
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    /// <summary>"left" (diagnostic tool) or "right" (intervention device).</summary>
    public string Hand { get; set; } = "left";
    /// <summary>auscultate, measure-spo2, measure-bp, measure-temp, measure-glucose, oxygen, iv-access, urine-output.</summary>
    public string Action { get; set; } = string.Empty;
    public List<string> Targets { get; set; } = new();
    /// <summary>Stays on the patient after it is applied.</summary>
    public bool Attaches { get; set; }
    public string Description { get; set; } = string.Empty;
}

public class EquipmentCatalog
{
    public List<EquipmentItem> Items { get; set; } = new();
}

/// <summary>Case-specific bedside data (wwwroot/data/bedside/{scenarioId}.json).</summary>
public class BedsideCase
{
    public string ScenarioId { get; set; } = string.Empty;
    public string ReviewStatus { get; set; } = "draft";
    public string ReviewNotes { get; set; } = string.Empty;
    public string DefaultSkinTone { get; set; } = "medium";
    /// <summary>Patient model id in scene.json "patients", or null for the default patient.</summary>
    public string? Patient { get; set; }
    /// <summary>Case states in which the patient looks sweaty whatever the SpO2 (for example, low glucose).</summary>
    public List<string> SweatingStates { get; set; } = new();
    /// <summary>Equipment id → engine intervention it starts.</summary>
    public Dictionary<string, Intervention> Interventions { get; set; } = new();
    /// <summary>Equipment id → reason it cannot be used in this case.</summary>
    public Dictionary<string, string> Unavailable { get; set; } = new();
    public List<AuscultationPoint> Auscultation { get; set; } = new();
}

public class AuscultationPoint
{
    public string Id { get; set; } = string.Empty;
    /// <summary>anterior, posterior or cardiac.</summary>
    public string View { get; set; } = "anterior";
    public string Label { get; set; } = string.Empty;
    /// <summary>Position on the 200 x 200 torso diagram.</summary>
    public double X { get; set; }
    public double Y { get; set; }
    public string Finding { get; set; } = string.Empty;
    /// <summary>Path to a licensed recording under wwwroot/audio/, or null when none is installed.</summary>
    public string? Sound { get; set; }
}

public class SkinTone
{
    public string Id { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string Skin { get; set; } = "#BE8460";
    public string Shadow { get; set; } = "#9C6646";
    public string Lip { get; set; } = "#9A5248";
    public string Nail { get; set; } = "#E0AE9C";
}

/// <summary>Display thresholds that map vitals to visible signs (wwwroot/data/bedside/presentation.json).</summary>
public class PresentationRules
{
    public string ReviewStatus { get; set; } = "draft";
    public string ReviewNotes { get; set; } = string.Empty;
    public int CyanosisStartSpo2 { get; set; } = 92;
    public int CyanosisFullSpo2 { get; set; } = 80;
    public int AccessoryMuscleRr { get; set; } = 24;
    public int DistressRr { get; set; } = 24;
    public int DistressSpo2 { get; set; } = 90;
    public int DiaphoresisSpo2 { get; set; } = 90;
    public string CyanosisNote { get; set; } = string.Empty;
    public List<SkinTone> SkinTones { get; set; } = new();
}
