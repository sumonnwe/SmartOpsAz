using AlertService.Domain.Enums;

namespace AlertService.Domain.Events;

/// <summary>
/// Domain event published when an alert is escalated due to prolonged unacknowledged status.
/// </summary>
public sealed class AlertEscalatedEvent : DomainEvent
{
    public Guid AlertId { get; }
    public int EscalationLevel { get; }
    public string EscalationReason { get; }
    public AlertSeverity Severity { get; }

    public AlertEscalatedEvent(Guid alertId, int escalationLevel, string escalationReason, AlertSeverity severity)
    {
        AlertId = alertId;
        EscalationLevel = escalationLevel;
        EscalationReason = escalationReason;
        Severity = severity;
    }
}
