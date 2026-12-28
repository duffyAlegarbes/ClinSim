using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ClinSim.Services;

/// <summary>
/// wwwroot/data/backend.json. Both values are public by design: the database checks every request with
/// row-level security, and the publishable (anon) key only identifies the project. Never put the secret
/// (service_role) key here. Empty values switch accounts off; the rest of the app works without them.
/// </summary>
public sealed class BackendConfig
{
    public string Url { get; set; } = "";
    public string PublishableKey { get; set; } = "";
    public bool IsSet => Uri.TryCreate(Url, UriKind.Absolute, out _) && PublishableKey.Length > 0;
}

public enum BackendErrorKind
{
    /// <summary>No connection, or the server did not answer. Nothing was lost; try again later.</summary>
    Offline,
    /// <summary>Not signed in, or the session ended.</summary>
    SignedOut,
    /// <summary>The server refused the request; the message says why.</summary>
    Rejected,
}

public sealed class BackendException(string message, BackendErrorKind kind) : Exception(message)
{
    public BackendErrorKind Kind { get; } = kind;
}

public sealed record BackendSession(string AccessToken, string RefreshToken, DateTime ExpiresAt, string UserId);

/// <summary>
/// Talks to Supabase over plain HTTP (Batch 2, Phase 23): sign-up, sign-in and session refresh, and calls to the
/// database functions in supabase/migrations. The session is kept on this device so the app opens signed in.
/// </summary>
public class BackendClient(HttpClient http, OfflineStorageService storage)
{
    public const string SessionKey = "auth:session";
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    private readonly SemaphoreSlim _refreshing = new(1, 1);
    private Task<BackendConfig>? _config;
    private Task? _restoring;

    public BackendSession? Session { get; private set; }

    public Task<BackendConfig> ConfigAsync() => _config ??= LoadConfigAsync();

    private async Task<BackendConfig> LoadConfigAsync()
    {
        try { return await http.GetFromJsonAsync<BackendConfig>("data/backend.json", Json) ?? new(); }
        catch (Exception) { return new(); }
    }

    /// <summary>Reads the saved session once. Safe to call from every page.</summary>
    public Task RestoreAsync() => _restoring ??= RestoreCoreAsync();

    private async Task RestoreCoreAsync()
    {
        var json = await storage.GetSettingAsync(SessionKey);
        if (string.IsNullOrEmpty(json) || Session != null) return;
        try { Session = JsonSerializer.Deserialize<BackendSession>(json, Json); }
        catch (JsonException) { }
    }

    /// <summary>Creates the account. False when the project asks people to confirm their email before signing in.</summary>
    public async Task<bool> SignUpAsync(string email, string password, object metadata, string redirectTo)
    {
        var r = await AuthAsync<AuthResponse>(HttpMethod.Post, $"signup?redirect_to={Uri.EscapeDataString(redirectTo)}",
            new { email = email.Trim(), password, data = metadata });
        if (string.IsNullOrEmpty(r?.AccessToken)) return false;
        await SetSessionAsync(r);
        return true;
    }

    public async Task SignInAsync(string email, string password) =>
        await SetSessionAsync(await AuthAsync<AuthResponse>(HttpMethod.Post, "token?grant_type=password", new { email = email.Trim(), password }));

    public Task SendPasswordResetAsync(string email, string redirectTo) =>
        AuthAsync<JsonElement?>(HttpMethod.Post, $"recover?redirect_to={Uri.EscapeDataString(redirectTo)}", new { email = email.Trim() });

    /// <summary>Signs in with the refresh token from an email link (confirmation or password reset).</summary>
    public async Task AdoptAsync(string refreshToken) =>
        await SetSessionAsync(await AuthAsync<AuthResponse>(HttpMethod.Post, "token?grant_type=refresh_token", new { refresh_token = refreshToken }));

    public async Task ChangePasswordAsync(string password)
    {
        var token = await TokenAsync();
        await AuthAsync<JsonElement?>(HttpMethod.Put, "user", new { password }, token);
    }

    /// <summary>Ends the session here, and on the server when it can be reached.</summary>
    public async Task SignOutAsync()
    {
        var token = Session?.AccessToken;
        await ClearSessionAsync();
        if (token == null) return;
        try { await AuthAsync<JsonElement?>(HttpMethod.Post, "logout?scope=local", new { }, token); }
        catch (BackendException) { } // the local session is gone either way
    }

    /// <summary>Calls a database function. Argument names must match the function (p_class, p_code...).</summary>
    public async Task<T?> RpcAsync<T>(string function, object? args = null)
    {
        for (var attempt = 0; ; attempt++)
        {
            var token = await TokenAsync();
            using var res = await SendAsync(HttpMethod.Post, $"rest/v1/rpc/{function}", args ?? new { }, token);
            if (res.StatusCode == HttpStatusCode.Unauthorized && attempt == 0)
            {
                await RefreshAsync(token); // expired early (clock difference, or revoked)
                continue;
            }
            return await ReadAsync<T>(res);
        }
    }

    public Task RpcAsync(string function, object? args = null) => RpcAsync<JsonElement?>(function, args);

    private async Task<string> TokenAsync()
    {
        await RestoreAsync();
        var s = Session ?? throw SignedOut();
        if (s.ExpiresAt > DateTime.UtcNow.AddSeconds(30)) return s.AccessToken;
        await RefreshAsync(s.AccessToken);
        return (Session ?? throw SignedOut()).AccessToken;
    }

    /// <summary>One refresh at a time: a refresh token works once, so two in parallel would end the session.</summary>
    private async Task RefreshAsync(string staleToken)
    {
        await _refreshing.WaitAsync();
        try
        {
            if (Session == null) throw SignedOut();
            if (Session.AccessToken != staleToken) return; // another call already refreshed it
            if (await AdoptOtherTabAsync()) return;
            try
            {
                await SetSessionAsync(await AuthAsync<AuthResponse>(HttpMethod.Post, "token?grant_type=refresh_token", new { refresh_token = Session.RefreshToken }));
            }
            catch (BackendException ex) when (ex.Kind != BackendErrorKind.Offline)
            {
                await ClearSessionAsync();
                throw SignedOut();
            }
        }
        finally { _refreshing.Release(); }
    }

    /// <summary>
    /// Another tab may have refreshed, signed out or signed in as someone else since this one read the session.
    /// Using this tab's old refresh token then would end the session everywhere. True when a fresh token was taken over.
    /// </summary>
    private async Task<bool> AdoptOtherTabAsync()
    {
        const string unknown = "?"; // nothing saved: storage is off (private browsing)
        var json = await storage.GetSettingAsync(SessionKey, unknown);
        if (json == unknown) return false;
        BackendSession? saved = null;
        try { if (json.Length > 0) saved = JsonSerializer.Deserialize<BackendSession>(json, Json); }
        catch (JsonException) { return false; }
        if (saved == null || saved.UserId != Session!.UserId)
        {
            Session = null; // only here: what the other tab saved stays
            throw SignedOut();
        }
        if (saved.AccessToken == Session.AccessToken) return false;
        Session = saved;
        return saved.ExpiresAt > DateTime.UtcNow.AddSeconds(30);
    }

    private static BackendException SignedOut() => new("Your session has ended. Please sign in again.", BackendErrorKind.SignedOut);

    private async Task SetSessionAsync(AuthResponse? r)
    {
        if (string.IsNullOrEmpty(r?.AccessToken) || string.IsNullOrEmpty(r.RefreshToken) || string.IsNullOrEmpty(r.User?.Id))
            throw new BackendException("The server sent an incomplete sign-in. Please try again.", BackendErrorKind.Rejected);
        Session = new(r.AccessToken, r.RefreshToken, DateTime.UtcNow.AddSeconds(r.ExpiresIn), r.User.Id);
        await storage.SaveSettingAsync(SessionKey, JsonSerializer.Serialize(Session, Json));
    }

    private async Task ClearSessionAsync()
    {
        Session = null;
        await storage.SaveSettingAsync(SessionKey, "");
    }

    private async Task<T?> AuthAsync<T>(HttpMethod method, string path, object body, string? token = null)
    {
        using var res = await SendAsync(method, $"auth/v1/{path}", body, token);
        return await ReadAsync<T>(res);
    }

    private async Task<HttpResponseMessage> SendAsync(HttpMethod method, string path, object body, string? token)
    {
        var config = await ConfigAsync();
        if (!config.IsSet) throw new BackendException("Accounts are not set up on this site.", BackendErrorKind.Rejected);
        using var req = new HttpRequestMessage(method, $"{config.Url.TrimEnd('/')}/{path}") { Content = JsonContent.Create(body, body.GetType(), options: Json) };
        req.Headers.Add("apikey", config.PublishableKey);
        if (token != null) req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        HttpResponseMessage res;
        try { res = await http.SendAsync(req); }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            throw new BackendException("Could not reach the server. Check your connection and try again.", BackendErrorKind.Offline);
        }
        if ((int)res.StatusCode < 500 && res.StatusCode != HttpStatusCode.TooManyRequests) return res;
        res.Dispose();
        // Temporary, like a lost connection: it must not end the session or mark work as refused.
        if (res.StatusCode == HttpStatusCode.TooManyRequests) throw new BackendException("Too many tries. Wait a few minutes and try again.", BackendErrorKind.Offline);
        throw new BackendException("The server is not answering right now. Try again later.", BackendErrorKind.Offline);
    }

    private static async Task<T?> ReadAsync<T>(HttpResponseMessage res)
    {
        var text = await res.Content.ReadAsStringAsync();
        if (res.IsSuccessStatusCode)
        {
            try { return string.IsNullOrWhiteSpace(text) || text == "null" ? default : JsonSerializer.Deserialize<T>(text, Json); }
            catch (JsonException) { throw new BackendException("The server sent something ClinSim could not read. Reload the page and try again.", BackendErrorKind.Offline); }
        }
        ErrorResponse? e = null;
        try { e = JsonSerializer.Deserialize<ErrorResponse>(text, Json); }
        catch (JsonException) { }
        if (res.StatusCode == HttpStatusCode.Unauthorized) throw SignedOut();
        throw new BackendException(Friendly(e, res.StatusCode), BackendErrorKind.Rejected);
    }

    private static string Friendly(ErrorResponse? e, HttpStatusCode code) => e?.ErrorCode switch
    {
        "invalid_credentials" => "The email or password is not right.",
        "email_not_confirmed" => "Confirm your email first. The link is in the message we sent you.",
        "user_already_exists" or "email_exists" => "An account already uses this email. Sign in instead.",
        "weak_password" => "Choose a longer password (at least 8 characters).",
        "over_email_send_rate_limit" or "over_request_rate_limit" => "Too many tries. Wait a few minutes and try again.",
        // Postgres error classes 22 and 23 (a malformed id, a broken constraint): the text is for programmers.
        _ when e?.Code is "22P02" => "This was not found. Check the link.",
        _ when e?.Code is { Length: 5 } c && (c.StartsWith("22") || c.StartsWith("23")) => "The server could not accept these details. Check them and try again.",
        _ => e?.Message ?? e?.Msg ?? $"The server refused the request ({(int)code}).",
    };

    private sealed class AuthResponse
    {
        [JsonPropertyName("access_token")] public string? AccessToken { get; set; }
        [JsonPropertyName("refresh_token")] public string? RefreshToken { get; set; }
        [JsonPropertyName("expires_in")] public int ExpiresIn { get; set; }
        public AuthUser? User { get; set; }
    }

    private sealed class AuthUser
    {
        public string? Id { get; set; }
    }

    private sealed class ErrorResponse
    {
        [JsonPropertyName("error_code")] public string? ErrorCode { get; set; }
        /// <summary>From the database a text such as "P0001"; from sign-in a number.</summary>
        [JsonPropertyName("code")] public JsonElement RawCode { get; set; }
        [JsonIgnore] public string? Code => RawCode.ValueKind == JsonValueKind.String ? RawCode.GetString() : null;
        public string? Message { get; set; }
        public string? Msg { get; set; }
    }
}
