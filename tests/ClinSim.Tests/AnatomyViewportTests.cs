using System.Net;
using System.Text;
using Bunit;
using ClinSim.Components;
using ClinSim.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ClinSim.Tests;

public class AnatomyViewportTests : BunitContext
{
    private sealed class StubHandler(string json) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json"),
            });
    }

    private (BunitJSModuleInterop Module, BunitJSModuleInterop Viewer) SetUp(string stagesJson)
    {
        var http = new HttpClient(new StubHandler(stagesJson)) { BaseAddress = new Uri("http://localhost/") };
        Services.AddSingleton(new AnatomyStageService(http));
        var module = JSInterop.SetupModule("./js/anatomyViewer.js");
        module.Mode = JSRuntimeMode.Loose;
        // createViewer returns the viewer instance as a JS object reference.
        var viewer = module.SetupModule(i => i.Identifier == "createViewer");
        viewer.Mode = JSRuntimeMode.Loose;
        return (module, viewer);
    }

    [Fact]
    public void Imports_the_viewer_module_and_loads_the_stage()
    {
        var (module, viewer) = SetUp("""{"stages":[{"id":"cardiovascular","label":"Heart","models":[{"url":"models/zanatomy/heart.glb","role":"heart"}]}]}""");

        var cut = Render<AnatomyViewport>(p => p.Add(c => c.StageId, "cardiovascular"));

        cut.WaitForAssertion(() => Assert.Single(viewer.Invocations["loadStage"]));
        Assert.Single(module.Invocations["createViewer"]);
        Assert.Contains("Heart", cut.Markup);
        Assert.DoesNotContain("Model not installed", cut.Markup);
    }

    [Fact]
    public void Sends_engine_vitals_to_the_viewer_once_per_change()
    {
        var (_, viewer) = SetUp("""{"stages":[{"id":"respiratory","label":"Lungs","models":[{"url":"m.glb","role":"lungs"}]}]}""");
        var vitals = new ClinSim.Models.PatientVitals { HeartRate = 112, RespiratoryRate = 28, OxygenSaturation = 89 };

        var cut = Render<AnatomyViewport>(p => p
            .Add(c => c.StageId, "respiratory")
            .Add(c => c.Physiology, ViewerPhysiology.FromVitals(vitals)));
        cut.WaitForAssertion(() => Assert.Single(viewer.Invocations["setPhysiology"]));

        cut.Render(p => p.Add(c => c.Physiology, ViewerPhysiology.FromVitals(vitals))); // same values
        Assert.Single(viewer.Invocations["setPhysiology"]);

        vitals.OxygenSaturation = 90;
        cut.Render(p => p.Add(c => c.Physiology, ViewerPhysiology.FromVitals(vitals)));
        cut.WaitForAssertion(() => Assert.Equal(2, viewer.Invocations["setPhysiology"].Count));
        var sent = Assert.IsType<ViewerPhysiology>(viewer.Invocations["setPhysiology"][1].Arguments[0]);
        Assert.Equal(90, sent.Spo2);
    }

    [Fact]
    public void Shows_model_not_installed_for_an_unknown_stage()
    {
        SetUp("""{"stages":[]}""");

        var cut = Render<AnatomyViewport>(p => p.Add(c => c.StageId, "renal"));

        cut.WaitForAssertion(() => Assert.Contains("Model not installed", cut.Markup));
        Assert.Contains("renal", cut.Markup);
    }

    [Fact]
    public void Shows_status_reported_by_the_viewer()
    {
        SetUp("""{"stages":[]}""");
        var cut = Render<AnatomyViewport>(p => p.Add(c => c.StageId, "x"));

        cut.WaitForAssertion(() => Assert.Contains("Model not installed", cut.Markup));
        cut.InvokeAsync(() => cut.Instance.OnViewerStatus("missing", "Model not installed: models/nih/heart-male.glb"));

        Assert.Contains("models/nih/heart-male.glb", cut.Markup);
    }
}

public class AnatomyViewportDisposeTests : BunitContext
{
    [Fact]
    public async Task Disposing_the_component_disposes_the_viewer()
    {
        var http = new HttpClient(new StubJson("{\"stages\":[]}")) { BaseAddress = new Uri("http://localhost/") };
        Services.AddSingleton(new AnatomyStageService(http));
        var module = JSInterop.SetupModule("./js/anatomyViewer.js");
        module.Mode = JSRuntimeMode.Loose;
        var viewer = module.SetupModule(i => i.Identifier == "createViewer");
        viewer.Mode = JSRuntimeMode.Loose;

        var cut = Render<AnatomyViewport>(p => p.Add(c => c.StageId, "x"));
        cut.WaitForAssertion(() => Assert.Contains("Model not installed", cut.Markup));

        await DisposeComponentsAsync();

        Assert.Single(viewer.Invocations["dispose"]);
    }

    private sealed class StubJson(string json) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json, Encoding.UTF8, "application/json") });
    }
}
