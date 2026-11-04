namespace AlertService.Infrastructure.Persistence.Entities;

/// <summary>
/// Entity for alert rule persistence.
/// </summary>
public sealed class AlertRuleEntity
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string EventType { get; set; } = null!;
    public string Condition { get; set; } = null!;
    public string Severity { get; set; } = null!;
    public bool IsEnabled { get; set; }
    public string NotificationChannelsJson { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
