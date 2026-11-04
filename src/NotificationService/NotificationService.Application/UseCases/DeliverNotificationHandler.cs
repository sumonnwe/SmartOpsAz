using MediatR;
using NotificationService.Application.Interfaces;
using NotificationService.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace NotificationService.Application.UseCases;

/// <summary>
/// Command handler for delivering a notification through its channel.
/// Attempts delivery and handles retries.
/// </summary>
public sealed class DeliverNotificationHandler : IRequestHandler<DeliverNotificationCommand>
{
    private readonly INotificationRepository _repository;
    private readonly IEmailSender _emailSender;
    private readonly ITeamsSender _teamsSender;
    private readonly IEventPublisher _eventPublisher;
    private readonly ILogger<DeliverNotificationHandler> _logger;

    public DeliverNotificationHandler(
        INotificationRepository repository,
        IEmailSender emailSender,
        ITeamsSender teamsSender,
        IEventPublisher eventPublisher,
        ILogger<DeliverNotificationHandler> logger)
    {
        _repository = repository;
        _emailSender = emailSender;
        _teamsSender = teamsSender;
        _eventPublisher = eventPublisher;
        _logger = logger;
    }

    public async Task Handle(DeliverNotificationCommand request, CancellationToken cancellationToken)
    {
        var notification = await _repository.GetByIdAsync(request.NotificationId, cancellationToken)
            ?? throw new InvalidOperationException($"Notification with ID {request.NotificationId} not found.");

        try
        {
            var success = await DeliverAsync(notification, cancellationToken);

            if (success)
            {
                notification.MarkAsSent();
                await _repository.UpdateAsync(notification, cancellationToken);

                // Publish domain events
                foreach (var @event in notification.Events)
                {
                    await _eventPublisher.PublishAsync(@event, cancellationToken);
                }

                notification.ClearEvents();

                _logger.LogInformation(
                    "Notification delivered: NotificationId={NotificationId}, Channel={Channel}",
                    notification.Id, notification.Channel);
            }
            else
            {
                notification.MarkAsFailed("Delivery failed");
                await _repository.UpdateAsync(notification, cancellationToken);

                _logger.LogWarning(
                    "Notification delivery failed: NotificationId={NotificationId}, Channel={Channel}, RetryCount={RetryCount}",
                    notification.Id, notification.Channel, notification.RetryCount);
            }
        }
        catch (Exception ex)
        {
            notification.MarkAsFailed($"Error: {ex.Message}");
            await _repository.UpdateAsync(notification, cancellationToken);

            _logger.LogError(
                ex,
                "Error delivering notification: NotificationId={NotificationId}, Channel={Channel}",
                notification.Id, notification.Channel);
        }
    }

    private async Task<bool> DeliverAsync(dynamic notification, CancellationToken cancellationToken)
    {
        return notification.Channel switch
        {
            NotificationChannel.Email => await _emailSender.SendAsync(
                notification.Recipient,
                notification.Subject,
                notification.Body,
                cancellationToken),

            NotificationChannel.Teams => await _teamsSender.SendAsync(
                notification.Recipient,
                notification.Subject,
                notification.Body,
                notification.AlertSeverity,
                cancellationToken),

            NotificationChannel.Log => SimulateLogDelivery(notification),

            _ => throw new InvalidOperationException($"Unknown channel: {notification.Channel}")
        };
    }

    private bool SimulateLogDelivery(dynamic notification)
    {
        var severityLabel = notification.AlertSeverity switch
        {
            0 => "INFO",
            1 => "WARNING",
            2 => "CRITICAL",
            _ => "UNKNOWN"
        };

        // Cast dynamic arguments to object to avoid CS1973
        _logger.LogInformation(
            "NOTIFICATION [{Severity}] - Subject: {Subject} | Body: {Body}",
            (object)severityLabel,
            (object)notification.Subject,
            (object)notification.Body);

        return true;
    }
}

/// <summary>
/// Command to deliver a notification.
/// </summary>
public sealed class DeliverNotificationCommand : IRequest
{
    public Guid NotificationId { get; set; }
}