using System.Text.Json;
using CyberPortal.Automation.Data;
using CyberPortal.Automation.Models;
using CyberPortal.Automation.Services.Interfaces;
using CyberPortal.Automation.Services.Models;
using Microsoft.EntityFrameworkCore;

namespace CyberPortal.Automation.Services;

public class IngestionService : IIngestionService
{
    private readonly AutomationDbContext _dbContext;
    private readonly INvdClient _nvdClient;
    private readonly IRssFeedClient _rssFeedClient;
    private readonly IIocExtractor _iocExtractor;
    private readonly ILogger<IngestionService> _logger;

    public IngestionService(
        AutomationDbContext dbContext,
        INvdClient nvdClient,
        IRssFeedClient rssFeedClient,
        IIocExtractor iocExtractor,
        ILogger<IngestionService> logger)
    {
        _dbContext = dbContext;
        _nvdClient = nvdClient;
        _rssFeedClient = rssFeedClient;
        _iocExtractor = iocExtractor;
        _logger = logger;
    }

    public async Task<IngestionSummary> RunAsync(CancellationToken cancellationToken)
    {
        await _dbContext.Database.MigrateAsync(cancellationToken);

        var summary = new IngestionSummary();
        var vulnerabilities = await _nvdClient.FetchAsync(cancellationToken);
        foreach (var vulnerability in vulnerabilities)
        {
            var existingCve = await _dbContext.Cves.FirstOrDefaultAsync(x => x.CveId == vulnerability.CveId, cancellationToken);
            if (existingCve is not null)
            {
                summary.SkippedDuplicateCves++;

                if (string.IsNullOrWhiteSpace(existingCve.Description) && !string.IsNullOrWhiteSpace(vulnerability.Description))
                {
                    existingCve.Description = vulnerability.Description;
                }

                if (existingCve.CvssScore is null && vulnerability.CvssScore is not null)
                {
                    existingCve.CvssScore = vulnerability.CvssScore;
                }

                if (string.IsNullOrWhiteSpace(existingCve.Severity) && !string.IsNullOrWhiteSpace(vulnerability.Severity))
                {
                    existingCve.Severity = vulnerability.Severity;
                }

                if (string.IsNullOrWhiteSpace(existingCve.CveProgram) && !string.IsNullOrWhiteSpace(vulnerability.CveProgram))
                {
                    existingCve.CveProgram = vulnerability.CveProgram;
                }

                if (existingCve.ProductStatusJson == "[]" && vulnerability.ProductStatuses.Count > 0)
                {
                    existingCve.ProductStatusJson = JsonSerializer.Serialize(vulnerability.ProductStatuses);
                }

                if (existingCve.ReferencesJson == "[]" && vulnerability.References.Count > 0)
                {
                    existingCve.ReferencesJson = JsonSerializer.Serialize(vulnerability.References);
                }

                continue;
            }

            await _dbContext.Cves.AddAsync(new CveRecord
            {
                CveId = vulnerability.CveId,
                Description = vulnerability.Description,
                PublishedAtUtc = vulnerability.PublishedAtUtc,
                LastModifiedAtUtc = vulnerability.LastModifiedAtUtc,
                CvssScore = vulnerability.CvssScore,
                Severity = vulnerability.Severity,
                CveProgram = vulnerability.CveProgram,
                ProductStatusJson = JsonSerializer.Serialize(vulnerability.ProductStatuses),
                ReferencesJson = JsonSerializer.Serialize(vulnerability.References)
            }, cancellationToken);
            summary.InsertedCves++;
        }

        var articles = await _rssFeedClient.FetchAsync(cancellationToken);
        foreach (var article in articles)
        {
            var existingArticle = await _dbContext.Articles.FirstOrDefaultAsync(
                x => x.Url == article.Url || (!string.IsNullOrWhiteSpace(article.GuidValue) && x.GuidValue == article.GuidValue),
                cancellationToken);
            if (existingArticle is not null)
            {
                summary.SkippedDuplicateArticles++;

                if (string.IsNullOrWhiteSpace(existingArticle.ThumbnailUrl) && !string.IsNullOrWhiteSpace(article.ThumbnailUrl))
                {
                    existingArticle.ThumbnailUrl = article.ThumbnailUrl;
                }

                if (string.IsNullOrWhiteSpace(existingArticle.Description) && !string.IsNullOrWhiteSpace(article.Description))
                {
                    existingArticle.Description = article.Description;
                }

                continue;
            }

            var iocs = _iocExtractor.Extract($"{article.Title} {article.Description}");

            await _dbContext.Articles.AddAsync(new ArticleRecord
            {
                SourceName = article.SourceName,
                Title = article.Title,
                Url = article.Url,
                GuidValue = article.GuidValue,
                Description = article.Description,
                PublishedAtUtc = article.PublishedAtUtc,
                IocsJson = JsonSerializer.Serialize(iocs),
                ThumbnailUrl = article.ThumbnailUrl
            }, cancellationToken);
            summary.InsertedArticles++;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation(
            "Ingestion complete. InsertedCves={InsertedCves} InsertedArticles={InsertedArticles} SkippedCves={SkippedCves} SkippedArticles={SkippedArticles}",
            summary.InsertedCves,
            summary.InsertedArticles,
            summary.SkippedDuplicateCves,
            summary.SkippedDuplicateArticles);

        return summary;
    }
}
