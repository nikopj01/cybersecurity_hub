namespace CyberPortal.Automation.Models;

public class ArticleRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string SourceName { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;

    public string? GuidValue { get; set; }

    public string? Description { get; set; }

    public DateTime PublishedAtUtc { get; set; }

    public string IocsJson { get; set; } = "[]";

    public string? ThumbnailUrl { get; set; }

    public string? AiSummary { get; set; }

    public string? AiRecommendation { get; set; }

    public string? AiEntitiesJson { get; set; }
}

