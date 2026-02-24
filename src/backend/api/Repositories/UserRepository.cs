using CyberPortal.Api.Models;
using CyberPortal.Api.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace CyberPortal.Api.Repositories;

public class UserRepository : IUserRepository
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UserRepository(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public Task<ApplicationUser?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _userManager.FindByIdAsync(id.ToString())!;
    }
}
