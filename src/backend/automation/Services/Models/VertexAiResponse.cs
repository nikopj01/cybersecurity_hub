namespace CyberPortal.Automation.Services.Models;

public sealed class VertexAiResponse
{
    public string Summary { get; set; } = string.Empty;

    public ExtractedEntities Entities { get; set; } = new();

    public int PromptTokens { get; set; }

    public int OutputTokens { get; set; }
}
