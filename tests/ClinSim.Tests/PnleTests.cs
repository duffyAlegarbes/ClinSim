using Bunit;
using ClinSim.Models;
using ClinSim.Pages;
using ClinSim.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ClinSim.Tests;

/// <summary>PNLE practice bank (wwwroot/data/pnle/questions.json) and the practice page.</summary>
public class PnleBankTests
{
    private static Task<PnleBank> Bank() => new PnleService(TestHttp.Wwwroot()).GetBankAsync();

    [Fact]
    public async Task The_bank_is_draft_and_every_question_is_well_formed()
    {
        var bank = await Bank();
        Assert.Equal("draft", bank.ReviewStatus);
        Assert.Contains("TODO(faculty)", bank.ReviewNotes);
        Assert.True(bank.Questions.Count >= 50, $"{bank.Questions.Count} questions");
        Assert.Equal(bank.Questions.Count, bank.Questions.Select(q => q.Id).Distinct().Count());
        Assert.All(bank.Questions, q =>
        {
            Assert.Equal(5, q.Options.Count);
            Assert.InRange(q.CorrectOptionIndex, 0, 4);
            Assert.NotNull(PnleArea.Short(q.Area));
            Assert.False(string.IsNullOrWhiteSpace(q.ScenarioText));
            Assert.False(string.IsNullOrWhiteSpace(q.Rationale));
            Assert.False(string.IsNullOrWhiteSpace(q.Competency));
            Assert.All(q.Options, o => Assert.DoesNotMatch(@"^[A-E]\.\s", o)); // letters are added by the page
        });
    }

    [Fact]
    public async Task Every_PNLE_area_has_questions()
    {
        var bank = await Bank();
        Assert.All(PnleArea.All, a => Assert.True(bank.Questions.Count(q => q.Area == a.Id) >= 8, a.Id));
    }

    [Fact]
    public async Task The_COPD_oxygen_question_is_flagged_and_unchanged()
    {
        // CLAUDE.md: clinical values are not changed before review; the conflict is flagged instead.
        var q = (await Bank()).Questions.Single(q => q.Id == "pnle-01");
        Assert.Equal(2, q.CorrectOptionIndex);
        Assert.Contains("TODO(faculty)", q.ReviewNotes);
        Assert.Contains("88-92%", q.ReviewNotes);
    }

    [Fact]
    public async Task A_practice_set_is_capped_and_can_be_limited_to_one_area()
    {
        var pnle = new PnleService(TestHttp.Wwwroot());
        var set = await pnle.GetSetAsync();
        Assert.Equal(PnleService.SetSize, set.Count);
        Assert.Equal(set.Count, set.Select(q => q.Id).Distinct().Count());
        var np2 = await pnle.GetSetAsync("NP2");
        Assert.NotEmpty(np2);
        Assert.All(np2, q => Assert.Equal("NP2", q.Area));
    }
}

public class PnlePageTests : BunitContext
{
    public PnlePageTests()
    {
        Services.AddSingleton(TestHttp.Wwwroot());
        Services.AddSingleton<PnleService>();
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    [Fact]
    public void The_page_shows_a_draft_set_with_lettered_options_and_area_filters()
    {
        var cut = Render<PnlePractice>();
        cut.WaitForAssertion(() => Assert.Equal(5, cut.FindAll("[data-pnle-option]").Count));
        Assert.StartsWith("A. ", cut.Find("[data-pnle-option='0']").TextContent.Trim());
        Assert.Contains("Question 1 of 20", cut.Markup);
        Assert.Equal("draft", cut.Find("[data-review]").GetAttribute("data-review"));
        Assert.Equal(6, cut.FindAll("[data-pnle-area]").Count);

        cut.Find("[data-pnle-area='NP5']").Click();
        cut.WaitForAssertion(() => Assert.Contains("NP V", cut.Markup.Split("Area:")[1][..200]));
        Assert.Equal("true", cut.Find("[data-pnle-area='NP5']").GetAttribute("aria-pressed"));
    }
}
