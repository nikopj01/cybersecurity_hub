using System.Xml.Linq;
using CyberPortal.Automation.Services.Interfaces;
using CyberPortal.Automation.Services.Models;
using System.Net;
using System.Text.RegularExpressions;

namespace CyberPortal.Automation.Services;

public class RssFeedClient : IRssFeedClient
{
    private static readonly (string Name, string Url)[] FeedSources =
    {
        ("TheHackersNews", "https://feeds.feedburner.com/TheHackersNews"),
        ("BleepingComputer", "https://www.bleepingcomputer.com/feed/"),
        ("DarkReading", "https://www.darkreading.com/rss.xml"),
        ("CSOOnline", "https://www.csoonline.com/feed/"),
        ("SecurityWeek", "https://feeds.feedburner.com/securityweek")
    };

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<RssFeedClient> _logger;

    public RssFeedClient(IHttpClientFactory httpClientFactory, ILogger<RssFeedClient> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<IReadOnlyCollection<NewsFeedItem>> FetchAsync(CancellationToken cancellationToken)
    {
        var client = _httpClientFactory.CreateClient("RssClient");
        client.Timeout = TimeSpan.FromSeconds(30);

        var items = new List<NewsFeedItem>();
        foreach (var source in FeedSources)
        {
            try
            {
                var xml = await client.GetStringAsync(source.Url, cancellationToken);
                var doc = XDocument.Parse(xml);
                var channelItems = doc.Descendants("item");
                var mediaNs = XNamespace.Get("http://search.yahoo.com/mrss/");

                foreach (var item in channelItems)
                {
                    var title = item.Element("title")?.Value ?? "Untitled";
                    var link = item.Element("link")?.Value ?? string.Empty;
                    if (string.IsNullOrWhiteSpace(link))
                    {
                        continue;
                    }

                    var guid = item.Element("guid")?.Value;
                    var description = item.Element("description")?.Value;
                    var publishedAtUtc = DateTime.TryParse(item.Element("pubDate")?.Value, out var published)
                        ? published.ToUniversalTime()
                        : DateTime.UtcNow;
                    var thumbnailUrl = ResolveThumbnailUrl(item, mediaNs);
                    if (string.IsNullOrWhiteSpace(thumbnailUrl))
                    {
                        thumbnailUrl = await ResolveThumbnailFromArticleAsync(client, link, cancellationToken);
                    }

                    items.Add(new NewsFeedItem
                    {
                        SourceName = source.Name,
                        Title = title,
                        Url = link.Trim(),
                        GuidValue = string.IsNullOrWhiteSpace(guid) ? null : guid.Trim(),
                        Description = description,
                        PublishedAtUtc = publishedAtUtc,
                        ThumbnailUrl = thumbnailUrl
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to parse feed {SourceName}.", source.Name);
            }
        }

        _logger.LogInformation("Fetched {Count} RSS items.", items.Count);
        return items;
    }

    private static string? ResolveThumbnailUrl(XElement item, XNamespace mediaNs)
    {
        var mediaThumb = item.Element(mediaNs + "thumbnail")?.Attribute("url")?.Value;
        if (!string.IsNullOrWhiteSpace(mediaThumb))
        {
            return mediaThumb.Trim();
        }

        var mediaContent = item.Elements(mediaNs + "content")
            .FirstOrDefault(x =>
            {
                var type = x.Attribute("type")?.Value;
                return !string.IsNullOrWhiteSpace(type) && type.StartsWith("image/", StringComparison.OrdinalIgnoreCase);
            })
            ?.Attribute("url")?.Value;
        if (!string.IsNullOrWhiteSpace(mediaContent))
        {
            return mediaContent.Trim();
        }

        var enclosure = item.Elements("enclosure")
            .FirstOrDefault(x =>
            {
                var type = x.Attribute("type")?.Value;
                return !string.IsNullOrWhiteSpace(type) && type.StartsWith("image/", StringComparison.OrdinalIgnoreCase);
            })
            ?.Attribute("url")?.Value;
        if (!string.IsNullOrWhiteSpace(enclosure))
        {
            return enclosure.Trim();
        }

        return null;
    }

    private static async Task<string?> ResolveThumbnailFromArticleAsync(HttpClient client, string articleUrl, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await client.GetAsync(articleUrl, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var html = await response.Content.ReadAsStringAsync(cancellationToken);
            if (string.IsNullOrWhiteSpace(html))
            {
                return null;
            }

            var image = ExtractMetaImage(html, "og:image")
                        ?? ExtractMetaImage(html, "twitter:image")
                        ?? ExtractFirstImage(html);
            if (string.IsNullOrWhiteSpace(image))
            {
                return null;
            }

            if (Uri.TryCreate(image, UriKind.Absolute, out var absolute))
            {
                return absolute.ToString();
            }

            if (Uri.TryCreate(articleUrl, UriKind.Absolute, out var articleUri) &&
                Uri.TryCreate(articleUri, image, out var resolved))
            {
                return resolved.ToString();
            }

            return null;
        }
        catch
        {
            return null;
        }
    }

    private static string? ExtractMetaImage(string html, string property)
    {
        var pattern = $"""<meta[^>]+(?:property|name)\s*=\s*["']{Regex.Escape(property)}["'][^>]+content\s*=\s*["'](?<url>[^"']+)["'][^>]*>""";
        var match = Regex.Match(html, pattern, RegexOptions.IgnoreCase | RegexOptions.Singleline);
        if (!match.Success)
        {
            return null;
        }

        return WebUtility.HtmlDecode(match.Groups["url"].Value).Trim();
    }

    private static string? ExtractFirstImage(string html)
    {
        var match = Regex.Match(
            html,
            """<img[^>]+src\s*=\s*["'](?<url>[^"']+)["'][^>]*>""",
            RegexOptions.IgnoreCase | RegexOptions.Singleline);
        if (!match.Success)
        {
            return null;
        }

        return WebUtility.HtmlDecode(match.Groups["url"].Value).Trim();
    }
}
