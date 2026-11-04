using MediatR;
using EnvironmentService.Application.DTOs;
using EnvironmentService.Application.Interfaces;
using EnvironmentService.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EnvironmentService.Application.UseCases;

/// <summary>
/// Command handler for registering a new temperature sensor.
/// </summary>
public sealed class RegisterSensorHandler : IRequestHandler<RegisterSensorCommand, SensorResponseDto>
{
    private readonly ITemperatureSensorRepository _repository;
    private readonly ILogger<RegisterSensorHandler> _logger;

    public RegisterSensorHandler(ITemperatureSensorRepository repository, ILogger<RegisterSensorHandler> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<SensorResponseDto> Handle(RegisterSensorCommand request, CancellationToken cancellationToken)
    {
        // Check if sensor code already exists
        var existing = await _repository.GetBySensorCodeAsync(request.SensorCode, cancellationToken);
        if (existing != null)
            throw new InvalidOperationException($"Sensor with code '{request.SensorCode}' already exists.");

        var sensor = TemperatureSensor.Register(
            sensorCode: request.SensorCode,
            sensorName: request.SensorName,
            location: request.Location,
            minimumThreshold: request.MinimumThreshold,
            maximumThreshold: request.MaximumThreshold,
            linkedDeviceId: request.LinkedDeviceId,
            linkedAssetId: request.LinkedAssetId);

        await _repository.AddAsync(sensor, cancellationToken);

        _logger.LogInformation(
            "Temperature sensor registered: SensorId={SensorId}, SensorCode={SensorCode}, Location={Location}",
            sensor.Id, sensor.SensorCode, sensor.Location);

        return MapToDto(sensor);
    }

    private static SensorResponseDto MapToDto(TemperatureSensor sensor)
    {
        return new SensorResponseDto
        {
            SensorId = sensor.Id,
            SensorCode = sensor.SensorCode,
            SensorName = sensor.SensorName,
            Location = sensor.Location,
            LinkedDeviceId = sensor.LinkedDeviceId,
            LinkedAssetId = sensor.LinkedAssetId,
            MinimumThreshold = sensor.MinimumThreshold,
            MaximumThreshold = sensor.MaximumThreshold,
            CurrentTemperature = sensor.CurrentTemperature,
            LastReadingAtUtc = sensor.LastReadingAtUtc,
            Status = sensor.Status,
            RegisteredAtUtc = sensor.RegisteredAtUtc,
            UpdatedAtUtc = sensor.UpdatedAtUtc
        };
    }
}

/// <summary>
/// Command to register a new temperature sensor.
/// </summary>
public sealed class RegisterSensorCommand : IRequest<SensorResponseDto>
{
    public string SensorCode { get; set; } = null!;
    public string SensorName { get; set; } = null!;
    public string Location { get; set; } = null!;
    public decimal MinimumThreshold { get; set; }
    public decimal MaximumThreshold { get; set; }
    public Guid? LinkedDeviceId { get; set; }
    public Guid? LinkedAssetId { get; set; }
}