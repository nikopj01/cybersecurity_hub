using CyberPortal.Api.DTOs.Alerts;
using CyberPortal.Api.Repositories.Interfaces;
using CyberPortal.Api.Services.Interfaces;

namespace CyberPortal.Api.Services;

public class AlertService : IAlertService
{
    private readonly IAlertRepository _alertRepository;

    public AlertService(IAlertRepository alertRepository)
    {
        _alertRepository = alertRepository;
    }

    public async Task<IReadOnlyCollection<AlertItemDto>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        var alerts = await _alertRepository.GetByUserIdAsync(userId, cancellationToken);
        return alerts.Select(x => new AlertItemDto
        {
            Id = x.Id,
            CveId = x.CveId,
            Message = x.Message,
            Severity = x.Severity,
            IsRead = x.IsRead,
            CreatedAtUtc = x.CreatedAtUtc
        }).ToList();
    }

    public async Task<AlertItemDto?> UpdateStatusAsync(Guid userId, Guid alertId, bool isRead, CancellationToken cancellationToken)
    {
        var alert = await _alertRepository.GetByIdForUserAsync(userId, alertId, cancellationToken);
        if (alert is null)
        {
            return null;
        }

        alert.IsRead = isRead;
        await _alertRepository.SaveChangesAsync(cancellationToken);

        return new AlertItemDto
        {
            Id = alert.Id,
            CveId = alert.CveId,
            Message = alert.Message,
            Severity = alert.Severity,
            IsRead = alert.IsRead,
            CreatedAtUtc = alert.CreatedAtUtc
        };
    }
}
