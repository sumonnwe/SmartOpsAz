namespace AlertService.Domain.Events;

/// <summary>
/// Domain event published when an alert is resolved.
/// </summary>
public sealed class AlertResolvedEvent : DomainEvent
{
    public Guid AlertId { get; }
    public string ResolvedByUserId { get; }
    public string? ResolutionNotes { get; }

    public AlertResolvedEvent(Guid alertId, string resolvedByUserId, string? resolutionNotes = null)
    {
        AlertId = alertId;
        ResolvedByUserId = resolvedByUserId;
        ResolutionNotes = resolutionNotes;
    }
}