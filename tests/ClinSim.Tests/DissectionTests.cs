using System.Net;
using System.Text;
using Bunit;
using ClinSim.Components;
using ClinSim.Models;
using ClinSim.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;

namespace ClinSim.Tests;

public class StructureTreeTests : BunitContext
{
    public StructureTreeTests() => JSInterop.Mode = JSRuntimeMode.Loose;

    private static List<PartNode> Tree() => new()
    {
        new PartNode
        {
            Id = "m1", Label = "Heart", IsModel = true, Children =
            {
                new PartNode { Id = "p1", Label = "Left ventricle", Structure = "left-ventricle" },
                new PartNode
                {
                    Id = "p2", Label = "Great vessels", Children =
                    {
                        new PartNode { Id = "p3", Label = "Aorta", Structure = "aorta" },
                        new PartNode { Id = "p4", Label = "Pulmonary trunk" },
                    },
                },
            },
        },
    };

    private static string[] VisibleLabels(IRenderedComponent<StructureTree> cut) =>
        cut.FindAll("[role=treeitem]").Select(li => li.GetAttribute("title") ?? li.QuerySelector("span[title]")!.GetAttribute("title")!).ToArray();

    [Fact]
    public void Renders_an_aria_tree_with_models_expanded()
    {
        var cut = Render<StructureTree>(p => p.Add(c => c.Nodes, Tree()));

        Assert.NotNull(cut.Find("[role=tree]"));
        Assert.Equal(new[] { "Heart", "Left ventricle", "Great vessels" }, VisibleLabels(cut));
        var items = cut.FindAll("[role=treeitem]");
        Assert.Equal("1", items[0].GetAttribute("aria-level"));
        Assert.Equal("true", items[0].GetAttribute("aria-expanded"));
        Assert.Equal("2", items[1].GetAttribute("aria-level"));
        Assert.Null(items[1].GetAttribute("aria-expanded"));
        Assert.Equal("false", items[2].GetAttribute("aria-expanded"));
        // Roving tabindex: exactly one row is tabbable.
        Assert.Single(items, li => li.GetAttribute("tabindex") == "0");
    }

    [Fact]
    public void Arrow_keys_move_focus_and_expand()
    {
        var cut = Render<StructureTree>(p => p.Add(c => c.Nodes, Tree()));

        cut.FindAll("[role=treeitem]")[0].KeyDown(new KeyboardEventArgs { Key = "ArrowDown" });
        cut.FindAll("[role=treeitem]")[1].KeyDown(new KeyboardEventArgs { Key = "ArrowDown" });
        var items = cut.FindAll("[role=treeitem]");
        Assert.Equal("0", items[2].GetAttribute("tabindex"));

        items[2].KeyDown(new KeyboardEventArgs { Key = "ArrowRight" }); // expand "Great vessels"
        Assert.Equal(new[] { "Heart", "Left ventricle", "Great vessels", "Aorta", "Pulmonary trunk" }, VisibleLabels(cut));

        cut.FindAll("[role=treeitem]")[2].KeyDown(new KeyboardEventArgs { Key = "ArrowLeft" }); // collapse
        Assert.Equal(3, cut.FindAll("[role=treeitem]").Count);

        cut.FindAll("[role=treeitem]")[2].KeyDown(new KeyboardEventArgs { Key = "Home" });
        Assert.Equal("0", cut.FindAll("[role=treeitem]")[0].GetAttribute("tabindex"));
    }

    [Fact]
    public void Enter_selects_and_H_toggles_visibility()
    {
        PartNode? selected = null, toggled = null;
        var cut = Render<StructureTree>(p => p
            .Add(c => c.Nodes, Tree())
            .Add(c => c.OnSelect, n => selected = n)
            .Add(c => c.OnToggleVisibility, n => toggled = n));

        cut.FindAll("[role=treeitem]")[1].KeyDown(new KeyboardEventArgs { Key = "Enter" });
        Assert.Equal("p1", selected?.Id);

        cut.FindAll("[role=treeitem]")[1].KeyDown(new KeyboardEventArgs { Key = "h" });
        Assert.Equal("p1", toggled?.Id);
    }

    [Fact]
    public void Search_keeps_matches_and_their_ancestors()
    {
        var cut = Render<StructureTree>(p => p.Add(c => c.Nodes, Tree()));

        cut.Find("input[type=search]").Input("aort");

        Assert.Equal(new[] { "Heart", "Great vessels", "Aorta" }, VisibleLabels(cut));
        Assert.Contains("<mark", cut.Markup);

        cut.Find("input[type=search]").Input("zzz");
        Assert.Contains("No structures match", cut.Markup);
    }

    [Fact]
    public void A_3D_selection_expands_its_ancestors_and_marks_the_row()
    {
        var cut = Render<StructureTree>(p => p.Add(c => c.Nodes, Tree()));

        cut.Render(p => p.Add(c => c.SelectedId, "p4"));

        var row = cut.FindAll("[role=treeitem]").Single(li => li.GetAttribute("aria-selected") == "true");
        Assert.Contains("Pulmonary trunk", row.TextContent);
        Assert.Equal("0", row.GetAttribute("tabindex"));
    }

    [Fact]
    public void Hidden_parts_show_a_show_button()
    {
        var cut = Render<StructureTree>(p => p
            .Add(c => c.Nodes, Tree())
            .Add(c => c.HiddenIds, new HashSet<string> { "p1" })
            .Add(c => c.OnToggleVisibility, _ => { }));

        Assert.NotNull(cut.Find("button[aria-label='Show Left ventricle']"));
        Assert.NotNull(cut.Find("button[aria-label='Hide Great vessels']"));
    }
}

public class DissectionWorkspaceTests : BunitContext
{
    private sealed class RouteHandler(Dictionary<string, string> routes) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var path = request.RequestUri!.AbsolutePath.TrimStart('/');
            return Task.FromResult(routes.TryGetValue(path, out var json)
                ? new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json, Encoding.UTF8, "application/json") }
                : new HttpResponseMessage(HttpStatusCode.NotFound));
        }
    }

    private const string Stages = """{"stages":[{"id":"thorax","label":"Thorax","models":[{"url":"m.glb","role":"heart","label":"Heart"}],"structures":{"aorta":["Aorta"]},"hotspots":[{"structure":"aorta","label":"Aorta"}]}]}""";
    private const string Manifest = """[{"id":"aorta","name":"Aorta","taName":"Aorta","filipinoName":"Aorta","system":"Cardiovascular","layer":"vessels","provenance":"Z-Anatomy mesh","description":"Main artery.","function":"Carries blood.","clinicalNotes":"Check pulses."}]""";

    private BunitJSModuleInterop SetUp()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        var http = new HttpClient(new RouteHandler(new()
        {
            [AnatomyStageService.StagesPath] = Stages,
            ["data/anatomy/manifest.json"] = Manifest,
        })) { BaseAddress = new Uri("http://localhost/") };
        Services.AddSingleton(new AnatomyStageService(http));
        Services.AddSingleton(new AnatomyCatalogService(http));
        var module = JSInterop.SetupModule("./js/anatomyViewer.js");
        module.Mode = JSRuntimeMode.Loose;
        var viewer = module.SetupModule(i => i.Identifier == "createViewer");
        viewer.Mode = JSRuntimeMode.Loose;
        viewer.Setup<List<PartNode>>("getPartTree").SetResult(new List<PartNode>
        {
            new() { Id = "p1", Label = "Aorta", Structure = "aorta" },
            new() { Id = "p2", Label = "Pericardium" },
        });
        viewer.Setup<string[]>("getHiddenParts").SetResult(new[] { "p2" });
        return viewer;
    }

    private static async Task MakeReady(IRenderedComponent<DissectionWorkspace> cut)
    {
        var vp = cut.FindComponent<AnatomyViewport>();
        await cut.InvokeAsync(() => vp.Instance.OnViewerStatus("ready", ""));
    }

    [Fact]
    public async Task The_tree_still_fills_when_the_context_was_lost_while_loading()
    {
        SetUp();
        var cut = Render<DissectionWorkspace>(p => p.Add(c => c.StageId, "thorax"));
        var vp = cut.FindComponent<AnatomyViewport>();
        await cut.InvokeAsync(() => vp.Instance.OnViewerStatus("contextlost", ""));
        await cut.InvokeAsync(() => vp.Instance.OnViewerStatus("ready", ""));

        cut.WaitForAssertion(() => Assert.Equal(2, cut.FindAll("[role=treeitem]").Count));
    }

    [Fact]
    public async Task A_failed_model_can_be_tried_again()
    {
        var viewer = SetUp();
        var cut = Render<DissectionWorkspace>(p => p.Add(c => c.StageId, "thorax"));
        var vp = cut.FindComponent<AnatomyViewport>();
        await cut.InvokeAsync(() => vp.Instance.OnViewerStatus("missing", "Model not installed: m.glb"));
        Assert.DoesNotContain("Loading structures", cut.Markup);

        cut.Find("[data-retry-3d]").Click();

        cut.WaitForAssertion(() => Assert.Equal(2, viewer.Invocations["loadStage"].Count));
        Assert.Empty(cut.FindAll("[data-retry-3d]"));
    }

    [Fact]
    public async Task Reset_camera_leaves_the_dissection_alone()
    {
        var viewer = SetUp();
        var cut = Render<DissectionWorkspace>(p => p.Add(c => c.StageId, "thorax"));
        await MakeReady(cut);

        cut.FindAll("button").First(b => b.TextContent.Contains("Reset camera")).Click();

        Assert.Single(viewer.Invocations["resetCamera"]);
        Assert.Empty(viewer.Invocations["resetView"]);
    }

    [Fact]
    public async Task A_failed_download_is_tried_again_next_time()
    {
        var routes = new Dictionary<string, string>();
        var http = new HttpClient(new RouteHandler(routes)) { BaseAddress = new Uri("http://localhost/") };
        var stages = new AnatomyStageService(http);
        var catalog = new AnatomyCatalogService(http);
        Assert.Null(await stages.GetStageAsync("thorax"));
        Assert.Empty(await catalog.GetBuiltInAsync());

        routes[AnatomyStageService.StagesPath] = Stages;
        routes["data/anatomy/manifest.json"] = Manifest;

        Assert.NotNull(await stages.GetStageAsync("thorax"));
        Assert.Single(await catalog.GetBuiltInAsync());
    }

    [Fact]
    public async Task Tree_selection_drives_the_viewer_and_shows_the_study_card()
    {
        var viewer = SetUp();
        var cut = Render<DissectionWorkspace>(p => p.Add(c => c.StageId, "thorax"));
        await MakeReady(cut);

        cut.WaitForAssertion(() => Assert.Equal(2, cut.FindAll("[role=treeitem]").Count));
        cut.FindAll("[role=treeitem]")[0].Click();

        Assert.Equal("p1", viewer.Invocations["selectPart"].Single().Arguments[0]);
        Assert.NotNull(cut.Find("[data-part-card=structure]"));
        Assert.Contains("Check pulses.", cut.Markup);

        cut.FindAll("button").First(b => b.TextContent.Contains("Isolate")).Click();
        Assert.Equal("p1", viewer.Invocations["isolatePart"].Single().Arguments[0]);
    }

    [Fact]
    public async Task Unmapped_parts_get_a_generic_card_and_hiding_refreshes_the_tree()
    {
        var viewer = SetUp();
        var cut = Render<DissectionWorkspace>(p => p.Add(c => c.StageId, "thorax"));
        await MakeReady(cut);

        await cut.InvokeAsync(() => cut.FindComponent<AnatomyViewport>().Instance.OnPartSelectedFrom3D("p2", "Pericardium", null));
        Assert.NotNull(cut.Find("[data-part-card=generic]"));
        Assert.Contains("not written yet", cut.Markup);

        cut.FindAll("button").First(b => b.TextContent.Trim() == "Hide").Click();
        Assert.Equal("p2", viewer.Invocations["hidePart"].Single().Arguments[0]);
        cut.WaitForAssertion(() => Assert.NotNull(cut.Find("button[aria-label='Show Pericardium']")));
    }

    [Fact]
    public async Task Cut_plane_sends_axis_and_position()
    {
        var viewer = SetUp();
        var cut = Render<DissectionWorkspace>(p => p.Add(c => c.StageId, "thorax"));
        await MakeReady(cut);

        cut.FindAll("button").First(b => b.TextContent.Trim() == "Off").Click();
        cut.Find("button[role=radio][aria-checked=false]").Click(); // coronal
        cut.Find("input[type=range][min='-1']").Input("0.5");

        var last = viewer.Invocations["setClip"].Last().Arguments;
        Assert.Equal(true, last[0]);
        Assert.Equal("coronal", last[1]);
        Assert.Equal(0.5, (double)last[2]!);
    }
}
