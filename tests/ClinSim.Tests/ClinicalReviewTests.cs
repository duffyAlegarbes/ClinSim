using System.Text.Json;
using Bunit;
using ClinSim.Components;
using ClinSim.Models;
using ClinSim.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ClinSim.Tests;

/// <summary>
/// Phase 17: every scenario, glossary and anatomy entry carries reviewedBy, reviewedOn and sources[],
/// and "Faculty Verified" appears only with a named reviewer and date.
/// </summary>
public class ClinicalReviewTests : BunitContext
{
    public ClinicalReviewTests()
    {
        Services.AddSingleton(TestHttp.Wwwroot());
        Services.AddSingleton<ScenarioProvider>();
    }

    private static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true };

    /// <summary>(label, entry) for every reviewable entry in the content files.</summary>
    public static TheoryData<string, string> ContentEntries()
    {
        var data = new TheoryData<string, string>();
        foreach (var f in Directory.EnumerateFiles(Path.Combine(TestPaths.Wwwroot, "data", "scenarios"), "*.json"))
            data.Add($"scenario {Path.GetFileName(f)}", File.ReadAllText(f));
        foreach (var (file, key) in new[] { ("glossary.json", "term"), (Path.Combine("anatomy", "manifest.json"), "id") })
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(TestPaths.Wwwroot, "data", file)));
            foreach (var e in doc.RootElement.EnumerateArray())
                data.Add($"{file}: {e.GetProperty(key).GetString()}", e.GetRawText());
        }
        return data;
    }

    [Theory]
    [MemberData(nameof(ContentEntries))]
    public void Every_entry_has_review_fields(string label, string json)
    {
        using var doc = JsonDocument.Parse(json);
        var e = doc.RootElement;
        foreach (var field in new[] { "reviewStatus", "reviewedBy", "reviewedOn", "sources" })
            Assert.True(e.TryGetProperty(field, out _), $"{label}: missing \"{field}\"");
        Assert.Equal(JsonValueKind.Array, e.GetProperty("sources").ValueKind);
        Assert.False(e.TryGetProperty("source", out _), $"{label}: use \"sources\" (array), not \"source\"");
    }

    [Theory]
    [MemberData(nameof(ContentEntries))]
    public void Reviewed_status_needs_a_named_reviewer_date_and_sources(string label, string json)
    {
        var entry = JsonSerializer.Deserialize<ReviewFields>(json, Json)!;
        var verified = entry.IsFacultyVerified();
        Assert.True((entry.ReviewStatus == "reviewed") == verified,
            $"{label}: reviewStatus \"{entry.ReviewStatus}\" but reviewer \"{entry.ReviewedBy}\", date \"{entry.ReviewedOn}\", {entry.Sources.Count} sources");
        if (!verified) Assert.Equal("draft", entry.ReviewStatus);
    }

    [Theory]
    [InlineData("A. Reyes, RN, MAN", "2026-11-30", "GOLD 2025", true)]
    [InlineData(null, "2026-11-30", "GOLD 2025", false)]
    [InlineData("A. Reyes, RN, MAN", null, "GOLD 2025", false)]
    [InlineData("A. Reyes, RN, MAN", "30/11/2026", "GOLD 2025", false)]
    [InlineData("A. Reyes, RN, MAN", "2026-11-30", null, false)]
    [InlineData("  ", "2026-11-30", "GOLD 2025", false)]
    public void Faculty_verified_needs_all_three(string? by, string? on, string? source, bool expected)
    {
        var s = new Scenario { ReviewStatus = "reviewed", ReviewedBy = by, ReviewedOn = on };
        if (source != null) s.Sources.Add(source);
        Assert.Equal(expected, s.IsFacultyVerified());

        var cut = Render<ReviewBadge>(p => p.Add(c => c.Content, s).Add(c => c.ShowReviewer, true));
        Assert.Equal(expected ? "verified" : "draft", cut.Find("[data-review]").GetAttribute("data-review"));
        if (expected)
        {
            Assert.Contains("Faculty Verified", cut.Markup);
            Assert.Contains("A. Reyes, RN, MAN, Nov 30, 2026", cut.Markup);
        }
        else
        {
            Assert.Contains("Draft content", cut.Markup);
            Assert.DoesNotContain("Faculty Verified", cut.Markup);
        }
    }

    [Fact]
    public async Task Case_library_shows_faculty_verified_only_for_signed_off_cases()
    {
        var cut = Render<ClinSim.Pages.Scenarios>();
        cut.WaitForAssertion(() => Assert.NotEmpty(cut.FindAll("[data-case-card]")), TimeSpan.FromSeconds(5));

        var provider = Services.GetRequiredService<ScenarioProvider>();
        var expected = (await provider.GetScenariosAsync()).Count(s => s.IsFacultyVerified());
        Assert.Equal(expected, cut.FindAll("[data-case-card] [data-review=verified]").Count);
        Assert.Equal(cut.FindAll("[data-case-card]").Count, cut.FindAll("[data-case-card] [data-review]").Count);
    }

    [Fact]
    public void Legacy_source_string_becomes_sources_list()
    {
        var s = JsonSerializer.Deserialize<Scenario>("""{"source": "GINA 2023; PAFP Guidelines"}""", Json)!;
        Assert.Equal(new[] { "GINA 2023", "PAFP Guidelines" }, s.Sources);
        Assert.Equal("GINA 2023; PAFP Guidelines", s.Source);
    }

    [Fact]
    public async Task Ai_answers_from_unreviewed_glossary_entries_are_labelled_draft()
    {
        var ai = new CurriculumGroundedAiCompanion(TestHttp.Wwwroot());
        var glossary = await ai.GetGlossaryEntriesAsync();
        var nrb = glossary.Single(g => g.Term.Contains("Non-Rebreather"));

        var answer = await ai.AskCompanionAsync("Why use a non-rebreather?");
        Assert.Equal(!nrb.IsFacultyVerified(), answer.IsDraftContent);
        Assert.Contains(nrb.Sources[0], answer.Citations);
    }

    [Fact]
    public void Clinical_review_checklist_covers_every_case_and_lists_the_copd_flag_first()
    {
        var md = File.ReadAllText(Path.Combine(Directory.GetParent(TestPaths.Wwwroot)!.FullName, "docs", "CLINICAL_REVIEW.md"));
        foreach (var f in Directory.EnumerateFiles(Path.Combine(TestPaths.Wwwroot, "data", "scenarios"), "*.json"))
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(f));
            Assert.Contains($"## {doc.RootElement.GetProperty("title").GetString()}", md);
        }
        var flags = md[md.IndexOf("## Flagged values", StringComparison.Ordinal)..];
        var first = flags.Split('\n').First(l => l.StartsWith("1. "));
        Assert.Contains("Acute Respiratory Distress", first);
        Assert.Contains("88-92%", first);
    }

    private sealed class ReviewFields : IReviewable
    {
        public string ReviewStatus { get; set; } = "";
        public string? ReviewedBy { get; set; }
        public string? ReviewedOn { get; set; }
        public List<string> Sources { get; set; } = new();
        public string? ReviewNotes { get; set; }
    }
}
