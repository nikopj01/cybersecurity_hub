using CyberPortal.Api.Models;

namespace CyberPortal.Api.Repositories.Interfaces;

public interface ITechStackRepository
{
    Task<IReadOnlyCollection<TechStackItem>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);
    Task<TechStackItem> AddAsync(TechStackItem item, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid userId, Guid techStackId, CancellationToken cancellationToken);
}
