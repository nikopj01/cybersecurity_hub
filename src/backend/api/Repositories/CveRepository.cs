using CyberPortal.Api.Data;
using CyberPortal.Api.Models;
using CyberPortal.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CyberPortal.Api.Repositories;

public class CveRepository : ICveRepository
{
    private readonly ApplicationDbContext _dbContext;

    public CveRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<(IReadOnlyCollection<Cve> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken)
    {
        var query = _dbContext.Cves.AsNoTracking().OrderByDescending(x => x.PublishedAtUtc);
        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return (items, totalCount);
    }

    public Task<Cve?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _dbContext.Cves.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
}
