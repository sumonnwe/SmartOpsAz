using MassTransit;
using EnvironmentService.Application.Interfaces;
using EnvironmentService.Domain.Events;
using SmartOpsAz.IntegrationEvents.Events;
using Microsoft.Extensions.Logging;

namespace EnvironmentService.Infrastructure.Messaging;

/// <summary>
/// Publishes domain events to RabbitMQ via MassTransit.
/// Converts domain events to integration events for cross-service communication.
/// </summary>
public sealed class RabbitMQEventPublisher : IEventPublisher
{
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ILogger<RabbitMQEventPublisher> _logger;

    public RabbitMQEventPublisher(IPublishEndpoint publishEndpoint, ILogger<RabbitMQEventPublisher> logger)
    {
        _publishEndpoint = publishEndpoint;
        _logger = logger;
    }

    public async Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default)
        where TEvent : DomainEvent
    {
        if (@event is TemperatureAlertRaisedEvent temperatureAlert)
        {
            var integrationEvent = new TemperatureAlertRaisedV1
            {
                SensorId = temperatureAlert.SensorId,
                SensorCode = temperatureAlert.SensorCode,
                SensorName = temperatureAlert.SensorName,
                Location = temperatureAlert.Location,
                Temperature = temperatureAlert.Temperature,
                MinimumThreshold = temperatureAlert.MinimumThreshold,
                MaximumThreshold = temperatureAlert.MaximumThreshold,
                DetectedAtUtc = temperatureAlert.DetectedAtUtc,
                OccurredAtUtc = temperatureAlert.OccurredAtUtc,
                CorrelationId = Guid.NewGuid(),
                Producer = "EnvironmentService"
            };

            await _publishEndpoint.Publish(integrationEvent, cancellationToken);

            _logger.LogInformation(
                "Temperature alert published: SensorId={SensorId}, Temperature={Temperature}C, EventId={EventId}",
                temperatureAlert.SensorId, temperatureAlert.Temperature, integrationEvent.EventId);
        }
    }
}