using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using CyberPortal.Automation.Services.Interfaces;
using CyberPortal.Automation.Services.Models;
using Google.Apis.Auth.OAuth2;
using Microsoft.Extensions.Options;

namespace CyberPortal.Automation.Services;

public class VertexAiClient : IVertexAiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IOptions<VertexAiOptions> _options;
    private readonly ILogger<VertexAiClient> _logger;

    public VertexAiClient(
        IHttpClientFactory httpClientFactory,
        IOptions<VertexAiOptions> options,
        ILogger<VertexAiClient> logger)
    {
        _httpClientFactory = httpClientFactory;
        _options = options;
        _logger = logger;
    }

    public async Task<VertexAiResponse> GenerateAsync(string prompt, CancellationToken cancellationToken)
    {
        var settings = _options.Value;
        if (string.IsNullOrWhiteSpace(settings.ProjectId))
        {
            throw new InvalidOperationException("VertexAi:ProjectId is required when Vertex AI is enabled.");
        }

        var endpoint = BuildEndpoint(settings);
        var requestBody = BuildRequestBody(prompt, settings.MaxOutputTokens);
        var payload = JsonSerializer.Serialize(requestBody, JsonOptions);

        var credential = await GoogleCredential.GetApplicationDefaultAsync(cancellationToken);
        var scopedCredential = credential.CreateScoped("https://www.googleapis.com/auth/cloud-platform");
        var accessToken = await scopedCredential.UnderlyingCredential.GetAccessTokenForRequestAsync();

        var maxAttempts = Math.Max(1, settings.RetryCount + 1);
        Exception? lastError = null;

        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                request.Content = new StringContent(payload, Encoding.UTF8, "application/json");

                var client = _httpClientFactory.CreateClient("VertexAiClient");
                client.Timeout = TimeSpan.FromSeconds(Math.Max(1, settings.TimeoutSeconds));

                using var response = await client.SendAsync(request, cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    if (IsTransient(response.StatusCode) && attempt < maxAttempts)
                    {
                        await Task.Delay(GetBackoffDelay(attempt), cancellationToken);
                        continue;
                    }

                    var errorBody = await response.Content.ReadAsStringAsync(cancellationToken);
                    throw new InvalidOperationException(
                        $"Vertex AI request failed with {(int)response.StatusCode}. Body length: {errorBody.Length}.");
                }

                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                return ParseResponse(content);
            }
            catch (Exception ex) when (attempt < maxAttempts && IsTransient(ex))
            {
                lastError = ex;
                _logger.LogWarning(ex, "Vertex AI transient error on attempt {Attempt}.", attempt);
                await Task.Delay(GetBackoffDelay(attempt), cancellationToken);
            }
            catch (Exception ex)
            {
                lastError = ex;
                break;
            }
        }

        throw new InvalidOperationException("Vertex AI request failed after retries.", lastError);
    }

    private static VertexAiResponse ParseResponse(string content)
    {
        using var doc = JsonDocument.Parse(content);
        var root = doc.RootElement;

        var modelText = root
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString();
        if (string.IsNullOrWhiteSpace(modelText))
        {
            throw new InvalidOperationException("Vertex AI returned empty model output.");
        }

        var normalizedModelText = NormalizeModelJsonText(modelText);
        using var modelDoc = JsonDocument.Parse(normalizedModelText);
        var modelRoot = modelDoc.RootElement;

        var summary = modelRoot.TryGetProperty("summary", out var summaryElement)
            ? summaryElement.GetString() ?? string.Empty
            : string.Empty;

        ExtractedEntities entities = new();
        if (modelRoot.TryGetProperty("entities", out var entitiesElement))
        {
            entities = new ExtractedEntities
            {
                Vendor = ReadArray(entitiesElement, "vendor"),
                Product = ReadArray(entitiesElement, "product"),
                Version = ReadArray(entitiesElement, "version"),
                TechStack = ReadArray(entitiesElement, "techStack")
            };
        }

        var promptTokens = 0;
        var outputTokens = 0;
        if (root.TryGetProperty("usageMetadata", out var usageMetadata))
        {
            if (usageMetadata.TryGetProperty("promptTokenCount", out var promptTokenCount))
            {
                promptTokens = promptTokenCount.GetInt32();
            }

            if (usageMetadata.TryGetProperty("candidatesTokenCount", out var candidatesTokenCount))
            {
                outputTokens = candidatesTokenCount.GetInt32();
            }
        }

        return new VertexAiResponse
        {
            Summary = summary,
            Entities = entities,
            PromptTokens = promptTokens,
            OutputTokens = outputTokens
        };
    }

    private static string NormalizeModelJsonText(string input)
    {
        var trimmed = input.Trim();
        if (trimmed.StartsWith("```", StringComparison.Ordinal))
        {
            var firstNewline = trimmed.IndexOf('\n');
            if (firstNewline > -1)
            {
                trimmed = trimmed[(firstNewline + 1)..];
            }

            var fenceEnd = trimmed.LastIndexOf("```", StringComparison.Ordinal);
            if (fenceEnd >= 0)
            {
                trimmed = trimmed[..fenceEnd];
            }
        }

        var firstBrace = trimmed.IndexOf('{');
        if (firstBrace < 0)
        {
            return trimmed;
        }

        var depth = 0;
        for (var i = firstBrace; i < trimmed.Length; i++)
        {
            var ch = trimmed[i];
            if (ch == '{')
            {
                depth++;
            }
            else if (ch == '}')
            {
                depth--;
                if (depth == 0)
                {
                    return trimmed[firstBrace..(i + 1)];
                }
            }
        }

        return trimmed[firstBrace..];
    }

    private static string[] ReadArray(JsonElement parent, string key)
    {
        if (!parent.TryGetProperty(key, out var node) || node.ValueKind != JsonValueKind.Array)
        {
            return Array.Empty<string>();
        }

        return node.EnumerateArray()
            .Where(x => x.ValueKind == JsonValueKind.String)
            .Select(x => x.GetString())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x!.Trim())
            .ToArray();
    }

    private static object BuildRequestBody(string prompt, int maxOutputTokens)
    {
        return new
        {
            contents = new[]
            {
                new
                {
                    role = "user",
                    parts = new[]
                    {
                        new { text = prompt }
                    }
                }
            },
            generationConfig = new
            {
                temperature = 0.1,
                maxOutputTokens,
                responseMimeType = "application/json",
                responseSchema = new
                {
                    type = "OBJECT",
                    required = new[] { "summary", "entities" },
                    properties = new
                    {
                        summary = new { type = "STRING" },
                        entities = new
                        {
                            type = "OBJECT",
                            properties = new
                            {
                                vendor = new { type = "ARRAY", items = new { type = "STRING" } },
                                product = new { type = "ARRAY", items = new { type = "STRING" } },
                                version = new { type = "ARRAY", items = new { type = "STRING" } },
                                techStack = new { type = "ARRAY", items = new { type = "STRING" } }
                            }
                        }
                    }
                }
            }
        };
    }

    private static string BuildEndpoint(VertexAiOptions options)
    {
        var location = string.IsNullOrWhiteSpace(options.Location) ? "global" : options.Location.Trim();
        var baseUrl = string.Equals(location, "global", StringComparison.OrdinalIgnoreCase)
            ? "https://aiplatform.googleapis.com"
            : $"https://{location}-aiplatform.googleapis.com";
        return $"{baseUrl}/v1/projects/{options.ProjectId}/locations/{location}/publishers/google/models/{options.ModelId}:generateContent";
    }

    private static bool IsTransient(HttpStatusCode statusCode)
    {
        return statusCode == HttpStatusCode.TooManyRequests || (int)statusCode >= 500;
    }

    private static bool IsTransient(Exception exception)
    {
        return exception is TaskCanceledException or HttpRequestException;
    }

    private static TimeSpan GetBackoffDelay(int attempt)
    {
        var capped = Math.Min(5, attempt);
        return TimeSpan.FromMilliseconds(250 * Math.Pow(2, capped));
    }
}
