using System.Net;
using System.Text;
using Bunit;
using ClinSim.Components;
using ClinSim.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ClinSim.Tests;

/// <summary>Phase 18 low-data mode: the anatomy viewer shows the pre-rendered image until 3D is requested.</summary>
public class LowDataModeTests : BunitContext
{
    private const string Stages = """{"stages":[{"id":"respiratory","label":"Lungs","models":[{"url":"models/sketchfab/lungs-hero.glb","role":"lungs"}]}]}""";

    private (BunitJSModuleInterop Module, BunitJSModuleInterop Viewer) SetUp(bool lowData)
    {
        var http = new HttpClient(new Stub(Stages)) { BaseAddress = new Uri("http://localhost/") };
        Services.AddSingleton(new AnatomyStageService(http));
        Services.AddScoped<OfflineStorageService>();
        Services.AddScoped<LowDataModeService>();
        JSInterop.Setup<string>("clinsimStorage.getSetting", "lowBandwidthMode", "false").SetResult(lowData ? "true" : "false");
        JSInterop.Setup<bool>("clinsimStorage.saveSetting", _ => true).SetResult(true);
        var module = JSInterop.SetupModule("./js/anatomyViewer.js");
        module.Mode = JSRuntimeMode.Loose;
        var viewer = module.SetupModule(i => i.Identifier == "createViewer");
        viewer.Mode = JSRuntimeMode.Loose;
        return (module, viewer);
    }

    [Fact]
    public void Low_data_mode_shows_the_organ_image_and_loads_no_models()
    {
        var (module, _) = SetUp(lowData: true);
        var cut = Render<AnatomyViewport>(p => p.Add(c => c.StageId, "respiratory"));

        cut.WaitForAssertion(() => Assert.NotNull(cut.Find("[data-low-data]")));
        Assert.Equal("images/organs/respiratory.webp", cut.Find("[data-low-data] img").GetAttribute("src"));
        Assert.DoesNotContain(JSInterop.Invocations, i => i.Identifier == "import");
        Assert.DoesNotContain(module.Invocations, i => i.Identifier == "createViewer");
    }

    [Fact]
    public void Load_3d_model_button_starts_the_viewer()
    {
        var (module, viewer) = SetUp(lowData: true);
        var cut = Render<AnatomyViewport>(p => p.Add(c => c.StageId, "respiratory"));
        cut.WaitForAssertion(() => Assert.NotNull(cut.Find("[data-load-3d]")));

        cut.Find("[data-load-3d]").Click();

        cut.WaitForAssertion(() => Assert.Single(viewer.Invocations["loadStage"]));
        Assert.Single(module.Invocations["createViewer"]);
        Assert.Empty(cut.FindAll("[data-low-data]"));
    }

    [Fact]
    public void Turning_low_data_mode_off_loads_the_model()
    {
        var (_, viewer) = SetUp(lowData: true);
        var cut = Render<AnatomyViewport>(p => p.Add(c => c.StageId, "respiratory"));
        cut.WaitForAssertion(() => Assert.NotNull(cut.Find("[data-low-data]")));

        cut.InvokeAsync(() => Services.GetRequiredService<LowDataModeService>().SetAsync(false));

        cut.WaitForAssertion(() => Assert.Single(viewer.Invocations["loadStage"]));
    }

    [Fact]
    public void Normal_mode_loads_the_viewer_directly()
    {
        var (_, viewer) = SetUp(lowData: false);
        var cut = Render<AnatomyViewport>(p => p.Add(c => c.StageId, "respiratory"));

        cut.WaitForAssertion(() => Assert.Single(viewer.Invocations["loadStage"]));
        Assert.Empty(cut.FindAll("[data-low-data]"));
    }

    private sealed class Stub(string json) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json, Encoding.UTF8, "application/json") });
    }
}
