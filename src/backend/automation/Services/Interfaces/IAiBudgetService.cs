namespace CyberPortal.Automation.Services.Interfaces;

public interface IAiBudgetService
{
    Task<bool> TryReserveAsync(DateOnly dateUtc, decimal reserveUsd, decimal capUsd, CancellationToken cancellationToken);

    Task CommitAsync(DateOnly dateUtc, decimal reservedUsd, decimal actualUsd, CancellationToken cancellationToken);

    Task ReleaseAsync(DateOnly dateUtc, decimal reservedUsd, CancellationToken cancellationToken);
}
