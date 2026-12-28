using ClinSim.Models;
using ClinSim.Services;

namespace ClinSim.Tests;

/// <summary>Ways around the case scoring that must not work, and runs that must never give impossible numbers.</summary>
public class CaseLoopholeTests : IDisposable
{
    private readonly PhysiologyEngine _engine = new();

    public void Dispose() => _engine.Dispose();

    public static IEnumerable<object[]> CaseIds() => CaseService.CaseIds.Select(id => new object[] { id });

    [Fact]
    public void Swapping_oxygen_devices_is_not_a_gap_in_oxygen()
    {
        TestCases.Start(_engine);
        _engine.Perform("o2-cannula");
        Assert.Equal("on-oxygen", _engine.CurrentState!.Id);
        var visits = _engine.StateHistory.Count;

        _engine.Perform("o2-nrb");

        Assert.Equal("on-oxygen", _engine.CurrentState!.Id);
        Assert.Equal(visits, _engine.StateHistory.Count);
        Assert.Equal(new[] { "o2-nrb" }, _engine.ActiveActionIds);
    }

    [Fact]
    public void Restarting_an_infusion_with_the_shown_answers_does_not_count_as_right()
    {
        var def = TestCases.Start(_engine, "dengue-warning-signs");
        var fluids = def.Action("crystalloid")!;
        foreach (var r in fluids.Requires) _engine.Perform(r);
        var question = fluids.Choices.First(c => !c.Critical);
        var answers = TestCases.Correct(fluids);
        answers[question.Id] = question.Options.FindIndex(o => !o.Correct);
        _engine.Perform("crystalloid", answers);
        _engine.Stop("crystalloid");

        var again = _engine.Perform("crystalloid", TestCases.Correct(fluids));

        Assert.Empty(again.WrongChoices);
        Assert.True(_engine.IsActive("crystalloid"));
        Assert.False(_engine.LastPerformed("crystalloid")!.Correct);
        Assert.Equal(new[] { question.Id }, _engine.LastPerformed("crystalloid")!.WrongChoices);
    }

    [Fact]
    public void An_infusion_given_right_after_a_stopped_error_counts_as_given()
    {
        var def = TestCases.Start(_engine, "dengue-warning-signs");
        var fluids = def.Action("crystalloid")!;
        foreach (var r in fluids.Requires) _engine.Perform(r);
        var dose = fluids.Choices.First(c => c.Critical);
        var answers = TestCases.Correct(fluids);
        answers[dose.Id] = dose.Options.FindIndex(o => !o.Correct);
        _engine.Perform("crystalloid", answers);
        Assert.False(_engine.IsActive("crystalloid"));

        _engine.Perform("crystalloid", TestCases.Correct(fluids));

        Assert.True(_engine.LastPerformed("crystalloid")!.Correct);
        Assert.NotEmpty(_engine.CriticalFailures);
    }

    [Fact]
    public void Nothing_changes_after_the_case_has_ended()
    {
        TestCases.Start(_engine);
        _engine.Perform("o2-nrb");
        _engine.EndCase();
        var (events, states) = (_engine.EventLog.Count, _engine.StateHistory.Count);

        _engine.Stop("o2-nrb");
        _engine.Perform("vitals");
        _engine.Tick();
        _engine.Start();

        Assert.False(_engine.IsRunning);
        Assert.Equal((events, states), (_engine.EventLog.Count, _engine.StateHistory.Count));
    }

    [Fact]
    public void An_effect_that_runs_away_from_its_target_blocks_an_authored_case()
    {
        var def = TestCases.Load("respiratory-distress");
        List<ContentProblem> Speed() => CaseValidator.Check(new AuthoredCase { Scenario = TestCases.Scenario("respiratory-distress"), Case = def }, TestCases.Catalog())
            .Where(p => p.Message.Contains("speed", StringComparison.OrdinalIgnoreCase)).ToList();
        Assert.Empty(Speed());

        def.Action("o2-nrb")!.Effects[0].Rate = -1;

        Assert.True(Assert.Single(Speed()).Blocks);
    }

    [Theory]
    [InlineData("Jo Ng", "Ms Ng, 30", true)]
    [InlineData("Jo Ng", "the patient, 30", false)]
    [InlineData("Maria D. Santos", "D., 30", false)]
    public void Handoff_finds_a_patient_with_a_short_name(string name, string identify, bool found)
    {
        var items = HandoffCheck.Check(new IsbarHandoff { Identify = identify }, new Patient { FullName = name }, new PatientVitals());
        Assert.Equal(found, items.Single(i => i.Text == "The patient's name").Found);
    }

    /// <summary>Random play, right and wrong answers, starting and stopping, for 15 minutes of case time.</summary>
    [Theory]
    [MemberData(nameof(CaseIds))]
    public void Random_play_never_gives_impossible_readings(string id)
    {
        for (var seed = 0; seed < 40; seed++)
        {
            var random = new Random(seed);
            var def = TestCases.Start(_engine, id);
            for (var second = 0; second < 900; second++)
            {
                if (random.Next(8) == 0)
                {
                    var a = def.Actions[random.Next(def.Actions.Count)];
                    if (_engine.IsActive(a.Id)) _engine.Stop(a.Id);
                    else
                    {
                        var answers = TestCases.Correct(a);
                        if (random.Next(3) == 0) foreach (var c in a.Choices) answers[c.Id] = random.Next(-1, c.Options.Count + 1);
                        _engine.Perform(a.Id, answers);
                    }
                }
                _engine.Tick();
                foreach (var p in CaseParams.Specs.Keys.Where(_engine.Has))
                    Assert.InRange(_engine.Value(p), CaseParams.Spec(p).Min, CaseParams.Spec(p).Max);
                var v = _engine.CurrentVitals;
                Assert.True(v.BloodPressureDiastolic < v.BloodPressureSystolic, $"{id} seed {seed} at {second}s: BP {v.BloodPressureSystolic}/{v.BloodPressureDiastolic}");
            }
            _engine.EndCase();
            var report = CaseScorer.Score(_engine);
            Assert.InRange(report.ObjectivesMet, 0, report.Objectives.Count);
        }
    }
}
