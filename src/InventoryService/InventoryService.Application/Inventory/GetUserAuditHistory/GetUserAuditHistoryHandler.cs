using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using InventoryService.Application.Common.Helpers;
using InventoryService.Application.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryService.Application.Inventory.GetUserAuditHistory;

/// <summary>
/// Handler for retrieving audit history for a specific user within a date range.
/// Used for generating user activity reports and compliance audits.
/// </summary>
public sealed class GetUserAuditHistoryHandler : IRequestHandler<GetUserAuditHistoryQuery, UserAuditHistoryResult>
{
    private readonly IInventoryMovementRepository _movementRepository;
    private readonly ILogger<GetUserAuditHistoryHandler> _logger;

    public GetUserAuditHistoryHandler(
        IInventoryMovementRepository movementRepository,
        ILogger<GetUserAuditHistoryHandler> logger)
    {
        _movementRepository = movementRepository;
        _logger = logger;
    }

    public async Task<UserAuditHistoryResult> Handle(
        GetUserAuditHistoryQuery request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Retrieving audit history for user {UserId} from {StartDate} to {EndDate}",
            request.UserId, request.StartDate, request.EndDate);

        // Validate date range
        if (request.EndDate < request.StartDate)
        {
            _logger.LogWarning("Invalid date range: EndDate is before StartDate");
            return new UserAuditHistoryResult
            {
                UserId = request.UserId,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                AuditEntries = new List<UserAuditEntry>(),
                TotalEntries = 0
            };
        }

        // Retrieve audit trail for the user
        var auditTrail = await _movementRepository.GetHistoryByUserIdAsync(
            request.UserId,
            request.StartDate,
            request.EndDate,
            cancellationToken);

        // Convert to user audit entries with display names
        var entries = new List<UserAuditEntry>();
        foreach (var movement in auditTrail)
        {
            entries.Add(new UserAuditEntry
            {
                InventoryId = Guid.Empty, // This would need to be added to AssetHistoryDto or retrieved separately
                MovementType = movement.MovementType,
                MovementTypeName = MovementTypeHelper.GetDisplayName(movement.MovementType),
                FromDepartment = movement.FromDepartment,
                ToDepartment = movement.ToDepartment,
                FromLocation = movement.FromLocation,
                ToLocation = movement.ToLocation,
                OccurredAt = movement.OccurredAt,
                CreatedAt = movement.CreatedAt,
                Notes = movement.Notes
            });
        }

        var result = new UserAuditHistoryResult
        {
            UserId = request.UserId,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            AuditEntries = entries.OrderBy(e => e.CreatedAt).ToList(),
            TotalEntries = entries.Count
        };

        _logger.LogInformation(
            "Retrieved {EntryCount} audit entries for user {UserId}",
            result.TotalEntries, request.UserId);

        return result;
    }
}
