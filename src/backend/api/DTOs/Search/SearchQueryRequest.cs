namespace CyberPortal.Api.DTOs.Search;

public sealed class SearchQueryRequest
{
    public string Query { get; set; } = string.Empty;

    public int Take { get; set; } = 20;
}
