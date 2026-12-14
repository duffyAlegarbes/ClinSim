using System.Text.Json;
using Bunit;
using ClinSim.Components;
using ClinSim.Models;
using ClinSim.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ClinSim.Tests;

/// <summary>Phase 26: charting, care plans, the ISBAR handoff check and the curriculum map.</summary>
public class DocumentationTests : BunitContext
{
    private readonly PhysiologyEngine _engine = new();

    public DocumentationTests() => Services.AddSingleton(_engine);

    protected override void Dispose(bool disposing)
    {
        _engine.Dispose();
        base.Dispose(disposing);
    }

    private static readonly Patient Maria = new() { FullName = "Maria Santos", Age = 58, BedLocation = "ED Bed 03" };
    private static readonly PatientVitals Now = new() { HeartRate = 112, BloodPressureSystolic = 138, BloodPressureDiastolic = 86, RespiratoryRate = 28, OxygenSaturation = 89, TemperatureCelsius = 37.1 };

    private static bool Found(IsbarHandoff h, string text) => HandoffCheck.Check(h, Maria, Now).Single(i => i.Text.Contains(text)).Found;

    [Fact]
    public void A_complete_handoff_names_everything()
    {
        var h = new IsbarHandoff
        {
            Identify = "I am Ana, student nurse. Ms. Santos, 58, in ED bed 03.",
            Situation = "She has severe shortness of breath.",
            Background = "Known asthma, came in today.",
            Assessment = "HR 112, SpO2 89% on room air.",
            Recommendation = "Please review her oxygen order.",
        };
        Assert.All(HandoffCheck.Check(h, Maria, Now), i => Assert.True(i.Found, i.Text));
    }

    [Fact]
    public void Missing_or_old_facts_are_named()
    {
        Assert.All(HandoffCheck.Check(new(), Maria, Now), i => Assert.False(i.Found));
        Assert.False(Found(new() { Identify = "Patient, 158 cm" }, "age")); // 58 inside another number
        Assert.False(Found(new() { Assessment = "HR 112 only" }, "readings"));
        Assert.False(Found(new() { Assessment = "HR 1125, SpO2 89.5, RR 280" }, "readings"));
        Assert.True(Found(new() { Assessment = "T 37.1, RR 28." }, "readings"));
    }

    [Fact]
    public void Charting_records_the_note_at_the_case_time_and_logs_the_action()
    {
        TestCases.Start(_engine);
        var document = _engine.Case!.Actions.First(a => a.Category == "document");
        Assert.True(_engine.Chart(document.Id, new() { Focus = "Breathing", Data = "RR 28" }).Accepted);
        Assert.Equal("Breathing", _engine.ChartNotes.Single().Focus);
        Assert.NotNull(_engine.LastPerformed(document.Id));
        TestCases.Start(_engine);
        Assert.Empty(_engine.ChartNotes);
    }

    [Fact]
    public void The_clock_stops_while_the_chart_is_open()
    {
        TestCases.Start(_engine);
        _engine.Start();
        FdarNote? saved = null;
        var cut = Render<ChartDialog>(p => p.Add(c => c.OnSave, n => saved = n));
        Assert.False(_engine.IsRunning);
        cut.Find("[data-save-chart]").Click();
        Assert.Contains("Write the focus", cut.Markup);
        cut.Find("#fdar-focus").Input("Breathing");
        cut.Find("[data-chip=readings]").Click();
        cut.Find("[data-save-chart]").Click();
        Assert.Contains($"HR {_engine.CurrentVitals.HeartRate}/min", saved!.Data);
        cut.Instance.Dispose();
        Assert.True(_engine.IsRunning);
    }

    [Fact]
    public void Written_work_survives_a_round_trip_and_old_attempts_still_load()
    {
        var r = new SimulationResult();
        r.Write(new() { Reflection = "x", Charts = { new() { Focus = "F" } }, Plans = { new() { Goal = "G" } }, Handoff = new() { Situation = "S" } });
        var back = JsonSerializer.Deserialize<SimulationResult>(JsonSerializer.Serialize(r))!.Written();
        Assert.Equal(("x", "F", "G", "S"), (back.Reflection, back.Charts.Single().Focus, back.Plans.Single().Goal, back.Handoff.Situation));
        Assert.Single(back.Plans.Single().Interventions);
        Assert.Empty(JsonSerializer.Deserialize<SimulationResult>("""{"Reflection":"old"}""")!.Written().Plans);
    }

    [Fact]
    public void Every_published_case_is_in_the_curriculum_map()
    {
        var outcomes = ProgramOutcome.All.Select(o => o.Id).ToHashSet();
        var md = File.ReadAllText(Path.Combine(Directory.GetParent(TestPaths.Wwwroot)!.FullName, "docs", "CURRICULUM_MAP.md"));
        foreach (var id in CaseService.CaseIds)
        {
            var c = TestCases.Load(id);
            Assert.NotEmpty(c.NpAreas);
            Assert.All(c.NpAreas, a => Assert.NotNull(PnleArea.Short(a)));
            foreach (var o in c.Objectives)
            {
                Assert.NotEmpty(o.Outcomes);
                Assert.NotEmpty(o.KeyAreas);
                Assert.All(o.Outcomes, x => Assert.Contains(x, outcomes));
                Assert.All(o.KeyAreas, x => Assert.Contains(x, KeyAreas.All));
                Assert.Contains($"| {o.Text} | {string.Join(", ", o.Outcomes)} | {string.Join(", ", o.KeyAreas)} |", md);
            }
            Assert.Contains($"### {TestCases.Scenario(id).Title}", md);
        }
    }
}
