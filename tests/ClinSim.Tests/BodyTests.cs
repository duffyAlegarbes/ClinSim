using System.Text.Json;
using Bunit;
using ClinSim.Components;
using ClinSim.Models;
using ClinSim.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ClinSim.Tests;

/// <summary>Batch 2, Phase 20: the whole body (systems, catalogue, search, case links).</summary>
public class BodyTests : BunitContext
{
    private BodyService body => Services.GetRequiredService<BodyService>();

    public BodyTests()
    {
        Services.AddSingleton(TestHttp.Wwwroot());
        Services.AddSingleton<ScenarioProvider>();
        Services.AddSingleton<SpacedRepetitionService>();
        Services.AddSingleton<BodyService>();
        Services.AddSingleton<AnatomyCatalogService>();
        Services.AddSingleton<AnatomyStageService>();
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    [Fact]
    public async Task Every_system_file_exists_with_its_stated_size()
    {
        var config = await body.GetConfigAsync();
        Assert.Equal(7, config.Systems.Count);
        foreach (var s in config.Systems)
        {
            var file = Path.Combine(TestPaths.Wwwroot, s.Url);
            Assert.True(File.Exists(file), $"Model not installed: {s.Url}; run tools/build-body.mjs");
            var mb = new FileInfo(file).Length / 1024.0 / 1024.0;
            Assert.True(Math.Abs(mb - s.SizeMb) < 0.1, $"{s.Id}: body.json says {s.SizeMb} MB, file is {mb:0.00} MB");
        }
    }

    [Fact]
    public async Task Body_stage_loads_the_default_systems_in_a_fixed_frame()
    {
        var config = await body.GetConfigAsync();
        var stage = await Services.GetRequiredService<AnatomyStageService>().GetStageAsync("body");
        Assert.NotNull(stage);
        Assert.Equal("body", stage!.Mode);
        Assert.NotNull(stage.Bounds);
        var defaults = config.Systems.Where(s => s.DefaultOn).ToList();
        Assert.NotEmpty(defaults);
        Assert.Equal(defaults.Select(s => (s.Id, s.Url)), stage.Models.Select(m => (m.Role, m.Url)));
    }

    [Fact]
    public async Task Catalogue_covers_every_system_and_names_are_unique_within_a_system()
    {
        var config = await body.GetConfigAsync();
        var catalog = await body.GetCatalogAsync();
        Assert.True(catalog.Count > 2500, $"{catalog.Count} structures");
        foreach (var s in config.Systems) Assert.Contains(catalog, c => c.System == s.Id);
        Assert.Empty(catalog.GroupBy(c => (c.System, c.Name)).Where(g => g.Count() > 1).Select(g => g.Key));
    }

    [Fact]
    public async Task Every_case_organ_links_to_real_structures_and_regions()
    {
        var config = await body.GetConfigAsync();
        var catalog = await body.GetCatalogAsync();
        var scenarios = await Services.GetRequiredService<ScenarioProvider>().GetScenariosAsync();
        foreach (var organSystem in scenarios.Select(s => s.PrimaryOrganSystem).Distinct())
            Assert.True(config.Organs.Any(o => o.Id == organSystem), $"body.json has no organ for cases with primaryOrganSystem \"{organSystem}\"");
        foreach (var o in config.Organs)
        {
            Assert.Contains(config.Regions, r => r.Id == o.Region);
            Assert.All(o.Systems, s => Assert.Contains(config.Systems, x => x.Id == s));
            foreach (var name in o.Structures)
                Assert.True(catalog.Any(c => c.Name == name && o.Systems.Contains(c.System)), $"{o.Id}: no structure \"{name}\" in {string.Join("/", o.Systems)}");
            Assert.True(o.Structures.Count > 0 || o.MatchRegion, $"{o.Id} relates to no structure");
        }
    }

    [Theory]
    [InlineData("Femur.l", "Femur (left)")]
    [InlineData("Urinary bladder", "Urinary bladder")]
    [InlineData(" Posterior transverse collateral sulcus.r", "Posterior transverse collateral sulcus (right)")]
    [InlineData("Anterior occipital sulcus*.l", "Anterior occipital sulcus (left)")]
    [InlineData("Central canal'", "Central canal")]
    [InlineData("(Ulnar recurrent artery).r", "Ulnar recurrent artery (right)")]
    [InlineData("?x.l", "Unlabelled blood vessel (left)")]
    [InlineData("????????", "Unlabelled blood vessel")]
    [InlineData("Lat_Fis-post.r", "Lateral sulcus, posterior ramus (right)")]
    [InlineData("Inferior vein of left ventricle (//Posterior '')", "Inferior vein of left ventricle")]
    [InlineData("Posterior lateral nasal branches of sphenopalatine artery..l", "Posterior lateral nasal branches of sphenopalatine artery (left)")]
    [InlineData("Abducens nerve (VI).l", "Abducens nerve (VI) (left)")]
    [InlineData("Cingulate gyrus (Posteroventral part*)", "Cingulate gyrus (Posteroventral part)")]
    public void Labels_are_readable(string name, string label) => Assert.Equal(label, BodyLabels.Pretty(name));

    [Fact]
    public async Task No_part_label_looks_broken()
    {
        var bad = (await body.GetCatalogAsync()).Select(c => BodyLabels.Pretty(c.Name))
            .Where(l => l.Contains('?') || l.Contains("//") || l.StartsWith('(') || l.EndsWith('.') || l.Contains('_') || l.Contains('*'))
            .Distinct().ToList();
        Assert.True(bad.Count == 0, string.Join(", ", bad));
    }

    [Fact]
    public void The_3D_viewer_uses_the_same_display_names()
    {
        var js = File.ReadAllText(Path.Combine(TestPaths.Wwwroot, "js", "viewer", "interaction.js"));
        var block = js[js.IndexOf("DISPLAY_NAMES = {")..];
        block = block[..block.IndexOf("};")];
        var pairs = System.Text.RegularExpressions.Regex.Matches(block, @"'([^']*)':\s*'([^']*)'")
            .ToDictionary(m => m.Groups[1].Value, m => m.Groups[2].Value);
        Assert.Equal(BodyLabels.DisplayNames.OrderBy(p => p.Key), pairs.OrderBy(p => p.Key));
    }

    [Theory]
    [InlineData("fem", "Femur (left)")]
    [InlineData("FEM", "Femur (left)")]
    [InlineData("kid", "Kidney (left)")]
    [InlineData("liv", "Liver")]
    [InlineData("sto", "Stomach")]
    [InlineData("lef ven", "Left ventricle")]
    [InlineData("vagus", "Vagus nerve (X) (left)")]
    public async Task Search_puts_the_expected_structure_first(string query, string first)
    {
        var r = await body.SearchAsync(query);
        Assert.Equal(first, r.Items[0].Label);
    }

    [Fact]
    public async Task Search_needs_every_word_and_reports_the_total()
    {
        Assert.Empty((await body.SearchAsync("")).Items);
        Assert.Empty((await body.SearchAsync("zzqx")).Items);
        var r = await body.SearchAsync("nerve");
        Assert.Equal(8, r.Items.Count);
        Assert.True(r.Total > 100);
        Assert.All((await body.SearchAsync("left lung")).Items, s => Assert.Contains("left", s.Label.ToLowerInvariant()));
    }

    /// <summary>Acceptance: every structure a case uses appears in the top 8 after at most three letters of one of its words.</summary>
    [Fact]
    public async Task Case_structures_are_found_in_three_keystrokes()
    {
        var config = await body.GetConfigAsync();
        var catalog = await body.GetCatalogAsync();
        var missed = new List<string>();
        foreach (var name in config.Organs.SelectMany(o => o.Structures))
        {
            var label = BodyLabels.Pretty(name);
            var words = label.ToLowerInvariant().Split(new[] { ' ', '(', ')' }, StringSplitOptions.RemoveEmptyEntries);
            var found = false;
            foreach (var w in words)
            {
                for (var k = 1; k <= Math.Min(3, w.Length) && !found; k++)
                    found = (await body.SearchAsync(w[..k])).Items.Any(s => s.Name == name);
                if (found) break;
            }
            if (!found) missed.Add(label);
        }
        Assert.True(missed.Count == 0, "Not in the top 8 after 3 letters: " + string.Join(", ", missed));
    }

    [Fact]
    public async Task Related_content_follows_the_organ()
    {
        var catalog = await body.GetCatalogAsync();
        var scenarios = await Services.GetRequiredService<ScenarioProvider>().GetScenariosAsync();

        var kidney = catalog.Single(c => c.Name == "Kidney.l" && c.System == "visceral");
        var renal = await body.RelatedAsync(kidney);
        Assert.Equal(new[] { "renal" }, renal.Organs.Select(o => o.Id));
        Assert.Equal(scenarios.Where(s => s.PrimaryOrganSystem == "renal").Select(s => s.Id).OrderBy(x => x), renal.Cases.Select(c => c.Id).OrderBy(x => x));

        var ventricle = catalog.Single(c => c.Name == "Left ventricle" && c.System == "cardiovascular");
        Assert.Equal(scenarios.Count(s => s.PrimaryOrganSystem == "cardiovascular"), (await body.RelatedAsync(ventricle)).Cases.Count);

        // The brain is matched by region: a gyrus in the head relates to the neurological case.
        var gyrus = catalog.First(c => c.System == "nervous" && c.Name.StartsWith("Angular gyrus"));
        Assert.Contains((await body.RelatedAsync(gyrus)).Organs, o => o.Id == "neurological");

        var femur = catalog.Single(c => c.Name == "Femur.l");
        Assert.Same(RelatedContent.Empty, await body.RelatedAsync(femur));
    }

    [Fact]
    public async Task Respiratory_structures_bring_their_flashcards()
    {
        var lobe = (await body.GetCatalogAsync()).Single(c => c.Name == "Middle lobe of right lung");
        var related = await body.RelatedAsync(lobe);
        Assert.Contains(related.Cases, c => c.Id == "respiratory-distress");
        Assert.Contains(related.Cards, c => c.SourceCaseLink == "Acute Respiratory Distress");
    }

    [Fact]
    public void Workspace_lists_systems_and_regions_and_searches_before_the_viewer_is_ready()
    {
        var cut = Render<BodyWorkspace>();
        cut.WaitForAssertion(() => Assert.Equal(7, cut.FindAll("[data-system]").Count), TimeSpan.FromSeconds(5));
        Assert.Equal(7, cut.FindAll("[data-region]").Count);
        // Bones are on by default; the rest are off, with no download size or spinner until they are shown.
        Assert.Equal("true", cut.Find("[data-system=skeletal] button").GetAttribute("aria-pressed"));
        Assert.Equal("false", cut.Find("[data-system=muscular] button").GetAttribute("aria-pressed"));
        Assert.DoesNotContain("MB", cut.Find("[data-system=muscular]").TextContent);
        Assert.Empty(cut.FindAll("[data-system-loading]"));

        cut.Find("[data-body-search]").Input("fem");
        cut.WaitForAssertion(() => Assert.Equal("Femur.l", cut.FindAll("[data-result]")[0].GetAttribute("data-result")));
    }

    [Fact]
    public void Briefing_links_to_the_case_organ_in_the_body()
    {
        var cut = Render<ClinSim.Pages.Briefing>(p => p.Add(b => b.Id, "dengue-warning-signs"));
        cut.WaitForAssertion(() => cut.Find("[data-see-in-body]"), TimeSpan.FromSeconds(5));
        Assert.Equal("anatomy?organ=cardiovascular", cut.Find("[data-see-in-body]").GetAttribute("href"));
    }
}
