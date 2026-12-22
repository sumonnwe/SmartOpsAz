using AlertService.Application.Interfaces;
using AlertService.Domain.Entities;
using MassTransit;
using Microsoft.Extensions.Logging;
using SmartOpsAz.IntegrationEvents.Events;

namespace AlertService.Infrastructure.Messaging.Consumers;

/// <summary>
/// Event consumer that creates alerts from security incident events.
/// Security incidents from the Access Monitoring Service include:
/// - Unauthorized access attempts
/// - Forced door opens
/// - Emergency unlocks
/// 
/// These are treated as critical alerts that require immediate attention.
/// Implements idempotency: only creates one alert per source event ID.
/// </summary>
public sealed class SecurityIncidentConsumer : IConsumer<SecurityIncidentDetectedV1>
{
    private readonly IAlertRepository _alertRepository;
    private readonly IEventPublisher _eventPublisher;
    private readonly ILogger<SecurityIncidentConsumer> _logger;

    public SecurityIncidentConsumer(
        IAlertRepository alertRepository,
        IEventPublisher eventPublisher,
        ILogger<SecurityIncidentConsumer> logger)
    {
        _alertRepository = alertRepository;
        _eventPublisher = eventPublisher;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<SecurityIncidentDetectedV1> context)
    {
        var securityEvent = context.Message;

        _logger.LogWarning(
            "Consuming SecurityIncidentDetectedV1: DoorId={DoorId}, DoorCode={DoorCode}, IncidentType={IncidentType}, Location={Location}",
            securityEvent.DoorId, securityEvent.DoorCode, securityEvent.IncidentType, securityEvent.Location);

        // Idempotency: check if alert already exists for this source event
        var existing = await _alertRepository.GetBySourceEventIdAsync(securityEvent.EventId);
        if (existing != null)
        {
            _logger.LogInformation(
                "Alert already exists for SecurityIncidentDetectedV1 event {EventId}, skipping duplicate",
                securityEvent.EventId);
            return;
        }

        // Create alert from security incident
        var alert = Alert.FromSecurityIncident(
            doorId: securityEvent.DoorId,
            doorCode: securityEvent.DoorCode,
            location: securityEvent.Location,
            incidentType: securityEvent.IncidentType,
            cardNumberMasked: securityEvent.CardNumberMasked,
            userReference: securityEvent.UserReference,
            departmentId: securityEvent.DepartmentId,
            severity: securityEvent.Severity,
            sourceEventId: securityEvent.EventId.ToString());

        await _alertRepository.AddAsync(alert);

        // Publish domain events (AlertCreated)
        foreach (var @event in alert.Events)
        {
            await _eventPublisher.PublishAsync(@event);
        }

        alert.ClearEvents();

        _logger.LogWarning(
            "Alert created from security incident: AlertId={AlertId}, DoorCode={DoorCode}, IncidentType={IncidentType}, Location={Location}",
            alert.Id, securityEvent.DoorCode, securityEvent.IncidentType, securityEvent.Location);
    }
}
