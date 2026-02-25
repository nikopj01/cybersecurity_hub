namespace CyberPortal.Automation.Services.Models;

public sealed class ArticleEnrichmentResult
{
    public bool Attempted { get; set; }

    public bool Succeeded { get; set; }

    public bool SkippedForInput { get; set; }

    public bool SkippedForBudget { get; set; }

    public string? AiSummary { get; set; }

    public string? AiRecommendation { get; set; }

    public string? AiEntitiesJson { get; set; }

    public int PromptTokens { get; set; }

    public int OutputTokens { get; set; }

    public decimal? ActualCostUsd { get; set; }
}
