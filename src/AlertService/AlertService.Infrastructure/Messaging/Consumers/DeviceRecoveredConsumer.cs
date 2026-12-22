using AlertService.Application.Interfaces;
using AlertService.Domain.Entities;
using MassTransit;
using Microsoft.Extensions.Logging;
using SmartOpsAz.IntegrationEvents.Events;

namespace AlertService.Infrastructure.Messaging.Consumers;

/// <summary>
/// Event consumer that processes device recovery events.
/// When a device comes back online, this consumer:
/// 1. Finds any active offline alerts for that device
/// 2. Updates their status to Resolved
/// 3. Publishes AlertResolved domain events
/// </summary>
public sealed class DeviceRecoveredConsumer : IConsumer<DeviceRecoveredV1>
{
    private readonly IAlertRepository _alertRepository;
    private readonly IEventPublisher _eventPublisher;
    private readonly ILogger<DeviceRecoveredConsumer> _logger;

    public DeviceRecoveredConsumer(
        IAlertRepository alertRepository,
        IEventPublisher eventPublisher,
        ILogger<DeviceRecoveredConsumer> logger)
    {
        _alertRepository = alertRepository;
        _eventPublisher = eventPublisher;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<DeviceRecoveredV1> context)
    {
        var deviceRecoveredEvent = context.Message;

        _logger.LogInformation(
            "Consuming DeviceRecoveredV1: DeviceId={DeviceId}, DeviceCode={DeviceCode}",
            deviceRecoveredEvent.DeviceId, deviceRecoveredEvent.DeviceCode);

        // Find active offline alerts for this device
        var activeAlerts = await _alertRepository.GetActiveAlertsBySourceAsync(
            sourceType: "Device",
            sourceId: deviceRecoveredEvent.DeviceId);

        if (activeAlerts == null || !activeAlerts.Any())
        {
            _logger.LogInformation(
                "No active alerts found for recovered device {DeviceCode}, nothing to resolve",
                deviceRecoveredEvent.DeviceCode);
            return;
        }

        foreach (var alert in activeAlerts)
        {
            // Only resolve offline-type alerts; other alert types may need different handling
            if (!alert.Title.Contains("offline", StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogDebug(
                    "Skipping non-offline alert {AlertId} for device recovery",
                    alert.Id);
                continue;
            }

            // Resolve the alert with device recovery reason
            alert.ResolveBySystem(resolutionNote: $"Device {deviceRecoveredEvent.DeviceCode} recovered and came back online at {deviceRecoveredEvent.RecoveredAtUtc:O}");

            // Update repository
            await _alertRepository.UpdateAsync(alert);

            // Publish domain events (AlertResolved)
            foreach (var @event in alert.Events)
            {
                await _eventPublisher.PublishAsync(@event);
            }

            alert.ClearEvents();

            _logger.LogInformation(
                "Resolved offline alert {AlertId} for recovered device {DeviceCode}",
                alert.Id, deviceRecoveredEvent.DeviceCode);
        }
    }
}
