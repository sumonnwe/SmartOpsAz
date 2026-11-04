using EnvironmentService.Domain.Entities;

namespace EnvironmentService.Application.Interfaces;

/// <summary>
/// Repository interface for temperature sensors.
/// </summary>
public interface ITemperatureSensorRepository
{
    /// <summary>
    /// Gets a sensor by ID.
    /// </summary>
    Task<TemperatureSensor?> GetByIdAsync(Guid sensorId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all active sensors.
    /// </summary>
    Task<List<TemperatureSensor>> GetActiveSensorsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a sensor by sensor code.
    /// </summary>
    Task<TemperatureSensor?> GetBySensorCodeAsync(string sensorCode, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new sensor.
    /// </summary>
    Task AddAsync(TemperatureSensor sensor, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing sensor.
    /// </summary>
    Task UpdateAsync(TemperatureSensor sensor, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets temperature readings for a sensor within a time range.
    /// </summary>
    Task<List<(decimal Temperature, DateTimeOffset ReadingAtUtc)>> GetReadingsAsync(
        Guid sensorId,
        DateTimeOffset from,
        DateTimeOffset to,
        CancellationToken cancellationToken = default);
}