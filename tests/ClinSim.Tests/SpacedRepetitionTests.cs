using ClinSim.Models;
using ClinSim.Services;

namespace ClinSim.Tests;

/// <summary>SM-2 behaviour of <see cref="Flashcard.ProcessReview"/>. The Review page uses grades 0, 2, 3 and 5.</summary>
public class SpacedRepetitionTests
{
    private const double Tolerance = 1e-9;

    [Theory]
    [InlineData(5, 2.6)]
    [InlineData(4, 2.5)]
    [InlineData(3, 2.36)]
    [InlineData(2, 2.18)]
    [InlineData(0, 1.7)]
    public void Ease_factor_follows_sm2_formula(int grade, double expectedEase)
    {
        var card = new Flashcard();
        card.ProcessReview(grade);

        Assert.Equal(expectedEase, card.EaseFactor, Tolerance);
    }

    [Fact]
    public void Ease_factor_never_drops_below_1_3()
    {
        var card = new Flashcard();
        for (var i = 0; i < 10; i++) card.ProcessReview(0);

        Assert.Equal(1.3, card.EaseFactor, Tolerance);
    }

    [Fact]
    public void Passing_grades_give_intervals_1_then_6_then_previous_times_ease()
    {
        var card = new Flashcard();

        card.ProcessReview(5);
        Assert.Equal(1, card.Repetitions);
        Assert.Equal(1, card.IntervalDays);

        card.ProcessReview(5);
        Assert.Equal(2, card.Repetitions);
        Assert.Equal(6, card.IntervalDays);

        card.ProcessReview(5); // EF now 2.8 -> round(6 * 2.8) = 17
        Assert.Equal(3, card.Repetitions);
        Assert.Equal(2.8, card.EaseFactor, Tolerance);
        Assert.Equal(17, card.IntervalDays);
    }

    [Fact]
    public void Good_grade_intervals_grow_more_slowly_than_easy()
    {
        var good = new Flashcard();
        var easy = new Flashcard();
        for (var i = 0; i < 4; i++)
        {
            good.ProcessReview(3);
            easy.ProcessReview(5);
        }

        Assert.True(good.IntervalDays < easy.IntervalDays);
        Assert.True(good.EaseFactor < easy.EaseFactor);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public void Failing_grade_resets_repetitions_and_interval(int grade)
    {
        var card = new Flashcard();
        card.ProcessReview(5);
        card.ProcessReview(5);
        card.ProcessReview(5);

        card.ProcessReview(grade);

        Assert.Equal(0, card.Repetitions);
        Assert.Equal(1, card.IntervalDays);
    }

    [Fact]
    public void Review_moves_due_date_forward_by_interval()
    {
        var card = new Flashcard();
        var before = DateTime.UtcNow;

        card.ProcessReview(5);
        card.ProcessReview(5);

        Assert.InRange(card.DueDate, before.AddDays(6), DateTime.UtcNow.AddDays(6));
        Assert.False(card.IsDue);
    }

    [Fact]
    public void Service_review_removes_card_from_due_list()
    {
        var service = new SpacedRepetitionService();
        var initialDue = service.GetDueCount();
        var card = service.GetDueCards()[0];

        service.ReviewCard(card.Id, 5);

        Assert.Equal(initialDue - 1, service.GetDueCount());
    }

    [Fact]
    public void Missed_card_is_added_immediately_due()
    {
        var service = new SpacedRepetitionService();
        var initialDue = service.GetDueCount();

        service.AddMissedCard("Q", "A", "Acute Respiratory Distress");

        Assert.Equal(initialDue + 1, service.GetDueCount());
        Assert.Contains(service.GetDueCards(), c => c.Category == "Remediation" && c.SourceCaseLink == "Acute Respiratory Distress");
    }

    [Fact]
    public void Reviewing_unknown_card_id_is_a_no_op()
    {
        var service = new SpacedRepetitionService();
        var initialDue = service.GetDueCount();

        service.ReviewCard("does-not-exist", 5);

        Assert.Equal(initialDue, service.GetDueCount());
    }

    [Fact(Skip = "Deviation from SM-2 (reported, not fixed): classic SM-2 leaves the ease factor unchanged when grade < 3; this implementation lowers it.")]
    public void Failing_grade_leaves_ease_factor_unchanged_per_classic_sm2()
    {
        var card = new Flashcard();
        card.ProcessReview(0);

        Assert.Equal(2.5, card.EaseFactor, Tolerance);
    }
}
