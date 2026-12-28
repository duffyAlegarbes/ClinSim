using System.Net.Http.Json;
using System.Text.Json;
using ClinSim.Models;

namespace ClinSim.Services;

/// <summary>PNLE practice questions from wwwroot/data/pnle/questions.json, loaded once.</summary>
public class PnleService
{
    public const string BankPath = "data/pnle/questions.json";
    public const int SetSize = 20;
    private static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true };

    private readonly HttpClient _http;
    private PnleBank? _bank;

    public PnleService(HttpClient http) => _http = http;

    public async Task<PnleBank> GetBankAsync()
    {
        if (_bank != null) return _bank;
        try { _bank = await _http.GetFromJsonAsync<PnleBank>(BankPath, Json); }
        catch (Exception e) when (e is HttpRequestException or JsonException or NotSupportedException or TaskCanceledException) { }
        return _bank ?? new PnleBank(); // a failed load is not kept: the next set tries again
    }

    /// <summary>A practice set: up to <paramref name="count"/> questions in random order, from one area (NP1..NP5) or all.</summary>
    public async Task<List<PnleQuestion>> GetSetAsync(string? area = null, int count = SetSize, Random? random = null)
    {
        var bank = await GetBankAsync();
        var pool = bank.Questions.Where(q => area == null || q.Area == area).ToList();
        var rng = random ?? Random.Shared;
        return pool.OrderBy(_ => rng.Next()).Take(count).ToList();
    }
}
