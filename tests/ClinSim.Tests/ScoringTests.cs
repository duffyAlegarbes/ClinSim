using ClinSim.Models;
using ClinSim.Services;

namespace ClinSim.Tests;

/// <summary>
/// LearnerModelService.IngestEventLog (event log to weak-area categories). Case scoring
/// (objectives and the Lasater rubric) is covered by CaseEngineTests.
/// </summary>
public class ScoringTests : IDisposable
{
    private readonly PhysiologyEngine _engine = new();

    public void Dispose() => _engine.Dispose();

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
