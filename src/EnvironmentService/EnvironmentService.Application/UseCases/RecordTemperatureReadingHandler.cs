using MediatR;
using EnvironmentService.Application.Interfaces;
using EnvironmentService.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EnvironmentService.Application.UseCases;

/// <summary>
/// Command handler for recording a temperature reading.
/// </summary>
public sealed class RecordTemperatureReadingHandler : IRequestHandler<RecordTemperatureReadingCommand>
{
    private readonly ITemperatureSensorRepository _repository;
    private readonly IEventPublisher _eventPublisher;
    private readonly ILogger<RecordTemperatureReadingHandler> _logger;

    public RecordTemperatureReadingHandler(
        ITemperatureSensorRepository repository,
        IEventPublisher eventPublisher,
        ILogger<RecordTemperatureReadingHandler> logger)
    {
        _repository = repository;
        _eventPublisher = eventPublisher;
        _logger = logger;
    }

    public async Task Handle(RecordTemperatureReadingCommand request, CancellationToken cancellationToken)
    {
        var sensor = await _repository.GetByIdAsync(request.SensorId, cancellationToken)
            ?? throw new InvalidOperationException($"Sensor with ID {request.SensorId} not found.");

        sensor.RecordReading(request.Temperature, request.ReadingAtUtc);

        await _repository.UpdateAsync(sensor, cancellationToken);

        // Publish any domain events (e.g., TemperatureAlertRaisedEvent)
        foreach (var @event in sensor.Events)
        {
            await _eventPublisher.PublishAsync(@event, cancellationToken);
        }

        sensor.ClearEvents();

        _logger.LogInformation(
            "Temperature reading recorded: SensorId={SensorId}, Temperature={Temperature}C, AlertPublished={AlertPublished}",
            sensor.Id, request.Temperature, sensor.Events.Count > 0);
    }
}

/// <summary>
/// Command to record a temperature reading.
/// </summary>
public sealed class RecordTemperatureReadingCommand : IRequest
{
    public Guid SensorId { get; set; }
    public decimal Temperature { get; set; }
    public DateTimeOffset ReadingAtUtc { get; set; }
}