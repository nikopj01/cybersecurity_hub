namespace CyberPortal.Api.Models;

public class TechStackItem
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Vendor { get; set; } = string.Empty;

    public string Product { get; set; } = string.Empty;

    public string? Version { get; set; }

    public ApplicationUser User { get; set; } = default!;
}
