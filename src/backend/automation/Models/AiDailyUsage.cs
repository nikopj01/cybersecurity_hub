namespace CyberPortal.Automation.Models;

public class AiDailyUsage
{
    public DateOnly UsageDateUtc { get; set; }

    public decimal SpentUsd { get; set; }

    public decimal ReservedUsd { get; set; }

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
