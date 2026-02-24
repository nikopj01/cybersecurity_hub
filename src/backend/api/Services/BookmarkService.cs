using CyberPortal.Api.DTOs.Bookmarks;
using CyberPortal.Api.Models;
using CyberPortal.Api.Repositories.Interfaces;
using CyberPortal.Api.Services.Interfaces;

namespace CyberPortal.Api.Services;

public class BookmarkService : IBookmarkService
{
    private readonly IBookmarkRepository _bookmarkRepository;

    public BookmarkService(IBookmarkRepository bookmarkRepository)
    {
        _bookmarkRepository = bookmarkRepository;
    }

    public async Task<IReadOnlyCollection<BookmarkItemDto>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        var bookmarks = await _bookmarkRepository.GetByUserIdAsync(userId, cancellationToken);
        return bookmarks.Select(ToDto).ToList();
    }

    public async Task<BookmarkItemDto> AddAsync(Guid userId, CreateBookmarkRequest request, CancellationToken cancellationToken)
    {
        var bookmark = await _bookmarkRepository.AddAsync(new BookmarkItem
        {
            UserId = userId,
            ItemType = request.ItemType,
            ItemId = request.ItemId
        }, cancellationToken);

        return ToDto(bookmark);
    }

    public Task<bool> DeleteAsync(Guid userId, Guid bookmarkId, CancellationToken cancellationToken)
    {
        return _bookmarkRepository.DeleteAsync(userId, bookmarkId, cancellationToken);
    }

    private static BookmarkItemDto ToDto(BookmarkItem item) =>
        new()
        {
            Id = item.Id,
            ItemType = item.ItemType,
            ItemId = item.ItemId,
            CreatedAtUtc = item.CreatedAtUtc
        };
}
