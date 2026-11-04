namespace EnvironmentService.Infrastructure.Persistence.Entities;

/// <summary>
/// Entity for temperature reading persistence.
/// Append-only table for audit and historical analysis.
/// </summary>
public sealed class TemperatureReadingEntity
{
    public Guid Id { get; set; }
    public Guid SensorId { get; set; }
    public decimal Temperature { get; set; }
    public DateTimeOffset ReadingAtUtc { get; set; }
    public DateTimeOffset RecordedAtUtc { get; set; }

    // Navigation
    public TemperatureSensorEntity Sensor { get; set; } = null!;
}