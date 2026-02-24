using CyberPortal.Api.Data;
using CyberPortal.Api.Models;
using CyberPortal.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CyberPortal.Api.Repositories;

public class BookmarkRepository : IBookmarkRepository
{
    private readonly ApplicationDbContext _dbContext;

    public BookmarkRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyCollection<BookmarkItem>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await _dbContext.Bookmarks
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<BookmarkItem> AddAsync(BookmarkItem bookmark, CancellationToken cancellationToken)
    {
        await _dbContext.Bookmarks.AddAsync(bookmark, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return bookmark;
    }

    public async Task<bool> DeleteAsync(Guid userId, Guid bookmarkId, CancellationToken cancellationToken)
    {
        var bookmark = await _dbContext.Bookmarks
            .FirstOrDefaultAsync(x => x.UserId == userId && x.Id == bookmarkId, cancellationToken);
        if (bookmark is null)
        {
            return false;
        }

        _dbContext.Bookmarks.Remove(bookmark);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
