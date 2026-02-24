namespace CyberPortal.Api.Models;

public class BookmarkItem
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }

    public string ItemType { get; set; } = string.Empty;

    public Guid ItemId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public ApplicationUser User { get; set; } = default!;
}
