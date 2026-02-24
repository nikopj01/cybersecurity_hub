using CyberPortal.Api.Models;

namespace CyberPortal.Api.Repositories.Interfaces;

public interface IBookmarkRepository
{
    Task<IReadOnlyCollection<BookmarkItem>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);
    Task<BookmarkItem> AddAsync(BookmarkItem bookmark, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid userId, Guid bookmarkId, CancellationToken cancellationToken);
}
