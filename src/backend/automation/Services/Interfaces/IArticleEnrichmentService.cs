using CyberPortal.Automation.Services.Models;

namespace CyberPortal.Automation.Services.Interfaces;

public interface IArticleEnrichmentService
{
    Task<ArticleEnrichmentResult> EnrichAsync(ArticleEnrichmentRequest request, CancellationToken cancellationToken);
}
