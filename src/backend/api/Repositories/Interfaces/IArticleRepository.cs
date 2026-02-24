using CyberPortal.Api.Models;

namespace CyberPortal.Api.Repositories.Interfaces;

public interface IArticleRepository
{
    Task<(IReadOnlyCollection<Article> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken);
    Task<Article?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
}
