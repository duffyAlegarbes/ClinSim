using Bunit;
using ClinSim.Components;
using ClinSim.Models;
using ClinSim.Services;

namespace ClinSim.Tests;

public class VitalsMonitorTests : BunitContext
{
    private (BunitJSModuleInterop Module, BunitJSModuleInterop Monitor) SetUp()
    {
        var module = JSInterop.SetupModule("./js/waveforms.js");
        module.Mode = JSRuntimeMode.Loose;
        var monitor = module.SetupModule(i => i.Identifier == "createMonitor");
        monitor.Mode = JSRuntimeMode.Loose;
        return (module, monitor);
    }

    private static PatientVitals Copd() => new()
    {
        HeartRate = 112, RespiratoryRate = 28, OxygenSaturation = 89,
        BloodPressureSystolic = 150, BloodPressureDiastolic = 95,
    };

    [Fact]
    public void Creates_one_monitor_with_four_traces_and_sends_the_engine_vitals()
    {
        var (module, monitor) = SetUp();

        var cut = Render<VitalsMonitor>(p => p.Add(c => c.Vitals, Copd()));

        cut.WaitForAssertion(() => Assert.Single(monitor.Invocations["setVitals"]));
        Assert.Single(module.Invocations["createMonitor"]);
        Assert.Equal(new[] { "ecg", "resp", "pleth", "art" },
            monitor.Invocations["addTrace"].Select(i => (string)i.Arguments[1]!).ToArray());
        var sent = Assert.IsType<WaveformVitals>(monitor.Invocations["setVitals"][0].Arguments[0]);
        Assert.Equal(new WaveformVitals(112, 28, 89, 150, 95), sent);
    }

    [Fact]
    public void Shows_engine_numbers_including_the_arterial_header()
    {
        SetUp();

        var cut = Render<VitalsMonitor>(p => p.Add(c => c.Vitals, Copd()));

        Assert.Equal("112", cut.Find("[data-vital=ecg]").TextContent);
        Assert.Equal("28", cut.Find("[data-vital=resp]").TextContent);
        Assert.Equal("89", cut.Find("[data-vital=pleth]").TextContent);
        Assert.Equal("150/95", cut.Find("[data-vital=art]").TextContent);
        Assert.Contains("MAP 113 mmHg", cut.Markup);
        Assert.Equal(4, cut.FindAll("canvas[data-waveform]").Count);
    }

    [Fact]
    public void Resends_vitals_only_when_they_change()
    {
        var (_, monitor) = SetUp();
        var vitals = Copd();
        var cut = Render<VitalsMonitor>(p => p.Add(c => c.Vitals, vitals));
        cut.WaitForAssertion(() => Assert.Single(monitor.Invocations["setVitals"]));

        cut.Render(p => p.Add(c => c.Vitals, vitals)); // same numbers
        Assert.Single(monitor.Invocations["setVitals"]);

        vitals.HeartRate = 96;
        cut.Render(p => p.Add(c => c.Vitals, vitals));
        cut.WaitForAssertion(() => Assert.Equal(2, monitor.Invocations["setVitals"].Count));
        Assert.Equal(96, ((WaveformVitals)monitor.Invocations["setVitals"][1].Arguments[0]!).Hr);
        Assert.Equal("96", cut.Find("[data-vital=ecg]").TextContent);
    }

    [Fact]
    public async Task Disposes_the_monitor()
    {
        var (_, monitor) = SetUp();
        var cut = Render<VitalsMonitor>(p => p.Add(c => c.Vitals, Copd()));
        cut.WaitForAssertion(() => Assert.Single(monitor.Invocations["setVitals"]));

        await cut.Instance.DisposeAsync();

        Assert.Single(monitor.Invocations["dispose"]);
    }
}

public class WaveformVitalsTests
{
    [Fact]
    public void Maps_engine_vitals()
    {
        var v = new PatientVitals { HeartRate = 75, RespiratoryRate = 16, OxygenSaturation = 98, BloodPressureSystolic = 120, BloodPressureDiastolic = 80 };
        Assert.Equal(new WaveformVitals(75, 16, 98, 120, 80), WaveformVitals.FromVitals(v));
    }

    [Theory]
    [InlineData(120, 80, 93)]  // 93.3
    [InlineData(150, 95, 113)] // 113.3
    [InlineData(90, 61, 71)]   // 70.7
    public void Map_is_sbp_plus_twice_dbp_over_three(int sbp, int dbp, int map)
    {
        Assert.Equal(map, new WaveformVitals(0, 0, 0, sbp, dbp).Map);
    }
}
