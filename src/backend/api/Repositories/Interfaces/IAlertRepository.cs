using CyberPortal.Api.Models;

namespace CyberPortal.Api.Repositories.Interfaces;

public interface IAlertRepository
{
    Task<IReadOnlyCollection<AlertInboxItem>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);
    Task<AlertInboxItem?> GetByIdForUserAsync(Guid userId, Guid alertId, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
