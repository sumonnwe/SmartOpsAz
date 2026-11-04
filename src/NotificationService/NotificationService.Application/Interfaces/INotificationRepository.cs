using NotificationService.Domain.Entities;
using NotificationService.Domain.Enums;

namespace NotificationService.Application.Interfaces;

/// <summary>
/// Repository interface for notification persistence.
/// </summary>
public interface INotificationRepository
{
    /// <summary>
    /// Gets a notification by ID.
    /// </summary>
    Task<Notification?> GetByIdAsync(Guid notificationId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets pending notifications ready for delivery.
    /// </summary>
    Task<List<Notification>> GetPendingNotificationsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets notifications for an alert.
    /// </summary>
    Task<List<Notification>> GetNotificationsForAlertAsync(Guid alertId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets notifications with optional filtering.
    /// </summary>
    Task<List<Notification>> GetNotificationsAsync(
        NotificationStatus? status = null,
        NotificationChannel? channel = null,
        DateTimeOffset? from = null,
        DateTimeOffset? to = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new notification.
    /// </summary>
    Task AddAsync(Notification notification, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing notification.
    /// </summary>
    Task UpdateAsync(Notification notification, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds multiple notifications in batch.
    /// </summary>
    Task AddBatchAsync(List<Notification> notifications, CancellationToken cancellationToken = default);
}
