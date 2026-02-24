namespace CyberPortal.Api.DTOs.Articles;

public sealed class ArticleDetailsDto
{
    public Guid Id { get; set; }
    public string SourceName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime PublishedAtUtc { get; set; }
    public string? ThumbnailUrl { get; set; }
    public IReadOnlyCollection<string> Iocs { get; set; } = Array.Empty<string>();
    public string? AiSummary { get; set; }
    public string? AiRecommendation { get; set; }
    public IReadOnlyCollection<string> AiEntities { get; set; } = Array.Empty<string>();
}

