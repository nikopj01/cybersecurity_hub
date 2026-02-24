namespace CyberPortal.Automation.Services.Models;

public sealed class IngestionSummary
{
    public int InsertedCves { get; set; }

    public int InsertedArticles { get; set; }

    public int SkippedDuplicateCves { get; set; }

    public int SkippedDuplicateArticles { get; set; }
}
