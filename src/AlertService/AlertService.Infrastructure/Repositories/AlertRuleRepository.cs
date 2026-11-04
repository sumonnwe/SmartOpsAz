using System.Text.Json;
using AlertService.Application.Interfaces;
using AlertService.Domain.Entities;
using AlertService.Infrastructure.Persistence;
using AlertService.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AlertService.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for AlertRule persistence using Entity Framework Core.
/// </summary>
public sealed class AlertRuleRepository : IAlertRuleRepository
{
    private readonly AlertDbContext _context;
    private readonly ILogger<AlertRuleRepository> _logger;

    public AlertRuleRepository(AlertDbContext context, ILogger<AlertRuleRepository> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Retrieves an alert rule by its unique identifier.
    /// </summary>
    public async Task<AlertRule?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            _logger.LogWarning("GetByIdAsync called with null or empty id");
            return null;
        }

        var entity = await _context.AlertRules
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? null : MapToDomain(entity);
    }

    /// <summary>
    /// Retrieves all alert rules.
    /// </summary>
    public async Task<List<AlertRule>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _context.AlertRules
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

        return entities.Select(MapToDomain).ToList();
    }

    /// <summary>
    /// Retrieves all alert rules for a specific event type.
    /// </summary>
    public async Task<List<AlertRule>> GetByEventTypeAsync(string eventType, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(eventType))
        {
            _logger.LogWarning("GetByEventTypeAsync called with null or empty eventType");
            return new List<AlertRule>();
        }

        var entities = await _context.AlertRules
            .AsNoTracking()
            .Where(x => x.EventType == eventType && x.IsEnabled)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

        return entities.Select(MapToDomain).ToList();
    }

    /// <summary>
    /// Adds a new alert rule to the repository.
    /// </summary>
    public async Task<AlertRule> AddAsync(AlertRule rule, CancellationToken cancellationToken = default)
    {
        if (rule == null)
        {
            throw new ArgumentNullException(nameof(rule));
        }

        var entity = MapToEntity(rule);
        _context.AlertRules.Add(entity);

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Alert rule {RuleId} added successfully", rule.Id);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Failed to add alert rule {RuleId}", rule.Id);
            throw;
        }

        return rule;
    }

    /// <summary>
    /// Updates an existing alert rule.
    /// </summary>
    public async Task UpdateAsync(AlertRule rule, CancellationToken cancellationToken = default)
    {
        if (rule == null)
        {
            throw new ArgumentNullException(nameof(rule));
        }

        var entity = await _context.AlertRules
            .FirstOrDefaultAsync(x => x.Id == rule.Id, cancellationToken);

        if (entity == null)
        {
            _logger.LogWarning("Alert rule {RuleId} not found for update", rule.Id);
            throw new InvalidOperationException($"Alert rule with id {rule.Id} not found.");
        }

        entity.Name = rule.Name;
        entity.Description = rule.Description;
        entity.EventType = rule.EventType;
        entity.Condition = rule.Condition;
        entity.Severity = rule.Severity;
        entity.IsEnabled = rule.IsEnabled;
        entity.NotificationChannelsJson = JsonSerializer.Serialize(rule.NotificationChannels);
        entity.UpdatedAt = DateTime.UtcNow;

        _context.AlertRules.Update(entity);

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Alert rule {RuleId} updated successfully", rule.Id);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Failed to update alert rule {RuleId}", rule.Id);
            throw;
        }
    }

    /// <summary>
    /// Deletes an alert rule from the repository.
    /// </summary>
    public async Task DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentNullException(nameof(id));
        }

        var entity = await _context.AlertRules
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (entity == null)
        {
            _logger.LogWarning("Alert rule {RuleId} not found for deletion", id);
            throw new InvalidOperationException($"Alert rule with id {id} not found.");
        }

        _context.AlertRules.Remove(entity);

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Alert rule {RuleId} deleted successfully", id);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Failed to delete alert rule {RuleId}", id);
            throw;
        }
    }

    /// <summary>
    /// Maps an AlertRuleEntity to an AlertRule domain entity.
    /// </summary>
    private static AlertRule MapToDomain(AlertRuleEntity entity)
    {
        var notificationChannels = new List<string>();

        if (!string.IsNullOrWhiteSpace(entity.NotificationChannelsJson))
        {
            try
            {
                notificationChannels = JsonSerializer.Deserialize<List<string>>(entity.NotificationChannelsJson)
                    ?? new List<string>();
            }
            catch (JsonException ex)
            {
                // Log but don't throw - return empty list if deserialization fails
                throw new InvalidOperationException(
                    $"Failed to deserialize notification channels for rule {entity.Id}", ex);
            }
        }

        return new AlertRule
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            EventType = entity.EventType,
            Condition = entity.Condition,
            Severity = entity.Severity,
            IsEnabled = entity.IsEnabled,
            NotificationChannels = notificationChannels,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };
    }

    /// <summary>
    /// Maps an AlertRule domain entity to an AlertRuleEntity for persistence.
    /// </summary>
    private static AlertRuleEntity MapToEntity(AlertRule rule)
    {
        return new AlertRuleEntity
        {
            Id = rule.Id,
            Name = rule.Name,
            Description = rule.Description,
            EventType = rule.EventType,
            Condition = rule.Condition,
            Severity = rule.Severity,
            IsEnabled = rule.IsEnabled,
            NotificationChannelsJson = JsonSerializer.Serialize(rule.NotificationChannels),
            CreatedAt = rule.CreatedAt,
            UpdatedAt = rule.UpdatedAt
        };
    }
}
