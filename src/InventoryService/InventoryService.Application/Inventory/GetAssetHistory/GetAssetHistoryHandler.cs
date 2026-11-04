using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using InventoryService.Application.Common.Helpers;
using InventoryService.Application.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryService.Application.Inventory.GetAssetHistory;

/// <summary>
/// Handler for retrieving the complete audit trail/history for an inventory asset.
/// Retrieves all movements and detailed audit information for the specified asset.
/// </summary>
public sealed class GetAssetHistoryHandler : IRequestHandler<GetAssetHistoryQuery, AssetHistoryResult>
{
    private readonly IInventoryMovementRepository _movementRepository;
    private readonly IInventoryRepository _repository;
    private readonly ILogger<GetAssetHistoryHandler> _logger;

    public GetAssetHistoryHandler(
        IInventoryMovementRepository movementRepository,
        IInventoryRepository repository,
        ILogger<GetAssetHistoryHandler> logger)
    {
        _movementRepository = movementRepository;
        _repository = repository;
        _logger = logger;
    }

    public async Task<AssetHistoryResult> Handle(GetAssetHistoryQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Retrieving asset history for inventory {InventoryId}", request.InventoryId);

        // Verify inventory exists
        var item = await _repository.GetByIdAsync(request.InventoryId, cancellationToken);
        if (item is null)
        {
            _logger.LogWarning("Inventory item {InventoryId} not found", request.InventoryId);
            return new AssetHistoryResult
            {
                InventoryId = request.InventoryId,
                Movements = new List<AssetHistoryEntry>(),
                TotalMovements = 0
            };
        }

        // Retrieve complete audit trail with all details
        var auditTrail = await _movementRepository.GetAssetHistoryAsync(request.InventoryId, cancellationToken);

        // Convert to result entries with display names
        var entries = auditTrail.Select(m => new AssetHistoryEntry
        {
            MovementType = m.MovementType,
            MovementTypeName = MovementTypeHelper.GetDisplayName(m.MovementType),
            FromDepartment = m.FromDepartment,
            ToDepartment = m.ToDepartment,
            FromLocation = m.FromLocation,
            ToLocation = m.ToLocation,
            OccurredAt = m.OccurredAt,
            UserId = m.UserId,
            CreatedAt = m.CreatedAt,
            ModifiedBy = m.ModifiedBy,
            ModifiedAt = m.ModifiedAt,
            Notes = m.Notes
        }).ToList();

        var result = new AssetHistoryResult
        {
            InventoryId = request.InventoryId,
            Movements = entries,
            TotalMovements = entries.Count,
            FirstRecordedDate = entries.FirstOrDefault()?.CreatedAt,
            LastModifiedDate = entries.OrderByDescending(e => e.ModifiedAt ?? e.CreatedAt).FirstOrDefault()?.ModifiedAt ?? entries.LastOrDefault()?.CreatedAt
        };

        _logger.LogInformation("Retrieved {MovementCount} movements for inventory {InventoryId}", 
            result.TotalMovements, request.InventoryId);

        return result;
    }
}
