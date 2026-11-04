using Microsoft.EntityFrameworkCore;
using NotificationService.Application.Interfaces;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Enums;
using NotificationService.Infrastructure.Persistence;
using NotificationService.Infrastructure.Persistence.Entities;

namespace NotificationService.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for notifications.
/// </summary>
public sealed class NotificationRepository : INotificationRepository
{
    private readonly NotificationDbContext _context;

    public NotificationRepository(NotificationDbContext context)
    {
        _context = context;
    }

    public async Task<Notification?> GetByIdAsync(Guid notificationId, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Notifications
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == notificationId, cancellationToken);

        return entity == null ? null : MapToDomain(entity);
    }

    public async Task<List<Notification>> GetPendingNotificationsAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _context.Notifications
            .Where(x => x.Status == (int)NotificationStatus.Pending || x.Status == (int)NotificationStatus.Retrying)
            .OrderBy(x => x.CreatedAtUtc)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return entities.Select(MapToDomain).ToList();
    }

    public async Task<List<Notification>> GetNotificationsForAlertAsync(Guid alertId, CancellationToken cancellationToken = default)
    {
        var entities = await _context.Notifications
            .Where(x => x.AlertId == alertId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return entities.Select(MapToDomain).ToList();
    }

    public async Task<List<Notification>> GetNotificationsAsync(
        NotificationStatus? status = null,
        NotificationChannel? channel = null,
        DateTimeOffset? from = null,
        DateTimeOffset? to = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Notifications.AsQueryable();

        if (status.HasValue)
            query = query.Where(x => x.Status == (int)status.Value);

        if (channel.HasValue)
            query = query.Where(x => x.Channel == (int)channel.Value);

        if (from.HasValue)
            query = query.Where(x => x.CreatedAtUtc >= from.Value);

        if (to.HasValue)
            query = query.Where(x => x.CreatedAtUtc <= to.Value);

        var entities = await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return entities.Select(MapToDomain).ToList();
    }

    public async Task AddAsync(Notification notification, CancellationToken cancellationToken = default)
    {
        var entity = MapToEntity(notification);
        _context.Notifications.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Notification notification, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Notifications
            .FirstOrDefaultAsync(x => x.Id == notification.Id, cancellationToken)
            ?? throw new InvalidOperationException($"Notification with ID {notification.Id} not found.");

        entity.Status = (int)notification.Status;
        entity.SentAtUtc = notification.SentAtUtc;
        entity.FailedAtUtc = notification.FailedAtUtc;
        entity.FailureReason = notification.FailureReason;
        entity.RetryCount = notification.RetryCount;
        entity.ExternalMessageId = notification.ExternalMessageId;

        _context.Notifications.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task AddBatchAsync(List<Notification> notifications, CancellationToken cancellationToken = default)
    {
        var entities = notifications.Select(MapToEntity).ToList();
        _context.Notifications.AddRange(entities);
        await _context.SaveChangesAsync(cancellationToken);
    }

    private static Notification MapToDomain(NotificationEntity entity)
    {
        return CreateNotificationFromEntity(entity);
    }

    private static Notification CreateNotificationFromEntity(NotificationEntity entity)
    {
        var notification = (Notification)Activator.CreateInstance(typeof(Notification), true)!;

        var properties = new[]
        {
            (nameof(Notification.Id), (object)entity.Id),
            (nameof(Notification.AlertId), (object)entity.AlertId),
            (nameof(Notification.AlertTitle), (object)entity.AlertTitle),
            (nameof(Notification.AlertSeverity), (object)entity.AlertSeverity),
            (nameof(Notification.Channel), (object)(NotificationChannel)entity.Channel),
            (nameof(Notification.Status), (object)(NotificationStatus)entity.Status),
            (nameof(Notification.Recipient), (object)entity.Recipient),
            (nameof(Notification.Subject), (object)entity.Subject),
            (nameof(Notification.Body), (object)entity.Body),
            (nameof(Notification.CreatedAtUtc), (object)entity.CreatedAtUtc),
            (nameof(Notification.SentAtUtc), (object?)entity.SentAtUtc),
            (nameof(Notification.FailedAtUtc), (object?)entity.FailedAtUtc),
            (nameof(Notification.FailureReason), (object?)entity.FailureReason),
            (nameof(Notification.RetryCount), (object)entity.RetryCount),
            (nameof(Notification.ExternalMessageId), (object?)entity.ExternalMessageId)
        };

        foreach (var (propName, value) in properties)
        {
            var prop = typeof(Notification).GetProperty(propName,
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance);
            if (prop?.CanWrite == true)
            {
                prop.SetValue(notification, value);
            }
        }

        return notification;
    }

    private static NotificationEntity MapToEntity(Notification notification)
    {
        return new NotificationEntity
        {
            Id = notification.Id,
            AlertId = notification.AlertId,
            AlertTitle = notification.AlertTitle,
            AlertSeverity = notification.AlertSeverity,
            Channel = (int)notification.Channel,
            Status = (int)notification.Status,
            Recipient = notification.Recipient,
            Subject = notification.Subject,
            Body = notification.Body,
            CreatedAtUtc = notification.CreatedAtUtc,
            SentAtUtc = notification.SentAtUtc,
            FailedAtUtc = notification.FailedAtUtc,
            FailureReason = notification.FailureReason,
            RetryCount = notification.RetryCount,
            ExternalMessageId = notification.ExternalMessageId
        };
    }
}
