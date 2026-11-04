using AccessMonitoringService.Domain.Entities;

namespace AccessMonitoringService.Application.Interfaces;

public interface IDoorAccessLogRepository
{
    Task<DoorAccessLog?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<DoorAccessLog>> SearchAsync(
        string? doorId = null,
        int? accessType = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);
    Task<IEnumerable<DoorAccessLog>> GetTodayAccessLogsAsync(CancellationToken cancellationToken = default);
    Task AddAsync(DoorAccessLog log, CancellationToken cancellationToken = default);
    Task UpdateAsync(DoorAccessLog log, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
