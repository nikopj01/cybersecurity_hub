namespace CyberPortal.Automation.Services.Models;

public sealed class VertexAiOptions
{
    public const string SectionName = "VertexAi";

    public bool Enabled { get; set; } = false;

    public string ProjectId { get; set; } = string.Empty;

    public string Location { get; set; } = "global";

    public string ModelId { get; set; } = "gemini-2.5-flash";

    public int TimeoutSeconds { get; set; } = 20;

    public int MaxInputCharacters { get; set; } = 3000;

    public int MinInputCharacters { get; set; } = 120;

    public int RetryCount { get; set; } = 1;

    public decimal DailyBudgetUsd { get; set; } = 2.0m;

    public decimal InputPricePerMillionTokens { get; set; } = 0.0m;

    public decimal OutputPricePerMillionTokens { get; set; } = 0.0m;

    public int MaxOutputTokens { get; set; } = 500;
}
