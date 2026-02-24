using CyberPortal.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CyberPortal.Api.Controllers;

[ApiController]
[Route("api/cves")]
public class CvesController : ControllerBase
{
    private readonly ICveService _cveService;

    public CvesController(ICveService cveService)
    {
        _cveService = cveService;
    }

    [HttpGet]
    public async Task<IActionResult> GetPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var result = await _cveService.GetPagedAsync(page, pageSize, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _cveService.GetByIdAsync(id, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }
}
