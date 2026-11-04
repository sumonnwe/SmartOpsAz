namespace NotificationService.Domain.Enums;

/// <summary>
/// Current status of notification delivery.
/// </summary>
public enum NotificationStatus
{
    Pending = 0,
    Sent = 1,
    Retrying = 2,
    Failed = 3
}
