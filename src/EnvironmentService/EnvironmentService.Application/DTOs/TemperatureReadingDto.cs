namespace EnvironmentService.Application.DTOs;

/// <summary>
/// Data transfer object for temperature readings.
/// </summary>
public sealed class TemperatureReadingDto
{
    public Guid SensorId { get; set; }
    public decimal Temperature { get; set; }
    public DateTimeOffset ReadingAtUtc { get; set; }
}