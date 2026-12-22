using AlertService.Application.Interfaces;
using AlertService.Domain.Events;
using Microsoft.Extensions.Logging;

namespace AlertService.Infrastructure.Messaging;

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

    public async Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default)
        where TEvent : DomainEvent
    {
        if (@event is AlertCreatedEvent alertCreated)
        {
            _logger.LogInformation(
                "[NoOp] Would publish AlertRaisedV1: AlertId={AlertId}, Title={Title}, Severity={Severity}, SourceEventId={SourceEventId}",
                alertCreated.AlertId, alertCreated.Title, alertCreated.Severity, alertCreated.SourceEventId);
        }
        else if (@event is AlertAcknowledgedEvent alertAcknowledged)
        {
            _logger.LogInformation(
                "[NoOp] Would publish AlertAcknowledgedV1: AlertId={AlertId}, AcknowledgedBy={UserId}",
                alertAcknowledged.AlertId, alertAcknowledged.AcknowledgedByUserId);
        }
        else if (@event is AlertResolvedEvent alertResolved)
        {
            _logger.LogInformation(
                "[NoOp] Would publish AlertResolvedV1: AlertId={AlertId}, ResolvedBy={UserId}, ResolutionNotes={Notes}",
                alertResolved.AlertId, alertResolved.ResolvedByUserId, alertResolved.ResolutionNotes);
        }
        else if (@event is AlertEscalatedEvent alertEscalated)
        {
            _logger.LogInformation(
                "[NoOp] Would publish AlertEscalatedV1: AlertId={AlertId}, EscalationLevel={Level}, Severity={Severity}",
                alertEscalated.AlertId, alertEscalated.EscalationLevel, alertEscalated.Severity);
        }
        else
        {
            _logger.LogWarning(
                "[NoOp] Unknown event type: {EventType}",
                @event.GetType().Name);
        }

        await Task.CompletedTask;
    }
}
