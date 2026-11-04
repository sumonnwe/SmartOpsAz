using AlertService.Domain.Entities;

namespace AlertService.Application.Interfaces;

public interface IAlertRuleRepository
{
    Task<AlertRule?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<List<AlertRule>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<List<AlertRule>> GetByEventTypeAsync(string eventType, CancellationToken cancellationToken = default);
    Task<AlertRule> AddAsync(AlertRule rule, CancellationToken cancellationToken = default);
    Task UpdateAsync(AlertRule rule, CancellationToken cancellationToken = default);
    Task DeleteAsync(string id, CancellationToken cancellationToken = default);
}