using AccessMonitoringService.Domain.Events;
using AccessMonitoringService.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace AccessMonitoringService.Infrastructure.Messaging;

/// <summary>
/// No-operation event publisher for testing and development.
/// Used when RabbitMQ is disabled.
/// Logs events but does not publish them.
/// </summary>
public sealed class NoOpEventPublisher : IEventPublisher
{
    private readonly ILogger<NoOpEventPublisher> _logger;

    public NoOpEventPublisher(ILogger<NoOpEventPublisher> logger)
    {
        _logger = logger;
    }

    public Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default)
        where TEvent : DomainEvent
    {
        if (@event is SecurityIncidentEvent securityIncident)
        {
            _logger.LogInformation(
                "NoOp: Security incident event logged. DoorId={DoorId}, Type={IncidentType}, Location={Location}, EventId={EventId}",
                securityIncident.DoorId, securityIncident.IncidentType, securityIncident.Location, @event.EventId);
        }
        else
        {
            _logger.LogInformation(
                "NoOp: Domain event logged. EventType={EventType}, EventId={EventId}",
                @event.GetType().Name, @event.EventId);
        }

        return Task.CompletedTask;
    }
}
