using CyberPortal.Api.DTOs.TechStacks;

namespace CyberPortal.Api.Services.Interfaces;

public interface ITechStackService
{
    Task<IReadOnlyCollection<TechStackItemDto>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);
    Task<TechStackItemDto> AddAsync(Guid userId, CreateTechStackRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid userId, Guid techStackId, CancellationToken cancellationToken);
}
