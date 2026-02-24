using CyberPortal.Api.Data;
using CyberPortal.Api.Models;
using CyberPortal.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CyberPortal.Api.Repositories;

public class TechStackRepository : ITechStackRepository
{
    private readonly ApplicationDbContext _dbContext;

    public TechStackRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyCollection<TechStackItem>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await _dbContext.TechStackItems
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<TechStackItem> AddAsync(TechStackItem item, CancellationToken cancellationToken)
    {
        await _dbContext.TechStackItems.AddAsync(item, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return item;
    }

    public async Task<bool> DeleteAsync(Guid userId, Guid techStackId, CancellationToken cancellationToken)
    {
        var item = await _dbContext.TechStackItems
            .FirstOrDefaultAsync(x => x.UserId == userId && x.Id == techStackId, cancellationToken);
        if (item is null)
        {
            return false;
        }

        _dbContext.TechStackItems.Remove(item);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
