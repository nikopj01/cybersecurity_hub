using CyberPortal.Api.Data;
using CyberPortal.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CyberPortal.Api.Repositories;

public class SearchRepository : ISearchRepository
{
    private readonly ApplicationDbContext _dbContext;

    public SearchRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyCollection<(string ItemType, Guid ItemId, string Title, string? Description)>> SearchAsync(
        string query,
        int take,
        CancellationToken cancellationToken)
    {
        var articleResults = await _dbContext.Articles
            .AsNoTracking()
            .Where(x => EF.Functions.ILike(x.Title, $"%{query}%") || EF.Functions.ILike(x.Description ?? string.Empty, $"%{query}%"))
            .OrderByDescending(x => x.PublishedAtUtc)
            .Take(take)
            .Select(x => new ValueTuple<string, Guid, string, string?>("Article", x.Id, x.Title, x.Description))
            .ToListAsync(cancellationToken);

        var cveResults = await _dbContext.Cves
            .AsNoTracking()
            .Where(x => EF.Functions.ILike(x.CveId, $"%{query}%") || EF.Functions.ILike(x.Description ?? string.Empty, $"%{query}%"))
            .OrderByDescending(x => x.PublishedAtUtc)
            .Take(take)
            .Select(x => new ValueTuple<string, Guid, string, string?>("Cve", x.Id, x.CveId, x.Description))
            .ToListAsync(cancellationToken);

        return articleResults.Concat(cveResults).Take(take).ToList();
    }
}
