using EnvironmentService.Application.Interfaces; 
using EnvironmentService.Domain;
using EnvironmentService.Infrastructure.Persistence;
using EnvironmentService.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace EnvironmentService.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for excursion history.
/// </summary>
public sealed class ExcursionRepository : IExcursionRepository
{
    private readonly EnvironmentDbContext _context;

    public ExcursionRepository(EnvironmentDbContext context)
    {
        _context = context;
    }

    public async Task<List<ExcursionEntity>> GetByZoneAndDateRangeAsync(
        string zoneId,
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken)
    {
        var entities = await _context.ExcursionHistory
            .Where(x => x.ZoneId == zoneId && 
                        x.OccurredAt >= from && 
                        x.OccurredAt <= to)
            .OrderBy(x => x.OccurredAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return entities.Select(MapToDomain).ToList();
    }

    private static ExcursionEntity MapToDomain(ExcursionHistoryEntity entity)
    {
        return new ExcursionEntity
        {
            Id = entity.Id,
            ZoneId = entity.ZoneId,
            Temperature = entity.Temperature,
            MinThreshold = entity.MinThreshold,
            MaxThreshold = entity.MaxThreshold,
            OccurredAt = entity.OccurredAt,
            DurationSeconds = entity.DurationSeconds,
            StartDate = DateTime.MinValue,
            EndDate = DateTime.MaxValue,
            Name = $"Excursion {entity.Id}",
            Description = $"Temperature excursion in zone {entity.ZoneId}"
        };
    }
}
