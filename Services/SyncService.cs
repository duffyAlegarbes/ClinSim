using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using ClinSim.Models;

namespace ClinSim.Services;

public enum SyncState { Idle, Syncing, Synced, Offline, Failed, OtherAccount }

/// <summary>
/// Local-first sync (Batch 2, Phase 23). Everything is saved on this device first; when someone is signed in,
/// attempts are uploaded and the flashcard decks are kept the same on all their devices. Being offline is normal:
/// the work waits and goes up on the next sync.
/// </summary>
public class SyncService(BackendClient backend, AccountService account, OfflineStorageService storage, SpacedRepetitionService decks)
{
    public const string DecksKey = "sync:flashcards";

    private readonly SemaphoreSlim _one = new(1, 1);
    private CancellationTokenSource? _pending;

    public SyncState State { get; private set; }
    public string? Message { get; private set; }
    public DateTime? LastSync { get; private set; }

    public event Action? Changed;

    /// <summary>Syncs after a short pause, so a burst of changes (a study session) goes up once.</summary>
    public void Queue(int delayMs = 4000)
    {
        _pending?.Cancel();
        var cts = _pending = new CancellationTokenSource();
        _ = Later();

        async Task Later()
        {
            try { await Task.Delay(delayMs, cts.Token); }
            catch (TaskCanceledException) { return; }
            await SyncAsync();
        }
    }

    /// <summary>Uploads attempts and syncs the decks. Never throws; see <see cref="State"/>.</summary>
    public async Task<bool> SyncAsync()
    {
        if (!account.IsSignedIn || account.NeedsConsent) return false;
        await _one.WaitAsync();
        try
        {
            if (await account.DeviceHoldsOtherAccountAsync())
            {
                Set(SyncState.OtherAccount, "This device still holds another account's work.");
                return false;
            }
            Set(SyncState.Syncing, null);
            await account.ClaimDeviceAsync();
            var refused = await PushAttemptsAsync();
            await PullAttemptsAsync();
            await SyncDecksAsync();
            LastSync = DateTime.UtcNow;
            if (refused != null)
            {
                Set(SyncState.Failed, $"One or more attempts could not be uploaded: {refused} Everything else is up to date.");
                return false;
            }
            Set(SyncState.Synced, null);
            return true;
        }
        catch (BackendException ex)
        {
            Set(ex.Kind == BackendErrorKind.Offline ? SyncState.Offline : SyncState.Failed, ex.Message);
            return false;
        }
        finally { _one.Release(); }
    }

    private void Set(SyncState state, string? message)
    {
        State = state;
        Message = message;
        Changed?.Invoke();
    }

    /// <summary>Attempts on this device that the server does not have yet.</summary>
    public async Task<int> WaitingAsync() => (await storage.GetSessionsAsync()).Count(s => !s.Synced);

    /// <summary>Returns why the server refused an attempt, or null. A refused one does not hold up the others.</summary>
    private async Task<string?> PushAttemptsAsync()
    {
        string? refused = null;
        foreach (var s in (await storage.GetSessionsAsync()).Where(s => !s.Synced))
        {
            var uploaded = true;
            try { await backend.RpcAsync("submit_attempt", new { p_attempt = Upload(s) }); }
            catch (BackendException ex) when (ex.Kind == BackendErrorKind.Rejected) { (refused, uploaded) = (ex.Message, false); }
            if (s.SubmissionId != null) await HandInAsync(s);
            // Notes typed during the upload stay unsynced, so they go up next time.
            var now = (await storage.GetSessionsAsync()).FirstOrDefault(x => x.Id == s.Id);
            if (now == null) continue;
            (now.HandedIn, now.HandInError) = (s.HandedIn, s.HandInError);
            now.Synced = uploaded && Text(now) == Text(s);
            await storage.SaveSessionAsync(now);
        }
        return refused;
    }

    /// <summary>Hands an assigned case in. The server grades it; sent again, only the written part changes.</summary>
    private async Task HandInAsync(SimulationResult s)
    {
        try
        {
            await backend.RpcAsync("submit_case", new { p_id = s.SubmissionId, p_log = s.Actions, p_elapsed = s.TimeElapsedSeconds, p_written = s.Written() });
            (s.HandedIn, s.HandInError) = (true, null);
        }
        catch (BackendException ex) when (ex.Kind == BackendErrorKind.Rejected) { s.HandInError = ex.Message; } // do not block the other work
    }

    private static string Text(SimulationResult s) => JsonSerializer.Serialize(s.Written());

    private static AttemptDto Upload(SimulationResult s) => new()
    {
        Id = s.Id,
        Kind = s.Kind,
        ContentId = s.ScenarioId,
        FinishedAt = s.CompletedAt,
        ElapsedSeconds = s.TimeElapsedSeconds,
        Log = new() { Actions = s.Actions },
        DeviceResult = new() { Title = s.Title, Score = s.Score, Met = s.ObjectivesMet, Total = s.ObjectivesTotal, Critical = s.CriticalFailures, Passed = s.Passed },
        Reactions = s.Reactions,
        Reflection = s.Reflection,
        Written = s.Written(),
    };

    /// <summary>Adds attempts made on the student's other devices. Local ones are never overwritten.</summary>
    private async Task PullAttemptsAsync()
    {
        var have = (await storage.GetSessionsAsync()).Select(s => s.Id).ToHashSet();
        foreach (var a in await backend.RpcAsync<List<AttemptDto>>("my_attempts") ?? new())
        {
            if (have.Contains(a.Id)) continue;
            var result = new SimulationResult
            {
                Id = a.Id, Kind = a.Kind, ScenarioId = a.ContentId, Title = a.DeviceResult.Title, Score = a.DeviceResult.Score,
                ObjectivesMet = a.DeviceResult.Met, ObjectivesTotal = a.DeviceResult.Total, CriticalFailures = a.DeviceResult.Critical,
                Passed = a.DeviceResult.Passed, TimeElapsedSeconds = a.ElapsedSeconds, CompletedAt = a.FinishedAt,
                Actions = a.Log.Actions, Synced = true,
            };
            a.Written.Reactions = a.Reactions;
            a.Written.Reflection = a.Reflection;
            result.Write(a.Written);
            await storage.SaveSessionAsync(result);
        }
    }

    private async Task SyncDecksAsync()
    {
        await decks.LoadAsync();
        for (var attempt = 0; attempt < 3; attempt++)
        {
            var mark = await ReadMarkAsync();
            var remote = await backend.RpcAsync<RemoteData>("pull_user_data", new { p_key = SpacedRepetitionService.StorageKey });
            var changedHere = Hash(decks.ExportState()) != mark.Hash;
            if (remote != null && remote.Revision != mark.Revision)
            {
                // Only the other device changed: take its copy. Both changed: combine them.
                var json = remote.Value.GetRawText();
                if (changedHere) decks.MergeState(json);
                else decks.ImportState(json);
                await decks.StoreAsync();
                if (!changedHere)
                {
                    await SaveMarkAsync(remote.Revision);
                    return;
                }
            }
            else if (remote != null && !changedHere)
            {
                return;
            }
            var state = decks.ExportState();
            var saved = await backend.RpcAsync<PushResult>("push_user_data", new
            {
                p_key = SpacedRepetitionService.StorageKey,
                p_value = JsonSerializer.Deserialize<JsonElement>(state),
                p_base = remote?.Revision ?? 0,
            });
            if (saved?.Saved != true) continue; // another device saved in between: pull, merge and try again
            await storage.SaveSettingAsync(DecksKey, $"{saved.Revision}:{Hash(state)}");
            return;
        }
    }

    private async Task<(int Revision, string Hash)> ReadMarkAsync()
    {
        var parts = (await storage.GetSettingAsync(DecksKey)).Split(':');
        return parts.Length == 2 && int.TryParse(parts[0], out var rev) ? (rev, parts[1]) : (0, "");
    }

    private Task SaveMarkAsync(int revision) => storage.SaveSettingAsync(DecksKey, $"{revision}:{Hash(decks.ExportState())}");

    private static string Hash(string s) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s)));

    private sealed class RemoteData
    {
        public int Revision { get; set; }
        public JsonElement Value { get; set; }
    }

    private sealed class PushResult
    {
        public bool Saved { get; set; }
        public int Revision { get; set; }
    }

    private sealed class AttemptDto
    {
        public string Id { get; set; } = "";
        public string Kind { get; set; } = "case";
        public string ContentId { get; set; } = "";
        public DateTime FinishedAt { get; set; }
        public int ElapsedSeconds { get; set; }
        public AttemptLog Log { get; set; } = new();
        public DeviceResultDto DeviceResult { get; set; } = new();
        public string Reactions { get; set; } = "";
        public string Reflection { get; set; } = "";
        public WrittenWork Written { get; set; } = new();
    }

    private sealed class AttemptLog
    {
        public List<LoggedAction> Actions { get; set; } = new();
    }

    private sealed class DeviceResultDto
    {
        public string Title { get; set; } = "";
        public int Score { get; set; }
        public int Met { get; set; }
        public int Total { get; set; }
        public int Critical { get; set; }
        public bool Passed { get; set; }
    }
}
