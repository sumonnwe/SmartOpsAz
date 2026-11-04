using AlertService.Domain.Entities;

namespace AlertService.Application.Interfaces;

public interface IAlertRuleEngine
{
    Task<Alert?> EvaluateAndCreateAlertAsync(
        string eventType,
        string resourceId,
        Dictionary<string, object> eventData,
        CancellationToken cancellationToken = default);
}