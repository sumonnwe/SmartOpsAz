using MassTransit;
using AlertService.Application.Interfaces;
using AlertService.Domain.Entities;
using Microsoft.Extensions.Logging;
using SmartOpsAz.IntegrationEvents.Events;

namespace AlertService.Infrastructure.Messaging.Consumers;

/// <summary>
/// Event consumer that creates alerts from TemperatureAlertRaisedV1 events.
/// Implements idempotency: only creates one alert per source event ID.
/// </summary>
public sealed class TemperatureAlertConsumer : IConsumer<TemperatureAlertRaisedV1>
{
    private readonly IAlertRepository _alertRepository;
    private readonly IEventPublisher _eventPublisher;
    private readonly ILogger<TemperatureAlertConsumer> _logger;

    public TemperatureAlertConsumer(
        IAlertRepository alertRepository,
        IEventPublisher eventPublisher,
        ILogger<TemperatureAlertConsumer> logger)
    {
        _alertRepository = alertRepository;
        _eventPublisher = eventPublisher;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<TemperatureAlertRaisedV1> context)
    {
        var temperatureEvent = context.Message;

        _logger.LogInformation(
            "Consuming TemperatureAlertRaisedV1: SensorId={SensorId}, Temp={Temperature}C",
            temperatureEvent.SensorId, temperatureEvent.Temperature);

        // Idempotency: check if alert already exists for this source event
        var existing = await _alertRepository.GetBySourceEventIdAsync(temperatureEvent.EventId);
        if (existing != null)
        {
            _logger.LogInformation(
                "Alert already exists for TemperatureAlertRaisedV1 event {EventId}, skipping duplicate",
                temperatureEvent.EventId);
            return;
        }

        // Create alert from temperature event
        var alert = Alert.FromTemperatureAlert(
            sensorId: temperatureEvent.SensorId,
            sensorCode: temperatureEvent.SensorCode,
            location: temperatureEvent.Location,
            temperature: temperatureEvent.Temperature,
            minThreshold: temperatureEvent.MinimumThreshold,
            maxThreshold: temperatureEvent.MaximumThreshold,
            sourceEventId: temperatureEvent.EventId.ToString());

        await _alertRepository.AddAsync(alert);

        // Publish domain events (AlertCreated)
        foreach (var @event in alert.Events)
        {
            await _eventPublisher.PublishAsync(@event);
        }

        alert.ClearEvents();

        _logger.LogInformation(
            "Alert created from temperature event: AlertId={AlertId}, SensorCode={SensorCode}, Severity={Severity}",
            alert.Id, temperatureEvent.SensorCode, alert.Severity);
    }
}