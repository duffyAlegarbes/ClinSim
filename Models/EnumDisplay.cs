using System.Text.RegularExpressions;

namespace ClinSim.Models;

/// <summary>Human-readable labels for enum values shown in the UI.</summary>
public static partial class EnumDisplay
{
    private static readonly Dictionary<Enum, string> Overrides = new()
    {
        [EquipmentType.LowFlowOxygen] = "Low-Flow Oxygen",
        [EquipmentType.HighFlowOxygen] = "High-Flow Oxygen",
        [EquipmentType.PersonalProtective] = "Personal Protective Equipment",
    };

    /// <summary>Returns an override if one exists, otherwise splits PascalCase ("ClinicalAssessment" -> "Clinical Assessment").</summary>
    public static string ToDisplayName(this Enum value) =>
        Overrides.TryGetValue(value, out var label) ? label : SplitPascal(value.ToString());

    private static string SplitPascal(string s) => PascalBoundary().Replace(s, " $1");

    [GeneratedRegex("(?<=[a-z])([A-Z])")]
    private static partial Regex PascalBoundary();
}
