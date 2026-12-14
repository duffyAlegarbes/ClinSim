using System.Text.Json;
using ClinSim.Models;

namespace ClinSim.Services;

/// <summary>Who is signed in. The profile is also kept on this device, so the app knows the role offline.</summary>
public class AccountService(BackendClient backend, OfflineStorageService storage, SpacedRepetitionService decks)
{
    /// <summary>Change when the privacy notice changes in substance: everyone is asked to accept it again.</summary>
    public const string PrivacyVersion = "2026-12";
    public const string ProfileKey = "account:profile";
    /// <summary>The account this device's decks and attempts belong to. Empty for work done before signing in.</summary>
    public const string OwnerKey = "account:owner";

    private Task? _loading;

    public AccountProfile? Me { get; private set; }
    public bool IsSignedIn => Me != null;
    public bool NeedsConsent => Me != null && Me.ConsentVersion != PrivacyVersion;
    public bool CanTeach => Me?.Role is "instructor" or "admin";
    public bool IsAdmin => Me?.Role == "admin";

    /// <summary>Raised after signing in or out, or when the profile changes.</summary>
    public event Action? Changed;

    /// <summary>Restores the session and the saved profile, then refreshes it from the server in the background.</summary>
    public Task LoadAsync() => _loading ??= LoadCoreAsync();

    private async Task LoadCoreAsync()
    {
        await backend.RestoreAsync();
        if (backend.Session == null) return;
        try { Me = JsonSerializer.Deserialize<AccountProfile>(await storage.GetSettingAsync(ProfileKey, "null"), BackendClient.Json); }
        catch (JsonException) { }
        if (Me?.Id != backend.Session.UserId) Me = null;
        if (Me == null) await TryRefreshAsync();
        else _ = TryRefreshAsync();
        Changed?.Invoke();
    }

    /// <summary>Reads the profile again (a role may have been approved). Offline, the saved one stays.</summary>
    public async Task<bool> TryRefreshAsync()
    {
        try
        {
            await RefreshAsync();
            return true;
        }
        catch (BackendException ex)
        {
            if (ex.Kind == BackendErrorKind.SignedOut && Me != null)
            {
                Me = null;
                Changed?.Invoke();
            }
            return false;
        }
    }

    private async Task RefreshAsync()
    {
        Me = await backend.RpcAsync<AccountProfile>("get_me");
        await storage.SaveSettingAsync(ProfileKey, JsonSerializer.Serialize(Me, BackendClient.Json));
        Changed?.Invoke();
    }

    /// <summary>False when the person must first confirm their email.</summary>
    public async Task<bool> SignUpAsync(SignUpForm f, string redirectTo)
    {
        var signedIn = await backend.SignUpAsync(f.Email, f.Password, new
        {
            full_name = f.FullName.Trim(),
            student_number = f.StudentNumber.Trim(),
            wants_instructor = f.WantsInstructor ? "true" : "false",
            consent_version = PrivacyVersion,
        }, redirectTo);
        if (signedIn) await RefreshAsync();
        return signedIn;
    }

    public async Task SignInAsync(string email, string password)
    {
        await backend.SignInAsync(email, password);
        await RefreshAsync();
    }

    public async Task AdoptAsync(string refreshToken)
    {
        await backend.AdoptAsync(refreshToken);
        await RefreshAsync();
    }

    public async Task AcceptPrivacyAsync()
    {
        await backend.RpcAsync("accept_privacy", new { p_version = PrivacyVersion });
        await RefreshAsync();
    }

    public async Task UpdateProfileAsync(string fullName, string studentNumber, string? licenceNo)
    {
        await backend.RpcAsync("update_profile", new { p_full_name = fullName, p_student_number = studentNumber, p_licence_no = licenceNo });
        await RefreshAsync();
    }

    public async Task RequestInstructorAsync()
    {
        await backend.RpcAsync("request_instructor");
        await RefreshAsync();
    }

    /// <summary>Another account's decks and attempts are on this device (a shared computer).</summary>
    public async Task<bool> DeviceHoldsOtherAccountAsync()
    {
        var owner = await storage.GetSettingAsync(OwnerKey);
        return Me != null && owner.Length > 0 && owner != Me.Id;
    }

    public async Task ClaimDeviceAsync()
    {
        if (Me != null) await storage.SaveSettingAsync(OwnerKey, Me.Id);
    }

    /// <summary>Signs out. With <paramref name="clearDevice"/> the account's work is removed from this device too.</summary>
    public async Task SignOutAsync(bool clearDevice)
    {
        await backend.SignOutAsync();
        Me = null;
        await storage.SaveSettingAsync(ProfileKey, "null");
        if (clearDevice) await ClearDeviceAsync();
        Changed?.Invoke();
    }

    /// <summary>Removes decks, attempts and notes from this device. The session and display settings stay.</summary>
    public async Task ClearDeviceAsync()
    {
        await decks.ResetAsync();
        await storage.ClearPersonalAsync();
    }

    public async Task DeleteAccountAsync()
    {
        await backend.RpcAsync("delete_my_account");
        await SignOutAsync(clearDevice: true);
    }
}
