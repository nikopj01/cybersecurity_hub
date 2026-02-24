namespace CyberPortal.Api.DTOs.Articles;

public sealed class ArticleSummaryDto
{
    public Guid Id { get; set; }
    public string SourceName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public DateTime PublishedAtUtc { get; set; }
    public string? ThumbnailUrl { get; set; }
}

