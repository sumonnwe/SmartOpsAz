using AlertService.Application.Interfaces;
using AlertService.Domain.Entities;
using MassTransit;
using Microsoft.Extensions.Logging;
using SmartOpsAz.IntegrationEvents.Events;

namespace AlertService.Infrastructure.Messaging.Consumers;

public class DeviceOfflineConsumer : IConsumer<DeviceOfflineV1>
{
    private readonly IAlertRepository _alertRepository;
    private readonly IEventPublisher _eventPublisher;
    private readonly ILogger<DeviceOfflineConsumer> _logger;

    public DeviceOfflineConsumer(
        IAlertRepository alertRepository,
        IEventPublisher eventPublisher,
        ILogger<DeviceOfflineConsumer> logger)
    {
        _alertRepository = alertRepository;
        _eventPublisher = eventPublisher;
        _logger = logger;
    } 

    public async Task Consume(ConsumeContext<DeviceOfflineV1> context)
    {
        var deviceOfflineEvent = context.Message;

        _logger.LogInformation(
            "Consuming DeviceOfflineV1: DeviceId={DeviceId}, DeviceCode={DeviceCode}",
            deviceOfflineEvent.DeviceId, deviceOfflineEvent.DeviceCode);

        // Idempotency: check if alert already exists for this source event
        var existing = await _alertRepository.GetBySourceEventIdAsync(deviceOfflineEvent.EventId);
        if (existing != null)
        {
            _logger.LogInformation(
                "Alert already exists for DeviceOfflineV1 event {EventId}, skipping duplicate",
                deviceOfflineEvent.EventId);
            return;
        }

        // Create alert from device offline event
        var alert = Alert.FromDeviceOffline(
            deviceId: deviceOfflineEvent.DeviceId,
            deviceCode: deviceOfflineEvent.DeviceCode,
            sourceEventId: deviceOfflineEvent.EventId.ToString());

        await _alertRepository.AddAsync(alert);

        // Publish domain events (AlertCreated)
        foreach (var @event in alert.Events)
        {
            await _eventPublisher.PublishAsync(@event);
        }

        alert.ClearEvents();

        _logger.LogInformation(
            "Alert created from device offline event: AlertId={AlertId}, DeviceCode={DeviceCode}",
            alert.Id, deviceOfflineEvent.DeviceCode);
    }
}