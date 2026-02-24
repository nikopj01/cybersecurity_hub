namespace CyberPortal.Api.Models;

public class Cve
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string CveId { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime PublishedAtUtc { get; set; }

    public DateTime LastModifiedAtUtc { get; set; }

    public decimal? CvssScore { get; set; }

    public string? Severity { get; set; }

    public string? CveProgram { get; set; }

    public string ProductStatusJson { get; set; } = "[]";

    public string ReferencesJson { get; set; } = "[]";

    public string? AiSummary { get; set; }

    public string? AiRecommendation { get; set; }

    public string? AiEntitiesJson { get; set; }

    public ICollection<AlertInboxItem> Alerts { get; set; } = new List<AlertInboxItem>();
}
