namespace SmartOpsAz.IntegrationEvents.Events;

/// <summary>
/// Integration event published when an alert is created in the AlertService.
/// Event Name: alert.alert-raised.v1
/// Producers: AlertService
/// Consumers: NotificationService, DashboardService
/// </summary>
public sealed class AlertRaisedV1 : IntegrationEventBase
{
    public AlertRaisedV1()
    {
        EventType = "alert.alert-raised.v1";
        Producer = "AlertService";
    }

    /// <summary>
    /// Unique ID of the alert.
    /// </summary>
    public Guid AlertId { get; set; }

    /// <summary>
    /// Service that originated the alert (e.g., "AlertService").
    /// </summary>
    public string SourceService { get; set; } = null!;

    /// <summary>
    /// ID of the original source event (DeviceOffline, TemperatureAlert, etc.).
    /// </summary>
    public string SourceEventId { get; set; } = null!;

    /// <summary>
    /// Alert severity: 0=Information, 1=Warning, 2=Critical.
    /// </summary>
    public int Severity { get; set; }

    /// <summary>
    /// Human-readable alert title.
    /// </summary>
    public string Title { get; set; } = null!;
}