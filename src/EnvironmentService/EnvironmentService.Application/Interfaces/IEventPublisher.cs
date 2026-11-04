using EnvironmentService.Domain.Events;

namespace EnvironmentService.Application.Interfaces;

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