using Bunit;
using ClinSim.Components;
using ClinSim.Models;

namespace ClinSim.Tests;

public class EventLogTimelineTests : BunitContext
{
    [Fact]
    public void Shows_empty_state_when_there_are_no_events()
    {
        var cut = Render<EventLogTimeline>(p => p.Add(c => c.Events, new List<SimEvent>()));

        Assert.Contains("0 events recorded", cut.Markup);
        Assert.Contains("Awaiting initial clinician actions", cut.Markup);
    }

    [Fact]
    public void Renders_each_event_with_time_source_and_severity_style()
    {
        var events = new List<SimEvent>
        {
            new() { TimestampSeconds = 75, SourceEntity = "Trainee", Description = "Applied intervention", Severity = "Success" },
            new() { TimestampSeconds = 5, SourceEntity = "System", Description = "Scenario initialized", Severity = "Warning" },
        };

        var cut = Render<EventLogTimeline>(p => p.Add(c => c.Events, events));

        Assert.Contains("2 events recorded", cut.Markup);
        Assert.Contains("[01:15]", cut.Markup);
        Assert.Contains("[00:05]", cut.Markup);
        Assert.Contains("Trainee:", cut.Markup);
        Assert.Single(cut.FindAll("div.bg-emerald-50\\/70"));
        Assert.Single(cut.FindAll("div.bg-amber-50\\/70"));
        Assert.DoesNotContain("Awaiting initial clinician actions", cut.Markup);
    }
}
