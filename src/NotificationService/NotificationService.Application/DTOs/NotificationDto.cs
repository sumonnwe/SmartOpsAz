using NotificationService.Domain.Enums;

namespace NotificationService.Application.DTOs;

/// <summary>
/// Data transfer object for notification responses.
/// </summary>
public sealed class NotificationDto
{
    public Guid NotificationId { get; set; }
    public Guid AlertId { get; set; }
    public string AlertTitle { get; set; } = null!;
    public int AlertSeverity { get; set; }
    public NotificationChannel Channel { get; set; }
    public NotificationStatus Status { get; set; }
    public string Recipient { get; set; } = null!;
    public string Subject { get; set; } = null!;
    public string Body { get; set; } = null!;
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset? SentAtUtc { get; set; }
    public DateTimeOffset? FailedAtUtc { get; set; }
    public string? FailureReason { get; set; }
    public int RetryCount { get; set; }
}