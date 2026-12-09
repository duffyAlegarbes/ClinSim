using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using Bunit;
using ClinSim.Components;
using ClinSim.Models;
using ClinSim.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;

namespace ClinSim.Tests;

/// <summary>Phase 16 app-wide polish: Lucide icons only, organ images on every case card, the dashboard hero.</summary>
public class PolishTests : BunitContext
{
    public PolishTests()
    {
        // ScenarioProvider reads data/scenarios/*.json over HTTP; serve them from wwwroot.
        Services.AddSingleton(new HttpClient(new WwwrootHandler()) { BaseAddress = new Uri("http://localhost/") });
        Services.AddSingleton<ScenarioProvider>();
        Services.AddSingleton<ILearnerModel, LearnerModelService>();
    }

    private static string Root => Directory.GetParent(TestPaths.Wwwroot)!.FullName;

    // Pictographic emoji and the check/cross/warning glyphs that were used as icons.
    private static readonly Regex Emoji = new("[\\u2600-\\u27BF\\u2B50\\u2B06\\u2934\\u2935\\u21BA\\u23F0-\\u23FA]|[\\uD83C-\\uD83E][\\uDC00-\\uDFFF]");

    public static TheoryData<string> UiSources()
    {
        var data = new TheoryData<string>();
        foreach (var dir in new[] { "Pages", "Components", "Layout", "Services" })
            foreach (var f in Directory.EnumerateFiles(Path.Combine(Root, dir), "*.*", SearchOption.AllDirectories)
                         .Where(f => f.EndsWith(".razor") || f.EndsWith(".cs")))
                data.Add(Path.GetRelativePath(Root, f));
        return data;
    }

    [Theory]
    [MemberData(nameof(UiSources))]
    public void Ui_code_has_no_emoji_icons(string file)
    {
        var hits = File.ReadAllLines(Path.Combine(Root, file))
            .Select((line, i) => (line, n: i + 1))
            .Where(x => !x.line.TrimStart().StartsWith("//") && Emoji.IsMatch(x.line))
            .Select(x => $"{file}:{x.n}: {x.line.Trim()}")
            .ToList();
        Assert.True(hits.Count == 0, "Use <LucideIcon> instead of emoji:\n" + string.Join("\n", hits));
    }

    [Fact]
    public void Every_case_has_a_credited_organ_image()
    {
        var assets = File.ReadAllText(Path.Combine(TestPaths.Wwwroot, "data", "assets.json"));
        foreach (var file in Directory.EnumerateFiles(Path.Combine(TestPaths.Wwwroot, "data", "scenarios"), "*.json"))
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(file));
            var organ = doc.RootElement.GetProperty("primaryOrganSystem").GetString()!;
            var rel = OrganImage.PathFor(organ);
            Assert.True(File.Exists(Path.Combine(TestPaths.Wwwroot, rel)), $"{Path.GetFileName(file)}: missing {rel}; run tools/render-organ-thumbnails.mjs");
            Assert.Contains($"\"{rel}\"", assets);
        }
    }

    [Fact]
    public void Organ_image_shows_skeleton_then_image_or_missing_note()
    {
        var cut = Render<OrganImage>(p => p.Add(c => c.Stage, "Renal").Add(c => c.Alt, "Kidneys"));
        var img = cut.Find("img");
        Assert.Equal("images/organs/renal.webp", img.GetAttribute("src"));
        Assert.Equal("Kidneys", img.GetAttribute("alt"));
        Assert.Contains("animate-pulse", cut.Markup);

        img.TriggerEvent("onload", EventArgs.Empty);
        Assert.DoesNotContain("animate-pulse", cut.Markup);

        cut.Find("img").TriggerEvent("onerror", new Microsoft.AspNetCore.Components.Web.ErrorEventArgs());
        Assert.Empty(cut.FindAll("img"));
        Assert.Contains("Image not installed: images/organs/renal.webp", cut.Markup);
    }

    [Fact]
    public void Case_library_cards_all_have_images_and_readable_labels()
    {
        var cut = Render<ClinSim.Pages.Scenarios>();
        cut.WaitForAssertion(() => Assert.NotEmpty(cut.FindAll("[data-case-card]")), TimeSpan.FromSeconds(5));

        var cards = cut.FindAll("[data-case-card]");
        Assert.Equal(ScenarioProvider.ScenarioFiles.Length, cards.Count);
        foreach (var card in cards)
            Assert.NotNull(card.QuerySelector("[data-organ-image] img"));

        AssertNoRawEnumText(cut.Markup);
    }

    [Fact]
    public void Case_library_empty_search_offers_to_clear_filters()
    {
        var cut = Render<ClinSim.Pages.Scenarios>();
        cut.WaitForAssertion(() => Assert.NotEmpty(cut.FindAll("[data-case-card]")), TimeSpan.FromSeconds(5));

        cut.Find("input[type=search]").Input("zzzz-no-such-case");
        Assert.Contains("No matching clinical scenarios found", cut.Markup);
        cut.FindAll("button").Single(b => b.TextContent.Contains("Clear filters")).Click();
        Assert.NotEmpty(cut.FindAll("[data-case-card]"));
    }

    [Fact]
    public void Dashboard_leads_with_the_active_case_hero()
    {
        var cut = Render<ClinSim.Pages.Dashboard>();
        cut.WaitForAssertion(() => Assert.Contains("Acute Respiratory Distress", cut.Find("[data-dashboard-hero]").TextContent), TimeSpan.FromSeconds(5));

        var hero = cut.Find("[data-dashboard-hero]");
        Assert.Equal("respiratory", hero.QuerySelector("[data-organ-image]")!.GetAttribute("data-organ-image"));
        Assert.Contains("Maria Santos", hero.TextContent);

        // The hero comes before the coach panel.
        var markup = cut.Markup;
        Assert.True(markup.IndexOf("data-dashboard-hero", StringComparison.Ordinal) < markup.IndexOf("Clinical Diagnostic Coach", StringComparison.Ordinal));
        AssertNoRawEnumText(markup);
    }

    /// <summary>Multi-word enum names (e.g. "ClinicalAssessment") must be shown through ToDisplayName().</summary>
    private static void AssertNoRawEnumText(string markup)
    {
        var text = Regex.Replace(markup, "<[^>]+>", " ");
        foreach (var type in new[] { typeof(ScenarioCategory), typeof(DifficultyLevel), typeof(EquipmentType) })
            foreach (var name in Enum.GetNames(type).Where(n => n.Count(char.IsUpper) > 1))
                Assert.DoesNotContain(name, text);
    }

    private sealed class WwwrootHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var path = Path.Combine(TestPaths.Wwwroot, request.RequestUri!.AbsolutePath.TrimStart('/'));
            var res = File.Exists(path)
                ? new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(File.ReadAllText(path), System.Text.Encoding.UTF8, "application/json") }
                : new HttpResponseMessage(HttpStatusCode.NotFound);
            return Task.FromResult(res);
        }
    }
}
