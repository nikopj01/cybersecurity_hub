using CyberPortal.Automation.Data;
using CyberPortal.Automation.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CyberPortal.Automation.Services;

public class AiBudgetService : IAiBudgetService
{
    private readonly AutomationDbContext _dbContext;

    public AiBudgetService(AutomationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> TryReserveAsync(
        DateOnly dateUtc,
        decimal reserveUsd,
        decimal capUsd,
        CancellationToken cancellationToken)
    {
        if (reserveUsd <= 0)
        {
            return true;
        }

        await _dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"""
              INSERT INTO "AiDailyUsages" ("UsageDateUtc", "SpentUsd", "ReservedUsd", "UpdatedAtUtc")
              VALUES ({dateUtc}, 0, 0, {DateTime.UtcNow})
              ON CONFLICT ("UsageDateUtc") DO NOTHING
              """,
            cancellationToken);

        var rowsAffected = await _dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"""
              UPDATE "AiDailyUsages"
              SET "ReservedUsd" = "ReservedUsd" + {reserveUsd},
                  "UpdatedAtUtc" = {DateTime.UtcNow}
              WHERE "UsageDateUtc" = {dateUtc}
                AND ("SpentUsd" + "ReservedUsd" + {reserveUsd}) <= {capUsd}
              """,
            cancellationToken);

        return rowsAffected > 0;
    }

    public Task CommitAsync(DateOnly dateUtc, decimal reservedUsd, decimal actualUsd, CancellationToken cancellationToken)
    {
        return _dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"""
              UPDATE "AiDailyUsages"
              SET "ReservedUsd" = CASE WHEN "ReservedUsd" - {reservedUsd} < 0 THEN 0 ELSE "ReservedUsd" - {reservedUsd} END,
                  "SpentUsd" = "SpentUsd" + {actualUsd},
                  "UpdatedAtUtc" = {DateTime.UtcNow}
              WHERE "UsageDateUtc" = {dateUtc}
              """,
            cancellationToken);
    }

    public Task ReleaseAsync(DateOnly dateUtc, decimal reservedUsd, CancellationToken cancellationToken)
    {
        if (reservedUsd <= 0)
        {
            return Task.CompletedTask;
        }

        return _dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"""
              UPDATE "AiDailyUsages"
              SET "ReservedUsd" = CASE WHEN "ReservedUsd" - {reservedUsd} < 0 THEN 0 ELSE "ReservedUsd" - {reservedUsd} END,
                  "UpdatedAtUtc" = {DateTime.UtcNow}
              WHERE "UsageDateUtc" = {dateUtc}
              """,
            cancellationToken);
    }
}
