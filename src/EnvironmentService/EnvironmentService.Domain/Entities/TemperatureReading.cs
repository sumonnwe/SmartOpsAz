namespace EnvironmentService.Domain.Entities;

/// <summary>
/// Temperature reading from a sensor device at a specific location.
/// Immutable record of temperature and humidity measurements.
/// </summary>
public class TemperatureReading
{
    /// <summary>
    /// Unique identifier for this temperature reading
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Reference to the IoT device that collected this reading
    /// </summary>
    public Guid SensorDeviceId { get; private set; }

    /// <summary>
    /// Physical location where the reading was taken
    /// </summary>
    public Guid LocationId { get; private set; }

    /// <summary>
    /// Temperature in Celsius
    /// </summary>
    public decimal TemperatureCelsius { get; private set; }

    /// <summary>
    /// Relative humidity as percentage (0-100)
    /// </summary>
    public decimal? HumidityPercentage { get; private set; }

    /// <summary>
    /// Calculated severity based on configured thresholds
    /// </summary>
    public int Severity { get; private set; } // TemperatureSeverity enum value

    /// <summary>
    /// UTC timestamp when the reading was recorded by the device
    /// </summary>
    public DateTime RecordedAtUtc { get; private set; }

    /// <summary>
    /// UTC timestamp when the reading was received by this service
    /// </summary>
    public DateTime ReceivedAtUtc { get; private set; }

    /// <summary>
    /// Correlation ID for distributed tracing
    /// </summary>
    public string CorrelationId { get; private set; } = string.Empty;

    /// <summary>
    /// Causation ID for event sourcing (if applicable)
    /// </summary>
    public string? CausationId { get; private set; }

    /// <summary>
    /// Unique message ID for idempotency
    /// </summary>
    public string MessageId { get; private set; } = string.Empty;

    /// <summary>
    /// Soft delete flag
    /// </summary>
    public bool IsDeleted { get; private set; }

    /// <summary>
    /// Timestamp of creation
    /// </summary>
    public DateTime CreatedAtUtc { get; private set; }

    /// <summary>
    /// Timestamp of last update
    /// </summary>
    public DateTime UpdatedAtUtc { get; private set; }

    /// <summary>
    /// Optimistic concurrency control token
    /// </summary>
    public int Version { get; private set; }

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor.
    private TemperatureReading()
    {
        // EF Core constructor
    }
#pragma warning restore CS8618

    /// <summary>
    /// Factory method to create a new temperature reading
    /// </summary>
    public static TemperatureReading Create(
        Guid sensorDeviceId,
        Guid locationId,
        decimal temperatureCelsius,
        decimal? humidityPercentage,
        int severity,
        DateTime recordedAtUtc,
        string correlationId,
        string? causationId = null,
        string? messageId = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sensorDeviceId.GetHashCode(), nameof(sensorDeviceId));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(locationId.GetHashCode(), nameof(locationId));

        if (temperatureCelsius < -50 || temperatureCelsius > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(temperatureCelsius), "Temperature must be between -50 and 100 Celsius");
        }

        if (humidityPercentage.HasValue && (humidityPercentage < 0 || humidityPercentage > 100))
        {
            throw new ArgumentOutOfRangeException(nameof(humidityPercentage), "Humidity must be between 0 and 100");
        }

        if (recordedAtUtc > DateTime.UtcNow.AddSeconds(5))
        {
            throw new ArgumentOutOfRangeException(nameof(recordedAtUtc), "Recorded time cannot be in the future");
        }

        if (string.IsNullOrWhiteSpace(correlationId))
        {
            throw new ArgumentException("Correlation ID is required", nameof(correlationId));
        }

        return new TemperatureReading
        {
            Id = Guid.NewGuid(),
            SensorDeviceId = sensorDeviceId,
            LocationId = locationId,
            TemperatureCelsius = temperatureCelsius,
            HumidityPercentage = humidityPercentage,
            Severity = severity,
            RecordedAtUtc = recordedAtUtc,
            ReceivedAtUtc = DateTime.UtcNow,
            CorrelationId = correlationId,
            CausationId = causationId,
            MessageId = messageId ?? Guid.NewGuid().ToString(),
            IsDeleted = false,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
            Version = 1
        };
    }

    /// <summary>
    /// Soft delete this temperature reading
    /// </summary>
    public void Delete()
    {
        IsDeleted = true;
        UpdatedAtUtc = DateTime.UtcNow;
        Version++;
    }
}
