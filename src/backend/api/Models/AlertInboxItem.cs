namespace CyberPortal.Api.Models;

public class AlertInboxItem
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }

    public Guid CveId { get; set; }

    public string Message { get; set; } = string.Empty;

    public string? Severity { get; set; }

    public bool IsRead { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public ApplicationUser User { get; set; } = default!;

    public Cve Cve { get; set; } = default!;
}
