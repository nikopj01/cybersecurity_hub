using CyberPortal.Automation.Services.Models;

namespace CyberPortal.Automation.Services.Interfaces;

public interface INvdClient
{
    Task<IReadOnlyCollection<NvdVulnerabilityItem>> FetchAsync(CancellationToken cancellationToken);
}
