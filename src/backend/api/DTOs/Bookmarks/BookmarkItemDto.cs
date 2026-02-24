namespace CyberPortal.Api.DTOs.Bookmarks;

public sealed class BookmarkItemDto
{
    public Guid Id { get; set; }
    public string ItemType { get; set; } = string.Empty;
    public Guid ItemId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
