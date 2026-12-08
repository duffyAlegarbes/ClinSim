using ClinSim.Models;
using ClinSim.Services;

namespace ClinSim.Tests;

public class ViewerPhysiologyTests
{
    [Fact]
    public void Copies_engine_vitals_unchanged()
    {
        var v = new PatientVitals { HeartRate = 112, RespiratoryRate = 28, OxygenSaturation = 89 };
        var p = ViewerPhysiology.FromVitals(v);
        Assert.Equal((112, 28, 89), (p.Hr, p.Rr, p.Spo2));
    }

    [Theory]
    [InlineData(12, 0.0)]
    [InlineData(16, 0.0)]
    [InlineData(28, 0.5)]
    [InlineData(40, 1.0)]
    [InlineData(60, 1.0)]
    public void Effort_scales_with_respiratory_rate(int rr, double expected)
    {
        var p = ViewerPhysiology.FromVitals(new PatientVitals { RespiratoryRate = rr, WorkOfBreathing = "Normal" });
        Assert.Equal(expected, p.Effort, 3);
    }

    [Fact]
    public void Labored_breathing_raises_effort_to_at_least_half()
    {
        var p = ViewerPhysiology.FromVitals(new PatientVitals { RespiratoryRate = 18, WorkOfBreathing = "Intercostal retractions" });
        Assert.Equal(0.5, p.Effort, 3);
    }
}
