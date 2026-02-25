namespace CyberPortal.Api.DTOs.Articles;

public sealed class GetArticlesQueryRequest
{
    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 20;

    public string? Title { get; set; }

    public string? SourceName { get; set; }
}
