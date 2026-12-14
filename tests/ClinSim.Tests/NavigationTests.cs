using Bunit;
using ClinSim.Components;
using ClinSim.Layout;
using ClinSim.Pages;
using ClinSim.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace ClinSim.Tests;

/// <summary>Batch 2, Phase 19: four destinations, one clear next step, honest case availability.</summary>
public class NavigationTests : BunitContext
{
    public NavigationTests()
    {
        Services.AddSingleton(TestHttp.Wwwroot());
        Services.AddSingleton<ScenarioProvider>();
        Services.AddSingleton<OfflineStorageService>();
        Services.AddSingleton<SpacedRepetitionService>();
        Services.AddAccounts();
        Services.AddSingleton<ILearnerModel, LearnerModelService>();
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    [Fact]
    public void Header_has_four_destinations_and_no_simulation_link()
    {
        Assert.Equal(new[] { "Home", "Learn", "Practice", "Review" }, MainLayout.NavLinks.Select(l => l.Label));

        var cut = Render<MainLayout>(p => p.Add(l => l.Body, (RenderFragment)(b => b.AddContent(0, "page"))));
        var primary = cut.Find("[data-primary-nav]");
        Assert.Equal(4, primary.QuerySelectorAll("a").Length);
        Assert.DoesNotContain("simulation", primary.InnerHtml);
        Assert.Equal(4, cut.Find("[data-compact-nav]").QuerySelectorAll("a").Length);
    }

    [Fact]
    public void Header_has_no_placeholder_identity_or_unbacked_alignment_claim()
    {
        var cut = Render<MainLayout>(p => p.Add(l => l.Body, (RenderFragment)(b => b.AddContent(0, "page"))));
        Assert.DoesNotContain("J. Doe", cut.Markup);
        Assert.DoesNotContain("CMO", cut.Markup);
        Assert.DoesNotContain("Launch Sim", cut.Markup);
    }

    [Fact]
    public void Profile_menu_holds_progress_and_credits()
    {
        var cut = Render<MainLayout>(p => p.Add(l => l.Body, (RenderFragment)(b => b.AddContent(0, "page"))));
        Assert.Empty(cut.FindAll("[data-profile-menu]"));
        cut.Find("[data-profile-button]").Click();
        var menu = cut.Find("[data-profile-menu]");
        Assert.NotNull(menu.QuerySelector("a[href=progress]"));
        Assert.NotNull(menu.QuerySelector("a[href=credits]"));
    }

    [Fact]
    public void First_visit_shows_the_guide_and_a_start_button_that_opens_the_briefing()
    {
        var cut = Render<Dashboard>();
        cut.WaitForAssertion(() => Assert.NotNull(cut.Find("[data-primary-action]")), TimeSpan.FromSeconds(5));

        Assert.Contains("Start your first case", cut.Find("[data-primary-action]").TextContent);
        Assert.Equal(3, cut.Find("[data-first-run-guide]").QuerySelectorAll("li").Length);

        cut.Find("[data-primary-action]").Click();
        Assert.EndsWith("/briefing/respiratory-distress", Services.GetRequiredService<NavigationManager>().Uri);
    }

    [Fact]
    public void Returning_student_continues_straight_into_the_case()
    {
        JSInterop.Setup<string>("clinsimStorage.getSetting", "lastCase", "").SetResult("respiratory-distress");
        JSInterop.Setup<string>("clinsimStorage.getSetting", "onboarded", "false").SetResult("true");
        var cut = Render<Dashboard>();
        cut.WaitForAssertion(() => Assert.Contains("Continue this case", cut.Find("[data-primary-action]").TextContent), TimeSpan.FromSeconds(5));
        Assert.Empty(cut.FindAll("[data-first-run-guide]"));

        cut.Find("[data-primary-action]").Click();
        Assert.EndsWith("/simulation/respiratory-distress", Services.GetRequiredService<NavigationManager>().Uri);
    }

    [Fact]
    public void Dismissing_the_guide_saves_the_setting()
    {
        var save = JSInterop.Setup<bool>("clinsimStorage.saveSetting", "onboarded", "true").SetResult(true);
        var cut = Render<Dashboard>();
        cut.WaitForAssertion(() => cut.Find("[data-dismiss-guide]"), TimeSpan.FromSeconds(5));
        cut.Find("[data-dismiss-guide]").Click();
        Assert.Empty(cut.FindAll("[data-first-run-guide]"));
        Assert.Single(save.Invocations);
    }

    [Theory]
    [InlineData("respiratory-distress", true)]
    [InlineData("dengue-warning-signs", true)] // Phase 21: every case has a v2 case file
    public void Briefing_starts_cases_with_a_built_simulation(string id, bool playable)
    {
        var cut = Render<Briefing>(p => p.Add(b => b.Id, id));
        cut.WaitForAssertion(() => cut.Find("[data-start-case]"), TimeSpan.FromSeconds(5));
        var start = cut.Find("[data-start-case]");

        Assert.Equal(!playable, start.HasAttribute("disabled"));
        Assert.Equal(!playable, cut.FindAll("[data-briefing-only]").Count == 1);
        if (playable)
        {
            start.Click();
            Assert.EndsWith($"/simulation/{id}", Services.GetRequiredService<NavigationManager>().Uri);
        }
    }

    [Fact]
    public void Practice_cards_say_which_cases_can_be_run()
    {
        var cut = Render<Scenarios>();
        cut.WaitForAssertion(() => Assert.NotEmpty(cut.FindAll("[data-case-card]")), TimeSpan.FromSeconds(5));
        foreach (var card in cut.FindAll("[data-case-card]"))
        {
            var id = card.GetAttribute("data-case-card");
            Assert.Equal(ScenarioProvider.IsPlayable(id), card.QuerySelector("[data-playable]") != null);
            Assert.Equal(!ScenarioProvider.IsPlayable(id), card.QuerySelector("[data-briefing-only]") != null);
        }
    }

    [Fact]
    public void Review_tabs_link_the_three_review_pages_under_review()
    {
        var cut = Render<ReviewTabs>();
        var hrefs = cut.FindAll("a").Select(a => a.GetAttribute("href")).ToArray();
        Assert.Equal(new[] { "review", "review/pnle", "review/challenges" }, hrefs);
    }
}
