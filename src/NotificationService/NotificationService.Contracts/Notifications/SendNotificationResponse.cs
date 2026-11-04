namespace NotificationService.Contracts.Notifications;

public sealed class SendNotificationResponse
{
    public Guid NotificationId { get; init; }
    public string Status { get; init; } = null!;
}
