namespace AlertService.Domain.Events;

/// <summary>
/// Domain event published when an alert is acknowledged.
/// </summary>
public sealed class AlertAcknowledgedEvent : DomainEvent
{
    public Guid AlertId { get; }
    public string AcknowledgedByUserId { get; }

    public AlertAcknowledgedEvent(Guid alertId, string acknowledgedByUserId)
    {
        AlertId = alertId;
        AcknowledgedByUserId = acknowledgedByUserId;
    }
}