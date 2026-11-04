namespace EnvironmentService.Domain.Events;

/// <summary>
/// Domain event published when a temperature reading violates configured thresholds.
/// Will be converted to TemperatureAlertRaisedV1 integration event for RabbitMQ.
/// </summary>
public sealed class TemperatureAlertRaisedEvent : DomainEvent
{
    public Guid SensorId { get; }
    public string SensorCode { get; }
    public string SensorName { get; }
    public string Location { get; }
    public decimal Temperature { get; }
    public decimal MinimumThreshold { get; }
    public decimal MaximumThreshold { get; }
    public DateTimeOffset DetectedAtUtc { get; }

    public TemperatureAlertRaisedEvent(
        Guid sensorId,
        string sensorCode,
        string sensorName,
        string location,
        decimal temperature,
        decimal minimumThreshold,
        decimal maximumThreshold,
        DateTimeOffset detectedAtUtc)
    {
        SensorId = sensorId;
        SensorCode = sensorCode;
        SensorName = sensorName;
        Location = location;
        Temperature = temperature;
        MinimumThreshold = minimumThreshold;
        MaximumThreshold = maximumThreshold;
        DetectedAtUtc = detectedAtUtc;
    }
}