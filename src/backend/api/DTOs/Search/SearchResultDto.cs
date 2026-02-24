namespace CyberPortal.Api.DTOs.Search;

public sealed class SearchResultDto
{
    public IReadOnlyCollection<SearchItemDto> Items { get; set; } = Array.Empty<SearchItemDto>();
}

public sealed class SearchItemDto
{
    public string ItemType { get; set; } = string.Empty;
    public Guid ItemId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
}
