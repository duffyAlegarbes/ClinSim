using System.Text.Json;
using Microsoft.JSInterop;
using ClinSim.Models;

namespace ClinSim.Services;

public class OfflineStorageService
{
    private readonly IJSRuntime _js;

    public OfflineStorageService(IJSRuntime js)
    {
        _js = js;
    }

    public async Task<bool> SaveSessionAsync(SimulationResult session)
    {
        try
        {
            // camelCase: the IndexedDB store's key is "id".
            var json = JsonSerializer.Serialize(session, JsonSerializerOptions.Web);
            return await _js.InvokeAsync<bool>("clinsimStorage.saveSession", json);
        }
        catch
        {
            return false;
        }
    }

    public async Task<List<SimulationResult>> GetSessionsAsync()
    {
        try
        {
            var json = await _js.InvokeAsync<string>("clinsimStorage.getSessions");
            // One by one: a damaged attempt (a hand-edited backup) must not hide all the others.
            return (JsonSerializer.Deserialize<List<JsonElement>>(json) ?? new()).Select(Read).OfType<SimulationResult>().ToList();
        }
        catch
        {
            return new List<SimulationResult>();
        }
    }

    private static SimulationResult? Read(JsonElement e)
    {
        try
        {
            var s = e.Deserialize<SimulationResult>(JsonSerializerOptions.Web);
            return s is { Id: not null, ScenarioId: not null, Title: not null, Actions: not null, Reactions: not null, Reflection: not null, Charts: not null, Plans: not null, Handoff: not null } ? s : null;
        }
        catch (JsonException) { return null; }
    }

    public async Task<bool> ExportBackupAsync()
    {
        try
        {
            return await _js.InvokeAsync<bool>("clinsimStorage.exportBackupFile");
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> ImportBackupAsync(string jsonContent)
    {
        try
        {
            using var doc = JsonDocument.Parse(jsonContent);
            if (!doc.RootElement.TryGetProperty("sessions", out var sessions) || sessions.EnumerateArray().Any(s => Read(s) == null)) return false;
            return await _js.InvokeAsync<bool>("clinsimStorage.importBackupData", jsonContent);
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> SetLowBandwidthModeAsync(bool enabled)
    {
        return await _js.InvokeAsync<bool>("clinsimStorage.saveSetting", "lowBandwidthMode", enabled.ToString().ToLower());
    }

    public async Task<bool> GetLowBandwidthModeAsync()
    {
        var val = await _js.InvokeAsync<string>("clinsimStorage.getSetting", "lowBandwidthMode", "false");
        return val == "true";
    }

    /// <summary>Reads a saved setting; returns the default when storage is unavailable.</summary>
    public async Task<string> GetSettingAsync(string key, string defaultValue = "")
    {
        try
        {
            return await _js.InvokeAsync<string>("clinsimStorage.getSetting", key, defaultValue) ?? defaultValue;
        }
        catch
        {
            return defaultValue;
        }
    }

    public async Task SaveSettingAsync(string key, string value)
    {
        try
        {
            await _js.InvokeAsync<bool>("clinsimStorage.saveSetting", key, value);
        }
        catch
        {
            // Storage is optional: private browsing or tests.
        }
    }

    /// <summary>Removes attempts, decks and notes from this device (a shared computer). Display settings and the session stay.</summary>
    public async Task ClearPersonalAsync()
    {
        try { await _js.InvokeAsync<bool>("clinsimStorage.clearPersonal", (object)new[] { "lowBandwidthMode", OnboardedKey, BackendClient.SessionKey, AccountService.ProfileKey }); }
        catch (Exception) { } // storage is optional
    }

    /// <summary>Setting keys used by the home page.</summary>
    public const string OnboardedKey = "onboarded";
    public const string LastCaseKey = "lastCase";

    public async Task<bool> IsOnlineAsync()
    {
        try
        {
            return await _js.InvokeAsync<bool>("clinsimStorage.isOnline");
        }
        catch
        {
            return true;
        }
    }
}