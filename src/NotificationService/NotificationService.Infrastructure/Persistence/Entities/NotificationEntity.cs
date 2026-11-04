using NotificationService.Domain.Enums;

namespace NotificationService.Infrastructure.Persistence.Entities;

/// <summary>
/// Entity for notification persistence.
/// </summary>
public sealed class NotificationEntity
{
    public Guid Id { get; set; }
    public Guid AlertId { get; set; }
    public string AlertTitle { get; set; } = null!;
    public int AlertSeverity { get; set; }
    public int Channel { get; set; } // NotificationChannel as int
    public int Status { get; set; } // NotificationStatus as int
    public string Recipient { get; set; } = null!;
    public string Subject { get; set; } = null!;
    public string Body { get; set; } = null!;
    public int Priority { get; set; }
    public int RelatedEventId { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset UpdatedAtUtc { get; set; }
    public DateTimeOffset? SentAtUtc { get; set; }
    public DateTimeOffset? FailedAtUtc { get; set; }
    public string? FailureReason { get; set; }
    public int RetryCount { get; set; }
    public bool IsDeleted { get; set; }
    public string? ExternalMessageId { get; set; }
}
