using EnvironmentService.Application.Interfaces;
using EnvironmentService.Domain.Events;
using Microsoft.Extensions.Logging;

namespace EnvironmentService.Infrastructure.Messaging;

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
        if (@event is TemperatureAlertRaisedEvent temperatureAlert)
        {
            _logger.LogInformation(
                "NoOp: Temperature alert event logged. SensorId={SensorId}, Temperature={Temperature}C, EventId={EventId}",
                temperatureAlert.SensorId, temperatureAlert.Temperature, @event.EventId);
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
