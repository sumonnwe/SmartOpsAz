namespace SmartOpsAz.IntegrationEvents.Events;

/// <summary>
/// Integration event published when a notification is successfully sent.
/// Event Name: notification.notification-sent.v1
/// Producers: NotificationService
/// Consumers: DashboardService, AuditService
/// </summary>
public sealed class NotificationSentV1 : IntegrationEventBase
{
    public NotificationSentV1()
    {
        EventType = "notification.notification-sent.v1";
        Producer = "NotificationService";
    }

    /// <summary>
    /// Unique ID of the notification.
    /// </summary>
    public Guid NotificationId { get; set; }

    /// <summary>
    /// ID of the alert that triggered this notification.
    /// </summary>
    public Guid AlertId { get; set; }

    /// <summary>
    /// Delivery channel: 0=Email, 1=Teams, 2=Log.
    /// </summary>
    public int Channel { get; set; }

    /// <summary>
    /// Timestamp when notification was sent.
    /// </summary>
    public DateTimeOffset SentAtUtc { get; set; }
}