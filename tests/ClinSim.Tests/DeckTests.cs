using Bunit;
using ClinSim.Components;
using ClinSim.Models;
using ClinSim.Pages;
using ClinSim.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace ClinSim.Tests;

/// <summary>Phase 22 deck logic: decks, card kinds, cloze, schedules across decks, export and import, saving.</summary>
public class DeckServiceTests
{
    private readonly SpacedRepetitionService _decks = new();

    private Flashcard Basic(string deckId, string front = "Q", string back = "A") =>
        new() { DeckId = deckId, Kind = CardKind.Basic, Front = front, Back = back };

    [Fact]
    public void The_starter_deck_is_built_in_and_read_only()
    {
        var starter = Assert.Single(_decks.Decks);
        Assert.True(starter.ReadOnly);
        Assert.Equal(40, _decks.CardsIn(starter.Id).Count);
        Assert.False(_decks.RenameDeck(starter.Id, "Mine"));
        Assert.False(_decks.DeleteDeck(starter.Id));
        Assert.False(_decks.DeleteCard("starter-1"));
        Assert.Throws<InvalidOperationException>(() => _decks.SaveCard(Basic(starter.Id)));
        var edit = _decks.GetAllCards().First(c => c.Id == "starter-1").CloneContent(starter.Id);
        edit.Id = "starter-1";
        Assert.Throws<InvalidOperationException>(() => _decks.SaveCard(edit));
    }

    [Fact]
    public void Students_create_rename_and_delete_decks()
    {
        var deck = _decks.CreateDeck("Maternal");
        Assert.Equal("maternal (2)", _decks.CreateDeck("maternal").Name); // names stay unique
        Assert.True(_decks.RenameDeck(deck.Id, "Maternal and child"));
        Assert.Equal("Maternal and child", _decks.GetDeck(deck.Id)!.Name);

        _decks.SaveCard(Basic(deck.Id));
        Assert.True(_decks.DeleteDeck(deck.Id));
        Assert.Null(_decks.GetDeck(deck.Id));
        Assert.DoesNotContain(_decks.GetAllCards(), c => c.DeckId == deck.Id);
    }

    [Theory]
    [InlineData(CardKind.Basic, "Q", "", "Write the back of the card.")]
    [InlineData(CardKind.Basic, "", "A", "Write the front of the card.")]
    [InlineData(CardKind.Cloze, "No deletions here", "", "Mark at least one deletion, like {{c1::oxytocin}}.")]
    public void Incomplete_cards_are_refused_with_a_reason(string kind, string front, string back, string reason)
    {
        var deck = _decks.CreateDeck("D");
        var card = new Flashcard { DeckId = deck.Id, Kind = kind, Front = front, Back = back };
        Assert.Equal(reason, SpacedRepetitionService.Validate(card));
        Assert.Throws<InvalidOperationException>(() => _decks.SaveCard(card));
    }

    [Fact]
    public void Multiple_choice_needs_two_options_a_correct_one_and_a_rationale()
    {
        var deck = _decks.CreateDeck("D");
        var card = new Flashcard { DeckId = deck.Id, Kind = CardKind.Mcq, Front = "Q", Options = new() { "A", "" }, CorrectOption = 0, Back = "Why" };
        Assert.Equal("Give at least two options.", SpacedRepetitionService.Validate(card));
        card.Options = new() { "A", "", "B" };
        card.CorrectOption = 1;
        Assert.Equal("Choose the correct option.", SpacedRepetitionService.Validate(card));
        card.CorrectOption = 2;
        card.Back = "";
        Assert.Equal("Write the rationale: why the answer is right.", SpacedRepetitionService.Validate(card));
        card.Back = "Because";

        var saved = Assert.Single(_decks.SaveCard(card));
        Assert.Equal(new[] { "A", "B" }, saved.Options); // blanks dropped
        Assert.Equal(1, saved.CorrectOption);            // still points at "B"
    }

    [Fact]
    public void A_cloze_note_makes_one_card_per_deletion_and_editing_keeps_schedules()
    {
        var deck = _decks.CreateDeck("D");
        var cards = _decks.SaveCard(new Flashcard { DeckId = deck.Id, Kind = CardKind.Cloze, Front = "Give {{c1::oxytocin}} {{c2::10 IU}} IM" });
        Assert.Equal(new[] { 1, 2 }, cards.Select(c => c.ClozeIndex));
        Assert.Single(cards.Select(c => c.NoteId).Distinct());

        var first = cards[0];
        _decks.ReviewCard(first.Id, 5);
        var due = first.DueDate;

        var edit = first.CloneContent(deck.Id);
        edit.Id = first.Id;
        edit.Front = "Give {{c1::oxytocin}} IM, then {{c3::massage the fundus}}";
        var after = _decks.SaveCard(edit);

        Assert.Equal(new[] { 1, 3 }, after.Select(c => c.ClozeIndex));
        Assert.Equal(2, _decks.CardsIn(deck.Id).Count);       // c2 removed
        Assert.Equal(due, after.Single(c => c.ClozeIndex == 1).DueDate); // c1 kept its schedule

        Assert.True(_decks.DeleteCard(after[1].Id));
        Assert.Empty(_decks.CardsIn(deck.Id)); // deleting a cloze card removes the note
    }

    [Fact]
    public void Cloze_hides_only_this_cards_deletion()
    {
        const string text = "Give {{c1::oxytocin::drug}} {{c2::10 IU}} IM";
        Assert.Equal("Give [drug] 10 IU IM", Cloze.Plain(text, 1, reveal: false));
        Assert.Equal("Give oxytocin [...] IM", Cloze.Plain(text, 2, reveal: false));
        var revealed = Cloze.Parts(text, 2, reveal: true);
        Assert.Equal("10 IU", Assert.Single(revealed, p => p.Kind == ClozePartKind.Answer).Text);
        Assert.Equal(new[] { 1, 2 }, Cloze.Indices(text));
    }

    [Fact]
    public void Study_all_due_spans_decks_and_reviewing_reschedules()
    {
        var a = _decks.CreateDeck("A");
        var b = _decks.CreateDeck("B");
        _decks.SaveCard(Basic(a.Id));
        _decks.SaveCard(Basic(b.Id));
        Assert.Equal(42, _decks.GetDueCount()); // 40 starter + 2
        Assert.Equal(1, _decks.GetDueCount(a.Id));

        var card = _decks.GetDueCards(b.Id).Single();
        _decks.ReviewCard(card.Id, 3);
        Assert.Equal(41, _decks.GetDueCount());
        Assert.True(card.DueDate > DateTime.UtcNow.AddHours(23));
    }

    [Fact]
    public void Missed_case_cards_go_to_my_cards()
    {
        _decks.AddMissedCard("Q", "A", "Case");
        var deck = Assert.Single(_decks.Decks, d => !d.ReadOnly);
        Assert.Equal(FlashcardDeck.MyCardsName, deck.Name);
        _decks.AddMissedCard("Q2", "A2", "Case");
        Assert.Equal(2, _decks.CardsIn(deck.Id).Count);
    }

    private FlashcardDeck SampleDeck()
    {
        var deck = _decks.CreateDeck("Shared, \"quoted\" deck");
        _decks.SaveCard(new Flashcard { DeckId = deck.Id, Front = "Front, with comma", Back = "Line one\nLine \"two\"", Tags = new() { "copd", "oxygen" }, NpArea = "NP3", CaseId = "respiratory-distress" });
        _decks.SaveCard(new Flashcard { DeckId = deck.Id, Kind = CardKind.Cloze, Front = "{{c1::Oxytocin}} first, {{c2::10 IU}}", Back = "WHO" });
        _decks.SaveCard(new Flashcard { DeckId = deck.Id, Kind = CardKind.Mcq, Front = "Best device?", Options = new() { "Cannula", "NRB mask" }, CorrectOption = 1, Back = "High FiO2", Structure = "Lung.l", StructureLabel = "Left lung" });
        return deck;
    }

    private static object Content(Flashcard c) => new
    {
        c.Kind, c.Front, c.Back, Options = string.Join("¦", c.Options), c.CorrectOption, Tags = string.Join(",", c.Tags), c.NpArea, c.CaseId, c.Structure, c.StructureLabel, c.ClozeIndex,
    };

    [Theory]
    [InlineData("json")]
    [InlineData("csv")]
    public void Export_then_import_round_trips(string format)
    {
        var deck = SampleDeck();
        var file = format == "json" ? _decks.ExportJson(deck.Id) : _decks.ExportCsv(deck.Id);

        var result = _decks.Import(file, $"shared.{format}");

        Assert.True(result.Ok, result.Message);
        Assert.Equal(4, result.Cards); // basic + 2 cloze + mcq
        var before = _decks.CardsIn(deck.Id).OrderBy(c => c.Front).ThenBy(c => c.ClozeIndex).Select(Content).ToList();
        var after = _decks.CardsIn(result.Deck!.Id).OrderBy(c => c.Front).ThenBy(c => c.ClozeIndex).Select(Content).ToList();
        Assert.Equal(before, after);
        Assert.All(_decks.CardsIn(result.Deck.Id), c => Assert.True(c.IsDue)); // imported cards start fresh
    }

    [Fact]
    public void Csv_from_a_spreadsheet_imports_with_only_front_and_back()
    {
        var result = _decks.Import("Front,Back\r\n\"What is CURB-65?\",\"A pneumonia severity score\"\r\nincomplete,\r\n", "pneumonia.csv");
        Assert.True(result.Ok);
        Assert.Equal("pneumonia", result.Deck!.Name);
        Assert.Equal(1, result.Cards);
        Assert.Contains("1 skipped", result.Message);
    }

    [Theory]
    [InlineData("{\"format\":\"other\"}", "x.json")]
    [InlineData("{not json", "x.json")]
    [InlineData("kind,question\nbasic,Q", "x.csv")]
    public void Bad_files_are_refused_and_make_no_deck(string content, string name)
    {
        var decks = _decks.Decks.Count;
        var result = _decks.Import(content, name);
        Assert.False(result.Ok);
        Assert.Equal(decks, _decks.Decks.Count);
    }

    [Fact]
    public void Saved_state_restores_decks_cards_and_starter_schedules()
    {
        var deck = SampleDeck();
        _decks.ReviewCard("starter-2", 5);
        var json = _decks.ExportState();

        var restored = new SpacedRepetitionService();
        restored.ImportState(json);

        Assert.Equal(_decks.Decks.Select(d => d.Name), restored.Decks.Select(d => d.Name));
        Assert.Equal(_decks.CardsIn(deck.Id).Select(Content), restored.CardsIn(deck.Id).Select(Content));
        Assert.False(restored.GetAllCards().Single(c => c.Id == "starter-2").IsDue);
        Assert.DoesNotContain("\"Front\":\"In acute COPD", json); // starter content is not stored, only schedules
    }

    [Fact]
    public void Loading_keeps_cards_made_before_the_load_finished()
    {
        var saved = new SpacedRepetitionService();
        saved.AddMissedCard("Saved earlier", "A", "Case");
        var json = saved.ExportState();

        var fresh = new SpacedRepetitionService();
        fresh.AddMissedCard("Made just now", "A", "Case");
        fresh.ImportState(json, replace: false);

        var mine = Assert.Single(fresh.Decks, d => !d.ReadOnly);
        Assert.Equal(new[] { "Made just now", "Saved earlier" }, fresh.CardsIn(mine.Id).Select(c => c.Front).Order());
    }
}

/// <summary>Phase 22 UI: the card editor, the decks page, the deck page and a study session.</summary>
public class DeckUiTests : BunitContext
{
    private readonly SpacedRepetitionService _decks = new();

    public DeckUiTests()
    {
        Services.AddSingleton(_decks);
        Services.AddSingleton(TestHttp.Wwwroot());
        Services.AddSingleton<ScenarioProvider>();
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    private IRenderedComponent<CardEditor> Editor(string deckId, Action<IReadOnlyList<Flashcard>>? saved = null) =>
        Render<CardEditor>(p => p.Add(e => e.DeckId, deckId).Add(e => e.OnSaved, (IReadOnlyList<Flashcard> c) => saved?.Invoke(c)));

    [Fact]
    public void Editor_adds_a_basic_card_with_tags_area_and_case()
    {
        var deck = _decks.CreateDeck("D");
        IReadOnlyList<Flashcard>? saved = null;
        var cut = Editor(deck.Id, c => saved = c);
        cut.WaitForAssertion(() => Assert.NotEmpty(cut.FindAll("[data-field=case] option[value=respiratory-distress]")));

        cut.Find("[data-field=front]").Change("What is the COPD SpO2 target?");
        cut.Find("[data-field=back]").Change("88 to 92%");
        cut.Find("[data-field=tags]").Change("copd, oxygen, copd");
        cut.Find("[data-field=np]").Change("NP3");
        cut.Find("[data-field=case]").Change("respiratory-distress");
        cut.Find("[data-save]").Click();

        var card = Assert.Single(saved!);
        Assert.Equal(new[] { "copd", "oxygen" }, card.Tags);
        Assert.Equal("NP3", card.NpArea);
        Assert.Equal("Acute Respiratory Distress", card.SourceCaseLink);
        Assert.Equal(deck.Id, card.DeckId);
    }

    [Fact]
    public void Editor_shows_why_a_card_cannot_be_saved()
    {
        var deck = _decks.CreateDeck("D");
        var cut = Editor(deck.Id);
        cut.Find("[data-field=front]").Change("Only a front");
        cut.Find("[data-save]").Click();
        Assert.Equal("Write the back of the card.", cut.Find("[data-error]").TextContent);
        Assert.Empty(_decks.CardsIn(deck.Id));
    }

    [Fact]
    public void Editor_cloze_counts_deletions_and_saves_one_card_each()
    {
        var deck = _decks.CreateDeck("D");
        var cut = Editor(deck.Id);
        cut.Find("[data-kind-option=cloze]").Change(true);
        cut.Find("[data-field=front]").Input("{{c1::Oxytocin}} {{c2::10 IU}} IM");
        Assert.Equal("2", cut.Find("[data-cloze-count]").GetAttribute("data-cloze-count"));
        cut.Find("[data-save]").Click();
        Assert.Equal(2, _decks.CardsIn(deck.Id).Count);
    }

    [Fact]
    public void Editor_multiple_choice_adds_options_and_marks_the_answer()
    {
        var deck = _decks.CreateDeck("D");
        var cut = Editor(deck.Id);
        cut.Find("[data-kind-option=mcq]").Change(true);
        cut.Find("[data-field=front]").Change("Which device gives the highest FiO2?");
        cut.Find("[data-option-text='0']").Change("Nasal cannula");
        cut.Find("[data-option-text='1']").Change("Non-rebreather mask");
        cut.Find("[data-field=back]").Change("The reservoir bag gives 60 to 90%.");
        cut.Find("[data-save]").Click();
        Assert.Equal("Choose the correct option.", cut.Find("[data-error]").TextContent);

        cut.Find("[data-option-correct='1']").Change(true);
        cut.Find("[data-save]").Click();
        var card = Assert.Single(_decks.CardsIn(deck.Id));
        Assert.Equal(new[] { "Nasal cannula", "Non-rebreather mask" }, card.Options); // empty options dropped
        Assert.Equal(1, card.CorrectOption);
    }

    [Fact]
    public void Editor_starts_a_fresh_card_after_saving_one()
    {
        var deck = _decks.CreateDeck("D");
        var cut = Editor(deck.Id);
        cut.Find("[data-field=front]").Change("First");
        cut.Find("[data-field=back]").Change("A");
        cut.Find("[data-save]").Click();
        cut.Find("[data-kind-option=cloze]").Change(true);
        cut.Find("[data-field=front]").Input("Second {{c1::B}}");
        cut.Find("[data-save]").Click();

        Assert.Equal(new[] { CardKind.Basic, CardKind.Cloze }, _decks.CardsIn(deck.Id).Select(c => c.Kind).Order());
    }

    [Fact]
    public void Editor_edits_an_existing_card_in_place()
    {
        var deck = _decks.CreateDeck("D");
        var card = _decks.SaveCard(new Flashcard { DeckId = deck.Id, Front = "Q", Back = "A" })[0];
        var cut = Render<CardEditor>(p => p.Add(e => e.Card, card).Add(e => e.DeckId, deck.Id));
        cut.Find("[data-field=back]").Change("Better answer");
        cut.Find("[data-save]").Click();
        Assert.Equal("Better answer", Assert.Single(_decks.CardsIn(deck.Id)).Back);
    }

    [Fact]
    public void Decks_page_lists_the_read_only_starter_deck_and_creates_a_deck()
    {
        var cut = Render<ReviewDeck>();
        var starter = cut.Find($"[data-deck={FlashcardDeck.StarterId}]");
        Assert.NotNull(starter.QuerySelector("[data-read-only]"));
        Assert.Contains("Study all due (40)", cut.Find("[data-study-all]").TextContent);

        cut.Find("#new-deck").Change("Pharmacology");
        cut.Find("[data-new-deck]").Submit();

        Assert.Contains(_decks.Decks, d => d.Name == "Pharmacology");
        Assert.EndsWith("/review/decks/" + _decks.Decks.Single(d => d.Name == "Pharmacology").Id, Services.GetRequiredService<NavigationManager>().Uri);
    }

    [Fact]
    public void Deck_page_renames_exports_and_deletes()
    {
        var deck = _decks.CreateDeck("Old name");
        _decks.SaveCard(new Flashcard { DeckId = deck.Id, Front = "Q", Back = "A" });
        var cut = Render<DeckPage>(p => p.Add(d => d.Id, deck.Id));

        cut.Find("[data-rename]").Click();
        cut.Find("#deck-name").Change("New name");
        cut.Find("[data-rename-form]").Submit();
        Assert.Equal("New name", cut.Find("[data-deck-title]").TextContent);

        cut.Find("[data-export=json]").Click();
        var download = JSInterop.Invocations["clinsimStorage.downloadText"].Single();
        Assert.Equal("new-name.clinsim-deck.json", download.Arguments[0]);
        Assert.Contains("\"format\": \"clinsim-deck\"", (string)download.Arguments[1]!);

        cut.Find("[data-delete-deck]").Click();
        cut.Find("[data-delete-confirm]").Click();
        Assert.Null(_decks.GetDeck(deck.Id));
    }

    [Fact]
    public void Starter_deck_page_has_no_editing()
    {
        var cut = Render<DeckPage>(p => p.Add(d => d.Id, FlashcardDeck.StarterId));
        Assert.Empty(cut.FindAll("[data-card-editor]"));
        Assert.Empty(cut.FindAll("[data-delete-deck]"));
        Assert.Empty(cut.FindAll("[data-edit-card]"));
        Assert.Equal(40, cut.FindAll("[data-card-row]").Count);
    }

    [Fact]
    public void Study_session_covers_basic_cloze_and_multiple_choice_and_reschedules()
    {
        var deck = _decks.CreateDeck("D");
        _decks.SaveCard(new Flashcard { DeckId = deck.Id, Kind = CardKind.Cloze, Front = "Give {{c1::oxytocin}} IM" });
        _decks.SaveCard(new Flashcard { DeckId = deck.Id, Kind = CardKind.Mcq, Front = "Best device?", Options = new() { "Cannula", "NRB" }, CorrectOption = 1, Back = "High FiO2" });
        var cut = Render<Study>(p => p.Add(s => s.DeckId, deck.Id));

        for (var i = 0; i < 2; i++)
        {
            var face = cut.Find("[data-card-face]");
            if (face.GetAttribute("data-card-face") == CardKind.Cloze)
            {
                Assert.Equal("[...]", cut.Find("[data-cloze-blank]").TextContent);
                cut.Find("[data-reveal]").Click();
                Assert.Equal("oxytocin", cut.Find("[data-cloze-answer]").TextContent);
                cut.Find("[data-grade='3']").Click();
            }
            else
            {
                Assert.Empty(cut.FindAll("[data-reveal]")); // pick an option instead
                cut.Find("[data-mcq-option='0']").Click();
                Assert.Equal("wrong", cut.Find("[data-mcq-option='0']").GetAttribute("data-result"));
                Assert.Equal("correct", cut.Find("[data-mcq-option='1']").GetAttribute("data-result"));
                Assert.Contains("High FiO2", cut.Find("[data-card-back]").TextContent);
                cut.Find("[data-grade='5']").Click(); // a wrong answer cannot be graded Easy
            }
        }

        Assert.NotNull(cut.Find("[data-study-done]"));
        Assert.Equal(0, _decks.GetDueCount(deck.Id));
        var mcq = _decks.CardsIn(deck.Id).Single(c => c.Kind == CardKind.Mcq);
        Assert.Equal(0, mcq.Repetitions); // counted as a lapse
    }

    [Fact]
    public void Review_tabs_keep_flashcards_active_on_deck_and_study_pages()
    {
        Services.GetRequiredService<NavigationManager>().NavigateTo("review/study");
        var cut = Render<ReviewTabs>();
        Assert.Equal("review", cut.Find("[aria-current=page]").GetAttribute("href"));
    }

    [Fact]
    public void Quick_card_dialog_saves_to_my_cards_with_its_links()
    {
        var prefill = new Flashcard { Front = "Left lung: ", Structure = "Lung.l", StructureLabel = "Left lung", Tags = new() { "anatomy" } };
        var cut = Render<QuickCardButton>(p => p.Add(b => b.Prefill, prefill).Add(b => b.Key, "structure"));
        cut.Find("[data-make-card]").Click();
        cut.Find("[data-field=front]").Change("Left lung: how many lobes?");
        cut.Find("[data-field=back]").Change("Two");
        cut.Find("[data-save]").Click();

        var card = Assert.Single(_decks.GetAllCards(), c => c.Structure == "Lung.l");
        Assert.Equal(FlashcardDeck.MyCardsName, _decks.GetDeck(card.DeckId)!.Name);
        Assert.Equal(new[] { "anatomy" }, card.Tags);
        Assert.Empty(cut.FindAll("[data-card-dialog]"));
    }
}
