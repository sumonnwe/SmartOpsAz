using AlertService.Domain.Enums;
using AlertService.Domain.Events;

namespace AlertService.Domain.Entities;

/// <summary>
/// Represents an alert in the system.
/// Aggregate root for alert lifecycle management.
/// Tracks source events, acknowledgements, and resolution status.
/// </summary>
public sealed class Alert
{
    public Guid Id { get; private set; }
    public AlertSource Source { get; private set; }
    public Guid SourceEventId { get; private set; }
    public string SourceService { get; private set; } = null!;
    public AlertSeverity Severity { get; private set; }
    public AlertStatus Status { get; private set; }
    public string Title { get; private set; } = null!;
    public string Message { get; private set; } = null!;
    public Guid? RelatedDeviceId { get; private set; }
    public Guid? RelatedSensorId { get; private set; }
    public Guid? RelatedAssetId { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset? AcknowledgedAtUtc { get; private set; }
    public string? AcknowledgedByUserId { get; private set; }
    public DateTimeOffset? ResolvedAtUtc { get; private set; }
    public string? ResolvedByUserId { get; private set; }
    public string? ResolutionNotes { get; private set; }
    public bool IsPublished { get; private set; }

    private readonly List<DomainEvent> _events = new();
    public IReadOnlyCollection<DomainEvent> Events => _events.AsReadOnly();

    // EF constructor
    private Alert() { }

    private Alert(
        Guid id,
        AlertSource source,
        Guid sourceEventId,
        string sourceService,
        AlertSeverity severity,
        string title,
        string message,
        DateTimeOffset now)
    {
        Id = id;
        Source = source;
        SourceEventId = sourceEventId;
        SourceService = sourceService;
        Severity = severity;
        Status = AlertStatus.Active;
        Title = title;
        Message = message;
        CreatedAtUtc = now;
        IsPublished = false;
    }

    /// <summary>
    /// Creates a new alert from a device offline event.
    /// </summary>
    public static Alert FromDeviceOffline(
        Guid deviceId,
        string deviceCode,
        string sourceEventId,
        DateTimeOffset? now = null)
    {
        now ??= DateTimeOffset.UtcNow;

        var alert = new Alert(
            id: Guid.NewGuid(),
            source: AlertSource.DeviceOffline,
            sourceEventId: Guid.Parse(sourceEventId),
            sourceService: "DeviceService",
            severity: AlertSeverity.Warning,
            title: $"Device Offline: {deviceCode}",
            message: $"IoT device {deviceCode} has been offline for more than 5 minutes.",
            now: now.Value)
        {
            RelatedDeviceId = deviceId
        };

        var createdEvent = new AlertCreatedEvent(
            alertId: alert.Id,
            source: AlertSource.DeviceOffline,
            severity: AlertSeverity.Warning,
            title: alert.Title,
            sourceEventId: sourceEventId);

        alert._events.Add(createdEvent);
        return alert;
    }

    /// <summary>
    /// Creates a new alert from a temperature alert event.
    /// </summary>
    public static Alert FromTemperatureAlert(
        Guid sensorId,
        string sensorCode,
        string location,
        decimal temperature,
        decimal minThreshold,
        decimal maxThreshold,
        string sourceEventId,
        DateTimeOffset? now = null)
    {
        now ??= DateTimeOffset.UtcNow;

        // Determine severity based on how far from thresholds
        var deviation = Math.Min(
            Math.Abs(temperature - minThreshold),
            Math.Abs(temperature - maxThreshold));

        var severity = deviation > 10m ? AlertSeverity.Critical : AlertSeverity.Warning;

        var title = temperature < minThreshold
            ? $"Low Temperature Alert: {sensorCode} ({location})"
            : $"High Temperature Alert: {sensorCode} ({location})";

        var message = temperature < minThreshold
            ? $"Temperature {temperature}°C is below minimum {minThreshold}°C at {location}"
            : $"Temperature {temperature}°C exceeds maximum {maxThreshold}°C at {location}";

        var alert = new Alert(
            id: Guid.NewGuid(),
            source: AlertSource.TemperatureThreshold,
            sourceEventId: Guid.Parse(sourceEventId),
            sourceService: "EnvironmentService",
            severity: severity,
            title: title,
            message: message,
            now: now.Value)
        {
            RelatedSensorId = sensorId
        };

        var createdEvent = new AlertCreatedEvent(
            alertId: alert.Id,
            source: AlertSource.TemperatureThreshold,
            severity: severity,
            title: alert.Title,
            sourceEventId: sourceEventId);

        alert._events.Add(createdEvent);
        return alert;
    }

    /// <summary>
    /// Acknowledges the alert by a user.
    /// </summary>
    public void Acknowledge(string userId, DateTimeOffset? now = null)
    {
        now ??= DateTimeOffset.UtcNow;

        if (Status != AlertStatus.Active)
            throw new InvalidOperationException($"Cannot acknowledge alert in {Status} status.");

        Status = AlertStatus.Acknowledged;
        AcknowledgedAtUtc = now;
        AcknowledgedByUserId = userId;

        var acknowledgedEvent = new AlertAcknowledgedEvent(Id, userId);
        _events.Add(acknowledgedEvent);
    }

    /// <summary>
    /// Resolves the alert.
    /// </summary>
    public void Resolve(string userId, string? notes = null, DateTimeOffset? now = null)
    {
        now ??= DateTimeOffset.UtcNow;

        if (Status == AlertStatus.Resolved)
            throw new InvalidOperationException("Alert is already resolved.");

        Status = AlertStatus.Resolved;
        ResolvedAtUtc = now;
        ResolvedByUserId = userId;
        ResolutionNotes = notes;

        var resolvedEvent = new AlertResolvedEvent(Id, userId, notes);
        _events.Add(resolvedEvent);
    }

    /// <summary>
    /// Marks the alert as published to notification service.
    /// </summary>
    public void MarkAsPublished()
    {
        IsPublished = true;
    }

    /// <summary>
    /// Clears published events (called after persisting to database).
    /// </summary>
    public void ClearEvents()
    {
        _events.Clear();
    }
}