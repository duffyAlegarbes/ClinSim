using ClinSim.Models;
using ClinSim.Services;

namespace ClinSim.Tests;

/// <summary>The glossary (wwwroot/data/glossary.json) and the AI preceptor's answers from it.</summary>
public class GlossaryTests
{
    private static CurriculumGroundedAiCompanion Ai() => new(TestHttp.Wwwroot());

    [Fact]
    public async Task The_glossary_has_many_unique_draft_entries()
    {
        var glossary = await Ai().GetGlossaryEntriesAsync();
        Assert.True(glossary.Count >= 40, $"{glossary.Count} entries");
        Assert.Equal(glossary.Count, glossary.Select(g => g.Term).Distinct().Count());
        Assert.All(glossary, g => Assert.False(g.IsFacultyVerified()));
    }

    [Theory]
    [InlineData("How do I compute the APGAR score?", "APGAR Score")]
    [InlineData("signs of magnesium toxicity", "Magnesium Sulfate")]
    [InlineData("What is SBAR?", "SBAR Handover")]
    [InlineData("When is a patient in septic shock?", "Sepsis")]
    public async Task The_preceptor_answers_from_a_matching_entry_and_marks_it_draft(string question, string term)
    {
        var answer = await Ai().AskCompanionAsync(question);
        Assert.Equal(term, answer.Glossary?.Term);
        Assert.True(answer.IsDraftContent);
        Assert.StartsWith(term, answer.AnswerText);
    }

    [Fact]
    public void Keywords_match_only_at_the_start_of_a_word()
    {
        var ors = new AiGlossaryEntry { Term = "Oral Rehydration Solution (ORS)", Keywords = new() { "ors" } };
        Assert.Null(CurriculumGroundedAiCompanion.FindGlossaryEntry(new[] { ors }, "Ask the doctors about factors"));
        Assert.Same(ors, CurriculumGroundedAiCompanion.FindGlossaryEntry(new[] { ors }, "How do I mix ORS?"));
    }
}
