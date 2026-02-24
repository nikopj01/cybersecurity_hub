using CyberPortal.Api.DTOs.Common;
using CyberPortal.Api.DTOs.Cves;

namespace CyberPortal.Api.Services.Interfaces;

public interface ICveService
{
    Task<PagedResult<CveSummaryDto>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken);
    Task<CveDetailsDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
}
