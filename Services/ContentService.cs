using System.Text.Json;
using System.Text.Json.Serialization;
using ClinSim.Models;

namespace ClinSim.Services;

/// <summary>
/// Reviewed instructor content (Batch 2, Phase 24): cases, decks and anatomy notes from the server, kept on this
/// device so they work offline. ScenarioProvider, CaseService, AnatomyCatalogService and AnatomyStageService read it
/// next to the built-in files, and decks go to the flashcards. Also holds the case an instructor is previewing.
/// </summary>
public class ContentService(BackendClient backend, AccountService account, OfflineStorageService storage, SpacedRepetitionService decks)
{
    public const string CacheKey = "content:published";
    /// <summary>Authored cases get this prefix, so an id can never replace a built-in case.</summary>
    public const string CasePrefix = "c-";
    public const string PreviewId = "preview";
    /// <summary>An instructor's case that runs for an assignment: "a-" and the assignment id.</summary>
    public const string AssignedPrefix = "a-";

    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };

    private Task? _loading;
    private List<PublishedContent> _published = new();

    public event Action? Changed;

    /// <summary>The unsaved or unreviewed case being previewed (this session only).</summary>
    public AuthoredCase? Preview { get; set; }
    /// <summary>Content id of the previewed case, to go back to its editor.</summary>
    public string? PreviewFrom { get; set; }

    /// <summary>The assigned case as it was when the instructor assigned it (this session only; opening the assignment loads it again).</summary>
    public AuthoredCase? Assigned { get; set; }
    public string AssignedId { get; set; } = "";

    public static bool IsAuthoredCase(string? id) => id != null
        && (id == PreviewId || id.StartsWith(CasePrefix, StringComparison.Ordinal) || id.StartsWith(AssignedPrefix, StringComparison.Ordinal));

    /// <summary>Loads the saved copy, then gets the latest in the background. Waits for the server only the first time.</summary>
    public Task LoadAsync() => _loading ??= LoadCoreAsync();

    private async Task LoadCoreAsync()
    {
        await account.LoadAsync();
        account.Changed += () => { if (account.IsSignedIn) _ = RefreshAsync(); };
        var json = await storage.GetSettingAsync(CacheKey);
        if (json.Length > 0)
        {
            try { _published = JsonSerializer.Deserialize<List<PublishedContent>>(json, Json) ?? new(); }
            catch (JsonException) { }
            ShowDecks();
            _ = RefreshAsync();
        }
        else await RefreshAsync();
    }

    /// <summary>Gets the latest published content. Offline or signed out, the saved copy stays.</summary>
    public async Task RefreshAsync()
    {
        if (!account.IsSignedIn || account.NeedsConsent) return;
        try
        {
            _published = await backend.RpcAsync<List<PublishedContent>>("published_content") ?? new();
            await storage.SaveSettingAsync(CacheKey, JsonSerializer.Serialize(_published, Json));
            ShowDecks();
            Changed?.Invoke();
        }
        catch (BackendException) { } // the saved copy is still good
    }

    public async Task<IReadOnlyList<AuthoredCase>> CasesAsync()
    {
        await LoadAsync();
        var list = new List<AuthoredCase>();
        foreach (var (p, body) in Read<AuthoredCase>(ContentKind.Case))
            list.Add(Ready(body, CasePrefix + p.Id, p));
        if (Preview != null) list.Add(Ready(Copy(Preview), PreviewId, null));
        if (Assigned != null) list.Add(Ready(Copy(Assigned), AssignedId, null));
        return list;
    }

    public async Task<IReadOnlyList<AuthoredNote>> NotesAsync()
    {
        await LoadAsync();
        var list = new List<AuthoredNote>();
        foreach (var (p, note) in Read<AuthoredNote>(ContentKind.Note))
        {
            var s = note.Structure;
            (s.ReviewStatus, s.ReviewedBy, s.ReviewedOn, s.Sources, s.ReviewNotes) = ("reviewed", p.ReviewedBy, p.ReviewedOn, p.Sources, null);
            list.Add(note);
        }
        return list;
    }

    private void ShowDecks() => decks.SetInstructorDecks(Read<AuthoredDeck>(ContentKind.Deck).Select(x =>
    {
        var (p, deck) = x;
        return (new FlashcardDeck { Id = p.Id, Name = p.Title, Credit = $"By {p.Author}. Reviewed by {p.ReviewedBy} on {p.ReviewedOn}." },
            deck.Cards.Select(c => c.ToFlashcard(p.Id)).ToList());
    }).ToList());

    private IEnumerable<(PublishedContent, T)> Read<T>(string kind) where T : class
    {
        foreach (var p in _published.Where(p => p.Kind == kind).ToList())
        {
            T? body = null;
            try { body = p.Body.Deserialize<T>(Json); }
            catch (JsonException) { } // made by a newer version of the app: skip it
            if (body != null) yield return (p, body);
        }
    }

    /// <summary>Puts the id, title and review on both halves of a case. The review comes from the server, never from the body.</summary>
    private static AuthoredCase Ready(AuthoredCase c, string id, PublishedContent? p)
    {
        c.Scenario.Id = c.Case.ScenarioId = id;
        c.Scenario.ReviewStatus = c.Case.ReviewStatus = p != null ? "reviewed" : "draft";
        c.Scenario.ReviewedBy = p?.ReviewedBy;
        c.Scenario.ReviewedOn = p?.ReviewedOn;
        if (p != null) c.Scenario.Sources = p.Sources;
        return c;
    }

    public static T Copy<T>(T value) => JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(value, Json), Json)!;
}
