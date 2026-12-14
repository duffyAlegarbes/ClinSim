using Bunit;
using ClinSim.Components;
using ClinSim.Models;
using ClinSim.Pages;
using ClinSim.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace ClinSim.Tests;

/// <summary>Phase 21 UI: the case actions panel, the medication check dialog, the debrief and the bedside mapping.</summary>
public class CaseUiTests : BunitContext
{
    private readonly PhysiologyEngine _engine = new();
    private readonly SpacedRepetitionService _deck = new();

    public CaseUiTests()
    {
        Services.AddSingleton(_engine);
        Services.AddSingleton(_deck);
        Services.AddSingleton<OfflineStorageService>();
        Services.AddAccounts();
        Services.AddSingleton(TestHttp.Wwwroot());
        Services.AddSingleton<ScenarioProvider>();
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    protected override void Dispose(bool disposing)
    {
        _engine.Dispose();
        base.Dispose(disposing);
    }

    private IRenderedComponent<CaseActionsPanel> Panel() =>
        Render<CaseActionsPanel>(p => p.Add(c => c.PatientName, "Maria Santos"));

    [Fact]
    public void Panel_has_a_tab_per_action_type_and_starts_on_assess()
    {
        TestCases.Start(_engine);
        var cut = Panel();

        var tabs = cut.FindAll("[data-tab]").Select(t => t.GetAttribute("data-tab")).ToList();
        Assert.Equal(new[] { "assess", "analyse", "act", "medicate", "report" }, tabs);
        Assert.Equal("true", cut.Find("[data-tab=assess]").GetAttribute("aria-selected"));
        Assert.NotEmpty(cut.FindAll("[data-action=vitals]"));
    }

    [Fact]
    public void Performing_an_assessment_reveals_its_finding_with_engine_numbers()
    {
        TestCases.Start(_engine);
        var cut = Panel();

        cut.Find("[data-action=vitals] button").Click();

        var finding = cut.Find("[data-finding-id=vitals]");
        Assert.Contains($"SpO₂ {_engine.CurrentVitals.OxygenSaturation}%", finding.TextContent);
        Assert.Equal("true", cut.Find("[data-action=vitals]").GetAttribute("data-done"));
    }

    [Fact]
    public void Auscultation_finding_has_a_listen_button()
    {
        TestCases.Start(_engine);
        var cut = Panel();

        cut.Find("[data-action=auscultate-lungs] button").Click();

        var sound = cut.Find("[data-finding-id=e1] [data-sound]");
        Assert.Equal("lung", sound.GetAttribute("data-sound"));
    }

    [Fact]
    public void Continuous_actions_can_be_stopped()
    {
        TestCases.Start(_engine);
        var cut = Panel();
        cut.Find("[data-tab=act]").Click();

        cut.Find("[data-action=o2-cannula] button").Click();
        Assert.True(_engine.IsActive("o2-cannula"));
        Assert.Equal("true", cut.Find("[data-action=o2-cannula]").GetAttribute("data-active"));

        cut.Find("[data-stop=o2-cannula]").Click();
        Assert.False(_engine.IsActive("o2-cannula"));
    }

    [Fact]
    public void Medication_opens_the_check_dialog_and_a_wrong_drug_is_not_given()
    {
        var def = TestCases.Start(_engine);
        var cut = Panel();
        cut.Find("[data-tab=medicate]").Click();
        cut.Find("[data-action=salbutamol] button").Click();

        var dialog = cut.Find("[data-choice-dialog=salbutamol]");
        Assert.NotNull(dialog.QuerySelector("[data-order]"));
        Assert.NotNull(dialog.QuerySelector("[data-ten-rights]"));
        Assert.True(cut.Find("[data-submit]").HasAttribute("disabled"));

        // Answer everything correctly except the drug.
        var action = def.Action("salbutamol")!;
        foreach (var c in action.Choices)
        {
            var index = c.Id == "drug" ? c.Options.FindIndex(o => !o.Correct) : c.Options.FindIndex(o => o.Correct);
            cut.Find($"[data-choice={c.Id}] [data-option='{index}']").Change(true);
        }
        cut.Find("[data-submit]").Click();

        Assert.Contains("Safety error", cut.Find("[data-choice-result]").TextContent);
        Assert.NotEmpty(_engine.CriticalFailures);
        cut.Find("[data-close]").Click();
        Assert.Empty(cut.FindAll("[data-choice-dialog]"));
    }

    [Fact]
    public void Medication_check_names_the_patient()
    {
        TestCases.Start(_engine);
        var cut = Panel();
        cut.Find("[data-tab=medicate]").Click();
        cut.Find("[data-action=salbutamol] button").Click();

        Assert.Contains("Maria", cut.Find("[data-choice-dialog]").TextContent);
    }

    [Theory]
    [InlineData("acute-gastroenteritis", "iv-plr", "act")]
    [InlineData("community-acquired-pneumonia", "ceftriaxone", "medicate")] // has questions: no dialog until IV access
    public void Requires_is_explained_when_a_step_is_skipped(string caseId, string actionId, string tab)
    {
        TestCases.Start(_engine, caseId);
        var cut = Panel();
        cut.Find($"[data-tab={tab}]").Click();

        cut.Find($"[data-action={actionId}] button").Click();

        Assert.StartsWith("First:", cut.Find("[data-action-message]").TextContent.Trim());
        Assert.Empty(cut.FindAll("[data-choice-dialog]"));
        Assert.Null(_engine.LastPerformed(actionId));
    }

    [Fact]
    public void Debrief_shows_each_objective_as_met_or_not_with_evidence()
    {
        var def = TestCases.Start(_engine);
        _engine.Perform("vitals");
        _engine.EndCase();

        var cut = Render<Debrief>();

        var objectives = cut.FindAll("[data-objective]");
        Assert.Equal(def.Objectives.Count, objectives.Count);
        Assert.All(objectives, o => Assert.Contains(o.GetAttribute("data-met"), new[] { "true", "false" }));
        Assert.All(objectives.Where(o => o.GetAttribute("data-met") == "false"), o => Assert.NotNull(o.QuerySelector("[data-missing]")));
        Assert.Equal(new[] { "reactions", "description", "analysis", "summary" }, cut.FindAll("[data-pearls]").Select(p => p.GetAttribute("data-pearls")));
        Assert.Equal(4, cut.FindAll("[data-rubric]").Count);
        Assert.Contains(cut.FindAll("[data-timeline-row]"), r => r.GetAttribute("data-done") == "false");
        Assert.Equal("review", cut.Find("[data-outcome]").GetAttribute("data-outcome"));
    }

    [Fact]
    public void Debrief_makes_a_flashcard_for_a_missed_objective()
    {
        TestCases.Start(_engine);
        _engine.EndCase();
        var cut = Render<Debrief>();
        var before = _deck.GetAllCards().Count;

        cut.FindAll("[data-make-card]")[0].Click();
        var dialog = cut.Find("[data-card-dialog]");
        Assert.Contains("What does the nurse do?", dialog.QuerySelector("[data-field=front]")!.GetAttribute("value") ?? dialog.QuerySelector("[data-field=front]")!.TextContent);
        cut.Find("[data-save]").Click();

        Assert.Equal(before + 1, _deck.GetAllCards().Count);
        var card = _deck.GetAllCards()[0];
        Assert.Equal("Remediation", card.Category);
        Assert.Equal("respiratory-distress", card.CaseId);
        Assert.Equal(FlashcardDeck.MyCardsName, _deck.GetDeck(card.DeckId)!.Name);
        Assert.Empty(cut.FindAll("[data-card-dialog]"));
        Assert.True(cut.FindAll("[data-make-card]")[0].HasAttribute("disabled"));
    }

    [Fact]
    public void Debrief_without_a_case_says_so()
    {
        var cut = Render<Debrief>();
        Assert.NotNull(cut.Find("[data-debrief-empty]"));
    }

    [Fact]
    public void Results_is_an_alias_for_the_debrief()
    {
        var routes = typeof(Debrief).GetCustomAttributes(typeof(RouteAttribute), false).Cast<RouteAttribute>().Select(r => r.Template);
        Assert.Equal(new[] { "/debrief", "/results" }, routes.OrderBy(r => r));
    }

    [Fact]
    public void Bedside_oxygen_runs_the_case_action_and_removing_it_stops_it()
    {
        TestCases.Start(_engine);
        var bedside = new BedsideController(_engine, BedsideData.Catalog(), BedsideData.Case());

        bedside.ApplyTo(BodyRegion.Face, "nrb-mask");
        Assert.True(_engine.IsActive("o2-nrb"));
        Assert.True(bedside.IsAttached("nrb-mask"));

        bedside.ApplyTo(BodyRegion.Face, "nasal-cannula"); // one face device at a time
        Assert.False(_engine.IsActive("o2-nrb"));
        Assert.True(_engine.IsActive("o2-cannula"));

        bedside.Remove("nasal-cannula");
        Assert.False(_engine.IsActive("o2-cannula"));
    }

    [Fact]
    public void Bedside_auscultation_counts_as_the_case_action()
    {
        TestCases.Start(_engine);
        var bedside = new BedsideController(_engine, BedsideData.Catalog(), BedsideData.Case());
        bedside.Equip("stethoscope");

        bedside.Auscultate(BedsideData.Case().Auscultation.First(p => p.View != "cardiac").Id);

        Assert.NotNull(_engine.LastPerformed("auscultate-lungs"));
    }

    [Fact]
    public void Bedside_picks_up_case_oxygen_that_is_already_running()
    {
        TestCases.Start(_engine);
        _engine.Perform("o2-cannula");

        var bedside = new BedsideController(_engine, BedsideData.Catalog(), BedsideData.Case());

        Assert.True(bedside.IsAttached("nasal-cannula"));
    }

    [Fact]
    public void Bedside_case_list_matches_the_bedside_files()
    {
        var shared = new[] { "equipment", "installed-models", "presentation", "scene" };
        var files = Directory.GetFiles(Path.Combine(TestPaths.Wwwroot, "data", "bedside"), "*.json")
            .Select(Path.GetFileNameWithoutExtension).Where(n => !shared.Contains(n)).OrderBy(n => n);
        Assert.Equal(files, BedsideDataService.CaseIds.OrderBy(n => n));
    }

    [Fact]
    public void Every_scenario_is_playable()
    {
        Assert.All(CaseService.CaseIds, id => Assert.True(ScenarioProvider.IsPlayable(id), id));
    }
}
