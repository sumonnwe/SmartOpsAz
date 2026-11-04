using Microsoft.EntityFrameworkCore;
using AccessMonitoringService.Application.Interfaces;
using AccessMonitoringService.Domain.Entities;
using AccessMonitoringService.Infrastructure.Persistence;
using DoorAccessLogEntity = AccessMonitoringService.Infrastructure.Persistence.Entities.DoorAccessLogEntity;

namespace AccessMonitoringService.Infrastructure.Repositories;

public sealed class DoorAccessLogRepository : IDoorAccessLogRepository
{
    private readonly AccessMonitoringDbContext _context;

    public DoorAccessLogRepository(AccessMonitoringDbContext context)
    {
        _context = context;
    }

    public async Task<DoorAccessLog?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.DoorAccessLogs
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id && !d.IsDeleted, cancellationToken);

        return entity == null ? null : MapToDoorAccessLog(entity);
    }

    public async Task<IEnumerable<DoorAccessLog>> SearchAsync(
        string? doorId = null,
        int? accessType = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = _context.DoorAccessLogs
            .AsNoTracking()
            .Where(d => !d.IsDeleted);

        if (!string.IsNullOrWhiteSpace(doorId))
            query = query.Where(d => d.DoorId.Contains(doorId));

        if (accessType.HasValue)
            query = query.Where(d => d.AccessType == accessType);

        if (fromDate.HasValue)
            query = query.Where(d => d.AccessTime >= fromDate);

        if (toDate.HasValue)
            query = query.Where(d => d.AccessTime <= toDate);

        var offset = (page - 1) * pageSize;
        var entities = await query
            .OrderByDescending(d => d.AccessTime)
            .Skip(offset)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return entities.Select(MapToDoorAccessLog);
    }

    public async Task<IEnumerable<DoorAccessLog>> GetTodayAccessLogsAsync(CancellationToken cancellationToken = default)
    {
        var today = DateTime.UtcNow.Date;
        var tomorrow = today.AddDays(1);

        var entities = await _context.DoorAccessLogs
            .AsNoTracking()
            .Where(d => !d.IsDeleted && d.AccessTime >= today && d.AccessTime < tomorrow)
            .OrderByDescending(d => d.AccessTime)
            .ToListAsync(cancellationToken);

        return entities.Select(MapToDoorAccessLog);
    }

    public async Task AddAsync(DoorAccessLog log, CancellationToken cancellationToken = default)
    {
        var entity = MapToEntity(log);
        _context.DoorAccessLogs.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(DoorAccessLog log, CancellationToken cancellationToken = default)
    {
        var entity = MapToEntity(log);
        _context.DoorAccessLogs.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.DoorAccessLogs.FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
        if (entity != null)
        {
            entity.IsDeleted = true;
            entity.UpdatedAt = DateTime.UtcNow;
            _context.DoorAccessLogs.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    private static DoorAccessLog MapToDoorAccessLog(DoorAccessLogEntity entity)
    {
        return DoorAccessLog.Create(
            entity.DoorId,
            entity.DoorName,
            (Domain.Enums.DoorAccessType)entity.AccessType,
            entity.AccessTime,
            entity.CardId,
            entity.UserId,
            entity.PersonName,
            entity.Location,
            entity.Notes);
    }

    private static DoorAccessLogEntity MapToEntity(DoorAccessLog log)
    {
        return new DoorAccessLogEntity
        {
            Id = log.Id,
            DoorId = log.DoorId,
            DoorName = log.DoorName,
            CardId = log.CardId,
            UserId = log.UserId,
            PersonName = log.PersonName,
            AccessType = (int)log.AccessType,
            AccessTime = log.AccessTime,
            Location = log.Location,
            Notes = log.Notes,
            IsAlertGenerated = log.IsAlertGenerated,
            CreatedAt = log.CreatedAt,
            UpdatedAt = log.UpdatedAt,
            IsDeleted = log.IsDeleted
        };
    }
}
