using CyberPortal.Api.DTOs.Alerts;

namespace CyberPortal.Api.Services.Interfaces;

public interface IAlertService
{
    Task<IReadOnlyCollection<AlertItemDto>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);
    Task<AlertItemDto?> UpdateStatusAsync(Guid userId, Guid alertId, bool isRead, CancellationToken cancellationToken);
}
