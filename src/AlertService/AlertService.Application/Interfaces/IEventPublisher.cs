using AlertService.Domain.Events;

namespace AlertService.Application.Interfaces;

/// <summary>
/// Publishes domain and integration events.
/// </summary>
public interface IEventPublisher
{
    /// <summary>
    /// Publishes a domain event.
    /// </summary>
    Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default)
        where TEvent : DomainEvent;
}