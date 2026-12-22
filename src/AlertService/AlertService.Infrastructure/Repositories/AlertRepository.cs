using Microsoft.EntityFrameworkCore;
using AlertService.Application.Interfaces;
using AlertService.Domain.Entities;
using AlertService.Domain.Enums;
using AlertService.Infrastructure.Persistence;
using AlertService.Infrastructure.Persistence.Entities;

namespace AlertService.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for alerts.
/// </summary>
public sealed class AlertRepository : IAlertRepository
{
    private readonly AlertDbContext _context;

    public AlertRepository(AlertDbContext context)
    {
        _context = context;
    }

    public async Task<Alert?> GetByIdAsync(Guid alertId, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Alerts
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == alertId, cancellationToken);

        return entity == null ? null : MapToDomain(entity);
    }

    public async Task<List<Alert>> GetActiveAlertsAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _context.Alerts
            .Where(x => x.Status == (int)AlertStatus.Active || x.Status == (int)AlertStatus.Acknowledged)
            .OrderByDescending(x => x.CreatedAtUtc)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return entities.Select(MapToDomain).ToList();
    }

    public async Task<List<Alert>> GetAlertsAsync(
        AlertStatus? status = null,
        AlertSeverity? severity = null,
        DateTimeOffset? from = null,
        DateTimeOffset? to = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Alerts.AsQueryable();

        if (status.HasValue)
            query = query.Where(x => x.Status == (int)status.Value);

        if (severity.HasValue)
            query = query.Where(x => x.Severity == (int)severity.Value);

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

    public async Task<Alert?> GetBySourceEventIdAsync(Guid sourceEventId, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Alerts
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.SourceEventId == sourceEventId, cancellationToken);

        return entity == null ? null : MapToDomain(entity);
    }

    public async Task<List<Alert>?> GetActiveAlertsBySourceAsync(string sourceType, Guid sourceId, CancellationToken cancellationToken = default)
    {
        // Parse source type string to AlertSource enum
        if (!Enum.TryParse<AlertSource>(sourceType, out var alertSource))
        {
            // If sourceType is "Device", map to DeviceOffline
            alertSource = sourceType switch
            {
                "Device" => AlertSource.DeviceOffline,
                "Door" => AlertSource.DoorAccessUnauthorized,
                "Sensor" => AlertSource.TemperatureThreshold,
                _ => throw new ArgumentException($"Unknown source type: {sourceType}")
            };
        }

        var entities = await _context.Alerts
            .Where(x => x.Source == (int)alertSource &&
                   (x.RelatedDeviceId == sourceId || x.RelatedAssetId == sourceId || x.RelatedSensorId == sourceId) &&
                   (x.Status == (int)AlertStatus.Active || x.Status == (int)AlertStatus.Acknowledged))
            .OrderByDescending(x => x.CreatedAtUtc)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        if (entities.Count == 0)
            return null;

        return entities.Select(MapToDomain).ToList();
    }

    public async Task AddAsync(Alert alert, CancellationToken cancellationToken = default)
    {
        var entity = MapToEntity(alert);
        _context.Alerts.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Alert alert, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Alerts
            .FirstOrDefaultAsync(x => x.Id == alert.Id, cancellationToken)
            ?? throw new InvalidOperationException($"Alert with ID {alert.Id} not found.");

        // Map domain entity to persistent entity
        entity.Status = (int)alert.Status;
        entity.AcknowledgedAtUtc = alert.AcknowledgedAtUtc;
        entity.AcknowledgedByUserId = alert.AcknowledgedByUserId;
        entity.ResolvedAtUtc = alert.ResolvedAtUtc;
        entity.ResolvedByUserId = alert.ResolvedByUserId;
        entity.ResolutionNotes = alert.ResolutionNotes;
        entity.IsPublished = alert.IsPublished;

        _context.Alerts.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    private static Alert MapToDomain(AlertEntity entity)
    {
        // Use reflection to access private fields/create alert with factory-like pattern
        var alert = CreateAlertFromEntity(entity);
        return alert;
    }

    private static Alert CreateAlertFromEntity(AlertEntity entity)
    {
        // Create new Alert instance by calling private constructor via reflection
        // This is a workaround for our DDD pattern where Alert uses factory methods
        var alertType = typeof(Alert);
        var constructor = alertType.GetConstructors(
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .FirstOrDefault();

        if (constructor == null)
        {
            throw new InvalidOperationException("Cannot find Alert constructor for mapping.");
        }

        var alert = (Alert)Activator.CreateInstance(alertType, true)!;

        // Set properties via reflection
        var properties = new[]
        {
            (nameof(Alert.Id), (object)entity.Id),
            (nameof(Alert.Source), (object)(AlertSource)entity.Source),
            (nameof(Alert.SourceEventId), (object)entity.SourceEventId),
            (nameof(Alert.SourceService), (object)entity.SourceService),
            (nameof(Alert.Severity), (object)(AlertSeverity)entity.Severity),
            (nameof(Alert.Status), (object)(AlertStatus)entity.Status),
            (nameof(Alert.Title), (object)entity.Title),
            (nameof(Alert.Message), (object)entity.Message),
            (nameof(Alert.RelatedDeviceId), (object?)entity.RelatedDeviceId),
            (nameof(Alert.RelatedSensorId), (object?)entity.RelatedSensorId),
            (nameof(Alert.RelatedAssetId), (object?)entity.RelatedAssetId),
            (nameof(Alert.CreatedAtUtc), (object)entity.CreatedAtUtc),
            (nameof(Alert.AcknowledgedAtUtc), (object?)entity.AcknowledgedAtUtc),
            (nameof(Alert.AcknowledgedByUserId), (object?)entity.AcknowledgedByUserId),
            (nameof(Alert.ResolvedAtUtc), (object?)entity.ResolvedAtUtc),
            (nameof(Alert.ResolvedByUserId), (object?)entity.ResolvedByUserId),
            (nameof(Alert.ResolutionNotes), (object?)entity.ResolutionNotes),
            (nameof(Alert.IsPublished), (object)entity.IsPublished)
        };

        foreach (var (propName, value) in properties)
        {
            var prop = alertType.GetProperty(propName, 
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance);
            if (prop?.CanWrite == true)
            {
                prop.SetValue(alert, value);
            }
        }

        return alert;
    }

    private static AlertEntity MapToEntity(Alert alert)
    {
        return new AlertEntity
        {
            Id = alert.Id,
            Source = (int)alert.Source,
            SourceEventId = alert.SourceEventId,
            SourceService = alert.SourceService,
            Severity = (int)alert.Severity,
            Status = (int)alert.Status,
            Title = alert.Title,
            Message = alert.Message,
            RelatedDeviceId = alert.RelatedDeviceId,
            RelatedSensorId = alert.RelatedSensorId,
            RelatedAssetId = alert.RelatedAssetId,
            CreatedAtUtc = alert.CreatedAtUtc,
            AcknowledgedAtUtc = alert.AcknowledgedAtUtc,
            AcknowledgedByUserId = alert.AcknowledgedByUserId,
            ResolvedAtUtc = alert.ResolvedAtUtc,
            ResolvedByUserId = alert.ResolvedByUserId,
            ResolutionNotes = alert.ResolutionNotes,
            IsPublished = alert.IsPublished
        };
    }
}