using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace CyberPortal.Api.Controllers.Base;

public abstract class UserScopedControllerBase : ControllerBase
{
    protected Guid GetUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (Guid.TryParse(claim, out var userId))
        {
            return userId;
        }

        throw new UnauthorizedAccessException("Missing authenticated user context.");
    }
}
