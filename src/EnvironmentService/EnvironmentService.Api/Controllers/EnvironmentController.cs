using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EnvironmentService.Application.DTOs;
using EnvironmentService.Application.Interfaces;
using EnvironmentService.Application.UseCases;

namespace EnvironmentService.Api.Controllers;

/// <summary>
/// API controller for environment (temperature) monitoring operations.
/// </summary>
[ApiController]
[Route("api/environment")]
[Authorize]
public sealed class EnvironmentController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ITemperatureSensorRepository _sensorRepository;
    private readonly ILogger<EnvironmentController> _logger;

    public EnvironmentController(
        IMediator mediator,
        ITemperatureSensorRepository sensorRepository,
        ILogger<EnvironmentController> logger)
    {
        _mediator = mediator;
        _sensorRepository = sensorRepository;
        _logger = logger;
    }

    /// <summary>
    /// Register a new temperature sensor.
    /// </summary>
    [HttpPost("sensors")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SensorResponseDto>> RegisterSensor(
        [FromBody] RegisterSensorDto request,
        CancellationToken cancellationToken)
    {
        var command = new RegisterSensorCommand
        {
            SensorCode = request.SensorCode,
            SensorName = request.SensorName,
            Location = request.Location,
            MinimumThreshold = request.MinimumThreshold,
            MaximumThreshold = request.MaximumThreshold,
            LinkedDeviceId = request.LinkedDeviceId,
            LinkedAssetId = request.LinkedAssetId
        };

        var result = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetSensor), new { sensorId = result.SensorId }, result);
    }

    /// <summary>
    /// Get a sensor by ID.
    /// </summary>
    [HttpGet("sensors/{sensorId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SensorResponseDto>> GetSensor(
        Guid sensorId,
        CancellationToken cancellationToken)
    {
        var query = new GetSensorQuery(sensorId);
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Get all active sensors.
    /// </summary>
    [HttpGet("sensors")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<SensorResponseDto>>> GetActiveSensors(
        CancellationToken cancellationToken)
    {
        var sensors = await _sensorRepository.GetActiveSensorsAsync(cancellationToken);
        var dtos = sensors.Select(s => new SensorResponseDto
        {
            SensorId = s.Id,
            SensorCode = s.SensorCode,
            SensorName = s.SensorName,
            Location = s.Location,
            LinkedDeviceId = s.LinkedDeviceId,
            LinkedAssetId = s.LinkedAssetId,
            MinimumThreshold = s.MinimumThreshold,
            MaximumThreshold = s.MaximumThreshold,
            CurrentTemperature = s.CurrentTemperature,
            LastReadingAtUtc = s.LastReadingAtUtc,
            Status = s.Status,
            RegisteredAtUtc = s.RegisteredAtUtc,
            UpdatedAtUtc = s.UpdatedAtUtc
        }).ToList();

        return Ok(dtos);
    }

    /// <summary>
    /// Record a temperature reading for a sensor.
    /// </summary>
    [HttpPost("readings")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RecordReading(
        [FromBody] TemperatureReadingDto request,
        CancellationToken cancellationToken)
    {
        var command = new RecordTemperatureReadingCommand
        {
            SensorId = request.SensorId,
            Temperature = request.Temperature,
            ReadingAtUtc = request.ReadingAtUtc
        };

        await _mediator.Send(command, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Update temperature thresholds for a sensor.
    /// </summary>
    [HttpPut("sensors/{sensorId:guid}/thresholds")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateThresholds(
        Guid sensorId,
        [FromBody] ThresholdUpdateDto request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateSensorThresholdsCommand
        {
            SensorId = sensorId,
            MinimumThreshold = request.MinimumThreshold,
            MaximumThreshold = request.MaximumThreshold
        };

        await _mediator.Send(command, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Get temperature readings for a sensor within a time range.
    /// </summary>
    [HttpGet("sensors/{sensorId:guid}/readings")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<object>>> GetReadings(
        Guid sensorId,
        [FromQuery] DateTimeOffset from,
        [FromQuery] DateTimeOffset to,
        CancellationToken cancellationToken)
    {
        var readings = await _sensorRepository.GetReadingsAsync(sensorId, from, to, cancellationToken);
        var dtos = readings.Select(r => new { temperature = r.Temperature, readingAtUtc = r.ReadingAtUtc }).ToList<object>();
        return Ok(dtos);
    }
}