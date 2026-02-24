using CyberPortal.Automation.Services.Models;

namespace CyberPortal.Automation.Services.Interfaces;

public interface IRssFeedClient
{
    Task<IReadOnlyCollection<NewsFeedItem>> FetchAsync(CancellationToken cancellationToken);
}
