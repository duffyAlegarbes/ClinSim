using System.Text.Json;
using Bunit;
using ClinSim.Components;
using ClinSim.Models;

namespace ClinSim.Tests;

/// <summary>Real lung recordings (Fraiwan et al., CC BY 4.0) for the patterns that have one; the rest stay synthesised.</summary>
public class LungSoundTests : BunitContext
{
    private static JsonElement Manifest() =>
        JsonDocument.Parse(File.ReadAllText(Path.Combine(TestPaths.Wwwroot, "audio", "lung", "lung-sounds.json"))).RootElement;

    [Fact]
    public void Every_recorded_pattern_has_an_installed_loop_and_stays_draft()
    {
        var m = Manifest();
        Assert.Equal("draft", m.GetProperty("reviewStatus").GetString());
        Assert.Contains("TODO(faculty)", m.GetProperty("reviewNotes").GetString());
        var patterns = m.GetProperty("sounds").EnumerateArray().Select(s => s.GetProperty("pattern").GetString()!).ToHashSet();
        Assert.Equal(SoundButton.RecordedPatterns.OrderBy(p => p), patterns.OrderBy(p => p));
        foreach (var s in m.GetProperty("sounds").EnumerateArray())
            Assert.True(File.Exists(Path.Combine(TestPaths.Wwwroot, s.GetProperty("file").GetString()!)), s.GetProperty("file").GetString());
    }

    [Theory]
    [InlineData("wheeze", "recording", "Recorded wheeze sound")]
    [InlineData("crackles", "recording", "Recorded crackles sound")]
    [InlineData("diminished", "synthesised", "Synthesised diminished breath sound")]
    [InlineData("absent", "synthesised", "Synthesised absent breath sound")]
    public void The_caption_says_whether_the_sound_is_recorded(string pattern, string source, string text)
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        var cut = Render<SoundButton>(p => p.Add(c => c.Type, "lung").Add(c => c.Pattern, pattern).Add(c => c.Vitals, new PatientVitals()));
        var caption = cut.Find("[data-sound-source]");
        Assert.Equal(source, caption.GetAttribute("data-sound-source"));
        Assert.Contains(text, caption.TextContent);
    }
}
