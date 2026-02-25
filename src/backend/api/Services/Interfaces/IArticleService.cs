using CyberPortal.Api.DTOs.Articles;
using CyberPortal.Api.DTOs.Common;

namespace CyberPortal.Api.Services.Interfaces;

public interface IArticleService
{
    Task<PagedResult<ArticleSummaryDto>> GetPagedAsync(
        int page,
        int pageSize,
        string? title,
        string? sourceName,
        CancellationToken cancellationToken);
    Task<ArticleDetailsDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
}
