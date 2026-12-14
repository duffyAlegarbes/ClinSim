using System.Text.Json;

namespace ClinSim.Models;

public static class ContentKind
{
    public const string Case = "case";
    public const string Quiz = "quiz";
    public const string Deck = "deck";
    public const string Note = "note";

    public static string Label(string kind) => kind switch { Case => "Case", Quiz => "Quiz", Deck => "Flashcard deck", Note => "Anatomy note", _ => kind };
}

/// <summary>A row from my_content, review_queue or get_content (supabase/migrations/0002_content.sql).</summary>
public sealed class ContentRow
{
    public string Id { get; set; } = "";
    public string Kind { get; set; } = "";
    public string Title { get; set; } = "";
    /// <summary>draft | in_review | published.</summary>
    public string Status { get; set; } = "draft";
    public int Version { get; set; }
    public List<string> Sources { get; set; } = new();
    public string ReviewComment { get; set; } = "";
    public int? PublishedVersion { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string? Author { get; set; }
    public bool Mine { get; set; }
    public JsonElement? Body { get; set; }

    public string StatusLabel => Status switch
    {
        "published" => "Published",
        "in_review" => "Waiting for review",
        _ => PublishedVersion != null ? "Published, with newer changes in draft" : "Draft",
    };
}

/// <summary>Reviewed content that students use.</summary>
public sealed class PublishedContent
{
    public string Id { get; set; } = "";
    public string Kind { get; set; } = "";
    public int Version { get; set; }
    public string Title { get; set; } = "";
    public JsonElement Body { get; set; }
    public List<string> Sources { get; set; } = new();
    public string Author { get; set; } = "";
    public string ReviewedBy { get; set; } = "";
    public string ReviewedOn { get; set; } = "";
}

/// <summary>An instructor's case: the briefing and what the engine runs, as in data/scenarios and data/cases.</summary>
public sealed class AuthoredCase
{
    public Scenario Scenario { get; set; } = new();
    public CaseDefinition Case { get; set; } = new();
}

/// <summary>A published deck: cards as in a shared deck file.</summary>
public sealed class AuthoredDeck
{
    public string Description { get; set; } = "";
    public List<AuthoredCard> Cards { get; set; } = new();
}

public sealed class AuthoredCard
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Kind { get; set; } = CardKind.Basic;
    public string Front { get; set; } = "";
    public string Back { get; set; } = "";
    public int ClozeIndex { get; set; }
    public string? NoteId { get; set; }
    public List<string> Options { get; set; } = new();
    public int CorrectOption { get; set; }
    public List<string> Tags { get; set; } = new();
    public string? NpArea { get; set; }

    /// <summary>The id joins both, so a schedule stays with its card when a new version is published.</summary>
    public Flashcard ToFlashcard(string deckId) => new()
    {
        Id = $"{deckId}:{Id}", DeckId = deckId, Kind = Kind, Front = Front, Back = Back, ClozeIndex = ClozeIndex, NoteId = NoteId,
        Options = new(Options), CorrectOption = CorrectOption, Tags = new(Tags), NpArea = NpArea,
    };

    public static AuthoredCard From(Flashcard c) => new()
    {
        Id = c.Id, Kind = c.Kind, Front = c.Front, Back = c.Back, ClozeIndex = c.ClozeIndex, NoteId = c.NoteId,
        Options = new(c.Options), CorrectOption = c.CorrectOption, Tags = new(c.Tags), NpArea = c.NpArea,
    };
}

/// <summary>An anatomy note with the parts of the whole-body model it covers (node names in body-catalog.json).</summary>
public sealed class AuthoredNote
{
    public AnatomyStructure Structure { get; set; } = new();
    public List<string> Parts { get; set; } = new();
}

public sealed class Quiz
{
    public string Description { get; set; } = "";
    public List<QuizItem> Items { get; set; } = new();
}

public sealed class QuizItem
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..12];
    /// <summary>single | multiple | truefalse.</summary>
    public string Kind { get; set; } = "single";
    public string Stem { get; set; } = "";
    public List<string> Options { get; set; } = new();
    /// <summary>Indexes of the right options. Never sent to a student before they submit.</summary>
    public List<int> Correct { get; set; } = new();
    public string Rationale { get; set; } = "";
    public string Reference { get; set; } = "";
    /// <summary>PNLE area, NP1 to NP5 (see <see cref="PnleArea"/>).</summary>
    public string NpArea { get; set; } = "";
    public string Competency { get; set; } = "";
    public string KeyArea { get; set; } = "";
    /// <summary>easy | moderate | difficult, as the author expects it. The item analysis shows the real one.</summary>
    public string Difficulty { get; set; } = "moderate";

    public static string KindLabel(string kind) => kind switch { "multiple" => "Multiple answers", "truefalse" => "True or false", _ => "Single answer" };
}

/// <summary>
/// The 11 Key Areas of Responsibility of the 2005 Core Competency Standards for Nursing Practice in the Philippines.
/// TODO(faculty): confirm the school tags items with these, and not with the 2012 National Nursing Core Competency Standards.
/// </summary>
public static class KeyAreas
{
    public static readonly IReadOnlyList<string> All = new[]
    {
        "Safe and quality nursing care", "Management of resources and environment", "Health education", "Legal responsibility",
        "Ethico-moral responsibility", "Personal and professional development", "Quality improvement", "Research",
        "Record management", "Communication", "Collaboration and teamwork",
    };
}

/// <summary>Something to fix before review. <see cref="Blocks"/> false: advice only.</summary>
public sealed record ContentProblem(string Where, string Message, bool Blocks = true);
