using CyberPortal.Api.DTOs.TechStacks;
using CyberPortal.Api.Models;
using CyberPortal.Api.Repositories.Interfaces;
using CyberPortal.Api.Services.Interfaces;

namespace CyberPortal.Api.Services;

public class TechStackService : ITechStackService
{
    private readonly ITechStackRepository _techStackRepository;

    public TechStackService(ITechStackRepository techStackRepository)
    {
        _techStackRepository = techStackRepository;
    }

    public async Task<IReadOnlyCollection<TechStackItemDto>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        var items = await _techStackRepository.GetByUserIdAsync(userId, cancellationToken);
        return items.Select(ToDto).ToList();
    }

    public async Task<TechStackItemDto> AddAsync(Guid userId, CreateTechStackRequest request, CancellationToken cancellationToken)
    {
        var item = await _techStackRepository.AddAsync(new TechStackItem
        {
            UserId = userId,
            Name = request.Name,
            Vendor = request.Vendor,
            Product = request.Product,
            Version = request.Version
        }, cancellationToken);

        return ToDto(item);
    }

    public Task<bool> DeleteAsync(Guid userId, Guid techStackId, CancellationToken cancellationToken)
    {
        return _techStackRepository.DeleteAsync(userId, techStackId, cancellationToken);
    }

    private static TechStackItemDto ToDto(TechStackItem item) =>
        new()
        {
            Id = item.Id,
            Name = item.Name,
            Vendor = item.Vendor,
            Product = item.Product,
            Version = item.Version
        };
}
