using CyberPortal.Api.DTOs.Search;

namespace CyberPortal.Api.Services.Interfaces;

public interface ISearchService
{
    Task<SearchResultDto> SearchAsync(string query, int take, CancellationToken cancellationToken);
}
