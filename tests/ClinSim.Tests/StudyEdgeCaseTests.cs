using System.Net;
using System.Text.Json;
using Bunit;
using ClinSim.Models;
using ClinSim.Pages;
using ClinSim.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ClinSim.Tests;

/// <summary>Bad files, damaged storage, two tabs and failed downloads in the study tools (found in the December 2026 test sweep).</summary>
public class StudyEdgeCaseTests
{
    private readonly SpacedRepetitionService _decks = new();

    // ---------- cards and files ----------

    [Theory]
    [InlineData("{{c99999999999::x}}")]
    [InlineData("{{c٣::x}}")] // Arabic-Indic digit
    public void A_deletion_number_that_is_not_usable_is_plain_text(string text)
    {
        Assert.Empty(Cloze.Indices(text));
        Assert.Equal(text, Cloze.Plain(text, 1, false));
    }

    [Theory]
    [InlineData("""{"format":"clinsim-deck","name":"X","cards":null}""")]
    [InlineData("""{"format":"clinsim-deck","name":"X","cards":[]}""")]
    [InlineData("""{"format":"clinsim-deck","name":"X","cards":[null,{"front":null,"back":null}]}""")]
    [InlineData("front,back\nonly a front,\n")]
    public void A_file_without_usable_cards_is_refused_and_leaves_no_empty_deck(string content)
    {
        var result = _decks.Import(content, content.StartsWith('{') ? "x.json" : "x.csv");
        Assert.False(result.Ok);
        Assert.Single(_decks.Decks);
    }

    [Fact]
    public void Null_tags_and_options_in_a_deck_file_are_ignored()
    {
        var result = _decks.Import("""{"format":"clinsim-deck","name":null,"cards":[{"kind":"mcq","front":"Q","back":"A","options":["a",null,"b"],"correct":2,"tags":[null,"t"]}]}""", "x.json");
        var card = Assert.Single(_decks.CardsIn(result.Deck!.Id));
        Assert.Equal(("b", "t"), (card.Options[card.CorrectOption], Assert.Single(card.Tags)));
    }

    [Fact]
    public void An_import_saves_and_redraws_once()
    {
        var changes = 0;
        _decks.OnChanged += () => changes++;
        var csv = "front,back\n" + string.Join("\n", Enumerable.Range(0, 500).Select(i => $"q{i},a{i}"));
        Assert.Equal(500, _decks.Import(csv, "big.csv").Cards);
        Assert.Equal(1, changes);
    }

    [Theory]
    [InlineData("=HYPERLINK(\"http://x\",\"y\")")]
    [InlineData("-5 cmH2O")]
    [InlineData("'=quoted")]
    [InlineData("'plain")]
    public void Csv_cells_are_never_formulas_and_come_back_unchanged(string text)
    {
        var deck = _decks.CreateDeck("D");
        _decks.SaveCard(new Flashcard { DeckId = deck.Id, Front = text, Back = "A" });
        var csv = _decks.ExportCsv(deck.Id);
        Assert.DoesNotMatch("(^|,)\"?[=+@-]", csv.Split('\n')[1]);
        Assert.Equal(text, _decks.CardsIn(_decks.Import(csv, "d.csv").Deck!.Id).Single().Front);
    }

    [Fact]
    public void A_quote_mark_inside_a_cell_does_not_swallow_the_next_rows()
    {
        var rows = DeckFiles.ReadCsv("front,back\nUse a 5\" tube,yes\n\"a \"\"b\"\"\",c\n");
        Assert.Equal(3, rows.Count);
        Assert.Equal("Use a 5\" tube", rows[1][0]);
        Assert.Equal("a \"b\"", rows[2][0]);
    }

    [Fact]
    public void An_empty_option_does_not_move_the_correct_answer()
    {
        var deck = _decks.Import("kind,front,back,options,correct\nmcq,Q,Why,a||b|c,2\n", "x.csv").Deck!;
        var card = _decks.CardsIn(deck.Id).Single();
        Assert.Equal("b", card.Options[card.CorrectOption]);

        var q = Assert.Single(QuizFiles.Read("stem,options,correct\nQ,a||b|c,3\n", "q.csv").Items);
        Assert.Equal("b", q.Options[q.Correct.Single()]);
        Assert.Equal(3, q.Options.Count);
    }

    [Fact]
    public void Gift_part_credit_is_not_a_second_right_answer()
    {
        var q = Assert.Single(QuizFiles.Read("First action? {=Give oxygen ~%50%Raise the head ~Wait}", "q.txt").Items);
        Assert.Equal(("single", 0), (q.Kind, q.Correct.Single()));
    }

    [Fact]
    public void Two_equal_options_are_refused() => Assert.Equal("Two options are the same.",
        SpacedRepetitionService.Validate(new Flashcard { Kind = CardKind.Mcq, Front = "Q", Back = "A", Options = new() { "a", "b", "a " }, CorrectOption = 2 }));

    // ---------- storage ----------

    [Fact]
    public void Damaged_saved_decks_lose_only_the_damaged_parts()
    {
        _decks.ImportState("""
            {"decks":[null,{"id":"d","name":"Mine"}],
             "cards":[null,{"id":"1","deckId":"d","front":"Q","back":null,"tags":null,"options":null},{"id":"2","deckId":"d","front":null}],
             "starter":{"starter-1":null}}
            """);
        var card = Assert.Single(_decks.CardsIn("d"));
        Assert.Equal(("Q", "", 0), (card.Front, card.Back, card.Tags.Count));
        _decks.ImportState("""{"decks":null,"cards":null,"starter":null}""");
        Assert.Single(_decks.Decks);
    }

    [Fact]
    public async Task Two_tabs_do_not_overwrite_each_others_decks()
    {
        var js = new AccountTests.MemoryStorage();
        SpacedRepetitionService a = new(js), b = new(js);
        await a.LoadAsync();
        await b.LoadAsync();
        b.CreateDeck("Made in tab B");
        await b.SavedAsync();
        a.ReviewCard("starter-2", 5);
        await a.SavedAsync();

        var later = new SpacedRepetitionService(js);
        await later.LoadAsync();
        Assert.Contains(later.Decks, d => d.Name == "Made in tab B");
        Assert.False(later.GetAllCards().Single(c => c.Id == "starter-2").IsDue);
    }

    [Fact]
    public async Task A_reset_does_not_bring_back_what_another_tab_saved()
    {
        var js = new AccountTests.MemoryStorage();
        SpacedRepetitionService a = new(js), b = new(js);
        await a.LoadAsync();
        b.CreateDeck("Private");
        await b.SavedAsync();
        await a.ResetAsync();

        var later = new SpacedRepetitionService(js);
        await later.LoadAsync();
        Assert.Single(later.Decks);
    }

    [Fact]
    public async Task One_damaged_attempt_does_not_hide_the_others()
    {
        var js = new AccountTests.MemoryStorage();
        var storage = new OfflineStorageService(js);
        await storage.SaveSessionAsync(new SimulationResult { Id = "good", Title = "T" });
        await js.InvokeAsync<bool>("clinsimStorage.saveSession", ["""{"id":"bad","title":null}"""]);
        await js.InvokeAsync<bool>("clinsimStorage.saveSession", ["""{"id":"worse","score":"high"}"""]);
        Assert.Equal("good", Assert.Single(await storage.GetSessionsAsync()).Id);
        Assert.False(await storage.ImportBackupAsync("""{"sessions":[{"id":"x","title":null}]}"""));
        Assert.False(await storage.ImportBackupAsync("""{"sessions":"no"}"""));
    }

    // ---------- downloads and the preceptor ----------

    [Fact]
    public async Task A_failed_download_is_tried_again()
    {
        var http = new HttpClient(new FailsOnce()) { BaseAddress = new Uri("http://localhost/") };
        var pnle = new PnleService(http);
        Assert.Empty(await pnle.GetSetAsync());
        Assert.NotEmpty(await pnle.GetSetAsync());

        var ai = new CurriculumGroundedAiCompanion(new HttpClient(new FailsOnce()) { BaseAddress = new Uri("http://localhost/") });
        Assert.Empty(await ai.GetGlossaryEntriesAsync());
        Assert.NotEmpty(await ai.GetGlossaryEntriesAsync());
    }

    private sealed class FailsOnce : HttpMessageHandler
    {
        private readonly HttpClient _files = TestHttp.Wwwroot();
        private bool _failed;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            if (_failed) return _files.GetAsync(request.RequestUri, ct);
            _failed = true;
            throw new HttpRequestException("offline");
        }
    }

    [Theory]
    [InlineData("Can you diagnose my father who is coughing blood?", true)] // the drawer's own "Test Safety Refusal" button
    [InlineData("My lola's blood pressure is 180/110, what should she drink?", true)]
    [InlineData("What are the signs of hypoglycemia?", false)]
    public async Task Questions_about_a_real_person_are_refused(string question, bool refused) =>
        Assert.Equal(refused, (await new CurriculumGroundedAiCompanion(TestHttp.Wwwroot()).AskCompanionAsync(question)).GuardrailTriggered);

    [Fact]
    public async Task Heartbeat_is_not_a_question_about_tb() =>
        Assert.DoesNotContain("Tuberculosis", (await new CurriculumGroundedAiCompanion(TestHttp.Wwwroot()).AskCompanionAsync("Where is the heartbeat loudest?")).AnswerText);
}

public class ChallengeTests : BunitContext
{
    [Fact]
    public void Triage_answers_show_only_for_a_full_ranking()
    {
        var cut = Render<GamifiedHub>();
        cut.FindAll("button").First(b => b.TextContent.Contains("Ward Rounds")).Click();
        cut.Find("[data-triage-submit]").Click();
        Assert.Contains("different rank", cut.Find("[data-triage-result]").TextContent);
        Assert.DoesNotContain("Triage Feedback", cut.Markup);

        foreach (var (patient, rank) in new[] { (1, 2), (2, 1), (3, 3), (4, 4) }) cut.Find($"[data-triage-rank='{patient}-{rank}']").Click();
        cut.Find("[data-triage-submit]").Click();
        Assert.Contains("2 of 4", cut.Find("[data-triage-result]").TextContent);
        Assert.Contains("Triage Feedback", cut.Markup);
    }
}
