using NotificationService.Domain.Enums;

namespace NotificationService.Domain.Events;

/// <summary>
/// Domain event published when a notification is successfully sent.
/// </summary>
public sealed class NotificationSentEvent : DomainEvent
{
    public Guid NotificationId { get; }
    public Guid AlertId { get; }
    public NotificationChannel Channel { get; }
    public DateTimeOffset SentAtUtc { get; }

    public NotificationSentEvent(Guid notificationId, Guid alertId, NotificationChannel channel, DateTimeOffset sentAtUtc)
    {
        NotificationId = notificationId;
        AlertId = alertId;
        Channel = channel;
        SentAtUtc = sentAtUtc;
    }
}
