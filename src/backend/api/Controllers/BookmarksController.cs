using CyberPortal.Api.Controllers.Base;
using CyberPortal.Api.DTOs.Bookmarks;
using CyberPortal.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CyberPortal.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/bookmarks")]
public class BookmarksController : UserScopedControllerBase
{
    private readonly IBookmarkService _bookmarkService;

    public BookmarksController(IBookmarkService bookmarkService)
    {
        _bookmarkService = bookmarkService;
    }

    [HttpGet]
    public async Task<IActionResult> GetMine(CancellationToken cancellationToken)
    {
        var bookmarks = await _bookmarkService.GetByUserIdAsync(GetUserId(), cancellationToken);
        return Ok(bookmarks);
    }

    [HttpPost]
    public async Task<IActionResult> Add([FromBody] CreateBookmarkRequest request, CancellationToken cancellationToken)
    {
        var bookmark = await _bookmarkService.AddAsync(GetUserId(), request, cancellationToken);
        return Ok(bookmark);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _bookmarkService.DeleteAsync(GetUserId(), id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
