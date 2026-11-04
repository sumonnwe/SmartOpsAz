using MediatR;
using EnvironmentService.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace EnvironmentService.Application.UseCases;

/// <summary>
/// Command handler for updating sensor thresholds.
/// </summary>
public sealed class UpdateSensorThresholdsHandler : IRequestHandler<UpdateSensorThresholdsCommand>
{
    private readonly ITemperatureSensorRepository _repository;
    private readonly ILogger<UpdateSensorThresholdsHandler> _logger;

    public UpdateSensorThresholdsHandler(
        ITemperatureSensorRepository repository,
        ILogger<UpdateSensorThresholdsHandler> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task Handle(UpdateSensorThresholdsCommand request, CancellationToken cancellationToken)
    {
        var sensor = await _repository.GetByIdAsync(request.SensorId, cancellationToken)
            ?? throw new InvalidOperationException($"Sensor with ID {request.SensorId} not found.");

        sensor.UpdateThresholds(request.MinimumThreshold, request.MaximumThreshold);

        await _repository.UpdateAsync(sensor, cancellationToken);

        _logger.LogInformation(
            "Temperature thresholds updated: SensorId={SensorId}, Min={Min}, Max={Max}",
            sensor.Id, request.MinimumThreshold, request.MaximumThreshold);
    }
}

/// <summary>
/// Command to update sensor thresholds.
/// </summary>
public sealed class UpdateSensorThresholdsCommand : IRequest
{
    public Guid SensorId { get; set; }
    public decimal MinimumThreshold { get; set; }
    public decimal MaximumThreshold { get; set; }
}