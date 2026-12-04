using System.Text.Json.Serialization;

namespace ClinSim.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum DifficultyLevel
{
    Beginner,
    Intermediate,
    Advanced
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ScenarioCategory
{
    Emergency,
    ClinicalAssessment,
    NursingSkills,
    OperatingRoom
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum EquipmentType
{
    Diagnostic,
    LowFlowOxygen,
    HighFlowOxygen,
    PersonalProtective,
    NursingSkills,
    Emergency
}