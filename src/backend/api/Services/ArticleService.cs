using System.Text.Json;
using CyberPortal.Api.DTOs.Articles;
using CyberPortal.Api.DTOs.Common;
using CyberPortal.Api.Repositories.Interfaces;
using CyberPortal.Api.Services.Interfaces;

namespace CyberPortal.Api.Services;

public class ArticleService : IArticleService
{
    private readonly IArticleRepository _articleRepository;

    public ArticleService(IArticleRepository articleRepository)
    {
        _articleRepository = articleRepository;
    }

    public async Task<PagedResult<ArticleSummaryDto>> GetPagedAsync(
        int page,
        int pageSize,
        string? title,
        string? sourceName,
        CancellationToken cancellationToken)
    {
        var normalizedTitle = NormalizeFilter(title);
        var normalizedSourceName = NormalizeFilter(sourceName);
        var (items, totalCount) = await _articleRepository.GetPagedAsync(
            page,
            pageSize,
            normalizedTitle,
            normalizedSourceName,
            cancellationToken);
        return new PagedResult<ArticleSummaryDto>
        {
            Items = items.Select(x => new ArticleSummaryDto
            {
                Id = x.Id,
                SourceName = x.SourceName,
                Title = x.Title,
                Url = x.Url,
                PublishedAtUtc = x.PublishedAtUtc,
                ThumbnailUrl = x.ThumbnailUrl
            }).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<ArticleDetailsDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var article = await _articleRepository.GetByIdAsync(id, cancellationToken);
        if (article is null)
        {
            return null;
        }

        var iocs = DeserializeStringList(article.IocsJson);
        var aiEntities = DeserializeStringList(article.AiEntitiesJson);
        return new ArticleDetailsDto
        {
            Id = article.Id,
            SourceName = article.SourceName,
            Title = article.Title,
            Url = article.Url,
            Description = article.Description,
            PublishedAtUtc = article.PublishedAtUtc,
            ThumbnailUrl = article.ThumbnailUrl,
            Iocs = iocs,
            AiSummary = article.AiSummary,
            AiRecommendation = article.AiRecommendation,
            AiEntities = aiEntities
        };
    }

    private static IReadOnlyCollection<string> DeserializeStringList(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return Array.Empty<string>();
        }

        try
        {
            return JsonSerializer.Deserialize<List<string>>(input) ?? new List<string>();
        }
        catch
        {
            return Array.Empty<string>();
        }
    }

    private static string? NormalizeFilter(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return null;
        }

        return input.Trim();
    }
}
