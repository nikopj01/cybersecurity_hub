namespace CyberPortal.Api.Repositories.Interfaces;

public interface ISearchRepository
{
    Task<IReadOnlyCollection<(string ItemType, Guid ItemId, string Title, string? Description)>> SearchAsync(string query, int take, CancellationToken cancellationToken);
}
