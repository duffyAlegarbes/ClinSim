using System.Text.Json;
using System.Text.Json.Serialization;

namespace ClinSim.Models;

// The JSON of supabase/migrations/0003_assignments.sql.

/// <summary>An assignment as the instructor sets it up (assign_content).</summary>
public sealed class AssignmentForm
{
    public string ClassId { get; set; } = "";
    public string? ContentId { get; set; }
    public string Kind { get; set; } = "quiz";
    public string Title { get; set; } = "";
    public string Instructions { get; set; } = "";
    public CaseSnapshot? Snapshot { get; set; }
    public DateTime? OpensAt { get; set; }
    public DateTime? ClosesAt { get; set; }
    public int? TimeLimitMinutes { get; set; }
    public int MaxAttempts { get; set; } = 1;
    public bool Shuffle { get; set; } = true;
    /// <summary>after_submit | after_close.</summary>
    public string Rationales { get; set; } = "after_submit";
    public double Points { get; set; } = 100;
    public List<RubricRow> Rubric { get; set; } = new();
}

/// <summary>One criterion for the written part, graded by the instructor.</summary>
public sealed class RubricRow
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..8];
    public string Text { get; set; } = "";
    public double Points { get; set; } = 10;
}

public sealed class CaseSnapshot
{
    public string CaseId { get; set; } = "";
    /// <summary>Only for an instructor's case; built-in cases are already in the app.</summary>
    public JsonElement? Body { get; set; }
    public CaseKey Key { get; set; } = new();
}

/// <summary>What the server needs to check a case log: the same objectives and critical actions the debrief uses.</summary>
public sealed class CaseKey
{
    public List<KeyObjective> Objectives { get; set; } = new();
    public List<KeyCritical> Critical { get; set; } = new();
    /// <summary>Safety questions, as "action:question". A wrong answer fails the case.</summary>
    public List<string> Checks { get; set; } = new();
    public List<string> Continuous { get; set; } = new();
    /// <summary>Action names, for the reports.</summary>
    public Dictionary<string, string> Labels { get; set; } = new();

    /// <summary>From a resolved case (CaseService.Resolve).</summary>
    public static CaseKey From(CaseDefinition def) => new()
    {
        Objectives = def.Objectives.Select(o => new KeyObjective(o.Id, o.Text, o.Evidence, o.AfterAny, o.WithinSeconds)).ToList(),
        Critical = def.CriticalActions.Select(c => new KeyCritical(c.Id, c.Kind, c.ActionIds.ToList(), c.WithinSeconds, c.Reason)).ToList(),
        Checks = def.Actions.SelectMany(a => a.Choices.Where(c => c.Critical).Select(c => $"{a.Id}:{c.Id}")).ToList(),
        Continuous = def.Actions.Where(a => a.Continuous).Select(a => a.Id).ToList(),
        Labels = def.Actions.ToDictionary(a => a.Id, a => a.Label),
    };
}

public sealed record KeyObjective(string Id, string Text, List<string> Evidence, List<string> AfterAny, int? WithinSeconds);
public sealed record KeyCritical(string Id, string Kind, List<string> Actions, int? WithinSeconds, string Reason);

/// <summary>A row of class_assignments.</summary>
public sealed class ClassAssignment
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Kind { get; set; } = "";
    public bool Reviewed { get; set; }
    public DateTime OpensAt { get; set; }
    public DateTime? ClosesAt { get; set; }
    public int? TimeLimitMinutes { get; set; }
    public int MaxAttempts { get; set; }
    public double Points { get; set; }
    public double WrittenPoints { get; set; }
    public int Submitted { get; set; }
    public int ToGrade { get; set; }
}

/// <summary>An assignment for the signed-in student (my_assignments).</summary>
public sealed class MyAssignment
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Kind { get; set; } = "";
    public string ClassName { get; set; } = "";
    public string Instructions { get; set; } = "";
    public bool Reviewed { get; set; }
    public DateTime OpensAt { get; set; }
    public DateTime? ClosesAt { get; set; }
    public int? TimeLimitMinutes { get; set; }
    public int MaxAttempts { get; set; }
    public double Points { get; set; }
    public double WrittenPoints { get; set; }
    public string? CaseId { get; set; }
    /// <summary>An attempt is started and not handed in.</summary>
    public bool Open { get; set; }
    public List<MyAttempt> Attempts { get; set; } = new();

    [JsonIgnore] public double MaxPoints => Points + WrittenPoints;
    [JsonIgnore] public bool Closed => ClosesAt is { } c && c.ToUniversalTime() < DateTime.UtcNow;
    [JsonIgnore] public bool CanStart => Open || (!Closed && Attempts.Count < MaxAttempts);
    /// <summary>Still to do: nothing handed in, and there is time.</summary>
    [JsonIgnore] public bool ToDo => Open || (!Closed && Attempts.Count == 0);
    [JsonIgnore] public MyAttempt? Best => Attempts.OrderByDescending(a => a.Total).FirstOrDefault();
    [JsonIgnore] public string Status => Open ? "Started" : Attempts.Count == 0 ? (Closed ? "Missed" : "To do") : Best!.Pending ? "Waiting for grading" : "Done";
}

public sealed class MyAttempt
{
    public string Id { get; set; } = "";
    public int AttemptNo { get; set; }
    public DateTime SubmittedAt { get; set; }
    public bool Late { get; set; }
    public double AutoPoints { get; set; }
    public double? WrittenScore { get; set; }
    public bool Pending { get; set; }
    [JsonIgnore] public double Total => AutoPoints + (WrittenScore ?? 0);
}

/// <summary>A started attempt (start_assignment). Quiz items carry no answers.</summary>
public sealed class StartedAttempt
{
    public string Id { get; set; } = "";
    public int AttemptNo { get; set; }
    public string Kind { get; set; } = "";
    public string Title { get; set; } = "";
    public string Instructions { get; set; } = "";
    public int? SecondsLeft { get; set; }
    public Dictionary<string, List<int>> Answers { get; set; } = new();
    public List<RubricRow> Rubric { get; set; } = new();
    public string? CaseId { get; set; }
    public JsonElement? CaseBody { get; set; }
    public List<PaperItem>? Items { get; set; }
}

public sealed class PaperItem
{
    public string Id { get; set; } = "";
    public string Kind { get; set; } = "single";
    public string Stem { get; set; } = "";
    public List<string> Options { get; set; } = new();
}

/// <summary>A finished attempt with its grade (my_submission).</summary>
public sealed class FinishedAttempt
{
    public string AssignmentId { get; set; } = "";
    public string Title { get; set; } = "";
    public string Kind { get; set; } = "";
    public int AttemptNo { get; set; }
    public DateTime SubmittedAt { get; set; }
    public bool Late { get; set; }
    public double Points { get; set; }
    public double AutoPoints { get; set; }
    public int Right { get; set; }
    public int Total { get; set; }
    public List<RubricRow> Rubric { get; set; } = new();
    public Dictionary<string, double>? Scores { get; set; }
    public double? WrittenScore { get; set; }
    public string Comment { get; set; } = "";
    public bool Graded { get; set; }
    public WrittenWork Written { get; set; } = new();
    public bool AnswersShown { get; set; }
    public DateTime? AnswersFrom { get; set; }
    public List<ReviewedItem>? Items { get; set; }
}

public sealed class ReviewedItem
{
    public string Id { get; set; } = "";
    public string Stem { get; set; } = "";
    public List<string> Options { get; set; } = new();
    public List<int> Correct { get; set; } = new();
    public List<int> Chosen { get; set; } = new();
    public bool Right { get; set; }
    public string Rationale { get; set; } = "";
    public string Reference { get; set; } = "";
}

/// <summary>What the student wrote, for the instructor to grade.</summary>
public sealed class WrittenWork
{
    public string Reactions { get; set; } = "";
    public string Reflection { get; set; } = "";
}

/// <summary>A row of grading_queue.</summary>
public sealed class GradingRow
{
    public string Id { get; set; } = "";
    public string Assignment { get; set; } = "";
    public string Kind { get; set; } = "";
    public string Student { get; set; } = "";
    public int AttemptNo { get; set; }
    public DateTime SubmittedAt { get; set; }
    public bool Late { get; set; }
    public WrittenWork Written { get; set; } = new();
    public List<RubricRow> Rubric { get; set; } = new();
    public Dictionary<string, double>? Scores { get; set; }
    public string Comment { get; set; } = "";
    public double AutoScore { get; set; }
    public double Points { get; set; }
    public GradeResult? Result { get; set; }
}

/// <summary>The server's automatic result: questions right, or objectives met and critical errors.</summary>
public sealed class GradeResult
{
    public int Right { get; set; }
    public int Total { get; set; }
    public bool Passed { get; set; }
    public List<ItemResult> Items { get; set; } = new();
    public List<ObjectiveMet> Objectives { get; set; } = new();
    public List<string> Critical { get; set; } = new();
}

public sealed record ItemResult(string Id, List<int> Chosen, bool Right);
public sealed record ObjectiveMet(string Id, bool Met);

public sealed class Gradebook
{
    public List<GradebookColumn> Assignments { get; set; } = new();
    public List<GradebookRow> Students { get; set; } = new();
}

public sealed class GradebookColumn
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Kind { get; set; } = "";
    public double Points { get; set; }
    public double WrittenPoints { get; set; }
    [JsonIgnore] public double Max => Points + WrittenPoints;
}

public sealed class GradebookRow
{
    public string Id { get; set; } = "";
    public string FullName { get; set; } = "";
    public string StudentNumber { get; set; } = "";
    public Dictionary<string, GradebookCell> Cells { get; set; } = new();
}

public sealed class GradebookCell
{
    public double Score { get; set; }
    public bool Pending { get; set; }
    public bool Late { get; set; }
    public int Attempts { get; set; }
}

/// <summary>First attempts of an assignment with the key (assignment_results), for the analysis.</summary>
public sealed class AssignmentResults
{
    public string Title { get; set; } = "";
    public string Kind { get; set; } = "";
    public List<QuizItem>? Items { get; set; }
    public CaseKey? Key { get; set; }
    public List<ResultRow> Attempts { get; set; } = new();
}

public sealed class ResultRow
{
    public string Student { get; set; } = "";
    public double Score { get; set; }
    public GradeResult? Result { get; set; }
    public List<LoggedAction>? Log { get; set; }
}

/// <summary>Right answers in one PNLE area on one day.</summary>
public sealed class MasteryRow
{
    public string Student { get; set; } = "";
    public string StudentId { get; set; } = "";
    public string Area { get; set; } = "";
    public string Day { get; set; } = "";
    public int Right { get; set; }
    public int Total { get; set; }
}
