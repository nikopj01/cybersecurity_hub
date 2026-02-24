namespace CyberPortal.Api.DTOs.TechStacks;

public sealed class CreateTechStackRequest
{
    public string Name { get; set; } = string.Empty;
    public string Vendor { get; set; } = string.Empty;
    public string Product { get; set; } = string.Empty;
    public string? Version { get; set; }
}
