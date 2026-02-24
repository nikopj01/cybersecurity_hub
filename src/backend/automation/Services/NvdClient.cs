using System.Text.Json;
using System.Text.RegularExpressions;
using CyberPortal.Automation.Services.Interfaces;
using CyberPortal.Automation.Services.Models;

namespace CyberPortal.Automation.Services;

public class NvdClient : INvdClient
{
    private const int PageSize = 2000;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<NvdClient> _logger;

    public NvdClient(IHttpClientFactory httpClientFactory, ILogger<NvdClient> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<IReadOnlyCollection<NvdVulnerabilityItem>> FetchAsync(CancellationToken cancellationToken)
    {
        var client = _httpClientFactory.CreateClient("NvdClient");
        client.Timeout = TimeSpan.FromSeconds(90);
        var map = new Dictionary<string, NvdVulnerabilityItem>(StringComparer.OrdinalIgnoreCase);
        var windowStart = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var hardEnd = DateTime.UtcNow;

        while (windowStart <= hardEnd && !cancellationToken.IsCancellationRequested)
        {
            var windowEnd = windowStart.AddDays(119);
            if (windowEnd > hardEnd)
            {
                windowEnd = hardEnd;
            }

            await FetchWindowAsync(client, windowStart, windowEnd, map, cancellationToken);
            windowStart = windowEnd.AddSeconds(1);
            await Task.Delay(TimeSpan.FromMilliseconds(650), cancellationToken);
        }

        _logger.LogInformation("Fetched {Count} unique NVD vulnerabilities from 2026-01-01 onward.", map.Count);
        return map.Values.ToArray();
    }

    private async Task FetchWindowAsync(
        HttpClient client,
        DateTime windowStart,
        DateTime windowEnd,
        IDictionary<string, NvdVulnerabilityItem> map,
        CancellationToken cancellationToken)
    {
        var startIndex = 0;
        var totalResults = int.MaxValue;
        var startText = FormatNvdDate(windowStart);
        var endText = FormatNvdDate(windowEnd);

        while (startIndex < totalResults && !cancellationToken.IsCancellationRequested)
        {
            var url =
                $"https://services.nvd.nist.gov/rest/json/cves/2.0?resultsPerPage={PageSize}&startIndex={startIndex}&pubStartDate={Uri.EscapeDataString(startText)}&pubEndDate={Uri.EscapeDataString(endText)}";
            using var response = await GetWithRetryAsync(client, url, cancellationToken);

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

            if (document.RootElement.TryGetProperty("totalResults", out var totalElement))
            {
                totalResults = totalElement.GetInt32();
            }

            if (!document.RootElement.TryGetProperty("vulnerabilities", out var vulnerabilities))
            {
                break;
            }

            foreach (var item in vulnerabilities.EnumerateArray())
            {
                if (!item.TryGetProperty("cve", out var cve))
                {
                    continue;
                }

                var parsed = ParseCveItem(cve);
                if (parsed is null)
                {
                    continue;
                }

                map[parsed.CveId] = parsed;
            }

            _logger.LogInformation(
                "Fetched NVD window {Start}..{End} startIndex={StartIndex} count={Count} total={Total}.",
                startText,
                endText,
                startIndex,
                vulnerabilities.GetArrayLength(),
                totalResults);

            startIndex += PageSize;
            if (startIndex < totalResults)
            {
                await Task.Delay(TimeSpan.FromMilliseconds(900), cancellationToken);
            }
        }
    }

    private static NvdVulnerabilityItem? ParseCveItem(JsonElement cve)
    {
        var cveId = cve.GetProperty("id").GetString();
        if (string.IsNullOrWhiteSpace(cveId))
        {
            return null;
        }

        string? description = null;
        if (cve.TryGetProperty("descriptions", out var descriptions))
        {
            var englishDescription = descriptions.EnumerateArray()
                .FirstOrDefault(x =>
                    x.TryGetProperty("lang", out var langElement) &&
                    string.Equals(langElement.GetString(), "en", StringComparison.OrdinalIgnoreCase));
            if (englishDescription.ValueKind != JsonValueKind.Undefined &&
                englishDescription.TryGetProperty("value", out var descriptionValue))
            {
                description = descriptionValue.GetString();
            }
        }

        ParseCvss(cve, out var cvssScore, out var severity);

        var publishedAtUtc = cve.TryGetProperty("published", out var publishedElement) &&
                             DateTime.TryParse(publishedElement.GetString(), out var published)
            ? published.ToUniversalTime()
            : DateTime.UtcNow;
        var modifiedAtUtc = cve.TryGetProperty("lastModified", out var modifiedElement) &&
                            DateTime.TryParse(modifiedElement.GetString(), out var modified)
            ? modified.ToUniversalTime()
            : publishedAtUtc;
        var cveProgram = cve.TryGetProperty("sourceIdentifier", out var sourceIdentifierElement)
            ? sourceIdentifierElement.GetString()
            : null;
        var references = ParseReferences(cve);
        var productStatuses = ParseProductStatuses(cve);

        return new NvdVulnerabilityItem
        {
            CveId = cveId,
            Description = description,
            PublishedAtUtc = publishedAtUtc,
            LastModifiedAtUtc = modifiedAtUtc,
            CvssScore = cvssScore,
            Severity = severity,
            CveProgram = cveProgram,
            References = references,
            ProductStatuses = productStatuses
        };
    }

    private static string FormatNvdDate(DateTime value)
    {
        return value.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fff");
    }

    private async Task<HttpResponseMessage> GetWithRetryAsync(HttpClient client, string url, CancellationToken cancellationToken)
    {
        var attempt = 0;
        while (true)
        {
            attempt++;
            var response = await client.GetAsync(url, cancellationToken);
            if (response.IsSuccessStatusCode)
            {
                return response;
            }

            if ((int)response.StatusCode == 429 && attempt < 8)
            {
                var retryDelay = GetRetryDelay(response, attempt);
                response.Dispose();
                _logger.LogWarning("NVD rate limited request. Retrying in {DelaySeconds} seconds. Attempt={Attempt}", retryDelay.TotalSeconds, attempt);
                await Task.Delay(retryDelay, cancellationToken);
                continue;
            }

            response.EnsureSuccessStatusCode();
            return response;
        }
    }

    private static TimeSpan GetRetryDelay(HttpResponseMessage response, int attempt)
    {
        if (response.Headers.TryGetValues("Retry-After", out var values))
        {
            var raw = values.FirstOrDefault();
            if (int.TryParse(raw, out var seconds) && seconds > 0)
            {
                return TimeSpan.FromSeconds(seconds);
            }
        }

        var backoffSeconds = Math.Min(30, Math.Pow(2, attempt));
        return TimeSpan.FromSeconds(backoffSeconds);
    }

    private static void ParseCvss(JsonElement cve, out decimal? cvssScore, out string? severity)
    {
        cvssScore = null;
        severity = null;

        if (!cve.TryGetProperty("metrics", out var metrics))
        {
            return;
        }

        var metricOrder = new[] { "cvssMetricV31", "cvssMetricV30", "cvssMetricV2" };
        foreach (var metricName in metricOrder)
        {
            if (!metrics.TryGetProperty(metricName, out var metricArray) || metricArray.GetArrayLength() == 0)
            {
                continue;
            }

            var first = metricArray[0];
            if (!first.TryGetProperty("cvssData", out var cvssData))
            {
                continue;
            }

            if (cvssData.TryGetProperty("baseScore", out var scoreElement) && scoreElement.TryGetDecimal(out var scoreValue))
            {
                cvssScore = scoreValue;
            }

            if (cvssData.TryGetProperty("baseSeverity", out var severityElement))
            {
                severity = severityElement.GetString();
            }
            else if (first.TryGetProperty("baseSeverity", out var v2SeverityElement))
            {
                severity = v2SeverityElement.GetString();
            }

            return;
        }
    }

    private static IReadOnlyCollection<string> ParseReferences(JsonElement cve)
    {
        if (!cve.TryGetProperty("references", out var references))
        {
            return Array.Empty<string>();
        }

        return references.EnumerateArray()
            .Select(x => x.TryGetProperty("url", out var urlElement) ? urlElement.GetString() : null)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x!.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(50)
            .ToArray();
    }

    private static IReadOnlyCollection<string> ParseProductStatuses(JsonElement cve)
    {
        if (!cve.TryGetProperty("configurations", out var configurations))
        {
            return Array.Empty<string>();
        }

        var products = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var node in configurations.EnumerateArray())
        {
            if (!node.TryGetProperty("nodes", out var nodes))
            {
                continue;
            }

            foreach (var subNode in nodes.EnumerateArray())
            {
                if (!subNode.TryGetProperty("cpeMatch", out var cpeMatches))
                {
                    continue;
                }

                foreach (var match in cpeMatches.EnumerateArray())
                {
                    var vulnerable = match.TryGetProperty("vulnerable", out var vulnerableElement) && vulnerableElement.GetBoolean();
                    if (!vulnerable)
                    {
                        continue;
                    }

                    var criteria = match.TryGetProperty("criteria", out var criteriaElement) ? criteriaElement.GetString() : null;
                    if (string.IsNullOrWhiteSpace(criteria))
                    {
                        continue;
                    }

                    var parsed = ParseProductFromCpe(criteria);
                    if (!string.IsNullOrWhiteSpace(parsed))
                    {
                        products.Add(parsed);
                    }
                }
            }
        }

        return products.Take(50).ToArray();
    }

    private static string? ParseProductFromCpe(string criteria)
    {
        var parts = criteria.Split(':');
        if (parts.Length < 5)
        {
            return criteria.Trim();
        }

        var vendor = parts[3];
        var product = parts[4];
        if (string.IsNullOrWhiteSpace(vendor) || string.IsNullOrWhiteSpace(product))
        {
            return criteria.Trim();
        }

        var normalizedVendor = Regex.Replace(vendor, "_+", " ").Trim();
        var normalizedProduct = Regex.Replace(product, "_+", " ").Trim();
        return $"{normalizedVendor} / {normalizedProduct}";
    }
}
