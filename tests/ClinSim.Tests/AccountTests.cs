using System.Net;
using System.Text;
using System.Text.Json;
using Bunit;
using ClinSim.Models;
using ClinSim.Pages;
using ClinSim.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;

namespace ClinSim.Tests;

/// <summary>
/// Batch 2, Phase 23: sessions, offline behaviour and sync against a scripted server. The database rules
/// themselves are tested by tools/test-database.mjs, and the whole flow by tools/smoke-accounts.mjs.
/// </summary>
public class AccountTests
{
    /// <summary>One device: its own storage, services and flashcards, talking to a shared server.</summary>
    private sealed class Device
    {
        public readonly MemoryStorage Js = new();
        public readonly OfflineStorageService Storage;
        public readonly BackendClient Backend;
        public readonly SpacedRepetitionService Decks;
        public readonly AccountService Account;
        public readonly SyncService Sync;

        public Device(FakeServer server, MemoryStorage? storage = null)
        {
            Js = storage ?? Js;
            Storage = new(Js);
            Backend = new(new HttpClient(server, disposeHandler: false) { BaseAddress = new Uri("http://localhost/") }, Storage);
            Decks = new(Js);
            Account = new(Backend, Storage, Decks);
            Sync = new(Backend, Account, Storage, Decks);
        }
    }

    [Fact]
    public async Task Without_a_backend_accounts_are_off_and_the_site_still_starts()
    {
        var storage = new OfflineStorageService(new MemoryStorage());
        var backend = new BackendClient(TestHttp.Wwwroot(), storage);
        Assert.False((await backend.ConfigAsync()).IsSet);
        var account = new AccountService(backend, storage, new SpacedRepetitionService());
        await account.LoadAsync();
        Assert.False(account.IsSignedIn);
        var ex = await Assert.ThrowsAsync<BackendException>(() => account.SignInAsync("a@b.c", "password"));
        Assert.Contains("not set up", ex.Message);
    }

    [Fact]
    public void Backend_config_never_holds_a_secret_key()
    {
        var json = File.ReadAllText(Path.Combine(TestPaths.Wwwroot, "data", "backend.json"));
        Assert.DoesNotContain("sb_secret_", json);
        var key = JsonSerializer.Deserialize<BackendConfig>(json, BackendClient.Json)!.PublishableKey;
        if (key.Split('.') is { Length: 3 } jwt) // an old-style key says its role inside
        {
            var body = jwt[1].Replace('-', '+').Replace('_', '/');
            Assert.DoesNotContain("service_role", Encoding.UTF8.GetString(Convert.FromBase64String(body.PadRight((body.Length + 3) / 4 * 4, '='))));
        }
    }

    [Fact]
    public async Task Wrong_password_says_so_and_stays_signed_out()
    {
        var d = new Device(new FakeServer());
        var ex = await Assert.ThrowsAsync<BackendException>(() => d.Account.SignInAsync("ana@school.test", "nope"));
        Assert.Equal("The email or password is not right.", ex.Message);
        Assert.False(d.Account.IsSignedIn);
    }

    [Fact]
    public async Task Parallel_calls_with_an_expired_token_refresh_once()
    {
        var server = new FakeServer();
        var d = new Device(server);
        await d.Account.SignInAsync("ana@school.test", "password");
        server.ExpireTokens();
        await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => d.Backend.RpcAsync<AccountProfile>("get_me")));
        Assert.Equal(1, server.Refreshes);
        Assert.NotNull(d.Backend.Session);
    }

    [Fact]
    public async Task A_second_tab_uses_the_session_the_first_one_refreshed()
    {
        var server = new FakeServer();
        var first = new Device(server);
        await first.Account.SignInAsync("ana@school.test", "password");
        var second = new Device(server, first.Js); // the same browser
        await second.Account.LoadAsync();
        await second.Account.TryRefreshAsync();
        server.ExpireTokens();
        Assert.True(await first.Account.TryRefreshAsync());
        Assert.True(await second.Account.TryRefreshAsync()); // its own refresh token is used up
        Assert.Equal(1, server.Refreshes);

        await first.Account.SignOutAsync(clearDevice: false);
        await first.Account.SignInAsync("ben@school.test", "password");
        server.ExpireTokens();
        Assert.False(await second.Account.TryRefreshAsync()); // never goes on as someone else
        Assert.True(await first.Account.TryRefreshAsync()); // and does not sign the other tab out
        Assert.Equal("Ben Diaz", first.Account.Me?.FullName);
    }

    [Fact]
    public async Task Too_many_requests_does_not_end_the_session()
    {
        var server = new FakeServer();
        var d = new Device(server);
        await d.Account.SignInAsync("ana@school.test", "password");
        server.ExpireTokens();
        server.TooMany = true;
        Assert.False(await d.Account.TryRefreshAsync());
        Assert.NotNull(d.Backend.Session);
        server.TooMany = false;
        Assert.True(await d.Account.TryRefreshAsync());
    }

    [Fact]
    public async Task A_refused_attempt_does_not_hold_up_the_other_work()
    {
        var server = new FakeServer { RefuseAttempt = "a" };
        var d = new Device(server);
        await d.Account.SignInAsync("ana@school.test", "password");
        await d.Storage.SaveSessionAsync(new SimulationResult { Id = "a", ScenarioId = "x", SubmissionId = "s1" });
        await d.Storage.SaveSessionAsync(new SimulationResult { Id = "b", ScenarioId = "x" });
        Add(d, "Deck", "f");
        Assert.False(await d.Sync.SyncAsync());
        Assert.Equal(SyncState.Failed, d.Sync.State);
        Assert.Contains("too large", d.Sync.Message);
        Assert.Contains("ana:b", server.Attempts.Keys);
        Assert.Equal(1, server.DeckRevision);
        Assert.Equal(1, await d.Sync.WaitingAsync());
        Assert.True((await d.Storage.GetSessionsAsync()).Single(s => s.Id == "a").HandedIn); // the graded copy still arrives
    }

    [Fact]
    public async Task Text_written_while_the_case_is_handed_in_is_kept()
    {
        var server = new FakeServer();
        var d = new Device(server);
        await d.Account.SignInAsync("ana@school.test", "password");
        var s = new SimulationResult { Id = "a", ScenarioId = "x", SubmissionId = "s1", Reflection = "first" };
        await d.Storage.SaveSessionAsync(s);
        server.DuringHandIn = async () => { s.Reflection = "first and second"; await d.Storage.SaveSessionAsync(s); };
        await d.Sync.SyncAsync();
        var now = Assert.Single(await d.Storage.GetSessionsAsync());
        Assert.Equal(("first and second", false, true), (now.Reflection, now.Synced, now.HandedIn));
    }

    [Theory]
    [InlineData("22P02", "invalid input syntax for type uuid", "not found")]
    [InlineData("23514", "violates check constraint", "could not accept")]
    [InlineData("P0001", "Enter a class name.", "Enter a class name.")]
    public async Task Database_errors_are_shown_in_plain_words(string code, string message, string shown)
    {
        var server = new FakeServer { Error = (code, message) };
        var d = new Device(server);
        await d.Account.SignInAsync("ana@school.test", "password");
        Assert.Contains(shown, (await Assert.ThrowsAsync<BackendException>(() => d.Backend.RpcAsync("other"))).Message);
    }

    [Theory]
    [InlineData("{\"reflection\":\"ok\",\"charts\":[]}", "[]", "ok")]
    [InlineData("{\"charts\":null}", "[]", "(This student")]
    [InlineData("{\"plans\":[{\"relatedTo\":null}]}", "[]", "(This student")]
    [InlineData("{}", "[{\"id\":null}]", "(This student")]
    [InlineData("{\"charts\":\"x\"}", "[]", "(This student")]
    public void One_students_malformed_work_does_not_block_grading(string written, string log, string shown)
    {
        var row = ClassWork.ReadRow(JsonDocument.Parse($"{{\"id\":\"s\",\"student\":\"Ana\",\"rubric\":[],\"written\":{written},\"log\":{log}}}").RootElement);
        Assert.Equal("Ana", row.Student);
        Assert.StartsWith(shown, row.Written.Reflection);
    }

    [Fact]
    public void Assignment_dates_are_checked_before_they_are_sent()
    {
        var now = DateTime.UtcNow;
        Assert.Contains("after the opening", ClassWork.DateProblem(now, now, 1, false));
        Assert.Contains("closing date", ClassWork.DateProblem(now, null, 1, true));
        Assert.Contains("1 to 20", ClassWork.DateProblem(now, null, 0, false));
        Assert.Null(ClassWork.DateProblem(now, now.AddHours(1), 20, true));
    }

    [Fact]
    public async Task Offline_keeps_the_session_and_the_saved_profile()
    {
        var server = new FakeServer();
        var first = new Device(server);
        await first.Account.SignInAsync("ana@school.test", "password");
        server.Offline = true;
        var restarted = new Device(server, first.Js); // the app opens again without a connection
        await restarted.Account.LoadAsync();
        Assert.Equal("Ana Cruz", restarted.Account.Me?.FullName);
        Assert.False(await restarted.Sync.SyncAsync());
        Assert.Equal(SyncState.Offline, restarted.Sync.State);
        Assert.NotNull(restarted.Backend.Session);
    }

    [Fact]
    public async Task A_revoked_session_signs_out()
    {
        var server = new FakeServer();
        var d = new Device(server);
        await d.Account.SignInAsync("ana@school.test", "password");
        server.ExpireTokens();
        server.RejectRefresh = true;
        Assert.False(await d.Account.TryRefreshAsync());
        Assert.False(d.Account.IsSignedIn);
        Assert.Null(d.Backend.Session);
    }

    [Fact]
    public async Task Attempts_made_offline_upload_later_and_reach_the_other_device()
    {
        var server = new FakeServer();
        var laptop = new Device(server);
        await laptop.Account.SignInAsync("ana@school.test", "password");
        server.Offline = true;
        await laptop.Storage.SaveSessionAsync(new SimulationResult { Id = "11111111-1111-1111-1111-111111111111", ScenarioId = "dengue-warning-signs", Title = "Dengue", ObjectivesMet = 2, ObjectivesTotal = 3, Reflection = "Check pulse pressure" });
        await laptop.Sync.SyncAsync();
        Assert.Equal(1, await laptop.Sync.WaitingAsync());

        server.Offline = false;
        Assert.True(await laptop.Sync.SyncAsync());
        Assert.Equal(0, await laptop.Sync.WaitingAsync());

        var phone = new Device(server);
        await phone.Account.SignInAsync("ana@school.test", "password");
        await phone.Sync.SyncAsync();
        var copy = Assert.Single(await phone.Storage.GetSessionsAsync());
        Assert.Equal(("Dengue", 2, "Check pulse pressure", true), (copy.Title, copy.ObjectivesMet, copy.Reflection, copy.Synced));
    }

    [Fact]
    public async Task Decks_changed_on_both_devices_are_combined()
    {
        var server = new FakeServer();
        var laptop = new Device(server);
        var phone = new Device(server);
        foreach (var d in new[] { laptop, phone })
        {
            await d.Account.SignInAsync("ana@school.test", "password");
            await d.Sync.SyncAsync();
        }
        Add(laptop, "Dengue", "From the laptop");
        Add(phone, "Asthma", "From the phone");
        await laptop.Sync.SyncAsync();
        await phone.Sync.SyncAsync();
        await laptop.Sync.SyncAsync();
        foreach (var d in new[] { laptop, phone })
            Assert.Equal(new[] { "Asthma", "Dengue" }, d.Decks.Decks.Where(x => !x.ReadOnly).Select(x => x.Name).Order());
        var pushes = server.DeckRevision;
        await laptop.Sync.SyncAsync();
        await phone.Sync.SyncAsync();
        Assert.Equal(pushes, server.DeckRevision); // nothing changed, nothing sent
    }

    [Fact]
    public async Task A_deleted_deck_stays_deleted_on_the_other_device()
    {
        var server = new FakeServer();
        var laptop = new Device(server);
        var phone = new Device(server);
        await laptop.Account.SignInAsync("ana@school.test", "password");
        await phone.Account.SignInAsync("ana@school.test", "password");
        var deck = Add(laptop, "Old deck", "x");
        await laptop.Sync.SyncAsync();
        await phone.Sync.SyncAsync();
        await laptop.Sync.SyncAsync();
        Assert.True(laptop.Decks.DeleteDeck(deck));
        await laptop.Sync.SyncAsync();
        await phone.Sync.SyncAsync();
        Assert.DoesNotContain(phone.Decks.Decks, d => d.Name == "Old deck");
    }

    [Fact]
    public async Task Another_person_on_a_shared_computer_never_gets_the_first_persons_work()
    {
        var server = new FakeServer();
        var lab = new Device(server);
        await lab.Account.SignInAsync("ana@school.test", "password");
        Add(lab, "Ana's deck", "private");
        await lab.Storage.SaveSessionAsync(new SimulationResult { ScenarioId = "x" });
        await lab.Sync.SyncAsync();
        await lab.Account.SignOutAsync(clearDevice: false);

        await lab.Account.SignInAsync("ben@school.test", "password");
        var uploads = server.Attempts.Count;
        Assert.False(await lab.Sync.SyncAsync());
        Assert.Equal(SyncState.OtherAccount, lab.Sync.State);
        Assert.Equal(uploads, server.Attempts.Count);

        await lab.Account.ClearDeviceAsync();
        Assert.True(await lab.Sync.SyncAsync());
        Assert.Empty(await lab.Storage.GetSessionsAsync());
        Assert.DoesNotContain(lab.Decks.Decks, d => !d.ReadOnly);
    }

    [Fact]
    public void Later_review_wins_when_merging_the_same_card()
    {
        var a = new SpacedRepetitionService();
        var deck = a.CreateDeck("D");
        var id = a.SaveCard(new Flashcard { DeckId = deck.Id, Front = "f", Back = "b" })[0].Id;
        var b = new SpacedRepetitionService();
        b.ImportState(a.ExportState());
        b.ReviewCard(id, 5);
        b.ReviewCard(id, 5);
        a.MergeState(b.ExportState());
        Assert.Equal(2, a.CardsIn(deck.Id).Single().Repetitions);
        a.MergeState(new SpacedRepetitionService().ExportState()); // an empty copy takes nothing away
        Assert.Equal(2, a.CardsIn(deck.Id).Single().Repetitions);
    }

    [Fact]
    public void Sign_up_needs_consent_and_a_long_password()
    {
        var f = new SignUpForm { FullName = "Ana", Email = "ana@school.test", Password = "short", Consent = true };
        Assert.Contains("8 characters", f.Problem());
        f.Password = "longer-password";
        Assert.Null(f.Problem());
        f.Consent = false;
        Assert.Contains("privacy notice", f.Problem());
    }

    private static string Add(Device d, string deckName, string front)
    {
        var deck = d.Decks.CreateDeck(deckName);
        d.Decks.SaveCard(new Flashcard { DeckId = deck.Id, Front = front, Back = "b" });
        return deck.Id;
    }

    // ---------- doubles ----------

    /// <summary>The parts of clinsimStorage the services use, in memory.</summary>
    internal sealed class MemoryStorage : IJSRuntime
    {
        private readonly Dictionary<string, string> _settings = new();
        private readonly Dictionary<string, string> _sessions = new();

        public ValueTask<T> InvokeAsync<T>(string id, object?[]? args) => ValueTask.FromResult((T)Run(id, args ?? [])!);
        public ValueTask<T> InvokeAsync<T>(string id, CancellationToken ct, object?[]? args) => InvokeAsync<T>(id, args);

        private object? Run(string id, object?[] a)
        {
            switch (id)
            {
                case "clinsimStorage.getSetting": return _settings.GetValueOrDefault((string)a[0]!, (string)a[1]!);
                case "clinsimStorage.saveSetting": _settings[(string)a[0]!] = (string)a[1]!; return true;
                case "clinsimStorage.getSessions": return $"[{string.Join(",", _sessions.Values)}]";
                case "clinsimStorage.saveSession":
                    // IndexedDB refuses a record without its key, "id" in lower case.
                    _sessions[JsonDocument.Parse((string)a[0]!).RootElement.GetProperty("id").GetString()!] = (string)a[0]!;
                    return true;
                case "clinsimStorage.clearPersonal":
                    _sessions.Clear();
                    foreach (var k in _settings.Keys.Except((string[])a[0]!).ToList()) _settings.Remove(k);
                    return true;
                default: throw new InvalidOperationException(id);
            }
        }
    }

    private sealed class FakeServer : HttpMessageHandler
    {
        public bool Offline, RejectRefresh, TooMany;
        public string? RefuseAttempt;
        public (string Code, string Message) Error;
        public Func<Task>? DuringHandIn;
        public int Refreshes, DeckRevision;
        public readonly Dictionary<string, JsonElement> Attempts = new();
        private readonly Dictionary<string, string> _access = new(), _refresh = new();
        private readonly Dictionary<string, (int Revision, JsonElement Value)> _decks = new();

        public void ExpireTokens() => _access.Clear();

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, CancellationToken ct)
        {
            var path = req.RequestUri!.PathAndQuery;
            if (path == "/data/backend.json") return Ok(new { url = "http://api.test", publishableKey = "sb_publishable_test" });
            if (Offline) throw new HttpRequestException("offline");
            await Task.Yield();
            if (TooMany) return Json(HttpStatusCode.TooManyRequests, new { error_code = "over_request_rate_limit", code = 429 });
            var body = JsonDocument.Parse(await req.Content!.ReadAsStringAsync(ct)).RootElement;
            Assert.Equal("sb_publishable_test", req.Headers.GetValues("apikey").Single());
            if (path.Contains("grant_type=password"))
                return body.GetProperty("password").GetString() == "password"
                    ? Session(body.GetProperty("email").GetString()!.Split('@')[0])
                    : Json(HttpStatusCode.BadRequest, new { error_code = "invalid_credentials", msg = "x" });
            if (path.Contains("grant_type=refresh_token"))
            {
                Refreshes++;
                return !RejectRefresh && _refresh.Remove(body.GetProperty("refresh_token").GetString()!, out var who)
                    ? Session(who) : Json(HttpStatusCode.BadRequest, new { error_code = "refresh_token_not_found" });
            }
            if (path.Contains("/logout")) return new(HttpStatusCode.NoContent);
            if (!_access.TryGetValue(req.Headers.Authorization?.Parameter ?? "", out var user))
                return Json(HttpStatusCode.Unauthorized, new { message = "JWT expired" });
            switch (path.Split('/')[^1])
            {
                case "get_me":
                    return Ok(new { id = user, fullName = user == "ana" ? "Ana Cruz" : "Ben Diaz", role = "student", consentVersion = AccountService.PrivacyVersion });
                case "submit_attempt":
                    var a = body.GetProperty("p_attempt").Clone();
                    if (a.GetProperty("id").GetString() == RefuseAttempt) return Json(HttpStatusCode.BadRequest, new { code = "P0001", message = "The attempt is too large." });
                    Attempts[$"{user}:{a.GetProperty("id").GetString()}"] = a;
                    return Ok(null);
                case "submit_case":
                    if (DuringHandIn != null) await DuringHandIn();
                    return Ok(null);
                case "other": return Json(HttpStatusCode.BadRequest, new { code = Error.Code, message = Error.Message });
                case "my_attempts": return Ok(Attempts.Where(x => x.Key.StartsWith(user + ":")).Select(x => x.Value));
                case "pull_user_data":
                    return Ok(_decks.TryGetValue(user, out var d) ? new { revision = d.Revision, value = d.Value } : null);
                case "push_user_data":
                    if (body.GetProperty("p_base").GetInt32() != _decks.GetValueOrDefault(user).Revision) return Ok(new { saved = false });
                    _decks[user] = (++DeckRevision, body.GetProperty("p_value").Clone());
                    return Ok(new { saved = true, revision = DeckRevision });
                default: return new(HttpStatusCode.NotFound);
            }
        }

        private HttpResponseMessage Session(string user)
        {
            var (a, r) = (Guid.NewGuid().ToString(), Guid.NewGuid().ToString());
            (_access[a], _refresh[r]) = (user, user);
            return Ok(new { access_token = a, refresh_token = r, expires_in = 3600, user = new { id = user } });
        }

        private static HttpResponseMessage Ok(object? o) => Json(HttpStatusCode.OK, o);
        private static HttpResponseMessage Json(HttpStatusCode code, object? o) =>
            new(code) { Content = new StringContent(JsonSerializer.Serialize(o), Encoding.UTF8, "application/json") };
    }
}

public class AccountPageTests : BunitContext
{
    public AccountPageTests()
    {
        Services.AddSingleton(TestHttp.Wwwroot());
        Services.AddSingleton<OfflineStorageService>();
        Services.AddSingleton<SpacedRepetitionService>();
        Services.AddAccounts();
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    [Fact]
    public void Without_a_backend_the_account_page_says_the_rest_still_works()
    {
        var cut = Render<AccountPage>();
        cut.WaitForAssertion(() => Assert.Contains("not set up on this site yet", cut.Find("[data-backend-off]").TextContent));
        Assert.Empty(cut.FindAll("form"));
    }

    [Fact]
    public void Privacy_notice_covers_the_fields_stored_the_rights_and_its_draft_state()
    {
        var text = Render<Privacy>().Markup;
        foreach (var s in new[] { "student number", "school email", "reflections", "RA 10173", "National Privacy Commission", "delete your account", "two years", "not reviewed this notice yet" })
            Assert.Contains(s, text);
    }

    [Fact]
    public void Classes_and_admin_need_a_signed_in_person()
    {
        Assert.Contains("Sign in to join a class", Render<Classes>().Markup);
        Assert.NotNull(Render<Admin>().Find("[data-not-admin]"));
    }
}
