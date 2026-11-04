namespace SmartOpsAz.IntegrationEvents.Events;

/// <summary>
/// Integration event published when a temperature sensor reading violates configured thresholds.
/// Event Name: environment.temperature-alert-raised.v1
/// Producers: EnvironmentService
/// Consumers: AlertService, DashboardService, NotificationService
/// </summary>
public sealed class TemperatureAlertRaisedV1 : IntegrationEventBase
{
    public TemperatureAlertRaisedV1()
    {
        EventType = "environment.temperature-alert-raised.v1";
        Producer = "EnvironmentService";
    }

    /// <summary>
    /// ID of the temperature sensor that detected the abnormal reading.
    /// </summary>
    public Guid SensorId { get; set; }

    /// <summary>
    /// Sensor code for operational reference.
    /// </summary>
    public string SensorCode { get; set; } = null!;

    /// <summary>
    /// Human-readable sensor name.
    /// </summary>
    public string SensorName { get; set; } = null!;

    /// <summary>
    /// Location where the sensor is deployed.
    /// </summary>
    public string Location { get; set; } = null!;

    /// <summary>
    /// The temperature reading that triggered the alert (in Celsius).
    /// </summary>
    public decimal Temperature { get; set; }

    /// <summary>
    /// Minimum configured threshold.
    /// </summary>
    public decimal MinimumThreshold { get; set; }

    /// <summary>
    /// Maximum configured threshold.
    /// </summary>
    public decimal MaximumThreshold { get; set; }

    /// <summary>
    /// Timestamp when the abnormal temperature was detected.
    /// </summary>
    public DateTimeOffset DetectedAtUtc { get; set; }
}