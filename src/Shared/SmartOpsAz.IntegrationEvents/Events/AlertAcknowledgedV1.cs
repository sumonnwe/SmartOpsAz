namespace SmartOpsAz.IntegrationEvents.Events;

/// <summary>
/// Integration event published when an alert is acknowledged by a user in the AlertService.
/// Event Name: alert.alert-acknowledged.v1
/// Producers: AlertService
/// Consumers: DashboardService, NotificationService
/// </summary>
public sealed class AlertAcknowledgedV1 : IntegrationEventBase
{
    public AlertAcknowledgedV1()
    {
        EventType = "alert.alert-acknowledged.v1";
        Producer = "AlertService";
    }

    /// <summary>
    /// Unique ID of the alert being acknowledged.
    /// </summary>
    public Guid AlertId { get; set; }

    /// <summary>
    /// User ID who acknowledged the alert.
    /// </summary>
    public string AcknowledgedByUserId { get; set; } = null!;

    /// <summary>
    /// UTC timestamp when the alert was acknowledged.
    /// </summary>
    public DateTimeOffset AcknowledgedAtUtc { get; set; }
}
