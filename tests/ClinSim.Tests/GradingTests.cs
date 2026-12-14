using System.IO.Compression;
using System.Text.Json;
using System.Xml.Linq;
using ClinSim.Models;
using ClinSim.Services;

namespace ClinSim.Tests;

/// <summary>Grading and analytics (Batch 2, Phase 25).</summary>
public class GradingTests
{
    // ---------- the server grades like the app ----------

    /// <summary>
    /// Runs every built-in case four ways in the engine and writes key, log and result to fixtures/case-grading.json.
    /// tools/test-database.mjs then checks that the database function gives the same results. If this test fails because
    /// cases or scoring changed, run it once with UPDATE_FIXTURES=1 and commit the file.
    /// </summary>
    [Fact]
    public async Task The_grading_fixture_matches_the_engine()
    {
        var cases = new CaseService(TestHttp.Wwwroot());
        var scenarios = new ScenarioProvider(TestHttp.Wwwroot());
        var runs = new List<object>();
        foreach (var id in CaseService.CaseIds)
        {
            var scenario = (await scenarios.GetScenarioByIdAsync(id))!;
            var def = (await cases.GetCaseAsync(id, scenario.Patient))!;
            var good = def.Objectives.OrderBy(o => o.AfterAny.Count).SelectMany(o => o.AfterAny.Take(1).Concat(o.Evidence)).Distinct()
                .Concat(def.CriticalActions.Where(c => c.Kind == "must-do").Select(c => c.ActionIds.First())).ToList();
            var again = def.Objectives.Where(o => o.AfterAny.Count > 0).SelectMany(o => o.Evidence).ToList();
            runs.Add(Run("all right", good.Concat(again), right: true, wait: 1, end: 1));
            runs.Add(Run("slow", good.Concat(again), right: true, wait: 45, end: 1));
            runs.Add(Run("wrong answers", good.Concat(again), right: false, wait: 2, end: 1));
            runs.Add(Run("wrong actions, then nothing", def.Actions.Where(a => a.Distractor).Select(a => a.Id), right: true, wait: 3, end: 700));

            object Run(string name, IEnumerable<string> actions, bool right, int wait, int end)
            {
                using var engine = new PhysiologyEngine();
                engine.LoadCase(def, scenario.Patient.Vitals, scenario.Title);
                engine.Pause();
                foreach (var a in actions)
                {
                    var answers = new ChoiceAnswers();
                    foreach (var c in def.Action(a)!.Choices) answers[c.Id] = c.Options.FindIndex(o => o.Correct == right);
                    engine.Perform(a, answers);
                    for (var i = 0; i < wait; i++) engine.Tick();
                }
                for (var i = 0; i < end; i++) engine.Tick();
                engine.EndCase();
                var report = CaseScorer.Score(engine);
                return new
                {
                    name = $"{id}: {name}", key = CaseKey.From(def), log = CaseScorer.ToResult(report, engine).Actions, elapsed = report.ElapsedSeconds,
                    met = report.Objectives.Where(o => o.Met).Select(o => o.Objective.Id), critical = report.CriticalFailures.Select(c => c.Id).Order(StringComparer.Ordinal), passed = report.Passed,
                };
            }
        }
        var json = JsonSerializer.Serialize(runs, BackendClient.Json).Replace("},{\"name\"", "},\n{\"name\"") + "\n";
        var path = Path.Combine(TestPaths.Wwwroot, "..", "tests", "ClinSim.Tests", "fixtures", "case-grading.json");
        if (Environment.GetEnvironmentVariable("UPDATE_FIXTURES") == "1")
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, json);
        }
        Assert.Equal(File.ReadAllText(path).ReplaceLineEndings("\n"), json);
    }

    // ---------- item analysis, worked out by hand ----------

    private static ResultRow Student(string name, double score, params (string Id, int Chosen, bool Right)[] items) => new()
    {
        Student = name, Score = score, Result = new() { Items = items.Select(i => new ItemResult(i.Id, i.Chosen < 0 ? new() : new() { i.Chosen }, i.Right)).ToList() },
    };

    [Fact]
    public void Item_analysis_matches_a_hand_computed_sample()
    {
        // 10 students, best first. 27% of 10 = 2.7, so the groups are the top 3 and the bottom 3.
        // q1 (key 0): right for students 1-7. Difficulty 7/10. Upper 3/3, lower 0/3: discrimination 1.
        // q2 (key 1): right for students 1, 2, 4, 8. Difficulty 4/10. Upper 2/3, lower 1/3: discrimination 1/3.
        // q3 (key 0): right for students 8, 9, 10 only. Difficulty 3/10. Upper 0/3, lower 3/3: discrimination -1.
        var q1 = new QuizItem { Id = "q1", Options = new() { "a", "b" }, Correct = new() { 0 } };
        var q2 = new QuizItem { Id = "q2", Options = new() { "a", "b", "c" }, Correct = new() { 1 } };
        var q3 = new QuizItem { Id = "q3", Options = new() { "a", "b" }, Correct = new() { 0 } };
        var rows = Enumerable.Range(1, 10).Select(n => Student($"s{n}", (11 - n) / 10.0,
            ("q1", n <= 7 ? 0 : 1, n <= 7),
            ("q2", n is 1 or 2 or 4 or 8 ? 1 : n == 10 ? -1 : n % 2 == 0 ? 0 : 2, n is 1 or 2 or 4 or 8),
            ("q3", n >= 8 ? 0 : 1, n >= 8))).Reverse().ToList();

        var stats = Analytics.Items(new[] { q1, q2, q3 }, rows);
        Assert.Equal(new[] { 0.7, 0.4, 0.3 }, stats.Select(s => Math.Round(s.Difficulty, 6)));
        Assert.Equal(new[] { 1.0, Math.Round(1 / 3.0, 6), -1.0 }, stats.Select(s => Math.Round(s.Discrimination!.Value, 6)));
        Assert.Equal(new[] { 7, 3 }, stats[0].Chosen);
        Assert.Equal(new[] { 1, 4, 4 }, stats[1].Chosen); // a: 6. b: 1, 2, 4, 8. c: 3, 5, 7, 9. Blank: 10.
        Assert.Equal(1, stats[1].Blank);
        Assert.StartsWith("Check the key", stats[2].Advice);
    }

    [Fact]
    public void Small_classes_get_no_discrimination_index()
    {
        var q = new QuizItem { Id = "q", Options = new() { "a", "b" }, Correct = new() { 0 } };
        Assert.Null(Analytics.Items(new[] { q }, new[] { Student("a", 1, ("q", 0, true)) })[0].Discrimination);
        Assert.Equal(0, Analytics.Items(new[] { q }, Array.Empty<ResultRow>())[0].Difficulty);
    }

    [Fact]
    public void Case_analysis_ranks_what_was_missed()
    {
        var key = new CaseKey
        {
            Objectives = { new("o1", "Give oxygen", new() { "oxygen" }, new(), null), new("o2", "Assess", new() { "vitals" }, new(), null) },
            Critical = { new("c1", "must-do", new() { "oxygen" }, 60, "r") },
            Labels = new() { ["oxygen"] = "Oxygen mask", ["vitals"] = "Vital signs" },
        };
        ResultRow Row(bool oxygen) => new()
        {
            Result = new() { Objectives = { new("o1", oxygen), new("o2", true) }, Critical = oxygen ? new() : new() { "c1", "drug:dose" } },
            Log = new List<LoggedAction> { new("vitals", 1, true, Array.Empty<string>()) }.Concat(oxygen ? new[] { new LoggedAction("oxygen", 5, true, Array.Empty<string>()) } : []).ToList(),
        };
        var stats = Analytics.Case(key, new[] { Row(true), Row(false), Row(false) });
        Assert.Equal(new MissCount("Give oxygen", 2, 3), Assert.Single(stats.MissedObjectives));
        Assert.Equal("Oxygen mask", Assert.Single(stats.MissedActions).Text);
        Assert.Equal(new[] { "Oxygen mask: not done in time", "drug: wrong answer in the safety check" }, stats.CriticalErrors.Select(c => c.Text));
    }

    [Fact]
    public void Mastery_adds_up_per_area_and_keeps_the_days_in_order()
    {
        var m = Analytics.Mastery(new MasteryRow[] { new() { Area = "NP2", Day = "2026-02-01", Right = 3, Total = 4 }, new() { Area = "NP1", Day = "2026-01-01", Right = 1, Total = 1 }, new() { Area = "NP2", Day = "2026-01-01", Right = 0, Total = 4 } });
        Assert.Equal(new[] { "NP1", "NP2" }, m.Select(x => x.Area));
        Assert.Equal((0.375, 8), (m[1].Share, m[1].Total));
        Assert.Equal(new[] { 0, 0.75 }, m[1].Trend.Select(t => t.Share));
    }

    // ---------- gradebook files ----------

    private static Gradebook Book() => new()
    {
        Assignments = { new() { Id = "a", Title = "Quiz 1, part A", Points = 30 }, new() { Id = "b", Title = "Case", Points = 50, WrittenPoints = 10 } },
        Students =
        {
            new() { FullName = "Peña, Ana", StudentNumber = "2023-1", Cells = new() { ["a"] = new() { Score = 22.5 }, ["b"] = new() { Score = 50, Pending = true } } },
            new() { FullName = "=HYPERLINK(1)", StudentNumber = "2" },
        },
    };

    [Fact]
    public void Csv_quotes_names_and_never_holds_a_formula()
    {
        var lines = GradebookFiles.Csv(Book()).TrimStart('﻿').Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal("Student,Student number,\"Quiz 1, part A\",Case,Total", lines[0]);
        Assert.Equal("Maximum points,,30,60,90", lines[1]);
        Assert.Equal("\"Peña, Ana\",2023-1,22.5,50 (written part not graded),72.5", lines[2]);
        Assert.StartsWith("'=HYPERLINK(1),2,,,0", lines[3]);
    }

    [Fact]
    public void Excel_file_is_a_valid_package_with_the_same_table()
    {
        using var zip = new ZipArchive(new MemoryStream(GradebookFiles.Xlsx(Book())));
        Assert.Equal(5, zip.Entries.Count);
        foreach (var e in zip.Entries) { using var s = e.Open(); XDocument.Load(s); }
        using var stream = zip.GetEntry("xl/worksheets/sheet1.xml")!.Open();
        var rows = XDocument.Load(stream).Descendants().Where(x => x.Name.LocalName == "row").Select(r => r.Elements().Select(c => c.Value).ToList()).ToList();
        Assert.Equal(new[] { "Peña, Ana", "2023-1", "22.5", "50 (written part not graded)", "72.5" }, rows[2]);
        Assert.Equal("=HYPERLINK(1)", rows[3][0]); // text cells are never formulas in Excel
    }
}
