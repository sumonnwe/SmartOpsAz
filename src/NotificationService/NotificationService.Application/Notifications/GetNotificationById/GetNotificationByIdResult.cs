namespace NotificationService.Application.Notifications.GetNotificationById;

public sealed class GetNotificationByIdResult
{
    public Guid Id { get; init; }
    public string Recipients { get; init; } = null!;
    public string Subject { get; init; } = null!;
    public string Body { get; init; } = null!;
    public int Channel { get; init; }
    public int Priority { get; init; }
    public int Status { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? SentAt { get; init; }
}
