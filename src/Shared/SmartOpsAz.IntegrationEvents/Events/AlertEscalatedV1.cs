namespace SmartOpsAz.IntegrationEvents.Events;

/// <summary>
/// Integration event published when an alert is escalated due to prolonged unacknowledged status.
/// Event Name: alert.alert-escalated.v1
/// Producers: AlertService
/// Consumers: DashboardService, NotificationService
/// </summary>
public sealed class AlertEscalatedV1 : IntegrationEventBase
{
    public AlertEscalatedV1()
    {
        EventType = "alert.alert-escalated.v1";
        Producer = "AlertService";
    }

    /// <summary>
    /// Unique ID of the alert being escalated.
    /// </summary>
    public Guid AlertId { get; set; }

    /// <summary>
    /// Current escalation level (1, 2, 3, etc.).
    /// </summary>
    public int EscalationLevel { get; set; }

    /// <summary>
    /// Human-readable escalation reason.
    /// </summary>
    public string EscalationReason { get; set; } = null!;

    /// <summary>
    /// UTC timestamp when the escalation occurred.
    /// </summary>
    public DateTimeOffset EscalatedAtUtc { get; set; }

    /// <summary>
    /// Original severity of the alert.
    /// </summary>
    public int Severity { get; set; }
}
