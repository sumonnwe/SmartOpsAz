using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using InventoryService.Application.Interfaces;
using InventoryService.Infrastructure.Persistence;
using InventoryService.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventoryService.Infrastructure.Repositories;

/// <summary>
/// Repository for managing inventory movement history and audit trails.
/// Provides data access operations for inventory movements with comprehensive audit information.
/// </summary>
public sealed class InventoryMovementRepository : IInventoryMovementRepository
{
    private readonly InventoryDbContext _db;

    public InventoryMovementRepository(InventoryDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Adds a new movement record for an inventory item with full audit trail.
    /// </summary>
    public async Task AddAsync(
        Guid inventoryId,
        int movementType,
        string? fromDepartment,
        string? toDepartment,
        string? fromLocation,
        string? toLocation,
        DateTime occurredAt,
        string? userId = null,
        string? notes = null,
        CancellationToken cancellationToken = default)
    {
        var entity = new InventoryMovementEntity
        {
            Id = Guid.NewGuid(),
            InventoryId = inventoryId,
            MovementType = movementType,
            FromDepartment = fromDepartment,
            ToDepartment = toDepartment,
            FromLocation = fromLocation,
            ToLocation = toLocation,
            OccurredAt = occurredAt,
            UserId = userId,
            CreatedAt = DateTime.UtcNow,
            Notes = notes
        };

        _db.InventoryMovements.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Retrieves all movements for a specific inventory item, ordered by occurrence date.
    /// </summary>
    public async Task<List<(int MovementType, string? FromDepartment, string? ToDepartment, string? FromLocation, string? ToLocation, DateTime OccurredAt)>>
        GetByInventoryIdAsync(Guid inventoryId, CancellationToken cancellationToken)
    {
        return await _db.InventoryMovements
            .AsNoTracking()
            .Where(x => x.InventoryId == inventoryId)
            .OrderBy(x => x.OccurredAt)
            .Select(x => new ValueTuple<int, string?, string?, string?, string?, DateTime>(
                x.MovementType, x.FromDepartment, x.ToDepartment, x.FromLocation, x.ToLocation, x.OccurredAt))
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Retrieves the complete audit trail/history for a specific asset with all details.
    /// </summary>
    public async Task<List<AssetHistoryDto>> GetAssetHistoryAsync(Guid assetId, CancellationToken cancellationToken)
    {
        return await _db.InventoryMovements
            .AsNoTracking()
            .Where(x => x.InventoryId == assetId)
            .OrderBy(x => x.OccurredAt)
            .Select(x => new AssetHistoryDto
            {
                MovementType = x.MovementType,
                FromDepartment = x.FromDepartment,
                ToDepartment = x.ToDepartment,
                FromLocation = x.FromLocation,
                ToLocation = x.ToLocation,
                OccurredAt = x.OccurredAt,
                UserId = x.UserId,
                CreatedAt = x.CreatedAt,
                ModifiedBy = x.ModifiedBy,
                ModifiedAt = x.ModifiedAt,
                Notes = x.Notes
            })
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Retrieves audit trail entries for a specific user within a date range.
    /// Useful for tracking user activities and generating audit reports.
    /// </summary>
    public async Task<List<AssetHistoryDto>> GetHistoryByUserIdAsync(
        string userId,
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken)
    {
        return await _db.InventoryMovements
            .AsNoTracking()
            .Where(x => x.UserId == userId &&
                        x.CreatedAt >= startDate &&
                        x.CreatedAt <= endDate)
            .OrderBy(x => x.CreatedAt)
            .Select(x => new AssetHistoryDto
            {
                MovementType = x.MovementType,
                FromDepartment = x.FromDepartment,
                ToDepartment = x.ToDepartment,
                FromLocation = x.FromLocation,
                ToLocation = x.ToLocation,
                OccurredAt = x.OccurredAt,
                UserId = x.UserId,
                CreatedAt = x.CreatedAt,
                ModifiedBy = x.ModifiedBy,
                ModifiedAt = x.ModifiedAt,
                Notes = x.Notes
            })
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Counts the total number of movements for an inventory item.
    /// </summary>
    public async Task<int> GetMovementCountAsync(Guid inventoryId, CancellationToken cancellationToken)
    {
        return await _db.InventoryMovements
            .AsNoTracking()
            .Where(x => x.InventoryId == inventoryId)
            .CountAsync(cancellationToken);
    }
}
