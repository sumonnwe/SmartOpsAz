using MassTransit;
using NotificationService.Application.Interfaces;
using NotificationService.Domain.Events;
using SmartOpsAz.IntegrationEvents.Events;
using Microsoft.Extensions.Logging;

namespace NotificationService.Infrastructure.Messaging;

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
        if (@event is NotificationSentEvent notificationSent)
        {
            var integrationEvent = new NotificationSentV1
            {
                NotificationId = notificationSent.NotificationId,
                AlertId = notificationSent.AlertId,
                Channel = (int)notificationSent.Channel,
                SentAtUtc = notificationSent.SentAtUtc,
                OccurredAtUtc = notificationSent.OccurredAtUtc,
                CorrelationId = Guid.NewGuid(),
                Producer = "NotificationService"
            };

            await _publishEndpoint.Publish(integrationEvent, cancellationToken);

            _logger.LogInformation(
                "Notification sent event published: NotificationId={NotificationId}, AlertId={AlertId}, Channel={Channel}",
                notificationSent.NotificationId, notificationSent.AlertId, notificationSent.Channel);
        }
    }
}