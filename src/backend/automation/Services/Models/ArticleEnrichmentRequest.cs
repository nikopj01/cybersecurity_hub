namespace CyberPortal.Automation.Services.Models;

public sealed class ArticleEnrichmentRequest
{
    public string SourceName { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;

    public string? Description { get; set; }
}
