using NotificationService.Domain.Enums;
using NotificationService.Domain.Events;

namespace NotificationService.Domain.Entities;

/// <summary>
/// Represents a notification sent through a delivery channel.
/// Aggregate root for notification lifecycle management.
/// Tracks delivery status, channel, and payload.
/// </summary>
public sealed class Notification
{
    public Guid Id { get; private set; }
    public Guid AlertId { get; private set; }
    public string AlertTitle { get; private set; } = null!;
    public int AlertSeverity { get; private set; }
    public NotificationChannel Channel { get; private set; }
    public NotificationStatus Status { get; private set; }
    public string Recipient { get; private set; } = null!;
    public string Subject { get; private set; } = null!;
    public string Body { get; private set; } = null!;
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset? SentAtUtc { get; private set; }
    public DateTimeOffset? FailedAtUtc { get; private set; }
    public string? FailureReason { get; private set; }
    public int RetryCount { get; private set; }
    public string? ExternalMessageId { get; private set; }

    private readonly List<DomainEvent> _events = new();
    public IReadOnlyCollection<DomainEvent> Events => _events.AsReadOnly();

    public bool IsDeleted { get; set; }
    public string Recipients { get; set; }
    public int Priority { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? SentAt { get; set; }

    // EF constructor
    private Notification() { }

    private Notification(
        Guid id,
        Guid alertId,
        string alertTitle,
        int alertSeverity,
        NotificationChannel channel,
        string recipient,
        string subject,
        string body,
        DateTimeOffset now)
    {
        Id = id;
        AlertId = alertId;
        AlertTitle = alertTitle;
        AlertSeverity = alertSeverity;
        Channel = channel;
        Status = NotificationStatus.Pending;
        Recipient = recipient;
        Subject = subject;
        Body = body;
        CreatedAtUtc = now;
        RetryCount = 0;
    }

    /// <summary>
    /// Creates a new notification for email delivery.
    /// </summary>
    public static Notification CreateEmailNotification(
        Guid alertId,
        string alertTitle,
        int alertSeverity,
        string recipientEmail,
        string subject,
        string body,
        DateTimeOffset? now = null)
    {
        now ??= DateTimeOffset.UtcNow;

        if (string.IsNullOrWhiteSpace(recipientEmail))
            throw new InvalidOperationException("Recipient email is required.");

        if (string.IsNullOrWhiteSpace(subject))
            throw new InvalidOperationException("Email subject is required.");

        if (string.IsNullOrWhiteSpace(body))
            throw new InvalidOperationException("Email body is required.");

        return new Notification(
            id: Guid.NewGuid(),
            alertId: alertId,
            alertTitle: alertTitle,
            alertSeverity: alertSeverity,
            channel: NotificationChannel.Email,
            recipient: recipientEmail,
            subject: subject,
            body: body,
            now: now.Value);
    }

    /// <summary>
    /// Creates a new notification for Teams webhook delivery.
    /// </summary>
    public static Notification CreateTeamsNotification(
        Guid alertId,
        string alertTitle,
        int alertSeverity,
        string webhookUrl,
        string subject,
        string body,
        DateTimeOffset? now = null)
    {
        now ??= DateTimeOffset.UtcNow;

        if (string.IsNullOrWhiteSpace(webhookUrl))
            throw new InvalidOperationException("Teams webhook URL is required.");

        if (string.IsNullOrWhiteSpace(subject))
            throw new InvalidOperationException("Teams message subject is required.");

        if (string.IsNullOrWhiteSpace(body))
            throw new InvalidOperationException("Teams message body is required.");

        return new Notification(
            id: Guid.NewGuid(),
            alertId: alertId,
            alertTitle: alertTitle,
            alertSeverity: alertSeverity,
            channel: NotificationChannel.Teams,
            recipient: webhookUrl,
            subject: subject,
            body: body,
            now: now.Value);
    }

    /// <summary>
    /// Creates a new notification for logging delivery.
    /// </summary>
    public static Notification CreateLogNotification(
        Guid alertId,
        string alertTitle,
        int alertSeverity,
        string subject,
        string body,
        DateTimeOffset? now = null)
    {
        now ??= DateTimeOffset.UtcNow;

        return new Notification(
            id: Guid.NewGuid(),
            alertId: alertId,
            alertTitle: alertTitle,
            alertSeverity: alertSeverity,
            channel: NotificationChannel.Log,
            recipient: "APPLICATION_LOG",
            subject: subject,
            body: body,
            now: now.Value);
    }

    /// <summary>
    /// Marks notification as successfully sent.
    /// </summary>
    public void MarkAsSent(string? externalMessageId = null, DateTimeOffset? now = null)
    {
        now ??= DateTimeOffset.UtcNow;

        if (Status == NotificationStatus.Sent)
            throw new InvalidOperationException("Notification is already sent.");

        Status = NotificationStatus.Sent;
        SentAtUtc = now;
        ExternalMessageId = externalMessageId;

        var sentEvent = new NotificationSentEvent(
            notificationId: Id,
            alertId: AlertId,
            channel: Channel,
            sentAtUtc: now.Value);

        _events.Add(sentEvent);
    }

    /// <summary>
    /// Marks notification as failed and increments retry count.
    /// </summary>
    public void MarkAsFailed(string failureReason, int maxRetries = 3, DateTimeOffset? now = null)
    {
        now ??= DateTimeOffset.UtcNow;

        RetryCount++;
        FailedAtUtc = now;
        FailureReason = failureReason;

        // If max retries exceeded, mark as permanently failed
        if (RetryCount >= maxRetries)
        {
            Status = NotificationStatus.Failed;
        }
        else
        {
            Status = NotificationStatus.Retrying;
        }
    }

    /// <summary>
    /// Clears published events (called after persisting to database).
    /// </summary>
    public void ClearEvents()
    {
        _events.Clear();
    }
}
