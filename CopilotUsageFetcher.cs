using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CopilotUsageTracker;

// Limited to things we find useful
record CopilotUsageQuota(
    float PercentRemaining,
    bool Unlimited,
    DateTime TimestampUtc,
    long CreditsUsed
);
record CopilotUsageSnapshots(
    CopilotUsageQuota Chat,
    CopilotUsageQuota Completions,
    CopilotUsageQuota PremiumInteractions
);
record CopilotUsage(
    string Login,
    DateTime QuotaResetDate,
    CopilotUsageSnapshots QuotaSnapshots
);

class CopilotUsageFetcher(string queryEndpoint)
{
    private readonly HttpClient _httpClient = new();
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web) {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    //-------------------------------------------------------------------------------------------------------------------------------------

    public bool TestCredentials(string username, string accessToken) {
        var req = BuildRequest(accessToken);
        var res = _httpClient.Send(req);
        return res.IsSuccessStatusCode;
    }

    //-------------------------------------------------------------------------------------------------------------------------------------

    public CopilotUsage? FetchUsage(string username, string accessToken) {
        var req = BuildRequest(accessToken);
        var res = _httpClient.Send(req);
        if (!res.IsSuccessStatusCode) {
            return null;
        }

        var stream = res.Content.ReadAsStream();
        var decoded = JsonSerializer.Deserialize<CopilotUsage>(stream, _jsonOptions);
        return decoded;
    }

    //-------------------------------------------------------------------------------------------------------------------------------------

    private HttpRequestMessage BuildRequest(string accessToken) {
        // See https://docs.github.com/en/rest/authentication/authenticating-to-the-rest-api?apiVersion=2026-03-10#about-authentication
        var req = new HttpRequestMessage(HttpMethod.Get, queryEndpoint);
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        req.Headers.UserAgent.Add(new ProductInfoHeaderValue("CopilotUsageTracker", "1.0"));
        req.Headers.Add("X-GitHub-Api-Version", "2026-03-10");
        return req;
    }
}
