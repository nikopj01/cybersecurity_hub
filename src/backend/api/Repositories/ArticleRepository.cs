using CyberPortal.Api.Data;
using CyberPortal.Api.Models;
using CyberPortal.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CyberPortal.Api.Repositories;

public class ArticleRepository : IArticleRepository
{
    private readonly ApplicationDbContext _dbContext;

    public ArticleRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<(IReadOnlyCollection<Article> Items, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        string? title,
        string? sourceName,
        CancellationToken cancellationToken)
    {
        IQueryable<Article> query = _dbContext.Articles.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(title))
        {
            query = query.Where(x => EF.Functions.ILike(x.Title, $"%{title}%"));
        }

        if (!string.IsNullOrWhiteSpace(sourceName))
        {
            query = query.Where(x => x.SourceName == sourceName);
        }

        query = query.OrderByDescending(x => x.PublishedAtUtc);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return (items, totalCount);
    }

    public Task<Article?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _dbContext.Articles.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
}
