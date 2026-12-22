namespace AccessMonitoringService.Application.Interfaces;

using AccessMonitoringService.Domain.Events;

/// <summary>
/// Publishes domain events to the message broker.
/// </summary>
public interface IEventPublisher
{
    /// <summary>
    /// Publishes a domain event.
    /// </summary>
    Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default)
        where TEvent : DomainEvent;
}
