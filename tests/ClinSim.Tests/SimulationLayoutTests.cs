using System.Text.Json;
using Bunit;
using ClinSim.Components;
using ClinSim.Models;
using ClinSim.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ClinSim.Tests;

/// <summary>Phase 15 Simulation page parts: organ status, patient summary, condition cards and the title data.</summary>
public class SimulationLayoutTests : BunitContext
{
    private readonly PhysiologyEngine _engine = new();

    public SimulationLayoutTests()
    {
        Services.AddSingleton(_engine);
        var module = JSInterop.SetupModule("./js/waveforms.js");
        module.Mode = JSRuntimeMode.Loose;
        module.SetupModule(i => i.Identifier == "createMonitor").Mode = JSRuntimeMode.Loose;
    }

    private static PatientVitals Copd() => new()
    {
        HeartRate = 112, RespiratoryRate = 28, OxygenSaturation = 89,
        BloodPressureSystolic = 150, BloodPressureDiastolic = 95, TemperatureCelsius = 37.4,
    };

    private static PatientVitals Settled() => new()
    {
        HeartRate = 88, RespiratoryRate = 18, OxygenSaturation = 96,
        BloodPressureSystolic = 128, BloodPressureDiastolic = 82,
    };

    private static string Value(IRenderedComponent<OrganStatusPanel> cut, string row) =>
        cut.Find($"[data-status-row={row}] [data-status-value]").TextContent;

    [Fact]
    public void Organ_status_shows_the_engine_values()
    {
        var cut = Render<OrganStatusPanel>(p => p.Add(c => c.Vitals, Copd()).Add(c => c.Organ, "Lungs"));

        Assert.Equal("89", Value(cut, "oxygenation"));
        Assert.Equal("28", Value(cut, "ventilation"));
        Assert.Equal("112", Value(cut, "heart"));
        Assert.Equal("113", Value(cut, "perfusion")); // MAP, same formula as the monitor header
        Assert.Equal("37.4", Value(cut, "temperature"));
        Assert.Contains("Focus: Lungs", cut.Markup);
    }

    [Fact]
    public void Organ_status_uses_the_monitor_wording()
    {
        var cut = Render<OrganStatusPanel>(p => p.Add(c => c.Vitals, Copd()));
        Assert.Contains("Hypoxemic", cut.Find("[data-status-row=oxygenation]").TextContent);
        Assert.Contains("Tachypneic", cut.Find("[data-status-row=ventilation]").TextContent);
        Assert.Contains("Sinus Tachy", cut.Find("[data-status-row=heart]").TextContent);

        cut.Render(p => p.Add(c => c.Vitals, Settled()));
        Assert.Contains("Acceptable", cut.Find("[data-status-row=oxygenation]").TextContent);
        Assert.Contains("Eupneic", cut.Find("[data-status-row=ventilation]").TextContent);
        Assert.Contains("Normal Sinus", cut.Find("[data-status-row=heart]").TextContent);
    }

    private static Patient Maria() => new()
    {
        FullName = "Maria Santos", Age = 58, Gender = "Female", BedLocation = "ED Bed 03",
        ChiefComplaint = "Severe shortness of breath.", MedicalHistory = "COPD.",
        Vitals = new PatientVitals { WorkOfBreathing = "Intercostal retractions" },
    };

    [Fact]
    public void Patient_summary_shows_identity_and_live_flags()
    {
        var cut = Render<PatientSummaryCard>(p => p.Add(c => c.Patient, Maria()).Add(c => c.Vitals, Copd()).Add(c => c.Review, new Scenario
        {
            ReviewStatus = "reviewed", ReviewedBy = "A. Reyes, RN, MAN", ReviewedOn = "2026-11-30", Sources = { "GOLD 2025" },
        }));

        Assert.Equal("Maria Santos", cut.Find("[data-patient-name]").TextContent);
        Assert.Contains("ED Bed 03", cut.Markup);
        Assert.Contains("58 years", cut.Markup);
        var flags = cut.FindAll("[data-flag]").Select(f => f.GetAttribute("data-flag")).ToArray();
        Assert.Equal(new[] { "Hypoxemic", "Tachypneic", "Tachycardic" }, flags);
        Assert.Contains("On arrival: Intercostal retractions", cut.Markup);
        Assert.DoesNotContain("Draft content", cut.Markup);
        Assert.Contains("Faculty Verified", cut.Markup); // named reviewer, date and source
    }

    [Fact]
    public void Patient_summary_flags_clear_when_vitals_settle_and_draft_is_labelled()
    {
        var cut = Render<PatientSummaryCard>(p => p.Add(c => c.Patient, Maria()).Add(c => c.Vitals, Settled()).Add(c => c.Review, new Scenario { ReviewStatus = "reviewed" }));

        Assert.Equal("none", Assert.Single(cut.FindAll("[data-flag]")).GetAttribute("data-flag"));
        Assert.Contains("Draft content", cut.Markup); // "reviewed" without a reviewer and date is still draft
        Assert.DoesNotContain("Faculty Verified", cut.Markup);
    }

    [Fact]
    public void Condition_card_orders_the_test_through_the_engine_and_opens_the_finding()
    {
        TestCases.Start(_engine);
        var cut = Render<ConditionCards>(p => p.Add(c => c.Vitals, Copd()));
        Assert.Empty(cut.FindAll("[data-finding-detail]"));

        cut.Find("[data-condition=abg]").Click();

        Assert.NotNull(_engine.LastPerformed("order-abg"));
        Assert.Contains(_engine.EventLog, e => e.Description.Contains("Arterial Blood Gas"));
        Assert.Equal("true", cut.Find("[data-condition=abg]").GetAttribute("data-ordered"));
        Assert.Contains("PaCO₂ 52 mmHg", cut.Find("[data-condition=abg]").TextContent);
        Assert.Contains("Acute on chronic respiratory acidosis", cut.Find("[data-finding-detail]").TextContent);

        // Clicking again closes the finding without ordering twice.
        cut.Find("[data-condition=abg]").Click();
        Assert.Empty(cut.FindAll("[data-finding-detail]"));
        Assert.Single(_engine.PerformedActions, p => p.ActionId == "order-abg");
    }

    [Fact]
    public void Condition_cards_show_only_the_tests_the_case_has()
    {
        TestCases.Start(_engine, "hypoglycemia-t2dm");
        var cut = Render<ConditionCards>(p => p.Add(c => c.Vitals, Copd()));

        Assert.Empty(cut.FindAll("[data-condition=abg]"));
        Assert.Empty(cut.FindAll("[data-condition=cxr]"));
        var ecg = cut.Find("[data-condition=ecg]"); // the live strip is always there
        Assert.True(ecg.HasAttribute("disabled"));
        Assert.Contains("no 12-lead order", ecg.TextContent);
    }

    [Fact]
    public void Ecg_card_draws_a_live_strip_from_the_engine_vitals()
    {
        var monitor = JSInterop.SetupModule("./js/waveforms.js").SetupModule(i => i.Identifier == "createMonitor");
        monitor.Mode = JSRuntimeMode.Loose;
        TestCases.Start(_engine);

        var cut = Render<ConditionCards>(p => p.Add(c => c.Vitals, Copd()));

        cut.WaitForAssertion(() => Assert.Single(monitor.Invocations["setVitals"]));
        Assert.Equal("ecg", (string)Assert.Single(monitor.Invocations["addTrace"]).Arguments[1]!);
        Assert.Equal(new WaveformVitals(112, 28, 89, 150, 95), monitor.Invocations["setVitals"][0].Arguments[0]);
    }

    [Fact]
    public void The_respiratory_case_has_all_three_condition_card_tests()
    {
        var def = TestCases.Load("respiratory-distress");
        foreach (var kind in new[] { "abg", "imaging", "ecg" })
            Assert.Contains(def.Actions, a => a.Reveals.Any(f => def.Finding(f)?.Kind == kind));
    }

    [Fact]
    public void Every_scenario_stage_has_an_organ_for_the_page_title()
    {
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var stages = JsonSerializer.Deserialize<AnatomyStageFile>(
            File.ReadAllText(Path.Combine(TestPaths.Wwwroot, "data", "anatomy", "stages.json")), options)!.Stages;
        Assert.All(stages, s => Assert.False(string.IsNullOrWhiteSpace(s.Organ), $"stage {s.Id} has no organ"));
        Assert.Equal("Lungs", stages.Single(s => s.Id == "respiratory").Organ);
    }
}
