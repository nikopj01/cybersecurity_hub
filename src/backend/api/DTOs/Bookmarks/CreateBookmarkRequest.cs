namespace CyberPortal.Api.DTOs.Bookmarks;

public sealed class CreateBookmarkRequest
{
    public string ItemType { get; set; } = string.Empty;
    public Guid ItemId { get; set; }
}
