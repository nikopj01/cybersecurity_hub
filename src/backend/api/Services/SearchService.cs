using CyberPortal.Api.DTOs.Search;
using CyberPortal.Api.Repositories.Interfaces;
using CyberPortal.Api.Services.Interfaces;

namespace CyberPortal.Api.Services;

public class SearchService : ISearchService
{
    private readonly ISearchRepository _searchRepository;

    public SearchService(ISearchRepository searchRepository)
    {
        _searchRepository = searchRepository;
    }

    public async Task<SearchResultDto> SearchAsync(string query, int take, CancellationToken cancellationToken)
    {
        var results = await _searchRepository.SearchAsync(query, take, cancellationToken);
        return new SearchResultDto
        {
            Items = results.Select(x => new SearchItemDto
            {
                ItemType = x.ItemType,
                ItemId = x.ItemId,
                Title = x.Title,
                Description = x.Description
            }).ToList()
        };
    }
}
