using System.Net;
using System.Text;
using System.Text.Json;
using Bunit;
using ClinSim.Components;
using ClinSim.Models;
using ClinSim.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ClinSim.Tests;

internal static class BedsideData
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public static string Read(string relative) => File.ReadAllText(Path.Combine(TestPaths.Wwwroot, relative));
    public static T Load<T>(string relative) => JsonSerializer.Deserialize<T>(Read(relative), Json)!;

    public static EquipmentCatalog Catalog() => Load<EquipmentCatalog>(BedsideDataService.EquipmentPath);
    public static BedsideCase Case() => Load<BedsideCase>(BedsideDataService.CasePath("respiratory-distress"));
    public static PresentationRules Rules() => Load<PresentationRules>(BedsideDataService.PresentationPath);

    public static Condition Copd() => new()
    {
        Id = "copd-exacerbation",
        Name = "COPD",
        BaselineHeartRate = 112,
        BaselineSystolicBp = 150,
        BaselineDiastolicBp = 95,
        BaselineRespRate = 28,
        BaselineOxygenSaturation = 89,
    };
}

public class BedsideControllerTests : IDisposable
{
    private readonly PhysiologyEngine _engine = new();
    private readonly BedsideController _bedside;

    public BedsideControllerTests()
    {
        _engine.InitializeScenario(BedsideData.Copd());
        _engine.Pause(); // ticks are driven manually
        _bedside = new BedsideController(_engine, BedsideData.Catalog(), BedsideData.Case());
    }

    public void Dispose() => _engine.Dispose();

    private int LogCount => _engine.EventLog.Count;
    private string LastLog => _engine.EventLog[0].Description;

    [Fact]
    public void Equipping_the_stethoscope_fills_the_left_hand_and_logs()
    {
        Assert.True(_bedside.Equip("stethoscope"));

        Assert.Equal("stethoscope", _bedside.LeftHand?.Id);
        Assert.Null(_bedside.RightHand);
        Assert.Contains("stethoscope", LastLog);
    }

    [Fact]
    public void Applying_the_nrb_to_the_face_starts_the_engine_response()
    {
        _bedside.Equip("nrb-mask");
        Assert.Equal("nrb-mask", _bedside.RightHand?.Id);

        _bedside.ApplyTo(BodyRegion.Face);

        var active = Assert.Single(_engine.ActiveInterventions);
        Assert.Equal("nrb-15l", active.Id);
        Assert.Equal(97, active.TargetSpO2); // value moved unchanged from the old Simulation page
        Assert.Equal(BodyRegion.Face, _bedside.Attached["nrb-mask"]);
        Assert.Null(_bedside.RightHand);
        Assert.Contains("Non-Rebreather", LastLog);

        var before = _engine.CurrentVitals.OxygenSaturation;
        for (var i = 0; i < 5; i++) _engine.Tick();
        Assert.True(_engine.CurrentVitals.OxygenSaturation > before);
    }

    [Fact]
    public void A_second_face_device_replaces_the_first()
    {
        _bedside.ApplyTo(BodyRegion.Face, "nasal-cannula");
        _bedside.ApplyTo(BodyRegion.Face, "nrb-mask");

        Assert.Equal("nrb-15l", Assert.Single(_engine.ActiveInterventions).Id);
        Assert.False(_bedside.IsAttached("nasal-cannula"));
        Assert.Contains(_engine.EventLog, e => e.Description.Contains("Discontinued intervention: Nasal Cannula"));
    }

    [Fact]
    public void Wrong_site_gives_feedback_without_acting()
    {
        _bedside.Equip("nrb-mask");
        var logs = LogCount;

        _bedside.ApplyTo(BodyRegion.Finger);

        Assert.Empty(_engine.ActiveInterventions);
        Assert.Equal(logs, LogCount);
        Assert.Equal(BedsideFeedback.Warning, _bedside.Feedback?.Kind);
    }

    [Fact]
    public void The_venturi_mask_is_not_available_until_its_response_is_reviewed()
    {
        Assert.False(_bedside.Equip("venturi-mask"));
        Assert.Null(_bedside.RightHand);
        Assert.Equal(BedsideFeedback.Warning, _bedside.Feedback?.Kind);
        Assert.Empty(_engine.ActiveInterventions);
    }

    [Fact]
    public void Readings_come_from_the_engine()
    {
        _bedside.ApplyTo(BodyRegion.Finger, "pulse-oximeter");
        Assert.Contains("SpO₂ 89%", LastLog);
        Assert.Contains("pulse 112/min", LastLog);

        _bedside.ApplyTo(BodyRegion.UpperArm, "bp-cuff");
        Assert.Contains("150/95 mmHg", LastLog);

        _bedside.ApplyTo(BodyRegion.Face, "thermometer");
        Assert.Contains("37.4 °C", LastLog);
    }

    [Fact]
    public void Auscultation_needs_the_stethoscope_and_records_an_exam()
    {
        var logs = LogCount;
        _bedside.Auscultate("ant-lower-r");
        Assert.Equal(logs, LogCount);

        _bedside.Equip("stethoscope");
        logs = LogCount;
        _bedside.Auscultate("ant-lower-r");

        Assert.Equal(logs + 1, LogCount);
        Assert.Contains("Diminished breath sounds", LastLog);
        Assert.Equal(BedsideFeedback.Finding, _bedside.Feedback?.Kind);
        Assert.Null(_bedside.Feedback?.Sound); // no licensed recording installed
    }

    [Fact]
    public void Removing_oxygen_stops_the_intervention()
    {
        _bedside.ApplyTo(BodyRegion.Face, "nrb-mask");
        _bedside.Remove("nrb-mask");

        Assert.Empty(_engine.ActiveInterventions);
        Assert.False(_bedside.IsAttached("nrb-mask"));
        Assert.Contains("Discontinued intervention", LastLog);
    }

    [Fact]
    public void Running_oxygen_is_shown_on_the_patient_when_the_page_reopens()
    {
        _bedside.ApplyTo(BodyRegion.Face, "nrb-mask");

        var reopened = new BedsideController(_engine, BedsideData.Catalog(), BedsideData.Case());

        Assert.True(reopened.IsAttached("nrb-mask"));
    }
}

public class BedsideDataTests
{
    [Fact]
    public void Every_tray_item_has_art_valid_targets_and_a_hand()
    {
        var catalog = BedsideData.Catalog();
        Assert.Equal(10, catalog.Items.Count);
        Assert.Equal(catalog.Items.Count, catalog.Items.Select(i => i.Id).Distinct().Count());
        foreach (var item in catalog.Items)
        {
            Assert.Contains(item.Id, EquipmentArt.Known);
            Assert.Contains(item.Hand, new[] { "left", "right" });
            Assert.NotEmpty(item.Targets);
            Assert.All(item.Targets, t => Assert.Contains(t, BodyRegion.All));
        }
    }

    [Fact]
    public void Case_data_refers_to_tray_items_and_stays_draft_until_reviewed()
    {
        var ids = BedsideData.Catalog().Items.Select(i => i.Id).ToHashSet();
        var c = BedsideData.Case();

        Assert.Equal("draft", c.ReviewStatus);
        Assert.Contains("TODO", c.ReviewNotes);
        Assert.All(c.Interventions.Keys, k => Assert.Contains(k, ids));
        Assert.All(c.Unavailable.Keys, k => Assert.Contains(k, ids));
        Assert.Equal(c.Auscultation.Count, c.Auscultation.Select(p => p.Id).Distinct().Count());
        Assert.All(c.Auscultation, p =>
        {
            Assert.Contains(p.View, new[] { "anterior", "posterior", "cardiac" });
            Assert.False(string.IsNullOrWhiteSpace(p.Finding));
            Assert.InRange(p.X, 0, 200);
            Assert.InRange(p.Y, 0, 200);
            if (p.Sound != null) Assert.True(File.Exists(Path.Combine(TestPaths.Wwwroot, p.Sound)), $"Missing sound {p.Sound}");
        });
    }

    [Fact]
    public void Presentation_rules_are_ordered_and_draft()
    {
        var r = BedsideData.Rules();
        Assert.Equal("draft", r.ReviewStatus);
        Assert.True(r.CyanosisStartSpo2 > r.CyanosisFullSpo2);
        Assert.True(r.SkinTones.Count >= 5);
        Assert.Contains(r.SkinTones, t => t.Id == BedsideData.Case().DefaultSkinTone);
    }
}

public class PatientPresentationTests
{
    private static readonly PresentationRules Rules = BedsideData.Rules();
    private static SkinTone Tone(string id) => Rules.SkinTones.Single(t => t.Id == id);
    private static PatientVitals Vitals(int spo2, int rr) => new() { OxygenSaturation = spo2, RespiratoryRate = rr, HeartRate = 100 };

    [Fact]
    public void Hypoxemia_shows_cyanosis_distress_and_accessory_muscles()
    {
        var p = PatientPresentation.From(Vitals(89, 28), Rules, Tone("medium"));

        Assert.True(p.Cyanosis > 0);
        Assert.NotEqual(Tone("medium").Lip, p.LipColor);
        Assert.True(p.AccessoryMuscles);
        Assert.True(p.Distress);
        Assert.True(p.Diaphoresis);
        Assert.Equal(60.0 / 28, p.BreathSeconds, 3);
    }

    [Fact]
    public void Recovered_vitals_clear_the_signs()
    {
        var p = PatientPresentation.From(Vitals(97, 18), Rules, Tone("medium"));

        Assert.Equal(0, p.Cyanosis);
        Assert.Equal(Tone("medium").Lip.ToUpperInvariant(), p.LipColor);
        Assert.False(p.AccessoryMuscles);
        Assert.False(p.Distress);
        Assert.False(p.Diaphoresis);
    }

    [Fact]
    public void Skin_tint_is_fainter_on_dark_skin_but_lips_and_nails_still_change()
    {
        var light = PatientPresentation.From(Vitals(84, 28), Rules, Tone("light"));
        var dark = PatientPresentation.From(Vitals(84, 28), Rules, Tone("dark"));

        Assert.True(dark.SkinCyanosisOpacity < light.SkinCyanosisOpacity);
        Assert.NotEqual(Tone("dark").Lip.ToUpperInvariant(), dark.LipColor);
        Assert.NotEqual(Tone("dark").Nail.ToUpperInvariant(), dark.NailColor);
    }

    [Fact]
    public void Mix_blends_hex_colours()
    {
        Assert.Equal("#000000", PatientPresentation.Mix("#000000", "#FFFFFF", 0));
        Assert.Equal("#808080", PatientPresentation.Mix("#000000", "#FFFFFF", 0.5));
        Assert.Equal("#FFFFFF", PatientPresentation.Mix("#000000", "#FFFFFF", 2));
    }
}

public class BedsidePanelTests : BunitContext
{
    private sealed class FileHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var path = Path.Combine(TestPaths.Wwwroot, request.RequestUri!.AbsolutePath.TrimStart('/'));
            return Task.FromResult(File.Exists(path)
                ? new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(File.ReadAllText(path), Encoding.UTF8, "application/json") }
                : new HttpResponseMessage(HttpStatusCode.NotFound));
        }
    }

    private readonly PhysiologyEngine _engine = new();

    public BedsidePanelTests()
    {
        _engine.InitializeScenario(BedsideData.Copd());
        _engine.Pause();
        JSInterop.Mode = JSRuntimeMode.Loose; // the 3D viewport's module calls
        Services.AddSingleton(_engine);
        Services.AddSingleton(new BedsideDataService(new HttpClient(new FileHandler()) { BaseAddress = new Uri("http://localhost/") }));
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _engine.Dispose();
        base.Dispose(disposing);
    }

    private IRenderedComponent<BedsidePanel> RenderPanel()
    {
        var cut = Render<BedsidePanel>(p => p.Add(c => c.ScenarioId, "respiratory-distress").Add(c => c.Vitals, _engine.CurrentVitals));
        cut.WaitForElement("[data-equipment=stethoscope]");
        return cut;
    }

    [Fact]
    public void Picking_up_the_stethoscope_changes_the_left_hand()
    {
        var cut = RenderPanel();
        Assert.Equal("", cut.Find("[data-hand=left]").GetAttribute("data-holding"));

        cut.Find("[data-equipment=stethoscope]").Click();

        Assert.Equal("stethoscope", cut.Find("[data-hand=left]").GetAttribute("data-holding"));
        Assert.NotNull(cut.Find("[data-hand=left] [data-equipment-art=stethoscope]"));
    }

    [Fact]
    public void Applying_the_nrb_shows_the_mask_starts_the_response_and_logs()
    {
        var cut = RenderPanel();
        Assert.Empty(cut.FindAll("[data-device=nrb-mask]"));

        cut.Find("[data-equipment=nrb-mask]").Click();
        Assert.Contains("is-target", cut.Find("[data-region=face]").GetAttribute("class"));
        cut.Find("[data-region=face]").Click();

        Assert.NotNull(cut.Find("[data-device=nrb-mask]"));
        Assert.Equal("nrb-15l", Assert.Single(_engine.ActiveInterventions).Id);
        Assert.Contains(_engine.EventLog, e => e.Description.Contains("Non-Rebreather"));
    }

    [Fact]
    public void Low_saturation_shows_cyanosis_on_the_patient()
    {
        var cut = RenderPanel();

        Assert.NotEqual("0", cut.Find("[data-bedside-viewport]").GetAttribute("data-cyanosis"));
        Assert.NotNull(cut.Find("[data-sign=accessory-muscles]"));
        Assert.NotNull(cut.Find("[data-cyanosis-note]"));
    }

    [Fact]
    public void Dragging_from_the_tray_onto_the_finger_applies_the_probe()
    {
        var cut = RenderPanel();

        cut.Find("[data-equipment=pulse-oximeter]").DragStart();
        cut.Find("[data-region=finger]").Drop();

        Assert.NotNull(cut.Find("[data-device=pulse-oximeter]"));
        Assert.Contains("Applied pulse oximeter", _engine.EventLog[0].Description);
    }
}

/// <summary>The child and the older adult: their own patient model, and only what their cases define.</summary>
public class PatientPerCaseTests : IDisposable
{
    private readonly PhysiologyEngine _engine = new();
    public void Dispose() => _engine.Dispose();

    private static BedsideCase Case(string id) => BedsideData.Load<BedsideCase>(BedsideDataService.CasePath(id));
    private BedsideController Start(string id)
    {
        TestCases.Start(_engine, id);
        return new BedsideController(_engine, BedsideData.Catalog(), Case(id));
    }

    [Theory]
    [InlineData("pediatric-asthma", "boy")]
    [InlineData("community-acquired-pneumonia", "older-woman")]
    public void The_case_names_its_patient_and_stays_a_draft(string id, string patient)
    {
        Assert.Equal(patient, Case(id).Patient);
        Assert.Equal("draft", Case(id).ReviewStatus);
        Assert.Contains("TODO(faculty)", Case(id).ReviewNotes);
    }

    [Theory]
    [InlineData("pediatric-asthma")]
    [InlineData("community-acquired-pneumonia")]
    public void The_stethoscope_gives_the_cases_own_lung_finding(string id)
    {
        var bedside = Start(id);
        bedside.ApplyTo(BodyRegion.Chest, "stethoscope");
        Assert.NotNull(_engine.LastPerformed("auscultate-lungs"));
        Assert.Contains(_engine.Case!.Findings.Single(f => f.Id == "lungs").Text, bedside.Feedback!.Text);
    }

    [Theory]
    [InlineData("pediatric-asthma")]
    [InlineData("community-acquired-pneumonia")]
    public void Oxygen_by_cannula_is_the_cases_action_and_the_masks_are_unavailable(string id)
    {
        var bedside = Start(id);
        bedside.ApplyTo(BodyRegion.Face, "nrb-mask");
        Assert.False(bedside.IsAttached("nrb-mask"));
        Assert.NotNull(bedside.UnavailableReason("venturi-mask"));
        bedside.ApplyTo(BodyRegion.Face, "nasal-cannula");
        Assert.True(bedside.IsAttached("nasal-cannula"));
        Assert.True(_engine.IsActive("o2-cannula"));

        // The actions panel beside the bedside stops and starts the same oxygen.
        _engine.Stop("o2-cannula");
        bedside.SyncDevices();
        Assert.False(bedside.IsAttached("nasal-cannula"));
        Assert.True(_engine.Perform("o2-cannula").Accepted);
        bedside.SyncDevices();
        Assert.True(bedside.IsAttached("nasal-cannula"));
    }

    [Fact]
    public void Swapping_oxygen_devices_at_the_bedside_is_not_a_gap_in_oxygen()
    {
        var bedside = Start("respiratory-distress");
        bedside.ApplyTo(BodyRegion.Face, "nasal-cannula");
        Assert.True(_engine.IsActive("o2-cannula"));
        var visits = _engine.StateHistory.Count;

        bedside.ApplyTo(BodyRegion.Face, "nrb-mask");

        Assert.Equal(visits, _engine.StateHistory.Count);
        Assert.Equal(new[] { "o2-nrb" }, _engine.ActiveActionIds);
        Assert.False(bedside.IsAttached("nasal-cannula"));
        Assert.True(bedside.IsAttached("nrb-mask"));
    }

    public static IEnumerable<object[]> AllCases() => BedsideDataService.CaseIds.Select(id => new object[] { id });

    [Theory]
    [MemberData(nameof(AllCases))]
    public void Every_tray_item_works_or_says_why_not(string id)
    {
        var bedside = Start(id);
        foreach (var item in bedside.Items)
        {
            bedside.ApplyTo(item.Targets[0], item.Id);
            // A case with an auscultation map asks for a point on it instead.
            var mapPrompt = item.Action == "auscultate" && bedside.Feedback!.Kind == BedsideFeedback.Info;
            if (bedside.UnavailableReason(item.Id) == null)
                Assert.True(bedside.Feedback!.Kind == BedsideFeedback.Success || mapPrompt, $"{id}, {item.Id}: {bedside.Feedback.Text}");
            else
                Assert.False(item.Attaches && bedside.IsAttached(item.Id), $"{id}, {item.Id} is unavailable but attached");
        }
    }

    [Theory]
    [InlineData("acute-gastroenteritis")]
    [InlineData("dengue-warning-signs")]
    [InlineData("leptospirosis-flood")]
    [InlineData("postpartum-hemorrhage")]
    public void The_urine_bag_measures_the_engines_urine_output(string id)
    {
        var bedside = Start(id);
        bedside.ApplyTo(BodyRegion.Groin, "urine-bag");
        Assert.True(bedside.IsAttached("urine-bag"));
        Assert.Contains($"{_engine.CurrentVitals.UrineOutput} mL/hour", bedside.Feedback!.Text);
        var reading = _engine.Case!.Actions.Single(a => a.Equipment == "urine-bag" && a.Category == "assess").Id;
        Assert.NotNull(_engine.LastPerformed(reading));
    }

    [Fact]
    public void In_postpartum_hemorrhage_the_bag_comes_with_the_catheter()
    {
        var bedside = Start("postpartum-hemorrhage");
        bedside.ApplyTo(BodyRegion.Groin, "urine-bag");
        Assert.True(_engine.Done("foley"));
    }

    [Fact]
    public void A_case_without_urine_output_says_so()
    {
        var bedside = Start("community-acquired-pneumonia");
        bedside.ApplyTo(BodyRegion.Groin, "urine-bag");
        Assert.False(bedside.IsAttached("urine-bag"));
        Assert.Equal(BedsideFeedback.Warning, bedside.Feedback!.Kind);
        Assert.Contains("urine output", bedside.Feedback.Text);
    }
}

/// <summary>Phase 27: the second bedside case uses the glucometer and the case's own actions.</summary>
public class HypoglycemiaBedsideTests : IDisposable
{
    private readonly PhysiologyEngine _engine = new();
    private readonly BedsideController _bedside;

    public HypoglycemiaBedsideTests()
    {
        TestCases.Start(_engine, "hypoglycemia-t2dm");
        _bedside = new BedsideController(_engine, BedsideData.Catalog(), Case());
    }

    private static BedsideCase Case() => BedsideData.Load<BedsideCase>(BedsideDataService.CasePath("hypoglycemia-t2dm"));
    public void Dispose() => _engine.Dispose();

    [Fact]
    public void The_glucometer_reads_the_engine_and_counts_as_the_case_action()
    {
        _bedside.ApplyTo(BodyRegion.Finger, "glucometer");
        Assert.Contains($"{_engine.CurrentVitals.Glucose} mg/dL", _bedside.Feedback!.Text);
        Assert.NotNull(_engine.LastPerformed("glucose-check"));
        _bedside.ApplyTo(BodyRegion.Finger, "glucometer"); // the recheck after treatment
        Assert.Equal(2, _engine.PerformedActions.Count(a => a.ActionId == "glucose-check"));
    }

    [Fact]
    public void The_iv_set_opens_the_way_for_dextrose()
    {
        _bedside.ApplyTo(BodyRegion.Forearm, "iv-set");
        Assert.True(_engine.Done("iv-access"));
    }

    [Fact]
    public void Sweating_follows_case_states_that_exist()
    {
        var c = Case();
        Assert.All(c.SweatingStates, s => Assert.NotNull(_engine.Case!.State(s)));
        Assert.Contains("baseline", c.SweatingStates);
        var ids = BedsideData.Catalog().Items.Select(i => i.Id).ToHashSet();
        Assert.All(c.Unavailable.Keys, k => Assert.Contains(k, ids));
    }

    [Fact]
    public void Every_bedside_case_has_its_data_file() =>
        Assert.All(BedsideDataService.CaseIds, id => Assert.True(File.Exists(Path.Combine(TestPaths.Wwwroot, BedsideDataService.CasePath(id)))));
}
