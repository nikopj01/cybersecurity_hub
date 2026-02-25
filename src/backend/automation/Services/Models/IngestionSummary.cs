namespace CyberPortal.Automation.Services.Models;

public sealed class IngestionSummary
{
    public int InsertedCves { get; set; }

    public int InsertedArticles { get; set; }

    public int SkippedDuplicateCves { get; set; }

    public int SkippedDuplicateArticles { get; set; }

    public int EnrichmentAttempted { get; set; }

    public int EnrichmentSucceeded { get; set; }

    public int EnrichmentFailed { get; set; }

    public int EnrichmentSkippedBudget { get; set; }

    public int EnrichmentSkippedInput { get; set; }
}
