using AccessMonitoringService.Domain.Events;
using AccessMonitoringService.Application.Interfaces;
using MassTransit;
using Microsoft.Extensions.Logging;
using SmartOpsAz.IntegrationEvents.Events;

namespace AccessMonitoringService.Infrastructure.Messaging;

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
        if (@event is SecurityIncidentEvent securityIncident)
        {
            var integrationEvent = new SecurityIncidentDetectedV1
            {
                DoorId = securityIncident.DoorId,
                DoorCode = securityIncident.DoorCode,
                Location = securityIncident.Location,
                IncidentType = securityIncident.IncidentType,
                CardNumberMasked = securityIncident.CardNumberMasked,
                UserReference = securityIncident.UserReference,
                DepartmentId = securityIncident.DepartmentId,
                Severity = securityIncident.IncidentType == "UnauthorizedAccess" || securityIncident.IncidentType == "ForcedOpen" || securityIncident.IncidentType == "EmergencyUnlock" ? "Critical" : "Warning",
                IncidentOccurredAtUtc = securityIncident.DetectedAtUtc,
                ExternalEventId = securityIncident.DoorId.ToString(),
                OccurredAtUtc = securityIncident.OccurredAtUtc,
                CorrelationId = Guid.NewGuid(),
                Producer = "AccessMonitoringService"
            };

            await _publishEndpoint.Publish(integrationEvent, cancellationToken);

            _logger.LogInformation(
                "Security incident published: DoorId={DoorId}, Type={IncidentType}, Location={Location}, EventId={EventId}",
                securityIncident.DoorId, securityIncident.IncidentType, securityIncident.Location, integrationEvent.EventId);
        }
    }
}
