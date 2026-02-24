using CyberPortal.Api.Controllers.Base;
using CyberPortal.Api.DTOs.TechStacks;
using CyberPortal.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CyberPortal.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/tech-stacks")]
public class TechStacksController : UserScopedControllerBase
{
    private readonly ITechStackService _techStackService;

    public TechStacksController(ITechStackService techStackService)
    {
        _techStackService = techStackService;
    }

    [HttpGet]
    public async Task<IActionResult> GetMine(CancellationToken cancellationToken)
    {
        var result = await _techStackService.GetByUserIdAsync(GetUserId(), cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTechStackRequest request, CancellationToken cancellationToken)
    {
        var result = await _techStackService.AddAsync(GetUserId(), request, cancellationToken);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _techStackService.DeleteAsync(GetUserId(), id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
