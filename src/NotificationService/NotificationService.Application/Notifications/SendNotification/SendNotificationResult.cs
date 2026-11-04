namespace NotificationService.Application.Notifications.SendNotification;

public sealed class SendNotificationResult
{
    public Guid NotificationId { get; init; }
    public string Status { get; init; } = null!;
}
