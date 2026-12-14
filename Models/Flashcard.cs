namespace ClinSim.Models;

/// <summary>
/// A flashcard (Batch 2, Phase 22). Three kinds: basic (front and back), cloze (<c>{{c1::text}}</c> in
/// <see cref="Front"/>, one card per deletion number) and multiple choice (question in <see cref="Front"/>,
/// options, the correct one, and the rationale in <see cref="Back"/>). Each card keeps its own SM-2 schedule.
/// </summary>
public class Flashcard
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string DeckId { get; set; } = FlashcardDeck.StarterId;
    /// <summary>basic | cloze | mcq.</summary>
    public string Kind { get; set; } = CardKind.Basic;
    public string Front { get; set; } = string.Empty;
    /// <summary>The answer (basic), extra notes (cloze) or the rationale (multiple choice).</summary>
    public string Back { get; set; } = string.Empty;
    /// <summary>Cloze: the deletion number this card asks for. Cards of one cloze note share <see cref="NoteId"/>.</summary>
    public int ClozeIndex { get; set; }
    public string? NoteId { get; set; }
    /// <summary>Multiple choice options and the index of the correct one.</summary>
    public List<string> Options { get; set; } = new();
    public int CorrectOption { get; set; }

    public List<string> Tags { get; set; } = new();
    /// <summary>PNLE Nursing Practice area, NP1 to NP5 (see <see cref="PnleArea"/>), or null.</summary>
    public string? NpArea { get; set; }
    /// <summary>Linked case (scenario id) and body structure (node name and label), all optional.</summary>
    public string? CaseId { get; set; }
    public string? Structure { get; set; }
    public string? StructureLabel { get; set; }

    public string Category { get; set; } = "Physiological Integrity";
    /// <summary>Case title shown on the card (and matched by the body's "Used in").</summary>
    public string SourceCaseLink { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // SuperMemo SM-2 Parameters
    public double EaseFactor { get; set; } = 2.5; // Default 2.5
    public int IntervalDays { get; set; } = 0;
    public int Repetitions { get; set; } = 0;
    public DateTime DueDate { get; set; } = DateTime.UtcNow;

    public bool IsDue => DateTime.UtcNow >= DueDate;

    public void ProcessReview(int grade) // Grade: 0 (Blackout), 3 (Good), 5 (Easy)
    {
        // SM-2 Ease Factor calculation: EF' = EF + (0.1 - (5 - grade) * (0.08 + (5 - grade) * 0.02))
        EaseFactor = Math.Max(1.3, EaseFactor + (0.1 - (5 - grade) * (0.08 + (5 - grade) * 0.02)));

        if (grade < 3)
        {
            Repetitions = 0;
            IntervalDays = 1;
        }
        else
        {
            Repetitions++;
            if (Repetitions == 1)
                IntervalDays = 1;
            else if (Repetitions == 2)
                IntervalDays = 6;
            else
                IntervalDays = (int)Math.Round(IntervalDays * EaseFactor);
        }

        DueDate = DateTime.UtcNow.AddDays(IntervalDays);
    }

    /// <summary>A copy of the content only (new id, fresh schedule), for export and import.</summary>
    public Flashcard CloneContent(string deckId) => new()
    {
        DeckId = deckId, Kind = Kind, Front = Front, Back = Back, ClozeIndex = ClozeIndex, NoteId = NoteId,
        Options = new(Options), CorrectOption = CorrectOption, Tags = new(Tags), NpArea = NpArea, CaseId = CaseId,
        Structure = Structure, StructureLabel = StructureLabel, Category = Category, SourceCaseLink = SourceCaseLink,
    };
}

public static class CardKind
{
    public const string Basic = "basic";
    public const string Cloze = "cloze";
    public const string Mcq = "mcq";

    public static string Label(string kind) => kind switch
    {
        Cloze => "Cloze",
        Mcq => "Multiple choice",
        _ => "Basic",
    };
}

/// <summary>A deck. The starter deck is built in and read-only; students own the rest and reviewed instructor decks are read-only too.</summary>
public class FlashcardDeck
{
    public const string StarterId = "starter";
    public const string MyCardsName = "My cards";

    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    /// <summary>starter | student | instructor.</summary>
    public string Owner { get; set; } = "student";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Who wrote and reviewed an instructor deck.</summary>
    public string? Credit { get; set; }

    public bool ReadOnly => Owner != "student";
}

/// <summary>
/// PNLE Nursing Practice areas, as titled in the PRC Board of Nursing examination programme
/// (Nurse Licensure Examination, August 2026). TODO(faculty): confirm the titles against the Enhanced
/// Table of Specifications (Board Resolution No. 10, s. 2025) when it is available; tags stay draft until then.
/// </summary>
public static class PnleArea
{
    public static readonly IReadOnlyList<(string Id, string Short, string Title)> All = new[]
    {
        ("NP1", "NP I · Community health", "Care of Individuals, Families, Population Groups and Community (Community Health Nursing)"),
        ("NP2", "NP II · Mother and child", "Care of Mother, Adolescent (Well Clients), At Risk or With Problems; Human Growth and Development"),
        ("NP3", "NP III · Surgery, oxygenation, fluids, infection", "Care of Clients with Problems in Surgery, Oxygenation, Fluid and Electrolytes, Infectious, Inflammatory and Immunologic Response, Cellular Aberrations"),
        ("NP4", "NP IV · Nutrition, GI, endocrine, perception", "Care of Client with Problems in Nutrition, Gastro-Intestinal, Metabolism and Endocrine, Perception and Coordination"),
        ("NP5", "NP V · Behaviour, critical and emergency care", "Care of Clients with Maladaptive Patterns of Behavior; Life-Threatening Conditions, Acutely Ill/Multi-Organ Problems, High Acuity and Emergency Situations"),
    };

    public static string? Short(string? id) => All.FirstOrDefault(a => a.Id == id).Short;
}
