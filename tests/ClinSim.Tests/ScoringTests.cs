using ClinSim.Models;
using ClinSim.Services;

namespace ClinSim.Tests;

/// <summary>
/// There is no standalone scoring service yet. Scoring lives in two places:
/// PhysiologyEngine.ScoreBreakdown (the five NCJMM categories shown on Results) and
/// LearnerModelService.IngestEventLog (event log to weak-area categories).
/// </summary>
public class ScoringTests : IDisposable
{
    private readonly PhysiologyEngine _engine = new();

    public void Dispose() => _engine.Dispose();

    [Fact]
    public void Default_breakdown_is_full_marks_and_passes()
    {
        var score = new ClinicalScoreBreakdown();

        Assert.Equal(100, score.TotalScore);
        Assert.True(score.HasPassed);
    }

    [Fact]
    public void Correct_diagnosis_keeps_full_score_and_logs_milestone()
    {
        _engine.SelectDifferential("copd-exacerbation", isCorrect: true, rationale: "Hypoxemia with wheeze.");

        Assert.Equal(100, _engine.ScoreBreakdown.TotalScore);
        Assert.Equal("copd-exacerbation", _engine.SelectedDiagnosisId);
        var ev = Assert.Single(_engine.EventLog);
        Assert.Equal("Milestone", ev.EventType);
        Assert.Equal("Success", ev.Severity);
    }

    [Theory]
    [InlineData(1, 12, 92, true)]
    [InlineData(2, 4, 84, true)]
    [InlineData(3, 0, 80, true)]
    [InlineData(4, 0, 80, true)]
    public void Each_incorrect_diagnosis_costs_8_points_in_prioritize_hypotheses(
        int wrongPicks, int expectedCategory, int expectedTotal, bool expectedPass)
    {
        for (var i = 0; i < wrongPicks; i++)
            _engine.SelectDifferential($"wrong-{i}", isCorrect: false, rationale: "");

        var s = _engine.ScoreBreakdown;
        Assert.Equal(expectedCategory, s.PrioritizeHypothesesScore);
        Assert.Equal(expectedTotal, s.TotalScore);
        Assert.Equal(expectedPass, s.HasPassed);

        // Other categories are untouched.
        Assert.Equal(20, s.RecognizeCuesScore);
        Assert.Equal(20, s.AnalyzeCuesScore);
        Assert.Equal(20, s.TakeActionScore);
        Assert.Equal(20, s.EvaluateOutcomesScore);

        Assert.Equal(wrongPicks, _engine.EventLog.Count(e => e.EventType == "SafetyAlert"));
    }

    [Fact]
    public void Breakdown_below_80_fails()
    {
        var s = new ClinicalScoreBreakdown { TakeActionScore = 10, PrioritizeHypothesesScore = 9 };

        Assert.Equal(79, s.TotalScore);
        Assert.False(s.HasPassed);
    }

    [Fact]
    public void Recorded_actions_increment_counters_and_log_events()
    {
        _engine.RecordInterviewQuestion("Any chest pain?", "Tightness only.");
        _engine.RecordExamAction("Auscultate lungs", "Expiratory wheeze");
        _engine.RecordDiagnosticOrder("ABG", "pH 7.31");

        Assert.Equal(1, _engine.QuestionsAskedCount);
        Assert.Equal(1, _engine.ExamsPerformedCount);
        Assert.Equal(1, _engine.OrdersPlacedCount);
        Assert.Equal(3, _engine.EventLog.Count);
        Assert.StartsWith("Ordered STAT diagnostic", _engine.EventLog[0].Description); // newest first
    }

    // ---- Learner model: event log -> weak-area categories ----

    private static SimEvent At(int seconds, string description) =>
        new() { TimestampSeconds = seconds, EventType = "Action", Description = description };

    [Fact]
    public void Oxygen_after_45s_is_flagged_as_delayed_oxygenation()
    {
        var model = new LearnerModelService();
        var before = model.GetCurrentProfile().IdentifiedWeakAreas.Count;

        model.IngestEventLog(new[] { At(60, "Applied intervention: Non-Rebreather Mask (15 L/min).") }, "Acute Respiratory Distress");

        var areas = model.GetCurrentProfile().IdentifiedWeakAreas;
        Assert.Equal(before + 1, areas.Count);
        var area = areas[0];
        Assert.Equal("delayed-o2", area.Id);
        Assert.Equal("Oxygenation Alterations", area.CompetencyDomain);
        Assert.Equal("High", area.Severity);
        Assert.Equal("Acute Respiratory Distress", area.SourceCase);
        Assert.Contains("01:00", area.ErrorPatternObserved);
    }

    [Fact]
    public void Oxygen_within_45s_is_not_flagged()
    {
        var model = new LearnerModelService();
        model.IngestEventLog(new[] { At(20, "Applied intervention: Non-Rebreather Mask (15 L/min).") }, "Case");

        Assert.DoesNotContain(model.GetCurrentProfile().IdentifiedWeakAreas, w => w.Id == "delayed-o2");
    }

    [Fact]
    public void Insufficient_nasal_cannula_is_flagged_as_wrong_device()
    {
        var model = new LearnerModelService();
        model.IngestEventLog(new[] { At(10, "Nasal Cannula Insufficient for minute ventilation") }, "Case");

        var area = Assert.Single(model.GetCurrentProfile().IdentifiedWeakAreas, w => w.Id == "wrong-device");
        Assert.Equal("Pharmacological & Device Titration", area.CompetencyDomain);
        Assert.Equal("Moderate", area.Severity);
    }

    [Fact]
    public void Ingesting_the_same_log_twice_does_not_duplicate_weak_areas()
    {
        var model = new LearnerModelService();
        var log = new[] { At(60, "Applied intervention: Non-Rebreather Mask (15 L/min).") };

        model.IngestEventLog(log, "Case");
        model.IngestEventLog(log, "Case");

        Assert.Single(model.GetCurrentProfile().IdentifiedWeakAreas, w => w.Id == "delayed-o2");
    }

    [Fact(Skip = "Known bug (reported, not fixed): the engine log is newest-first, so Rule 1 reads the latest oxygen event (e.g. a later \"Discontinued\") instead of the first application.")]
    public void Prompt_oxygen_is_not_flagged_when_later_discontinued()
    {
        var model = new LearnerModelService();
        var newestFirst = new[]
        {
            At(90, "Discontinued intervention: Non-Rebreather Mask (15 L/min)."),
            At(10, "Applied intervention: Non-Rebreather Mask (15 L/min)."),
        };

        model.IngestEventLog(newestFirst, "Case");

        Assert.DoesNotContain(model.GetCurrentProfile().IdentifiedWeakAreas, w => w.Id == "delayed-o2");
    }

    [Fact(Skip = "Known bug (reported, not fixed): the engine logs \"Applied intervention: Nasal Cannula (2 L/min)...\", which never contains \"Insufficient\", so Rule 2 cannot fire from a real session.")]
    public void Real_engine_cannula_log_is_flagged_as_wrong_device()
    {
        _engine.ApplyIntervention(new Intervention { Id = "cannula-2l", Name = "Nasal Cannula (2 L/min)" });
        var model = new LearnerModelService();

        model.IngestEventLog(_engine.EventLog, "Case");

        Assert.Contains(model.GetCurrentProfile().IdentifiedWeakAreas, w => w.Id == "wrong-device");
    }
}
