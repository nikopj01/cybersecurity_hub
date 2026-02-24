using System.Text.Json;
using CyberPortal.Api.DTOs.Common;
using CyberPortal.Api.DTOs.Cves;
using CyberPortal.Api.Repositories.Interfaces;
using CyberPortal.Api.Services.Interfaces;

namespace CyberPortal.Api.Services;

public class CveService : ICveService
{
    private readonly ICveRepository _cveRepository;

    public CveService(ICveRepository cveRepository)
    {
        _cveRepository = cveRepository;
    }

    public async Task<PagedResult<CveSummaryDto>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await _cveRepository.GetPagedAsync(page, pageSize, cancellationToken);
        return new PagedResult<CveSummaryDto>
        {
            Items = items.Select(x => new CveSummaryDto
            {
                Id = x.Id,
                CveId = x.CveId,
                CvssScore = x.CvssScore,
                Severity = x.Severity,
                PublishedAtUtc = x.PublishedAtUtc
            }).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<CveDetailsDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var cve = await _cveRepository.GetByIdAsync(id, cancellationToken);
        if (cve is null)
        {
            return null;
        }

        return new CveDetailsDto
        {
            Id = cve.Id,
            CveId = cve.CveId,
            Description = cve.Description,
            CvssScore = cve.CvssScore,
            Severity = cve.Severity,
            PublishedAtUtc = cve.PublishedAtUtc,
            LastModifiedAtUtc = cve.LastModifiedAtUtc,
            CveProgram = cve.CveProgram,
            ProductStatuses = DeserializeStringList(cve.ProductStatusJson),
            References = DeserializeStringList(cve.ReferencesJson),
            AiSummary = cve.AiSummary,
            AiRecommendation = cve.AiRecommendation,
            AiEntities = DeserializeStringList(cve.AiEntitiesJson)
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
}
