using System.Text.Json;
using ClinSim.Models;
using ClinSim.Services;

namespace ClinSim.Tests;

/// <summary>Instructor content (Batch 2, Phase 24): case and quiz checks, question imports, and decks from instructors.</summary>
public class AuthoringTests
{
    private readonly CaseService _cases = new(TestHttp.Wwwroot());
    private readonly ScenarioProvider _scenarios = new(TestHttp.Wwwroot());

    public static IEnumerable<object[]> CaseIds() => CaseService.CaseIds.Select(id => new object[] { id });

    private async Task<(AuthoredCase Case, ActionCatalog Catalog)> CopyOf(string id)
    {
        var catalog = await _cases.GetCatalogAsync();
        var copy = new AuthoredCase { Scenario = ContentService.Copy((await _scenarios.GetScenarioByIdAsync(id))!), Case = CaseService.Flatten((await _cases.GetRawAsync(id))!, catalog) };
        // Saved to the server and read again.
        return (JsonSerializer.Deserialize<AuthoredCase>(JsonSerializer.SerializeToElement(copy, ContentService.Json), ContentService.Json)!, catalog);
    }

    private static List<string> Blocking(AuthoredCase c, ActionCatalog catalog) => CaseValidator.Check(c, catalog).Where(p => p.Blocks).Select(p => $"{p.Where}: {p.Message}").ToList();

    [Theory]
    [MemberData(nameof(CaseIds))]
    public async Task A_copy_of_a_built_in_case_passes_the_checks_and_runs_the_same(string id)
    {
        var (copy, catalog) = await CopyOf(id);
        Assert.Empty(Blocking(copy, catalog));

        var original = (await _cases.GetCaseAsync(id, copy.Scenario.Patient))!;
        var resolved = CaseService.Resolve(copy.Case, catalog, copy.Scenario.Patient);
        Assert.Equal(original.Actions.Select(a => (a.Id, a.Label, a.Category, a.Choices.Count, string.Join(",", a.Reveals))), resolved.Actions.Select(a => (a.Id, a.Label, a.Category, a.Choices.Count, string.Join(",", a.Reveals))));
        Assert.Equal(original.CriticalActions.Select(c => string.Join(",", c.ActionIds)), resolved.CriticalActions.Select(c => string.Join(",", c.ActionIds)));
        Assert.Equal(original.States.Select(s => JsonSerializer.Serialize(s)), resolved.States.Select(s => JsonSerializer.Serialize(s)));
    }

    [Fact]
    public async Task The_checks_find_dead_ends_and_missing_links()
    {
        async Task<string> After(Action<AuthoredCase> change)
        {
            var (c, catalog) = await CopyOf("hypoglycemia-t2dm");
            change(c);
            return string.Join("\n", Blocking(c, catalog));
        }

        Assert.Contains("Nothing leads to \"Island\"", await After(c => c.Case.States.Add(new() { Id = "x", Label = "Island", Kind = "critical" })));
        Assert.Contains("No action shows that this objective is met", await After(c => c.Case.Objectives[0].Evidence.Clear()));
        Assert.Contains("No action shows the finding \"Extra\"", await After(c => c.Case.Findings.Add(new() { Id = "extra", Label = "Extra", Text = "t" })));
        Assert.Contains("Say what makes the patient go to", await After(c => c.Case.Transitions[0].When = new()));
        Assert.Contains("exactly one right option", await After(c => c.Case.Actions.First(a => a.Choices.Count > 0).Choices[0].Options.ForEach(o => o.Correct = true)));
        Assert.Contains("Heart rate: the starting value must be", await After(c => c.Scenario.Patient.Vitals.HeartRate = 0));
        Assert.Contains("Sources: List the guidelines", await After(c => c.Scenario.Sources.Clear()));
    }

    [Fact]
    public async Task A_medicine_without_an_effect_is_pointed_out()
    {
        var (copy, catalog) = await CopyOf("hypoglycemia-t2dm");
        copy.Case.Actions.Add(new() { Id = "m", Label = "Placebo", Category = "medicate" });
        Assert.Contains(CaseValidator.Check(copy, catalog), p => !p.Blocks && p.Message.StartsWith("\"Placebo\" has no effect"));
    }

    [Fact]
    public void An_empty_case_lists_what_to_do_and_does_not_throw()
    {
        Assert.True(CaseValidator.Check(new AuthoredCase(), new ActionCatalog()).Count(p => p.Blocks) > 8);
    }

    [Fact]
    public async Task A_quote_in_the_patients_name_does_not_break_the_case()
    {
        var (copy, catalog) = await CopyOf("hypoglycemia-t2dm");
        copy.Scenario.Patient.FullName = "\"Annie\" Cruz";
        Assert.Contains(CaseService.Resolve(copy.Case, catalog, copy.Scenario.Patient).Actions.SelectMany(a => a.Choices).SelectMany(c => c.Options.Select(o => c.Prompt + o.Text + o.Why)), t => t.Contains("\"Annie\""));
    }

    // ---------- question files ----------

    [Fact]
    public void Gift_choice_and_true_false_questions_are_read()
    {
        const string gift = """
            // a comment
            $CATEGORY: Oxygenation

            ::Q1:: Which device gives the highest FiO2\: at 15 L/min? {
              ~Nasal cannula#Only about 44%
              =Non-rebreather mask#The reservoir bag holds oxygen
              ~Simple face mask
            }

            ::Q2::[html]<p>SpO2 is measured with a pulse oximeter.</p>{TRUE####It reads light absorption.}

            Which are signs of hypoxia? {~%50%Restlessness ~%50%Cyanosis ~%-100%Warm pink skin}

            What is 2+2? {=4 =four}

            Match. {=a -> b =c -> d}
            """;
        var (items, skipped) = QuizFiles.Read(gift, "q.txt");
        Assert.Equal(3, items.Count);
        Assert.Equal(("Which device gives the highest FiO2: at 15 L/min?", "single", 1), (items[0].Stem, items[0].Kind, items[0].Correct.Single()));
        Assert.Equal(new[] { "Nasal cannula", "Non-rebreather mask", "Simple face mask" }, items[0].Options);
        Assert.Equal("The reservoir bag holds oxygen", items[0].Rationale);
        Assert.Equal(("SpO2 is measured with a pulse oximeter.", "truefalse", 0, "It reads light absorption."), (items[1].Stem, items[1].Kind, items[1].Correct.Single(), items[1].Rationale));
        Assert.Equal(("multiple", "0,1", "Restlessness"), (items[2].Kind, string.Join(",", items[2].Correct), items[2].Options[0]));
        Assert.Equal(2, skipped.Count);
    }

    [Fact]
    public void Aiken_questions_are_read()
    {
        var (items, skipped) = QuizFiles.Read("A nurse finds SpO2 of 88%.\r\nWhat is first?\r\nA. Call the family\r\nB) Give oxygen\r\nANSWER: B\r\n\r\nBroken\r\nA. only one\r\nANSWER: A\r\n", "q.txt");
        var q = Assert.Single(items);
        Assert.Equal(("A nurse finds SpO2 of 88%. What is first?", 1, 2), (q.Stem, q.Correct.Single(), q.Options.Count));
        Assert.Single(skipped);
    }

    [Fact]
    public void Csv_questions_keep_their_tags()
    {
        var csv = string.Join(",", QuizFiles.CsvColumns) + "\nFirst drug?,\"Oxytocin|Aspirin\",1,It contracts the uterus,WHO 2018,np2,NCM 107,Health education,easy\nEarth is flat,,false,,,,,,\nBad,a|b,5,,,,,,\n";
        var (items, skipped) = QuizFiles.Read(csv, "q.csv");
        Assert.Equal(2, items.Count);
        Assert.Equal(("NP2", "Health education", "easy", "WHO 2018", 0), (items[0].NpArea, items[0].KeyArea, items[0].Difficulty, items[0].Reference, items[0].Correct.Single()));
        Assert.Equal(("truefalse", 1), (items[1].Kind, items[1].Correct.Single()));
        Assert.Single(skipped);
    }

    [Fact]
    public void A_question_needs_an_answer_a_rationale_and_a_reference()
    {
        var q = new QuizItem { Stem = "S", Options = new() { "a", "b" }, Correct = new() { 1 }, Rationale = "r", Reference = "x", NpArea = "NP1" };
        Assert.Empty(QuizValidator.Check(new Quiz { Items = { q } }));
        q.Correct.Clear();
        q.Rationale = q.Reference = "";
        Assert.Equal(3, QuizValidator.Check(new Quiz { Items = { q } }).Count(p => p.Blocks));
    }

    // ---------- instructor decks ----------

    [Fact]
    public void Instructor_decks_are_read_only_and_keep_the_schedule_across_versions_and_devices()
    {
        static List<(FlashcardDeck, List<Flashcard>)> Deck(string front) =>
            new() { (new FlashcardDeck { Id = "d1", Name = "Shared", Credit = "By A" }, new() { new AuthoredCard { Id = "c1", Front = front, Back = "b" }.ToFlashcard("d1") }) };
        var s = new SpacedRepetitionService();
        s.SetInstructorDecks(Deck("v1"));
        var card = s.CardsIn("d1").Single();
        s.ReviewCard(card.Id, 5);
        var due = s.CardsIn("d1").Single().DueDate;
        Assert.True(s.GetDeck("d1")!.ReadOnly);
        Assert.False(s.DeleteDeck("d1"));

        s.SetInstructorDecks(Deck("v2"));
        Assert.Equal(("v2", 1, due), (s.CardsIn("d1").Single().Front, s.CardsIn("d1").Single().Repetitions, s.CardsIn("d1").Single().DueDate));

        // Another device loads the saved state before the deck arrives.
        var other = new SpacedRepetitionService();
        other.ImportState(s.ExportState());
        Assert.Null(other.GetDeck("d1"));
        Assert.Contains("d1:c1", other.ExportState());
        other.SetInstructorDecks(Deck("v2"));
        Assert.Equal(1, other.CardsIn("d1").Single().Repetitions);
    }
}
