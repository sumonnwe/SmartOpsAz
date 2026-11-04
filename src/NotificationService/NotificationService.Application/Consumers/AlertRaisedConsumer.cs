using MassTransit;
using NotificationService.Application.UseCases;
using MediatR;
using Microsoft.Extensions.Logging;
using SmartOpsAz.IntegrationEvents.Events;

namespace NotificationService.Application.Consumers;

/// <summary>
/// Event consumer that processes alerts and creates notifications.
/// Consumes AlertRaisedV1 events from AlertService.
/// </summary>
public sealed class AlertRaisedConsumer : IConsumer<AlertRaisedV1>
{
    private readonly IMediator _mediator;
    private readonly ILogger<AlertRaisedConsumer> _logger;

    public AlertRaisedConsumer(IMediator mediator, ILogger<AlertRaisedConsumer> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<AlertRaisedV1> context)
    {
        var alertEvent = context.Message;

        _logger.LogInformation(
            "Consuming AlertRaisedV1: AlertId={AlertId}, Title={Title}, Severity={Severity}",
            alertEvent.AlertId, alertEvent.Title, alertEvent.Severity);

        // Create notifications for the alert
        var command = new ProcessAlertNotificationCommand
        {
            AlertId = alertEvent.AlertId,
            AlertTitle = alertEvent.Title,
            AlertSeverity = alertEvent.Severity
        };

        await _mediator.Send(command);

        _logger.LogInformation(
            "Notifications created for alert {AlertId}",
            alertEvent.AlertId);
    }
}