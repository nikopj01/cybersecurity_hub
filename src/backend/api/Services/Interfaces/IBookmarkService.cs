using CyberPortal.Api.DTOs.Bookmarks;

namespace CyberPortal.Api.Services.Interfaces;

public interface IBookmarkService
{
    Task<IReadOnlyCollection<BookmarkItemDto>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);
    Task<BookmarkItemDto> AddAsync(Guid userId, CreateBookmarkRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid userId, Guid bookmarkId, CancellationToken cancellationToken);
}
