using System.Text.Json;
using Bunit;
using ClinSim.Components;
using ClinSim.Models;
using ClinSim.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ClinSim.Tests;

public class BedsideViewportTests : BunitContext
{
    private static PatientPresentation Presentation(int spo2 = 86, int rr = 28) =>
        PatientPresentation.From(new PatientVitals { OxygenSaturation = spo2, RespiratoryRate = rr, HeartRate = 110 },
            BedsideData.Rules(), BedsideData.Rules().SkinTones.First(t => t.Id == "medium"));

    private (BunitJSModuleInterop Module, BunitJSModuleInterop Viewer) SetUp()
    {
        var module = JSInterop.SetupModule("./js/bedsideViewer.js");
        module.Mode = JSRuntimeMode.Loose;
        var viewer = module.SetupModule(i => i.Identifier == "createBedsideViewer");
        viewer.Mode = JSRuntimeMode.Loose;
        return (module, viewer);
    }

    [Fact]
    public void Loads_the_scene_and_sends_the_engine_driven_signs()
    {
        var (_, viewer) = SetUp();
        var p = Presentation();

        var cut = Render<BedsideViewport>(c => c.Add(x => x.P, p).Add(x => x.ToneId, "dark"));

        cut.WaitForAssertion(() => Assert.Single(viewer.Invocations["setPresentation"]));
        Assert.Equal(new object?[] { BedsideViewport.ScenePath, null }, viewer.Invocations["load"].Single().Arguments);
        Assert.Equal("dark", viewer.Invocations["setSkinTone"].First().Arguments[0]);
        var json = JsonSerializer.Serialize(viewer.Invocations["setPresentation"].Single().Arguments[0]);
        Assert.Contains($"\"cyanosis\":{p.LipCyanosisMix.ToString(System.Globalization.CultureInfo.InvariantCulture)}", json);
        Assert.Contains("\"accessoryMuscles\":true", json);
        Assert.Contains($"\"cyanoticColor\":\"{PatientPresentation.CyanoticLip}\"", json);
    }

    [Fact]
    public void Active_regions_and_devices_are_sent_as_one_array_each()
    {
        var (_, viewer) = SetUp();
        var cut = Render<BedsideViewport>(c => c.Add(x => x.P, Presentation())
            .Add(x => x.ActiveTargets, new HashSet<string> { BodyRegion.Chest })
            .Add(x => x.Attached, new Dictionary<string, string> { ["nrb-mask"] = BodyRegion.Face }));

        cut.WaitForAssertion(() => Assert.Single(viewer.Invocations["setActiveRegions"]));
        var regions = Assert.Single(viewer.Invocations["setActiveRegions"].Single().Arguments);
        Assert.Equal(new[] { BodyRegion.Chest }, Assert.IsType<string[]>(regions));
        var devices = Assert.Single(viewer.Invocations["setDevices"].Single().Arguments);
        Assert.Equal(new[] { "nrb-mask" }, Assert.IsType<string[]>(devices));
    }

    [Fact]
    public void Shows_signs_as_text_for_screen_readers()
    {
        SetUp();
        var cut = Render<BedsideViewport>(c => c.Add(x => x.P, Presentation()));

        Assert.NotNull(cut.Find("[data-sign=cyanosis]"));
        Assert.NotNull(cut.Find("[data-sign=accessory-muscles]"));
        Assert.NotNull(cut.Find("[data-sign=distress]"));
    }

    [Fact]
    public void A_device_without_a_model_says_model_not_installed()
    {
        var (_, viewer) = SetUp();
        viewer.Setup<BedsideViewport.DeviceModel[]>("setDevices", _ => true)
              .SetResult(new[] { new BedsideViewport.DeviceModel("nrb-mask", "missing", "models/bedside/nrb-mask.glb") });

        var cut = Render<BedsideViewport>(c => c.Add(x => x.P, Presentation())
            .Add(x => x.Attached, new Dictionary<string, string> { ["nrb-mask"] = BodyRegion.Face }));

        cut.WaitForAssertion(() => Assert.Equal("missing", cut.Find("[data-device=nrb-mask]").GetAttribute("data-model-state")));
        Assert.Contains("Model not installed: models/bedside/nrb-mask.glb", cut.Find("[data-device=nrb-mask]").TextContent);
    }

    [Fact]
    public async Task A_pick_in_the_3D_view_applies_to_that_region()
    {
        SetUp();
        string? clicked = null, dropped = null;
        var cut = Render<BedsideViewport>(c => c.Add(x => x.P, Presentation())
            .Add(x => x.OnRegion, r => clicked = r)
            .Add(x => x.OnDropRegion, r => dropped = r));

        await cut.InvokeAsync(() => cut.Instance.OnRegionPicked(BodyRegion.Face, false));
        await cut.InvokeAsync(() => cut.Instance.OnRegionPicked(BodyRegion.Finger, true));
        await cut.InvokeAsync(() => cut.Instance.OnRegionPicked("", true));

        Assert.Equal(BodyRegion.Face, clicked);
        Assert.Equal(BodyRegion.Finger, dropped);
    }

    [Fact]
    public void Missing_patient_model_shows_the_path()
    {
        SetUp();
        var cut = Render<BedsideViewport>(c => c.Add(x => x.P, Presentation()));

        cut.InvokeAsync(() => cut.Instance.OnViewerStatus("missing", "Model not installed: http://localhost/models/bedside/patient.glb"));

        Assert.Contains("Model not installed: http://localhost/models/bedside/patient.glb", cut.Find("[role=alert]").TextContent);
    }
}

public class BedsideSceneTests
{
    private static JsonElement Scene() => JsonDocument.Parse(BedsideData.Read(BedsideViewport.ScenePath)).RootElement;

    [Fact]
    public void Every_region_has_a_bone_pattern()
    {
        var regions = Scene().GetProperty("regions");
        foreach (var r in BodyRegion.All) Assert.False(string.IsNullOrWhiteSpace(regions.GetProperty(r).GetString()), r);
    }

    [Fact]
    public void Every_attachable_item_has_a_device_placement()
    {
        var devices = Scene().GetProperty("devices");
        foreach (var item in BedsideData.Catalog().Items.Where(i => i.Attaches))
        {
            Assert.True(devices.TryGetProperty(item.Id, out var d), item.Id);
            Assert.StartsWith("models/bedside/", d.GetProperty("model").GetString());
            Assert.True(d.GetProperty("size").GetDouble() > 0, item.Id);
        }
    }

    public static IEnumerable<object?[]> Patients() =>
        new object?[][] { new object?[] { null } }.Concat(Scene().GetProperty("patients").EnumerateObject().Select(p => new object?[] { p.Name }));

    [Fact]
    public void Every_case_patient_exists_in_the_scene()
    {
        foreach (var id in BedsideDataService.CaseIds)
            if (BedsideData.Load<BedsideCase>(BedsideDataService.CasePath(id)).Patient is { } patient)
                Assert.True(Scene().GetProperty("patients").TryGetProperty(patient, out _), $"{id}: {patient}");
    }

    [Theory]
    [MemberData(nameof(Patients))]
    public void Patient_and_skins_are_installed_and_credited(string? id)
    {
        var patient = id == null ? Scene().GetProperty("patient") : Scene().GetProperty("patients").GetProperty(id);
        var files = new List<string> { patient.GetProperty("model").GetString()! };
        var rules = BedsideData.Rules();
        foreach (var tone in rules.SkinTones) files.Add(patient.GetProperty("skins").GetProperty(tone.Id).GetString()!);

        var registry = BedsideData.Read("data/assets.json");
        foreach (var f in files)
        {
            Assert.True(File.Exists(Path.Combine(TestPaths.Wwwroot, f)), $"missing {f}");
            Assert.Contains($"\"{f}\"", registry);
        }
    }
}

public class EquipmentImageTests : BunitContext
{
    private sealed class Installed(string json) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct) =>
            Task.FromResult(request.RequestUri!.AbsolutePath.EndsWith("installed-models.json")
                ? new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json") }
                : new HttpResponseMessage(System.Net.HttpStatusCode.NotFound));
    }

    private void Use(string json) => Services.AddSingleton(new BedsideDataService(new HttpClient(new Installed(json)) { BaseAddress = new Uri("http://localhost/") }));

    [Fact]
    public void Uses_the_render_when_it_is_installed()
    {
        Use("""{"files":["images/bedside/stethoscope.webp"]}""");
        var cut = Render<EquipmentImage>(p => p.Add(c => c.ItemId, "stethoscope"));
        cut.WaitForAssertion(() => Assert.Equal("images/bedside/stethoscope.webp", cut.Find("img[data-render]").GetAttribute("src")));
    }

    [Fact]
    public void Falls_back_to_the_drawing_without_a_render()
    {
        Use("""{"files":[]}""");
        var cut = Render<EquipmentImage>(p => p.Add(c => c.ItemId, "bp-cuff"));
        Assert.Equal("svg", cut.Find("[data-equipment-art=bp-cuff]").TagName.ToLowerInvariant());
        Assert.Empty(cut.FindAll("img"));
    }
}
