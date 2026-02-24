using CyberPortal.Api.DTOs.Search;
using CyberPortal.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CyberPortal.Api.Controllers;

[ApiController]
[Route("api/search")]
public class SearchController : ControllerBase
{
    private readonly ISearchService _searchService;

    public SearchController(ISearchService searchService)
    {
        _searchService = searchService;
    }

    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] SearchQueryRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _searchService.SearchAsync(request.Query, request.Take, cancellationToken);
        return Ok(result);
    }
}
