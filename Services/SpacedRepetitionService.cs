using System.Text.Json;
using ClinSim.Models;
using Microsoft.JSInterop;

namespace ClinSim.Services;

/// <summary>Result of importing a deck file.</summary>
public sealed record ImportResult(bool Ok, string Message, FlashcardDeck? Deck = null, int Cards = 0);

/// <summary>
/// Flashcard decks and SM-2 spaced repetition (Batch 2, Phase 22). The built-in starter deck is read-only;
/// students create their own decks of basic, cloze and multiple-choice cards. Every card keeps its own
/// schedule, so "Study all due" works across decks. Everything is kept on this device (IndexedDB, through
/// <c>clinsimStorage</c>) until accounts and sync arrive in Phase 23.
/// </summary>
public class SpacedRepetitionService
{
    public const string StorageKey = "flashcards";
    private const int StateVersion = 1;

    private readonly IJSRuntime? _js;
    private readonly List<FlashcardDeck> _decks = new();
    private readonly List<Flashcard> _deck = new();
    private Task? _loading;

    /// <summary>Raised after any change (cards added, reviewed, decks renamed...).</summary>
    public event Action? OnChanged;

    public SpacedRepetitionService(IJSRuntime? js = null)
    {
        _js = js;
        _decks.Add(new FlashcardDeck { Id = FlashcardDeck.StarterId, Name = "Starter deck", Owner = "starter", CreatedAt = DateTime.MinValue });
        SeedInitialPhilippineCards();
    }

    private void SeedInitialPhilippineCards()
    {
        // TODO(faculty): starter-1 teaches a non-rebreather for the COPD case; GOLD/BTS give controlled oxygen to SpO2 88-92%
        // when CO2 retention is a risk (see starter-5). Left unchanged pending review (docs/CLINICAL_REVIEW.md).
        _deck.Add(new Flashcard
        {
            Id = "starter-1",
            Front = "In acute COPD exacerbation with SpO₂ < 90% and tachypnea, why is a Non-Rebreather preferred over a standard 2L Nasal Cannula?",
            Back = "A 2L nasal cannula provides only 28% FiO₂. When a patient's minute ventilation is markedly elevated (RR 28), excess ambient air is entrained, failing to reverse life-threatening hypoxemia. A non-rebreather mask with an inflated reservoir bag provides 80–95% FiO₂.",
            Category = "Oxygenation",
            SourceCaseLink = "Acute Respiratory Distress"
        });

        _deck.Add(new Flashcard
        {
            Id = "starter-2",
            Front = "What pulse pressure value indicates impending shock during the critical defervescence phase of Dengue Fever?",
            Back = "A narrowed pulse pressure of ≤ 20 mmHg (e.g., 90/75 mmHg) or hypotension for age indicates severe plasma leakage and impending Dengue Shock Syndrome (DSS), requiring urgent isotonic crystalloid resuscitation.",
            Category = "Fluid & Electrolyte",
            SourceCaseLink = "Dengue with Warning Signs"
        });

        _deck.Add(new Flashcard
        {
            Id = "starter-3",
            Front = "Interpret this Room-Air ABG: pH 7.31, PaCO₂ 52 mmHg, PaO₂ 58 mmHg, HCO₃ 28 mEq/L.",
            Back = "Partially compensated acute-on-chronic respiratory acidosis with moderate-to-severe hypoxemia. The elevated HCO₃ (28) shows baseline renal compensation, while pH < 7.35 and PaCO₂ 52 indicate acute ventilatory fatigue.",
            Category = "Acid-Base Balance",
            SourceCaseLink = "Acute Respiratory Distress"
        });

        _deck.Add(new Flashcard
        {
            Id = "starter-4",
            Front = "What is the primary rapid diagnostic test recommended by the Philippine DOH National TB Control Program for pulmonary tuberculosis?",
            Back = "GeneXpert MTB/RIF assay. It simultaneously identifies Mycobacterium tuberculosis and detects Rifampicin resistance within 2 hours.",
            Category = "Infectious Disease",
            SourceCaseLink = "Pulmonary Tuberculosis"
        });

        _deck.AddRange(StarterCards.All());
    }

    // ---------- reading ----------

    /// <summary>The starter deck first, then the student's decks by creation date.</summary>
    public IReadOnlyList<FlashcardDeck> Decks => _decks.OrderBy(d => d.ReadOnly ? 0 : 1).ThenBy(d => d.CreatedAt).ToList();

    public FlashcardDeck? GetDeck(string id) => _decks.FirstOrDefault(d => d.Id == id);

    /// <summary>Every card in every deck (due or not).</summary>
    public IReadOnlyList<Flashcard> GetAllCards() => _deck;

    public IReadOnlyList<Flashcard> CardsIn(string deckId) => _deck.Where(c => c.DeckId == deckId).ToList();

    /// <summary>Due cards, across all decks or in one deck.</summary>
    public List<Flashcard> GetDueCards(string? deckId = null) =>
        _deck.Where(c => c.IsDue && (deckId == null || c.DeckId == deckId)).OrderBy(c => c.DueDate).ToList();

    public int GetDueCount(string? deckId = null) => _deck.Count(c => c.IsDue && (deckId == null || c.DeckId == deckId));

    // ---------- decks ----------

    public FlashcardDeck CreateDeck(string name)
    {
        var deck = new FlashcardDeck { Name = UniqueName(Clean(name, "New deck")) };
        _decks.Add(deck);
        Changed();
        return deck;
    }

    public bool RenameDeck(string id, string name)
    {
        var deck = GetDeck(id);
        if (deck == null || deck.ReadOnly || string.IsNullOrWhiteSpace(name)) return false;
        deck.Name = UniqueName(name.Trim(), except: id);
        Changed();
        return true;
    }

    /// <summary>Deletes a deck and its cards. The starter deck cannot be deleted.</summary>
    public bool DeleteDeck(string id)
    {
        var deck = GetDeck(id);
        if (deck == null || deck.ReadOnly) return false;
        _decks.Remove(deck);
        _deck.RemoveAll(c => c.DeckId == id);
        Changed();
        return true;
    }

    /// <summary>The student's default deck ("My cards"), created when first needed.</summary>
    public FlashcardDeck DefaultDeck() =>
        _decks.FirstOrDefault(d => !d.ReadOnly && d.Name == FlashcardDeck.MyCardsName) ?? CreateDeck(FlashcardDeck.MyCardsName);

    private string UniqueName(string name, string? except = null)
    {
        var taken = _decks.Where(d => d.Id != except).Select(d => d.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        if (!taken.Contains(name)) return name;
        for (var i = 2; ; i++) if (!taken.Contains($"{name} ({i})")) return $"{name} ({i})";
    }

    private static string Clean(string? s, string fallback) => string.IsNullOrWhiteSpace(s) ? fallback : s.Trim();

    // ---------- cards ----------

    /// <summary>Why a card cannot be saved, or null when it is valid.</summary>
    public static string? Validate(Flashcard c)
    {
        if (string.IsNullOrWhiteSpace(c.Front)) return c.Kind == CardKind.Mcq ? "Write the question." : c.Kind == CardKind.Cloze ? "Write the text with at least one {{c1::...}} deletion." : "Write the front of the card.";
        switch (c.Kind)
        {
            case CardKind.Basic when string.IsNullOrWhiteSpace(c.Back):
                return "Write the back of the card.";
            case CardKind.Cloze when Cloze.Indices(c.Front).Count == 0:
                return "Mark at least one deletion, like {{c1::oxytocin}}.";
            case CardKind.Mcq:
                var options = c.Options.Where(o => !string.IsNullOrWhiteSpace(o)).ToList();
                if (options.Count < 2) return "Give at least two options.";
                if (options.Select(o => o.Trim()).Distinct().Count() < options.Count) return "Two options are the same.";
                if (c.CorrectOption < 0 || c.CorrectOption >= c.Options.Count || string.IsNullOrWhiteSpace(c.Options[c.CorrectOption])) return "Choose the correct option.";
                if (string.IsNullOrWhiteSpace(c.Back)) return "Write the rationale: why the answer is right.";
                break;
        }
        if (c.NpArea != null && PnleArea.Short(c.NpArea) == null) return "Unknown PNLE area.";
        return null;
    }

    /// <summary>
    /// Adds or updates a card. A cloze note becomes one card per deletion number; editing the text adds or
    /// removes sibling cards and keeps the schedules of deletions that remain. Returns the saved cards, or
    /// throws <see cref="InvalidOperationException"/> for the starter deck or an invalid card.
    /// </summary>
    public IReadOnlyList<Flashcard> SaveCard(Flashcard card)
    {
        var deck = GetDeck(card.DeckId) ?? throw new InvalidOperationException("Choose a deck.");
        if (deck.ReadOnly) throw new InvalidOperationException("This deck is read-only.");
        var existing = _deck.FirstOrDefault(c => c.Id == card.Id);
        if (existing != null && GetDeck(existing.DeckId)?.ReadOnly == true) throw new InvalidOperationException("This deck is read-only.");
        if (Validate(card) is { } error) throw new InvalidOperationException(error);

        card.Tags = card.Tags.Select(t => t.Trim()).Where(t => t.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        if (card.Kind == CardKind.Mcq)
        {
            var correct = card.Options[card.CorrectOption].Trim();
            card.Options = card.Options.Where(o => !string.IsNullOrWhiteSpace(o)).Select(o => o.Trim()).ToList();
            card.CorrectOption = card.Options.IndexOf(correct);
        }
        else
        {
            card.Options = new();
            card.CorrectOption = 0;
        }

        List<Flashcard> saved;
        if (card.Kind == CardKind.Cloze)
        {
            var noteId = existing?.NoteId ?? card.NoteId ?? Guid.NewGuid().ToString();
            var siblings = _deck.Where(c => (c.NoteId != null && c.NoteId == noteId) || c.Id == card.Id).ToList();
            saved = new();
            foreach (var index in Cloze.Indices(card.Front))
            {
                var target = siblings.FirstOrDefault(s => s.Kind == CardKind.Cloze && s.ClozeIndex == index)
                             ?? siblings.FirstOrDefault(s => s.Kind != CardKind.Cloze && !saved.Contains(s));
                if (target == null)
                {
                    target = new Flashcard();
                    _deck.Insert(0, target);
                }
                CopyContent(card, target);
                target.NoteId = noteId;
                target.ClozeIndex = index;
                saved.Add(target);
            }
            _deck.RemoveAll(c => siblings.Contains(c) && !saved.Contains(c));
        }
        else
        {
            var target = existing;
            if (target == null)
            {
                target = card;
                _deck.Insert(0, target);
            }
            else
            {
                // A cloze note changed to another kind: keep this card, drop its siblings.
                if (target.NoteId != null) _deck.RemoveAll(c => c.NoteId == target.NoteId && c.Id != target.Id);
                CopyContent(card, target);
            }
            target.NoteId = null;
            target.ClozeIndex = 0;
            saved = new() { target };
        }
        Changed();
        return saved;
    }

    private static void CopyContent(Flashcard from, Flashcard to)
    {
        to.DeckId = from.DeckId;
        to.Kind = from.Kind;
        to.Front = from.Front.Trim();
        to.Back = from.Back.Trim();
        to.Options = new(from.Options);
        to.CorrectOption = from.CorrectOption;
        to.Tags = new(from.Tags);
        to.NpArea = from.NpArea;
        to.CaseId = from.CaseId;
        to.Structure = from.Structure;
        to.StructureLabel = from.StructureLabel;
        to.Category = from.Category;
        to.SourceCaseLink = from.SourceCaseLink;
    }

    /// <summary>Deletes a card (a cloze card takes its whole note). Starter cards cannot be deleted.</summary>
    public bool DeleteCard(string id)
    {
        var card = _deck.FirstOrDefault(c => c.Id == id);
        if (card == null || GetDeck(card.DeckId)?.ReadOnly == true) return false;
        _deck.RemoveAll(c => c.Id == id || (card.NoteId != null && c.NoteId == card.NoteId));
        Changed();
        return true;
    }

    public void ReviewCard(string cardId, int grade)
    {
        var card = _deck.FirstOrDefault(c => c.Id == cardId);
        if (card == null) return;
        card.ProcessReview(grade);
        Changed();
    }

    /// <summary>A card from a missed case objective, due now, in the student's default deck.</summary>
    public void AddMissedCard(string front, string back, string caseTitle)
    {
        _deck.Insert(0, new Flashcard
        {
            DeckId = DefaultDeck().Id,
            Front = front,
            Back = back,
            Category = "Remediation",
            SourceCaseLink = caseTitle,
            DueDate = DateTime.UtcNow // Immediately due for review
        });
        Changed();
    }

    // ---------- export and import ----------

    public string ExportJson(string deckId) => DeckFiles.ToJson(GetDeck(deckId)?.Name ?? "Deck", CardsIn(deckId));

    public string ExportCsv(string deckId) => DeckFiles.ToCsv(CardsIn(deckId));

    /// <summary>Imports a deck file (JSON) or CSV as a new deck. Incomplete cards are skipped and counted.</summary>
    public ImportResult Import(string content, string fileName)
    {
        DeckFile file;
        try { file = DeckFiles.Parse(content, fileName); }
        catch (FormatException ex) { return new ImportResult(false, ex.Message); }

        var cards = new List<Flashcard>();
        var skipped = 0;
        foreach (var n in file.Cards)
        {
            var card = new Flashcard
            {
                Kind = n.Kind is CardKind.Cloze or CardKind.Mcq ? n.Kind : CardKind.Basic,
                Front = n.Front ?? "",
                Back = n.Back ?? "",
                Options = n.Options ?? new(),
                CorrectOption = n.Correct ?? -1,
                Tags = n.Tags?.Where(t => t != null).ToList() ?? new(),
                NpArea = PnleArea.Short(n.NpArea) != null ? n.NpArea : null,
                CaseId = n.CaseId,
                Structure = n.Structure,
                StructureLabel = n.StructureLabel,
                Category = "Student card",
            };
            if (Validate(card) == null) cards.Add(card); else skipped++;
        }
        if (cards.Count == 0) return new ImportResult(false, skipped == 0 ? "This file has no cards." : $"No card could be imported: {skipped} incomplete.");

        // One save and one screen update for the whole file: with one per card a large deck froze the page.
        _batch = true;
        FlashcardDeck deck;
        var added = 0;
        try
        {
            deck = CreateDeck(file.Name);
            foreach (var card in cards)
            {
                card.DeckId = deck.Id;
                added += SaveCard(card).Count;
            }
        }
        finally { _batch = false; }
        Changed();
        var msg = $"Imported \"{deck.Name}\": {added} card{(added == 1 ? "" : "s")}" + (skipped > 0 ? $", {skipped} skipped (incomplete)." : ".");
        return new ImportResult(true, msg, deck, added);
    }

    // ---------- saving on this device ----------

    private sealed class StoredState
    {
        public int Version { get; set; } = StateVersion;
        public List<FlashcardDeck> Decks { get; set; } = new();
        public List<Flashcard> Cards { get; set; } = new();
        /// <summary>Starter cards are read-only content: only their schedules are stored, by id.</summary>
        public Dictionary<string, StarterSchedule> Starter { get; set; } = new();
    }

    private sealed record StarterSchedule(double EaseFactor, int IntervalDays, int Repetitions, DateTime DueDate);

    /// <summary>Everything the student made or reviewed, as JSON.</summary>
    public string ExportState() => JsonSerializer.Serialize(new StoredState
    {
        Decks = _decks.Where(d => !d.ReadOnly).ToList(),
        Cards = _deck.Where(c => !IsReadOnly(c)).ToList(),
        // Only reviewed cards: a new one is due "now", which would differ on every start.
        Starter = _deck.Where(c => IsReadOnly(c) && c.Repetitions + c.IntervalDays > 0)
            .Select(c => KeyValuePair.Create(c.Id, Schedule(c))).Concat(_waiting).ToDictionary(),
    }, DeckFiles.Json);

    /// <summary>Schedules of instructor deck cards that are not here (yet): the deck loads later, or was taken back.</summary>
    private readonly Dictionary<string, StarterSchedule> _waiting = new();

    private bool IsReadOnly(Flashcard c) => GetDeck(c.DeckId)?.ReadOnly == true;
    private static StarterSchedule Schedule(Flashcard c) => new(c.EaseFactor, c.IntervalDays, c.Repetitions, c.DueDate);
    private static void Apply(Flashcard c, StarterSchedule s) =>
        (c.EaseFactor, c.IntervalDays, c.Repetitions, c.DueDate) = (s.EaseFactor, s.IntervalDays, s.Repetitions, s.DueDate);

    /// <summary>Puts the instructors' reviewed decks next to the student's own, keeping each card's schedule.</summary>
    public void SetInstructorDecks(IEnumerable<(FlashcardDeck Deck, List<Flashcard> Cards)> decks)
    {
        foreach (var old in _decks.Where(d => d.Owner == "instructor").ToList())
        {
            foreach (var c in _deck.Where(c => c.DeckId == old.Id && c.Repetitions + c.IntervalDays > 0)) _waiting[c.Id] = Schedule(c);
            _deck.RemoveAll(c => c.DeckId == old.Id);
            _decks.Remove(old);
        }
        foreach (var (deck, cards) in decks)
        {
            deck.Owner = "instructor";
            _decks.Add(deck);
            foreach (var c in cards)
            {
                c.DeckId = deck.Id;
                if (_waiting.Remove(c.Id, out var s)) Apply(c, s);
                _deck.Add(c);
            }
        }
        OnChanged?.Invoke();
    }

    /// <summary>
    /// Restores saved decks, cards and starter schedules. With <paramref name="replace"/> the student's current
    /// decks are replaced; otherwise (loading at start-up) anything made before the load finished is kept.
    /// </summary>
    public void ImportState(string json, bool replace = true)
    {
        StoredState? state;
        try { state = JsonSerializer.Deserialize<StoredState>(json, DeckFiles.Json); }
        catch (JsonException) { return; }
        if (state == null) return;
        Repair(state);
        if (replace)
        {
            _overwrite = true;
            _deck.RemoveAll(c => !IsReadOnly(c));
            _decks.RemoveAll(d => !d.ReadOnly);
            _waiting.Clear();
        }
        foreach (var d in state.Decks.Where(d => d.Id != FlashcardDeck.StarterId && GetDeck(d.Id) == null))
        {
            d.Owner = "student";
            // Two "My cards" decks (one made before loading): fold the new one into the saved one.
            var twin = _decks.FirstOrDefault(x => !x.ReadOnly && x.Name == d.Name && d.Name == FlashcardDeck.MyCardsName);
            if (twin != null)
            {
                foreach (var c in _deck.Where(c => c.DeckId == twin.Id)) c.DeckId = d.Id;
                _decks.Remove(twin);
            }
            _decks.Add(d);
        }
        var deckIds = _decks.Select(d => d.Id).ToHashSet();
        var have = _deck.Select(c => c.Id).ToHashSet();
        _deck.AddRange(state.Cards.Where(c => deckIds.Contains(c.DeckId) && !IsReadOnly(c) && !have.Contains(c.Id)));
        foreach (var (id, s) in state.Starter)
        {
            var c = _deck.FirstOrDefault(c => c.Id == id);
            if (c == null) _waiting.TryAdd(id, s);
            else if (replace || c.Repetitions + c.IntervalDays == 0) Apply(c, s); // else reviewed before the load finished
        }
        OnChanged?.Invoke();
    }

    /// <summary>Saved data with missing pieces (edited by hand, or half written) loses those pieces, not the whole library.</summary>
    private static void Repair(StoredState s)
    {
        s.Decks = (s.Decks ?? new()).Where(d => d is { Id: not null, Name: not null }).DistinctBy(d => d.Id).ToList();
        s.Cards = (s.Cards ?? new()).Where(c => c is { Id: not null, DeckId: not null, Front: not null }).DistinctBy(c => c.Id).ToList();
        s.Starter = (s.Starter ?? new()).Where(p => p.Value != null).ToDictionary();
        foreach (var c in s.Cards)
        {
            c.Kind ??= CardKind.Basic;
            c.Back ??= "";
            c.Options = c.Options?.Where(o => o != null).ToList() ?? new();
            c.Tags = c.Tags?.Where(t => t != null).ToList() ?? new();
        }
    }

    /// <summary>
    /// Combines a copy saved on another device with this one (both changed): decks and cards from both are kept, and a
    /// card on both takes the schedule of the later review. A card deleted on one side only comes back.
    /// </summary>
    public void MergeState(string json)
    {
        StoredState? other;
        try { other = JsonSerializer.Deserialize<StoredState>(json, DeckFiles.Json); }
        catch (JsonException) { return; }
        if (other == null) return;
        Repair(other);
        ImportState(json, replace: false);
        foreach (var theirs in other.Cards)
            if (_deck.FirstOrDefault(c => c.Id == theirs.Id) is { } c)
                TakeLater(c, new StarterSchedule(theirs.EaseFactor, theirs.IntervalDays, theirs.Repetitions, theirs.DueDate));
        foreach (var (id, s) in other.Starter)
            if (_deck.FirstOrDefault(c => c.Id == id) is { } c) TakeLater(c, s);
            else if (_waiting.TryGetValue(id, out var ours) && s.DueDate.AddDays(-s.IntervalDays) > ours.DueDate.AddDays(-ours.IntervalDays)) _waiting[id] = s;
        OnChanged?.Invoke();

        static void TakeLater(Flashcard c, StarterSchedule s)
        {
            if (s.Repetitions + s.IntervalDays == 0) return;
            if (c.Repetitions + c.IntervalDays > 0 && c.DueDate.AddDays(-c.IntervalDays) >= s.DueDate.AddDays(-s.IntervalDays)) return;
            Apply(c, s);
        }
    }

    /// <summary>Back to the built-in starter deck, unreviewed (when someone else signs in on this device).</summary>
    public async Task ResetAsync()
    {
        await LoadAsync();
        _deck.RemoveAll(c => !IsReadOnly(c));
        _decks.RemoveAll(d => !d.ReadOnly);
        _waiting.Clear();
        _overwrite = true;
        foreach (var c in _deck) (c.EaseFactor, c.IntervalDays, c.Repetitions, c.DueDate) = (2.5, 0, 0, DateTime.UtcNow);
        Changed();
        await SavedAsync();
    }

    /// <summary>Writes the current decks to this device and waits for it.</summary>
    public Task StoreAsync() => _saves = SaveAfter(_saves);

    /// <summary>Loads the saved decks once per app start (safe to call from every page).</summary>
    public Task LoadAsync() => _loading ??= LoadCoreAsync();

    private async Task LoadCoreAsync()
    {
        if (_js == null) return;
        try
        {
            var json = await _js.InvokeAsync<string>("clinsimStorage.getSetting", StorageKey, "");
            _stored = json;
            if (!string.IsNullOrEmpty(json)) ImportState(json, replace: false);
        }
        catch (Exception)
        {
            // Storage is optional (private browsing, tests).
        }
    }

    private Task _saves = Task.CompletedTask;
    private bool _batch;
    /// <summary>What this tab last read or wrote. Different text in storage means another tab saved since.</summary>
    private string? _stored;
    /// <summary>The next save replaces what is stored (a sync or a sign-out decided so) instead of combining with it.</summary>
    private bool _overwrite;

    /// <summary>Saves run one after another, each writing the latest state, so an older snapshot never lands last.</summary>
    private void Changed()
    {
        if (_batch) return;
        OnChanged?.Invoke();
        _saves = SaveAfter(_saves);
    }

    private async Task SaveAfter(Task previous)
    {
        await previous;
        await SaveAsync();
    }

    /// <summary>Completes when every change so far is written (for tests and page unloads).</summary>
    public Task SavedAsync() => _saves;

    private async Task SaveAsync()
    {
        if (_js == null) return;
        try
        {
            await LoadAsync(); // never overwrite saved decks before they are read (the load merges)
            var now = await _js.InvokeAsync<string>("clinsimStorage.getSetting", StorageKey, "");
            // Another tab saved: keep its decks and reviews too, instead of writing this tab's older copy over them.
            if (!_overwrite && !string.IsNullOrEmpty(now) && now != _stored) MergeState(now);
            _overwrite = false;
            var state = ExportState();
            await _js.InvokeAsync<bool>("clinsimStorage.saveSetting", StorageKey, state);
            _stored = state;
        }
        catch (Exception)
        {
            // Storage is optional.
        }
    }
}
