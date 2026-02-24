namespace CyberPortal.Api.DTOs.Cves;

public sealed class CveDetailsDto
{
    public Guid Id { get; set; }
    public string CveId { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal? CvssScore { get; set; }
    public string? Severity { get; set; }
    public DateTime PublishedAtUtc { get; set; }
    public DateTime LastModifiedAtUtc { get; set; }
    public string? CveProgram { get; set; }
    public IReadOnlyCollection<string> ProductStatuses { get; set; } = Array.Empty<string>();
    public IReadOnlyCollection<string> References { get; set; } = Array.Empty<string>();
    public string? AiSummary { get; set; }
    public string? AiRecommendation { get; set; }
    public IReadOnlyCollection<string> AiEntities { get; set; } = Array.Empty<string>();
}
