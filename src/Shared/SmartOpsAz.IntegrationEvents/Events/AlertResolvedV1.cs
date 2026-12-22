namespace SmartOpsAz.IntegrationEvents.Events;

/// <summary>
/// Integration event published when an alert is resolved in the AlertService.
/// Event Name: alert.alert-resolved.v1
/// Producers: AlertService
/// Consumers: DashboardService, NotificationService
/// </summary>
public sealed class AlertResolvedV1 : IntegrationEventBase
{
    public AlertResolvedV1()
    {
        EventType = "alert.alert-resolved.v1";
        Producer = "AlertService";
    }

    /// <summary>
    /// Unique ID of the alert being resolved.
    /// </summary>
    public Guid AlertId { get; set; }

    /// <summary>
    /// User ID who resolved the alert. May be "System" for automated resolution.
    /// </summary>
    public string ResolvedByUserId { get; set; } = null!;

    /// <summary>
    /// Optional notes about the resolution.
    /// </summary>
    public string? ResolutionNotes { get; set; }

    /// <summary>
    /// UTC timestamp when the alert was resolved.
    /// </summary>
    public DateTimeOffset ResolvedAtUtc { get; set; }
}
