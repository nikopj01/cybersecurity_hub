namespace CyberPortal.Api.DTOs.Cves;

public sealed class CveSummaryDto
{
    public Guid Id { get; set; }
    public string CveId { get; set; } = string.Empty;
    public decimal? CvssScore { get; set; }
    public string? Severity { get; set; }
    public DateTime PublishedAtUtc { get; set; }
}
