using System.Diagnostics;
using System.Net;
using System.Text.Json;

namespace WebApplication1.Services;

public record EndpointStatus(string Name, string Category, string Url, string Status, long LatencyMs, int? StatusCode = null);

public record DomainReadinessResult(
    string Domain,
    bool DnsResolves,
    bool HasMxRecord,
    bool HasSpfRecord,
    bool HttpsReachable,
    string Summary
);

public class OpsMonitorService
{
    private readonly HttpClient _httpClient;

    public OpsMonitorService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<EndpointStatus>> CheckCloudEndpointsAsync()
    {
        var targets = new List<(string Name, string Category, string Url)>
        {
            ("Entra ID / Login Gateway", "Azure Core", "https://entra.microsoft.com/auth/login/"),
            ("Azure Portal", "Azure Core", "https://portal.azure.com"),
            ("Azure Resource Manager", "Azure Core", "https://management.azure.com"),
            ("Azure Status Feed", "Azure Core", "https://azurestatuscdn.azureedge.net/status/feed/"),
            ("Partner Center Portal", "CSP / Partner", "https://partner.microsoft.com"),
            ("Microsoft Graph API", "M365 / Partner", "https://microsoft.com")
        };

        var tasks = targets.Select(async t =>
        {
            var sw = Stopwatch.StartNew();
            try
            {
                using var response = await _httpClient.GetAsync(t.Url, HttpCompletionOption.ResponseHeadersRead);
                sw.Stop();
                long ms = sw.ElapsedMilliseconds;
                int code = (int)response.StatusCode;

                // 2xx, 3xx, and 401/403 (auth required) mean the gateway is alive and healthy
                bool isHealthy = code < 500 && code != 404;

                string status = !isHealthy
                    ? "Outage"
                    : (ms > 1500 ? "Degraded" : "Operational");

                return new EndpointStatus(t.Name, t.Category, t.Url, status, ms, code);
            }
            catch
            {
                sw.Stop();
                return new EndpointStatus(t.Name, t.Category, t.Url, "Outage", sw.ElapsedMilliseconds, null);
            }
        });

        return (await Task.WhenAll(tasks)).ToList();
    }

    public async Task<DomainReadinessResult> CheckPartnerDomainAsync(string rawDomain)
    {
        var domain = rawDomain.Trim().ToLower()
            .Replace("https://", "").Replace("http://", "").Split('/')[0];

        bool dnsResolves = false;
        try
        {
            var addresses = await Dns.GetHostAddressesAsync(domain);
            dnsResolves = addresses.Length > 0;
        }
        catch { }

        bool hasMx = await QueryDnsRecordExistsAsync(domain, "MX");
        bool hasSpf = await QueryDnsRecordExistsAsync(domain, "TXT", "v=spf1");

        bool httpsReachable = false;
        try
        {
            using var res = await _httpClient.GetAsync($"https://{domain}", HttpCompletionOption.ResponseHeadersRead);
            httpsReachable = true;
        }
        catch { }

        string summary = (dnsResolves && hasMx && hasSpf)
            ? "Ready for M365 / Azure Onboarding"
            : "Action Required: Missing DNS or Mail Records";

        return new DomainReadinessResult(domain, dnsResolves, hasMx, hasSpf, httpsReachable, summary);
    }

    private async Task<bool> QueryDnsRecordExistsAsync(string domain, string recordType, string? containsText = null)
    {
        try
        {
            var url = $"https://dns.google{Uri.EscapeDataString(domain)}&type={recordType}";
            var json = await _httpClient.GetStringAsync(url);

            using var doc = JsonDocument.Parse(json);
            if (!doc.RootElement.TryGetProperty("Answer", out var answers)) return false;

            if (containsText == null) return answers.GetArrayLength() > 0;

            foreach (var item in answers.EnumerateArray())
            {
                if (item.TryGetProperty("data", out var data) &&
                    data.GetString()?.Contains(containsText, StringComparison.OrdinalIgnoreCase) == true)
                {
                    return true;
                }
            }
        }
        catch { }
        return false;
    }
}
