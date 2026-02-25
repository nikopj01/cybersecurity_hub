namespace CyberPortal.Automation.Services.Models;

public sealed class ExtractedEntities
{
    public IReadOnlyCollection<string> Vendor { get; set; } = Array.Empty<string>();

    public IReadOnlyCollection<string> Product { get; set; } = Array.Empty<string>();

    public IReadOnlyCollection<string> Version { get; set; } = Array.Empty<string>();

    public IReadOnlyCollection<string> TechStack { get; set; } = Array.Empty<string>();
}
