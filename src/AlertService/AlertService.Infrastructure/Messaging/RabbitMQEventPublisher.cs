using MassTransit;
using AlertService.Application.Interfaces;
using AlertService.Domain.Events;
using SmartOpsAz.IntegrationEvents.Events;
using Microsoft.Extensions.Logging;

namespace AlertService.Infrastructure.Messaging;

/// <summary>
/// Publishes domain events to RabbitMQ via MassTransit.
/// Converts domain events to integration events for cross-service communication.
/// Publishes:
/// - AlertCreatedEvent ? AlertRaisedV1
/// - AlertAcknowledgedEvent ? AlertAcknowledgedV1
/// - AlertResolvedEvent ? AlertResolvedV1
/// - AlertEscalatedEvent ? AlertEscalatedV1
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
        else if (@event is AlertAcknowledgedEvent alertAcknowledged)
        {
            var integrationEvent = new AlertAcknowledgedV1
            {
                AlertId = alertAcknowledged.AlertId,
                AcknowledgedByUserId = alertAcknowledged.AcknowledgedByUserId,
                AcknowledgedAtUtc = alertAcknowledged.OccurredAtUtc,
                OccurredAtUtc = alertAcknowledged.OccurredAtUtc,
                CorrelationId = Guid.NewGuid(),
                Producer = "AlertService"
            };

            await _publishEndpoint.Publish(integrationEvent, cancellationToken);

            _logger.LogInformation(
                "Alert acknowledged event published: AlertId={AlertId}, AcknowledgedBy={UserId}, EventId={EventId}",
                alertAcknowledged.AlertId, alertAcknowledged.AcknowledgedByUserId, integrationEvent.EventId);
        }
        else if (@event is AlertResolvedEvent alertResolved)
        {
            var integrationEvent = new AlertResolvedV1
            {
                AlertId = alertResolved.AlertId,
                ResolvedByUserId = alertResolved.ResolvedByUserId,
                ResolutionNotes = alertResolved.ResolutionNotes,
                ResolvedAtUtc = alertResolved.OccurredAtUtc,
                OccurredAtUtc = alertResolved.OccurredAtUtc,
                CorrelationId = Guid.NewGuid(),
                Producer = "AlertService"
            };

            await _publishEndpoint.Publish(integrationEvent, cancellationToken);

            _logger.LogInformation(
                "Alert resolved event published: AlertId={AlertId}, ResolvedBy={UserId}, EventId={EventId}",
                alertResolved.AlertId, alertResolved.ResolvedByUserId, integrationEvent.EventId);
        }
        else if (@event is AlertEscalatedEvent alertEscalated)
        {
            var integrationEvent = new AlertEscalatedV1
            {
                AlertId = alertEscalated.AlertId,
                EscalationLevel = alertEscalated.EscalationLevel,
                EscalationReason = alertEscalated.EscalationReason,
                Severity = (int)alertEscalated.Severity,
                EscalatedAtUtc = alertEscalated.OccurredAtUtc,
                OccurredAtUtc = alertEscalated.OccurredAtUtc,
                CorrelationId = Guid.NewGuid(),
                Producer = "AlertService"
            };

            await _publishEndpoint.Publish(integrationEvent, cancellationToken);

            _logger.LogInformation(
                "Alert escalated event published: AlertId={AlertId}, EscalationLevel={Level}, EventId={EventId}",
                alertEscalated.AlertId, alertEscalated.EscalationLevel, integrationEvent.EventId);
        }
    }
}