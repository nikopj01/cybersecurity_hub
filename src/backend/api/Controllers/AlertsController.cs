using CyberPortal.Api.Controllers.Base;
using CyberPortal.Api.DTOs.Alerts;
using CyberPortal.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CyberPortal.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/alerts")]
public class AlertsController : UserScopedControllerBase
{
    private readonly IAlertService _alertService;

    public AlertsController(IAlertService alertService)
    {
        _alertService = alertService;
    }

    [HttpGet]
    public async Task<IActionResult> GetMine(CancellationToken cancellationToken)
    {
        var alerts = await _alertService.GetByUserIdAsync(GetUserId(), cancellationToken);
        return Ok(alerts);
    }

    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateAlertStatusRequest request, CancellationToken cancellationToken)
    {
        var result = await _alertService.UpdateStatusAsync(GetUserId(), id, request.IsRead, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }
}
