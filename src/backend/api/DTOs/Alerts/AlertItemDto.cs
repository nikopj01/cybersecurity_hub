namespace CyberPortal.Api.DTOs.Alerts;

public sealed class AlertItemDto
{
    public Guid Id { get; set; }
    public Guid CveId { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? Severity { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
