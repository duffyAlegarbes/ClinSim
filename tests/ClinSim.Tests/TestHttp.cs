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
            var path = Path.Combine(TestPaths.Wwwroot, request.RequestUri!.AbsolutePath.TrimStart('/'));
            var res = File.Exists(path)
                ? new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(File.ReadAllText(path), System.Text.Encoding.UTF8, "application/json") }
                : new HttpResponseMessage(HttpStatusCode.NotFound);
            return Task.FromResult(res);
        }
    }
}
