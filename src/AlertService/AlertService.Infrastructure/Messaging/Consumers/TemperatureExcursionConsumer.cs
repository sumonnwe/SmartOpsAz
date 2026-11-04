using MassTransit;
using AlertService.Application.Interfaces;
using AlertService.Domain.Entities;
using Microsoft.Extensions.Logging;
using AlertService.Domain.Enums;

namespace AlertService.Infrastructure.Messaging.Consumers;

public record TemperatureExcursionEvent
{
    public string ZoneId { get; init; } = string.Empty;
    public decimal CurrentTemperature { get; init; }
    public decimal ThresholdMin { get; init; }
    public decimal ThresholdMax { get; init; }
    public DateTime OccurredAt { get; init; }
}

public class TemperatureExcursionConsumer : IConsumer<TemperatureExcursionEvent>
{
    private readonly IAlertRepository _alertRepository;
    private readonly ILogger<TemperatureExcursionConsumer> _logger;

    public TemperatureExcursionConsumer(
        IAlertRepository alertRepository,
        ILogger<TemperatureExcursionConsumer> logger)
    {
        _alertRepository = alertRepository;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<TemperatureExcursionEvent> context)
    {
        _logger.LogWarning(
            "Temperature excursion in zone {ZoneId}: {Temperature}°C (Expected: {Min}-{Max}°C)",
            context.Message.ZoneId,
            context.Message.CurrentTemperature,
            context.Message.ThresholdMin,
            context.Message.ThresholdMax);

        var severity = DetermineSeverity(context.Message.CurrentTemperature, context.Message.ThresholdMin, context.Message.ThresholdMax);

        // Use AlertSeverity enum as required by Alert class
        var alertSeverity = severity == "critical" ? AlertSeverity.Critical : AlertSeverity.Warning;

        // Use Alert static factory method instead of inaccessible constructor
        var alert = Alert.FromTemperatureAlert(
            sensorId: Guid.Empty, // Replace with actual sensorId if available
            sensorCode: context.Message.ZoneId,
            location: context.Message.ZoneId,
            temperature: context.Message.CurrentTemperature,
            minThreshold: context.Message.ThresholdMin,
            maxThreshold: context.Message.ThresholdMax,
            sourceEventId: context.Message.OccurredAt.ToString("O")
        );

        await _alertRepository.AddAsync(alert, context.CancellationToken);
    }

    private string DetermineSeverity(decimal current, decimal min, decimal max)
    {
        var deviation = current < min
            ? min - current
            : current - max;

        return deviation > 5 ? "critical" : "warning";
    }
}