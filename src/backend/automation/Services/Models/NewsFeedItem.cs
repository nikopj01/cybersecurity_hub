namespace CyberPortal.Automation.Services.Models;

public sealed class NewsFeedItem
{
    public string SourceName { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;

    public string? GuidValue { get; set; }

    public string? Description { get; set; }

    public DateTime PublishedAtUtc { get; set; }

    public string? ThumbnailUrl { get; set; }
}

