using AlertService.Domain.Enums;

namespace AlertService.Domain.Events;

/// <summary>
/// Domain event published when an alert is created.
/// </summary>
public sealed class AlertCreatedEvent : DomainEvent
{
    public Guid AlertId { get; }
    public AlertSource Source { get; }
    public AlertSeverity Severity { get; }
    public string Title { get; }
    public string SourceEventId { get; }

    public AlertCreatedEvent(Guid alertId, AlertSource source, AlertSeverity severity, string title, string sourceEventId)
    {
        AlertId = alertId;
        Source = source;
        Severity = severity;
        Title = title;
        SourceEventId = sourceEventId;
    }
}