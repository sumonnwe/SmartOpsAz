using MediatR;
using EnvironmentService.Application.DTOs;
using EnvironmentService.Application.Interfaces;

namespace EnvironmentService.Application.UseCases;

/// <summary>
/// Query handler to retrieve a sensor by ID.
/// </summary>
public sealed class GetSensorHandler : IRequestHandler<GetSensorQuery, SensorResponseDto>
{
    private readonly ITemperatureSensorRepository _repository;

    public GetSensorHandler(ITemperatureSensorRepository repository)
    {
        _repository = repository;
    }

    public async Task<SensorResponseDto> Handle(GetSensorQuery request, CancellationToken cancellationToken)
    {
        var sensor = await _repository.GetByIdAsync(request.SensorId, cancellationToken)
            ?? throw new InvalidOperationException($"Sensor with ID {request.SensorId} not found.");

        return MapToDto(sensor);
    }

    private static SensorResponseDto MapToDto(dynamic sensor)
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
/// Query to retrieve a sensor by ID.
/// </summary>
public sealed class GetSensorQuery : IRequest<SensorResponseDto>
{
    public Guid SensorId { get; set; }

    public GetSensorQuery(Guid sensorId)
    {
        SensorId = sensorId;
    }
}