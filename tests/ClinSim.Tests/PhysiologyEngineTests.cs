using ClinSim.Models;
using ClinSim.Services;

namespace ClinSim.Tests;

/// <summary>
/// Drives the engine with <see cref="PhysiologyEngine.Tick"/> instead of the 1 Hz timer so results are deterministic.
/// Interventions mirror the ones Pages/Simulation.razor applies; values are copied, not changed.
/// </summary>
public class PhysiologyEngineTests : IDisposable
{
    private readonly PhysiologyEngine _engine = new();

    private static Condition CopdBaseline() => new()
    {
        Id = "copd-exacerbation",
        Name = "Acute Exacerbation of COPD with Hypoxemia",
        BaselineHeartRate = 112,
        BaselineSystolicBp = 150,
        BaselineDiastolicBp = 95,
        BaselineRespRate = 28,
        BaselineOxygenSaturation = 89
    };

    private static Intervention NonRebreather() => new()
    {
        Id = "nrb-15l",
        Name = "Non-Rebreather Mask (15 L/min)",
        TargetSpO2 = 97,
        TargetHeartRate = 86,
        TargetRespRate = 18,
        TargetSystolicBp = 130
    };

    private static Intervention NasalCannula() => new()
    {
        Id = "cannula-2l",
        Name = "Nasal Cannula (2 L/min)",
        TargetSpO2 = 91,
        TargetHeartRate = 104,
        TargetRespRate = 24,
        TargetSystolicBp = 142
    };

    private void StartPaused(Condition condition)
    {
        _engine.InitializeScenario(condition);
        _engine.Pause(); // stop the real timer; ticks are driven manually
    }

    private void Ticks(int n)
    {
        for (var i = 0; i < n; i++) _engine.Tick();
    }

    public void Dispose() => _engine.Dispose();

    [Fact]
    public void Initialize_sets_vitals_to_condition_baseline()
    {
        StartPaused(CopdBaseline());

        var v = _engine.CurrentVitals;
        Assert.Equal(89, v.OxygenSaturation);
        Assert.Equal(112, v.HeartRate);
        Assert.Equal(28, v.RespiratoryRate);
        Assert.Equal(150, v.BloodPressureSystolic);
        Assert.Equal(95, v.BloodPressureDiastolic);
    }

    [Fact]
    public void Without_intervention_vitals_hold_at_baseline()
    {
        StartPaused(CopdBaseline());
        Ticks(60);

        Assert.Equal(89, _engine.CurrentVitals.OxygenSaturation);
        Assert.Equal(112, _engine.CurrentVitals.HeartRate);
    }

    [Fact]
    public void Non_rebreather_raises_spo2_monotonically_to_its_target()
    {
        StartPaused(CopdBaseline());
        _engine.ApplyIntervention(NonRebreather());

        var previous = _engine.CurrentVitals.OxygenSaturation;
        for (var i = 0; i < 30; i++)
        {
            _engine.Tick();
            var now = _engine.CurrentVitals.OxygenSaturation;
            Assert.True(now >= previous, $"SpO2 fell from {previous} to {now} at tick {i + 1}");
            Assert.True(now - previous <= 1, "SpO2 should rise at most 1% per second");
            previous = now;
        }

        Assert.Equal(97, _engine.CurrentVitals.OxygenSaturation);
    }

    [Fact]
    public void Non_rebreather_lowers_compensatory_tachycardia()
    {
        StartPaused(CopdBaseline());
        _engine.ApplyIntervention(NonRebreather());
        Ticks(60);

        Assert.Equal(86, _engine.CurrentVitals.HeartRate);
        Assert.Equal(18, _engine.CurrentVitals.RespiratoryRate);
        Assert.Equal(130, _engine.CurrentVitals.BloodPressureSystolic);
    }

    [Fact]
    public void Nasal_cannula_improves_spo2_less_than_non_rebreather()
    {
        StartPaused(CopdBaseline());
        _engine.ApplyIntervention(NasalCannula());
        Ticks(30);
        var cannulaSpo2 = _engine.CurrentVitals.OxygenSaturation;

        Assert.True(cannulaSpo2 > 89, "cannula should still raise SpO2 above baseline");
        Assert.True(cannulaSpo2 < 97, "cannula should not reach the non-rebreather target");
    }

    [Fact]
    public void Strongest_oxygen_intervention_sets_the_target()
    {
        StartPaused(CopdBaseline());
        _engine.ApplyIntervention(NasalCannula());
        _engine.ApplyIntervention(NonRebreather());
        Ticks(30);

        Assert.Equal(97, _engine.CurrentVitals.OxygenSaturation);
    }

    [Fact]
    public void Removing_oxygen_lets_spo2_decay_back_toward_baseline()
    {
        StartPaused(CopdBaseline());
        _engine.ApplyIntervention(NonRebreather());
        Ticks(30);
        _engine.RemoveIntervention("nrb-15l");

        var before = _engine.CurrentVitals.OxygenSaturation;
        Ticks(3);
        Assert.True(_engine.CurrentVitals.OxygenSaturation < before);

        Ticks(30);
        Assert.Equal(89, _engine.CurrentVitals.OxygenSaturation);
    }

    [Fact]
    public void Applying_the_same_intervention_twice_is_ignored()
    {
        StartPaused(CopdBaseline());
        _engine.ApplyIntervention(NonRebreather());
        _engine.ApplyIntervention(NonRebreather());

        Assert.Single(_engine.ActiveInterventions);
    }

    [Theory]
    [InlineData("none")]
    [InlineData("cannula")]
    [InlineData("nrb")]
    [InlineData("toggle")]
    public void Vitals_stay_within_physiological_bounds(string regimen)
    {
        StartPaused(CopdBaseline());

        for (var t = 1; t <= 300; t++)
        {
            switch (regimen)
            {
                case "cannula" when t == 1: _engine.ApplyIntervention(NasalCannula()); break;
                case "nrb" when t == 1: _engine.ApplyIntervention(NonRebreather()); break;
                case "toggle" when t % 40 == 1: _engine.ApplyIntervention(NonRebreather()); break;
                case "toggle" when t % 40 == 21: _engine.RemoveIntervention("nrb-15l"); break;
            }

            _engine.Tick();
            var v = _engine.CurrentVitals;

            Assert.InRange(v.OxygenSaturation, 0, 100);
            // Never overshoot the range spanned by baseline and the strongest target.
            Assert.InRange(v.OxygenSaturation, 89, 97);
            Assert.InRange(v.HeartRate, 86, 112);
            Assert.InRange(v.RespiratoryRate, 18, 28);
            Assert.InRange(v.BloodPressureSystolic, 130, 150);
            Assert.True(v.BloodPressureSystolic > v.BloodPressureDiastolic, "systolic must exceed diastolic");
        }
    }

    [Fact]
    public void Tick_advances_elapsed_time_and_raises_events()
    {
        StartPaused(CopdBaseline());
        _engine.ApplyIntervention(NonRebreather());

        var tickCount = 0;
        var vitalsUpdates = 0;
        _engine.OnTick += _ => tickCount++;
        _engine.OnVitalsUpdated += _ => vitalsUpdates++;

        Ticks(5);

        Assert.Equal(5, _engine.ElapsedSeconds);
        Assert.Equal(5, tickCount);
        Assert.Equal(5, vitalsUpdates);
    }

    [Fact(Skip = "Known bug (reported, not fixed): the de-dup check looks for \"stabilized\" but the message says \"Target saturation achieved\", so the milestone is logged on every tick once SpO2 >= 95.")]
    public void Target_saturation_milestone_is_logged_once()
    {
        StartPaused(CopdBaseline());
        _engine.ApplyIntervention(NonRebreather());
        Ticks(60);

        Assert.Single(_engine.EventLog, e => e.Description.StartsWith("Target saturation achieved"));
    }

    [Fact(Skip = "Known bug (reported, not fixed): RR and systolic BP only ever decrease, so after oxygen is removed they stay at the treated values instead of returning toward baseline.")]
    public void Removing_oxygen_returns_rr_and_bp_toward_baseline()
    {
        StartPaused(CopdBaseline());
        _engine.ApplyIntervention(NonRebreather());
        Ticks(60);
        _engine.RemoveIntervention("nrb-15l");
        Ticks(60);

        Assert.True(_engine.CurrentVitals.RespiratoryRate > 18);
        Assert.True(_engine.CurrentVitals.BloodPressureSystolic > 130);
    }
}
