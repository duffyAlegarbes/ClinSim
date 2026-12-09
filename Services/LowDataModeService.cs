namespace ClinSim.Services;

/// <summary>
/// Low-data mode (Phase 18): the anatomy viewer shows the pre-rendered organ image
/// (images/organs/&lt;stage&gt;.webp) instead of downloading 3D models, until the learner asks for 3D.
/// The setting is stored with the other offline settings (IndexedDB, "lowBandwidthMode").
/// </summary>
public class LowDataModeService
{
    private readonly OfflineStorageService _storage;
    private bool? _enabled;

    public LowDataModeService(OfflineStorageService storage) => _storage = storage;

    /// <summary>Raised after the setting changes, so open viewers can react.</summary>
    public event Action? Changed;

    public async Task<bool> IsEnabledAsync()
    {
        if (_enabled is null)
        {
            try { _enabled = await _storage.GetLowBandwidthModeAsync(); }
            catch (Exception) { _enabled = false; } // storage unavailable: full 3D
        }
        return _enabled.Value;
    }

    public async Task SetAsync(bool enabled)
    {
        _enabled = enabled;
        try { await _storage.SetLowBandwidthModeAsync(enabled); }
        catch (Exception ex) { Console.WriteLine($"[LowDataMode] Could not save the setting: {ex.Message}"); }
        Changed?.Invoke();
    }
}
