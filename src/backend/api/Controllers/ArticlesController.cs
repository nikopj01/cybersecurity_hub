using CyberPortal.Api.DTOs.Articles;
using CyberPortal.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CyberPortal.Api.Controllers;

[ApiController]
[Route("api/articles")]
public class ArticlesController : ControllerBase
{
    private readonly IArticleService _articleService;

    public ArticlesController(IArticleService articleService)
    {
        _articleService = articleService;
    }

    [HttpGet]
    public async Task<IActionResult> GetPaged([FromQuery] GetArticlesQueryRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _articleService.GetPagedAsync(
            request.Page,
            request.PageSize,
            request.Title,
            request.SourceName,
            cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _articleService.GetByIdAsync(id, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }
}
