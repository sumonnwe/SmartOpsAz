using Microsoft.EntityFrameworkCore;
using EnvironmentService.Application.Interfaces;
using EnvironmentService.Domain.Entities;
using EnvironmentService.Domain.Enums;
using EnvironmentService.Infrastructure.Persistence;
using EnvironmentService.Infrastructure.Persistence.Entities;

namespace EnvironmentService.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for temperature sensors.
/// </summary>
public sealed class TemperatureSensorRepository : ITemperatureSensorRepository
{
    private readonly EnvironmentDbContext _context;

    public TemperatureSensorRepository(EnvironmentDbContext context)
    {
        _context = context;
    }

    public async Task<TemperatureSensor?> GetByIdAsync(Guid sensorId, CancellationToken cancellationToken = default)
    {
        var entity = await _context.TemperatureSensors
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == sensorId, cancellationToken);

        return entity == null ? null : MapToDomain(entity);
    }

    public async Task<List<TemperatureSensor>> GetActiveSensorsAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _context.TemperatureSensors
            .Where(x => x.Status == (int)SensorStatus.Active && !x.IsDeleted)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return entities.Select(MapToDomain).ToList();
    }

    // Example: Get sensor by ID (active only)
    public async Task<TemperatureSensorEntity?> GetActiveSensorByIdAsync(Guid id)
    {
        return await _context.TemperatureSensors
            .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted);
    }

    // Example: Get readings with sensor (allows access to deleted sensor data)
    public async Task<IEnumerable<TemperatureReadingEntity>> GetReadingsBySensorIdAsync(Guid sensorId)
    {
        return await _context.TemperatureReadings
            .Where(r => r.SensorId == sensorId)
            .Include(r => r.Sensor)
            .ToListAsync();
    }

    public async Task<TemperatureSensor?> GetBySensorCodeAsync(string sensorCode, CancellationToken cancellationToken = default)
    {
        var entity = await _context.TemperatureSensors
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.SensorCode == sensorCode, cancellationToken);

        return entity == null ? null : MapToDomain(entity);
    }

    public async Task AddAsync(TemperatureSensor sensor, CancellationToken cancellationToken = default)
    {
        var entity = MapToEntity(sensor);
        _context.TemperatureSensors.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(TemperatureSensor sensor, CancellationToken cancellationToken = default)
    {
        var entity = await _context.TemperatureSensors
            .FirstOrDefaultAsync(x => x.Id == sensor.Id, cancellationToken)
            ?? throw new InvalidOperationException($"Sensor with ID {sensor.Id} not found.");

        // Map domain entity to persistent entity
        entity.SensorName = sensor.SensorName;
        entity.Location = sensor.Location;
        entity.MinimumThreshold = sensor.MinimumThreshold;
        entity.MaximumThreshold = sensor.MaximumThreshold;
        entity.CurrentTemperature = sensor.CurrentTemperature;
        entity.LastReadingAtUtc = sensor.LastReadingAtUtc;
        entity.Status = (int)sensor.Status;
        entity.UpdatedAtUtc = sensor.UpdatedAtUtc;
        entity.IsDeleted = sensor.IsDeleted;

        _context.TemperatureSensors.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<(decimal Temperature, DateTimeOffset ReadingAtUtc)>> GetReadingsAsync(
        Guid sensorId,
        DateTimeOffset from,
        DateTimeOffset to,
        CancellationToken cancellationToken = default)
    {
        return await _context.TemperatureReadings
            .Where(x => x.SensorId == sensorId && x.ReadingAtUtc >= from && x.ReadingAtUtc <= to)
            .OrderBy(x => x.ReadingAtUtc)
            .Select(x => new ValueTuple<decimal, DateTimeOffset>(x.Temperature, x.ReadingAtUtc))
            //.AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    private static TemperatureSensor MapToDomain(TemperatureSensorEntity entity)
    {
        return TemperatureSensor.Register(
            sensorCode: entity.SensorCode,
            sensorName: entity.SensorName,
            location: entity.Location,
            minimumThreshold: entity.MinimumThreshold,
            maximumThreshold: entity.MaximumThreshold,
            linkedDeviceId: entity.LinkedDeviceId,
            linkedAssetId: entity.LinkedAssetId,
            now: entity.RegisteredAtUtc);
    }

    private static TemperatureSensorEntity MapToEntity(TemperatureSensor sensor)
    {
        return new TemperatureSensorEntity
        {
            Id = sensor.Id,
            SensorCode = sensor.SensorCode,
            SensorName = sensor.SensorName,
            Location = sensor.Location,
            LinkedDeviceId = sensor.LinkedDeviceId,
            LinkedAssetId = sensor.LinkedAssetId,
            MinimumThreshold = sensor.MinimumThreshold,
            MaximumThreshold = sensor.MaximumThreshold,
            CurrentTemperature = sensor.CurrentTemperature,
            LastReadingAtUtc = sensor.LastReadingAtUtc,
            Status = (int)sensor.Status,
            RegisteredAtUtc = sensor.RegisteredAtUtc,
            UpdatedAtUtc = sensor.UpdatedAtUtc,
            IsDeleted = sensor.IsDeleted
        };
    }
}