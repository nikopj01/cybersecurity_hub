using CyberPortal.Automation.Services.Models;

namespace CyberPortal.Automation.Services.Interfaces;

public interface IIngestionService
{
    Task<IngestionSummary> RunAsync(CancellationToken cancellationToken);
}
