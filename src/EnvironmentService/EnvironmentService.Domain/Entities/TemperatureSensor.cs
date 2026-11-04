using EnvironmentService.Domain.Enums;
using EnvironmentService.Domain.Events;

namespace EnvironmentService.Domain.Entities;

/// <summary>
/// Represents a temperature sensor deployed in a monitored location.
/// Aggregate root for temperature monitoring bounded context.
/// </summary>
public sealed class TemperatureSensor
{
    public Guid Id { get; private set; }
    public string SensorCode { get; private set; } = null!;
    public string SensorName { get; private set; } = null!;
    public string Location { get; private set; } = null!;
    public Guid? LinkedDeviceId { get; private set; }
    public Guid? LinkedAssetId { get; private set; }
    
    public decimal MinimumThreshold { get; private set; }
    public decimal MaximumThreshold { get; private set; }
    
    public decimal? CurrentTemperature { get; private set; }
    public DateTimeOffset? LastReadingAtUtc { get; private set; }
    
    public SensorStatus Status { get; private set; }
    public DateTimeOffset RegisteredAtUtc { get; private set; }
    public DateTimeOffset? UpdatedAtUtc { get; private set; }
    public bool IsDeleted { get; private set; }
    
    // Idempotency: track last published alert to avoid duplicates
    private DateTimeOffset? _lastAlertPublishedAtUtc;
    private decimal? _lastAlertTemperature;

    private readonly List<DomainEvent> _events = new();
    public IReadOnlyCollection<DomainEvent> Events => _events.AsReadOnly();

    // EF constructor
    private TemperatureSensor() { }

    private TemperatureSensor(
        Guid id,
        string sensorCode,
        string sensorName,
        string location,
        decimal minimumThreshold,
        decimal maximumThreshold,
        DateTimeOffset now)
    {
        Id = id;
        SensorCode = sensorCode;
        SensorName = sensorName;
        Location = location;
        MinimumThreshold = minimumThreshold;
        MaximumThreshold = maximumThreshold;
        Status = SensorStatus.Active;
        RegisteredAtUtc = now;
        IsDeleted = false;
    }

    /// <summary>
    /// Registers a new temperature sensor.
    /// </summary>
    public static TemperatureSensor Register(
        string sensorCode,
        string sensorName,
        string location,
        decimal minimumThreshold,
        decimal maximumThreshold,
        Guid? linkedDeviceId = null,
        Guid? linkedAssetId = null,
        DateTimeOffset? now = null)
    {
        now ??= DateTimeOffset.UtcNow;

        if (string.IsNullOrWhiteSpace(sensorCode))
            throw new InvalidOperationException("SensorCode is required.");

        if (string.IsNullOrWhiteSpace(sensorName))
            throw new InvalidOperationException("SensorName is required.");

        if (string.IsNullOrWhiteSpace(location))
            throw new InvalidOperationException("Location is required.");

        if (minimumThreshold >= maximumThreshold)
            throw new InvalidOperationException("MinimumThreshold must be less than MaximumThreshold.");

        var sensor = new TemperatureSensor(
            Guid.NewGuid(),
            sensorCode.Trim(),
            sensorName.Trim(),
            location.Trim(),
            minimumThreshold,
            maximumThreshold,
            now.Value)
        {
            LinkedDeviceId = linkedDeviceId,
            LinkedAssetId = linkedAssetId
        };

        return sensor;
    }

    /// <summary>
    /// Records a temperature reading and evaluates thresholds.
    /// Publishes TemperatureAlertRaised if threshold violated.
    /// Implements duplicate alert suppression (max once per minute).
    /// </summary>
    public void RecordReading(decimal temperature, DateTimeOffset readingAtUtc)
    {
        if (IsDeleted)
            throw new InvalidOperationException("Cannot record reading for deleted sensor.");

        if (Status != SensorStatus.Active)
            throw new InvalidOperationException($"Cannot record reading for sensor in {Status} status.");

        CurrentTemperature = temperature;
        LastReadingAtUtc = readingAtUtc;
        UpdatedAtUtc = DateTimeOffset.UtcNow;

        // Check threshold violations
        bool isAbnormal = temperature < MinimumThreshold || temperature > MaximumThreshold;

        if (isAbnormal)
        {
            // Suppress duplicate alerts: only publish if more than 60 seconds since last alert
            // or temperature changed significantly (differs from last alert temp by >1 degree)
            bool shouldPublishAlert = _lastAlertPublishedAtUtc == null
                || (_lastAlertPublishedAtUtc.HasValue && (DateTimeOffset.UtcNow - _lastAlertPublishedAtUtc.Value).TotalSeconds > 60)
                || (_lastAlertTemperature.HasValue && Math.Abs(temperature - _lastAlertTemperature.Value) > 1m);

            if (shouldPublishAlert)
            {
                _lastAlertPublishedAtUtc = DateTimeOffset.UtcNow;
                _lastAlertTemperature = temperature;

                var alertEvent = new TemperatureAlertRaisedEvent(
                    sensorId: Id,
                    sensorCode: SensorCode,
                    sensorName: SensorName,
                    location: Location,
                    temperature: temperature,
                    minimumThreshold: MinimumThreshold,
                    maximumThreshold: MaximumThreshold,
                    detectedAtUtc: readingAtUtc);

                _events.Add(alertEvent);
            }
        }
    }

    /// <summary>
    /// Updates temperature thresholds.
    /// </summary>
    public void UpdateThresholds(decimal minimumThreshold, decimal maximumThreshold, DateTimeOffset? now = null)
    {
        now ??= DateTimeOffset.UtcNow;

        if (IsDeleted)
            throw new InvalidOperationException("Cannot update thresholds for deleted sensor.");

        if (minimumThreshold >= maximumThreshold)
            throw new InvalidOperationException("MinimumThreshold must be less than MaximumThreshold.");

        MinimumThreshold = minimumThreshold;
        MaximumThreshold = maximumThreshold;
        UpdatedAtUtc = now;
    }

    /// <summary>
    /// Deactivates the sensor.
    /// </summary>
    public void Deactivate(DateTimeOffset? now = null)
    {
        now ??= DateTimeOffset.UtcNow;

        if (IsDeleted)
            throw new InvalidOperationException("Cannot deactivate deleted sensor.");

        Status = SensorStatus.Inactive;
        UpdatedAtUtc = now;
    }

    /// <summary>
    /// Soft-deletes the sensor.
    /// </summary>
    public void Delete(DateTimeOffset? now = null)
    {
        now ??= DateTimeOffset.UtcNow;

        IsDeleted = true;
        Status = SensorStatus.Inactive;
        UpdatedAtUtc = now;
    }

    /// <summary>
    /// Clears published events (called after persisting to outbox/publishing).
    /// </summary>
    public void ClearEvents()
    {
        _events.Clear();
    }
}