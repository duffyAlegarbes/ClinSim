using System.Text.Json;
using ClinSim.Models;
using ClinSim.Services;

namespace ClinSim.Tests;

/// <summary>Validates every shipped file in wwwroot/data/scenarios (copied to the test output by the .csproj).</summary>
public class ScenarioDataTests
{
    private static readonly string ScenarioDir = Path.Combine(AppContext.BaseDirectory, "data", "scenarios");

    public static TheoryData<string> ScenarioFileNames()
    {
        var data = new TheoryData<string>();
        foreach (var path in Directory.GetFiles(ScenarioDir, "*.json").OrderBy(p => p))
            data.Add(Path.GetFileName(path));
        return data;
    }

    private static Scenario Load(string fileName)
    {
        var json = File.ReadAllText(Path.Combine(ScenarioDir, fileName));
        var scenario = JsonSerializer.Deserialize<Scenario>(json, ScenarioProvider.JsonOptions);
        Assert.NotNull(scenario);
        return scenario!;
    }

    [Fact]
    public void Scenario_folder_is_not_empty()
    {
        Assert.NotEmpty(Directory.GetFiles(ScenarioDir, "*.json"));
    }

    [Fact]
    public void Provider_file_list_matches_files_on_disk()
    {
        var onDisk = Directory.GetFiles(ScenarioDir, "*.json").Select(Path.GetFileName).OrderBy(n => n);
        var listed = ScenarioProvider.ScenarioFiles.OrderBy(n => n);

        Assert.Equal(onDisk, listed);
    }

    [Theory]
    [MemberData(nameof(ScenarioFileNames))]
    public void Scenario_loads_and_has_required_fields(string fileName)
    {
        var s = Load(fileName);

        Assert.Equal(Path.GetFileNameWithoutExtension(fileName), s.Id);
        Assert.False(string.IsNullOrWhiteSpace(s.Title), "title");
        Assert.False(string.IsNullOrWhiteSpace(s.Description), "description");
        Assert.False(string.IsNullOrWhiteSpace(s.Source), "source");
        Assert.Contains(s.ReviewStatus, new[] { "draft", "reviewed" });
        Assert.True(Enum.IsDefined(s.Category), "category");
        Assert.True(Enum.IsDefined(s.Difficulty), "difficulty");
        Assert.True(s.EstimatedDurationMinutes > 0, "estimatedDurationMinutes");
        Assert.NotEmpty(s.Objectives);
        Assert.NotEmpty(s.CurriculumTags);

        Assert.False(string.IsNullOrWhiteSpace(s.Patient.FullName), "patient.fullName");
        Assert.True(s.Patient.Age > 0, "patient.age");
        Assert.False(string.IsNullOrWhiteSpace(s.Patient.ChiefComplaint), "patient.chiefComplaint");
    }

    [Theory]
    [MemberData(nameof(ScenarioFileNames))]
    public void Scenario_vitals_are_physiologically_plausible(string fileName)
    {
        // Wide sanity bounds to catch typos and missing values, not clinical judgement.
        var v = Load(fileName).Patient.Vitals;

        Assert.InRange(v.HeartRate, 20, 250);
        Assert.InRange(v.RespiratoryRate, 4, 80);
        Assert.InRange(v.OxygenSaturation, 50, 100);
        Assert.InRange(v.BloodPressureSystolic, 40, 260);
        Assert.InRange(v.BloodPressureDiastolic, 20, 160);
        Assert.True(v.BloodPressureSystolic > v.BloodPressureDiastolic, "systolic > diastolic");
        Assert.InRange(v.TemperatureCelsius, 30.0, 43.0);
    }

    [Theory]
    [MemberData(nameof(ScenarioFileNames))]
    public void Scenario_equipment_has_unique_ids_and_names(string fileName)
    {
        var equipment = Load(fileName).AvailableEquipment;

        Assert.All(equipment, e =>
        {
            Assert.False(string.IsNullOrWhiteSpace(e.Id));
            Assert.False(string.IsNullOrWhiteSpace(e.Name));
        });
        Assert.Equal(equipment.Count, equipment.Select(e => e.Id).Distinct().Count());
    }
}
