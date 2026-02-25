using CyberPortal.Automation.Data;
using CyberPortal.Automation.Services;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CyberPortal.Automation.Tests.Services;

public class AiBudgetServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<AutomationDbContext> _dbOptions;

    public AiBudgetServiceTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
        _dbOptions = new DbContextOptionsBuilder<AutomationDbContext>()
            .UseSqlite(_connection)
            .Options;

        using var dbContext = new AutomationDbContext(_dbOptions);
        dbContext.Database.EnsureCreated();
    }

    [Fact]
    public async Task TryReserveAsync_ShouldReserveWithinCap()
    {
        var date = DateOnly.FromDateTime(DateTime.UtcNow);

        await using var firstContext = new AutomationDbContext(_dbOptions);
        var firstService = new AiBudgetService(firstContext);
        var firstReserve = await firstService.TryReserveAsync(date, 0.25m, 2.0m, CancellationToken.None);

        firstReserve.Should().BeTrue();

        var row = await firstContext.AiDailyUsages.SingleAsync(x => x.UsageDateUtc == date);
        row.ReservedUsd.Should().Be(0.25m);
    }

    [Fact]
    public async Task CommitAndRelease_ShouldAdjustLedgerFields()
    {
        var date = DateOnly.FromDateTime(DateTime.UtcNow);

        await using var setupContext = new AutomationDbContext(_dbOptions);
        var setupService = new AiBudgetService(setupContext);
        var reserved = await setupService.TryReserveAsync(date, 0.50m, 2.0m, CancellationToken.None);
        reserved.Should().BeTrue();

        await using var commitContext = new AutomationDbContext(_dbOptions);
        var commitService = new AiBudgetService(commitContext);
        await commitService.CommitAsync(date, 0.50m, 0.20m, CancellationToken.None);

        await using var releaseContext = new AutomationDbContext(_dbOptions);
        var releaseService = new AiBudgetService(releaseContext);
        await releaseService.ReleaseAsync(date, 0.10m, CancellationToken.None);

        await using var verifyContext = new AutomationDbContext(_dbOptions);
        var row = await verifyContext.AiDailyUsages.SingleAsync(x => x.UsageDateUtc == date);
        row.SpentUsd.Should().Be(0.20m);
        row.ReservedUsd.Should().Be(0m);
    }

    public void Dispose()
    {
        _connection.Dispose();
    }
}
