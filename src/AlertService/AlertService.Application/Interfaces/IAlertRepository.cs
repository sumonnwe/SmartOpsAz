using AlertService.Domain.Entities;
using AlertService.Domain.Enums;

namespace AlertService.Application.Interfaces;

/// <summary>
/// Repository interface for alert persistence.
/// </summary>
public interface IAlertRepository
{
    /// <summary>
    /// Gets an alert by ID.
    /// </summary>
    Task<Alert?> GetByIdAsync(Guid alertId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all active alerts.
    /// </summary>
    Task<List<Alert>> GetActiveAlertsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all alerts with optional filtering.
    /// </summary>
    Task<List<Alert>> GetAlertsAsync(
        AlertStatus? status = null,
        AlertSeverity? severity = null,
        DateTimeOffset? from = null,
        DateTimeOffset? to = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all active alerts by source type and source ID.
    /// Used for resolving related alerts when source events are recovered.
    /// </summary>
    Task<List<Alert>?> GetActiveAlertsBySourceAsync(string sourceType, Guid sourceId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if an alert with the same source event ID already exists.
    /// Used for idempotency.
    /// </summary>
    Task<Alert?> GetBySourceEventIdAsync(Guid sourceEventId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new alert.
    /// </summary>
    Task AddAsync(Alert alert, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing alert.
    /// </summary>
    Task UpdateAsync(Alert alert, CancellationToken cancellationToken = default);
}