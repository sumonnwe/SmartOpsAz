namespace NotificationService.Contracts.Notifications;

public sealed class SendNotificationRequest
{
    public string Recipients { get; init; } = null!;
    public string Subject { get; init; } = null!;
    public string Body { get; init; } = null!;
    public int Channel { get; init; }
    public int Priority { get; init; }
    public string? RelatedEventId { get; init; }
}
