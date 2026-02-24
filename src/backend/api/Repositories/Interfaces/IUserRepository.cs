using CyberPortal.Api.Models;

namespace CyberPortal.Api.Repositories.Interfaces;

public interface IUserRepository
{
    Task<ApplicationUser?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
}
