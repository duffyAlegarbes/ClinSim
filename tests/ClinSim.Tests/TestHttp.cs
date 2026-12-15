using System.Net;

namespace ClinSim.Tests;

/// <summary>An HttpClient that serves the app's wwwroot files, for services that fetch data/*.json.</summary>
internal static class TestHttp
{
    public static HttpClient Wwwroot() => new(new WwwrootHandler()) { BaseAddress = new Uri("http://localhost/") };

    private sealed class WwwrootHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var file = request.RequestUri!.AbsolutePath.TrimStart('/');
            // Tests never reach the real Supabase project in the shipped backend.json: accounts are off here.
            if (file == "data/backend.json")
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("""{"url":"","publishableKey":""}""", System.Text.Encoding.UTF8, "application/json") });
            var path = Path.Combine(TestPaths.Wwwroot, file);
            var res = File.Exists(path)
                ? new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(File.ReadAllText(path), System.Text.Encoding.UTF8, "application/json") }
                : new HttpResponseMessage(HttpStatusCode.NotFound);
            return Task.FromResult(res);
        }
    }
}

internal static class TestServices
{
    /// <summary>Accounts and sync, switched off (TestHttp serves an empty backend.json). Needs storage, decks and HttpClient.</summary>
    public static void AddAccounts(this Microsoft.Extensions.DependencyInjection.IServiceCollection s)
    {
        Microsoft.Extensions.DependencyInjection.ServiceCollectionServiceExtensions.AddSingleton<ClinSim.Services.BackendClient>(s);
        Microsoft.Extensions.DependencyInjection.ServiceCollectionServiceExtensions.AddSingleton<ClinSim.Services.AccountService>(s);
        Microsoft.Extensions.DependencyInjection.ServiceCollectionServiceExtensions.AddSingleton<ClinSim.Services.SyncService>(s);
        Microsoft.Extensions.DependencyInjection.ServiceCollectionServiceExtensions.AddSingleton<ClinSim.Services.ContentService>(s);
    }
}
