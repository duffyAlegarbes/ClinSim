namespace ClinSim.Models;

/// <summary>
/// One finished attempt, saved on this device (IndexedDB "sessions") and uploaded when signed in. The numbers come
/// from CaseScorer over the engine's run. They are the student's own practice record, not a grade.
/// </summary>
public class SimulationResult
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    /// <summary>case | quiz.</summary>
    public string Kind { get; set; } = "case";
    public string ScenarioId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    /// <summary>Percentage of objectives met (or of questions right).</summary>
    public int Score { get; set; }
    public int ObjectivesMet { get; set; }
    public int ObjectivesTotal { get; set; }
    public int CriticalFailures { get; set; }
    public bool Passed { get; set; }
    public int TimeElapsedSeconds { get; set; }
    public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
    public List<LoggedAction> Actions { get; set; } = new();
    public string Reactions { get; set; } = string.Empty;
    public string Reflection { get; set; } = string.Empty;
    public List<FdarNote> Charts { get; set; } = new();
    public List<CarePlan> Plans { get; set; } = new();
    public IsbarHandoff Handoff { get; set; } = new();
    /// <summary>The assigned attempt this run is handed in for, or null for practice.</summary>
    public string? SubmissionId { get; set; }
    /// <summary>The server has this run as assigned work (later notes still go up until it is graded).</summary>
    public bool HandedIn { get; set; }
    /// <summary>Why the server refused the run (the assignment was deleted).</summary>
    public string? HandInError { get; set; }
    /// <summary>False until the server has this version (the attempt, and the latest notes).</summary>
    public bool Synced { get; set; }

    /// <summary>Everything the student wrote, as it is shown and uploaded.</summary>
    public WrittenWork Written() => new() { Reactions = Reactions, Reflection = Reflection, Charts = Charts, Plans = Plans, Handoff = Handoff };
    public void Write(WrittenWork w) => (Reactions, Reflection, Charts, Plans, Handoff) = (w.Reactions, w.Reflection, w.Charts, w.Plans, w.Handoff);
}

/// <summary>An action in an attempt's log: what was done, when (case seconds), and whether its questions were right.</summary>
public sealed record LoggedAction(string Id, int Seconds, bool Correct, IReadOnlyList<string> Wrong);
