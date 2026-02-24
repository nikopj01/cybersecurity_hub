using CyberPortal.Api.Models;

namespace CyberPortal.Api.Repositories.Interfaces;

public interface ICveRepository
{
    Task<(IReadOnlyCollection<Cve> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken);
    Task<Cve?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
}
