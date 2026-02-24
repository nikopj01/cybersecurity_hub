using Microsoft.AspNetCore.Identity;

namespace CyberPortal.Api.Models;

public class ApplicationUser : IdentityUser<Guid>
{
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();

    public ICollection<TechStackItem> TechStackItems { get; set; } = new List<TechStackItem>();

    public ICollection<AlertInboxItem> Alerts { get; set; } = new List<AlertInboxItem>();

    public ICollection<BookmarkItem> Bookmarks { get; set; } = new List<BookmarkItem>();
}
