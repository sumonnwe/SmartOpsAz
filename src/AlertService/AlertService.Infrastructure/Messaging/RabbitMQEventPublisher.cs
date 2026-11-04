using MassTransit;
using AlertService.Application.Interfaces;
using AlertService.Domain.Events;
using SmartOpsAz.IntegrationEvents.Events;
using Microsoft.Extensions.Logging;

namespace AlertService.Infrastructure.Messaging;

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
        if (@event is AlertCreatedEvent alertCreated)
        {
            var integrationEvent = new AlertRaisedV1
            {
                AlertId = alertCreated.AlertId,
                SourceService = "AlertService",
                SourceEventId = alertCreated.SourceEventId,
                Severity = (int)alertCreated.Severity,
                Title = alertCreated.Title,
                OccurredAtUtc = alertCreated.OccurredAtUtc,
                CorrelationId = Guid.NewGuid(),
                Producer = "AlertService"
            };

            await _publishEndpoint.Publish(integrationEvent, cancellationToken);

            _logger.LogInformation(
                "Alert raised event published: AlertId={AlertId}, Severity={Severity}, EventId={EventId}",
                alertCreated.AlertId, alertCreated.Severity, integrationEvent.EventId);
        }
    }
}