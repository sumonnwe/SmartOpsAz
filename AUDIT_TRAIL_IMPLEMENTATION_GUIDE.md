# Inventory Service Audit Trail - Implementation Guide

## Getting Started

### 1. Apply the Database Migration

First, apply the EF Core migration to add the audit trail tables and indexes:

```bash
# Navigate to the Infrastructure project
cd src/InventoryService/InventoryService.Infrastructure

# Apply migrations
dotnet ef database update

# Or using Package Manager Console in Visual Studio
Update-Database -Context InventoryDbContext
```

The migration `20260830120000_AddAuditTrailToInventoryMovements` will:
- Add 5 new columns to `inventory_movements` table
- Create 2 new indexes on audit columns
- Add composite unique index on `AssetTag + SerialNumber` in `inventory_items`
- Create 5 new performance indexes on `inventory_items`

### 2. Verify Database Schema

After migration, verify the schema:

```sql
-- Check new columns in inventory_movements
SELECT column_name, data_type, is_nullable
FROM information_schema.columns
WHERE table_name = 'inventory_movements'
ORDER BY ordinal_position;

-- Check all indexes
SELECT indexname, indexdef
FROM pg_indexes
WHERE tablename IN ('inventory_movements', 'inventory_items')
ORDER BY indexname;
```

### 3. Update API Controllers

Update your API controllers to use the new query methods:

```csharp
[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly IMediator _mediator;

    public InventoryController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get complete audit trail for an inventory item
    /// </summary>
    [HttpGet("{id}/history")]
    public async Task<ActionResult<AssetHistoryResult>> GetAssetHistory(
        Guid id,
        CancellationToken cancellationToken)
    {
        var query = new GetAssetHistoryQuery { InventoryId = id };
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Get audit history for a specific user
    /// </summary>
    [HttpGet("audit/user/{userId}")]
    public async Task<ActionResult<UserAuditHistoryResult>> GetUserAuditHistory(
        string userId,
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate,
        CancellationToken cancellationToken)
    {
        var query = new GetUserAuditHistoryQuery
        {
            UserId = userId,
            StartDate = startDate,
            EndDate = endDate
        };
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }
}
```

### 4. Inject Current User ID

Modify your command handlers to capture the current user:

```csharp
public sealed class TransferLocationHandler : IRequestHandler<TransferLocationCommand, bool>
{
    private readonly IInventoryRepository _repository;
    private readonly IInventoryMovementRepository _movementRepository;
    private readonly ICurrentUserService _currentUserService;

    public async Task<bool> Handle(TransferLocationCommand request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (item is null) return false;

        item.TransferLocation(request.Location);
        await _repository.UpdateAsync(item, cancellationToken);

        // Extract and persist domain events
        foreach (var evt in item.Events)
        {
            if (evt is InventoryMovedEvent movementEvent)
            {
                // Get current user ID
                var userId = _currentUserService.GetCurrentUserId();

                await _movementRepository.AddAsync(
                    movementEvent.InventoryId,
                    (int)movementEvent.MovementType,
                    movementEvent.FromDepartment,
                    movementEvent.ToDepartment,
                    movementEvent.FromLocation,
                    movementEvent.ToLocation,
                    movementEvent.OccurredAt,
                    userId: userId,
                    notes: $"Transferred by {_currentUserService.GetCurrentUserName()}",
                    cancellationToken: cancellationToken);
            }
        }

        item.ClearEvents();
        return true;
    }
}
```

### 5. Create Current User Service

```csharp
// In Application/Interfaces/ICurrentUserService.cs
public interface ICurrentUserService
{
    string GetCurrentUserId();
    string GetCurrentUserName();
}

// In Infrastructure/Services/CurrentUserService.cs
public sealed class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string GetCurrentUserId()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        return user?.FindFirst(ClaimTypes.NameIdentifier)?.Value 
            ?? "system";
    }

    public string GetCurrentUserName()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        return user?.FindFirst(ClaimTypes.Name)?.Value 
            ?? "Unknown";
    }
}

// In DependencyInjection.cs
services.AddScoped<ICurrentUserService, CurrentUserService>();
services.AddHttpContextAccessor();
```

### 6. Add Logging for Audit Events

```csharp
public sealed class InventoryMovementRepository : IInventoryMovementRepository
{
    private readonly InventoryDbContext _db;
    private readonly ILogger<InventoryMovementRepository> _logger;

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
        _logger.LogInformation(
            "Recording inventory movement: Asset={InventoryId}, Type={MovementType}, " +
            "From={FromDept}/{FromLoc}, To={ToDept}/{ToLoc}, User={UserId}",
            inventoryId, movementType, fromDepartment, fromLocation,
            toDepartment, toLocation, userId);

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

        _logger.LogInformation(
            "Inventory movement recorded successfully: Id={RecordId}",
            entity.Id);
    }
}
```

## Testing Strategy

### Unit Tests

```csharp
[TestClass]
public class InventoryMovementRepositoryTests
{
    [TestMethod]
    public async Task AddAsync_RecordsMovementWithUserAndNotes()
    {
        // Arrange
        var repository = new InventoryMovementRepository(dbContext);
        var inventoryId = Guid.NewGuid();
        var userId = "test-user-123";
        var notes = "Test notes";

        // Act
        await repository.AddAsync(
            inventoryId,
            (int)MovementType.DepartmentTransferred,
            "IT",
            "Finance",
            "Building A",
            "Building B",
            DateTime.UtcNow,
            userId,
            notes);

        // Assert
        var recorded = dbContext.InventoryMovements
            .FirstOrDefault(x => x.InventoryId == inventoryId);
        Assert.IsNotNull(recorded);
        Assert.AreEqual(userId, recorded.UserId);
        Assert.AreEqual(notes, recorded.Notes);
        Assert.IsNotNull(recorded.CreatedAt);
    }

    [TestMethod]
    public async Task GetAssetHistoryAsync_ReturnsMovementsInOrder()
    {
        // Arrange
        var repository = new InventoryMovementRepository(dbContext);
        var inventoryId = Guid.NewGuid();

        // Create movements in reverse order
        await repository.AddAsync(inventoryId, 1, "IT", "Finance", null, null,
            DateTime.UtcNow.AddDays(-1), userId: "user1");
        await repository.AddAsync(inventoryId, 0, null, "IT", null, null,
            DateTime.UtcNow.AddDays(-2), userId: "user2");

        // Act
        var history = await repository.GetAssetHistoryAsync(inventoryId, CancellationToken.None);

        // Assert
        Assert.AreEqual(2, history.Count);
        Assert.IsTrue(history[0].CreatedAt < history[1].CreatedAt);
    }
}

[TestClass]
public class GetAssetHistoryHandlerTests
{
    [TestMethod]
    public async Task Handle_ReturnsCompleteHistoryWithMetadata()
    {
        // Arrange
        var handler = new GetAssetHistoryHandler(
            movementRepository, inventoryRepository, logger);
        var query = new GetAssetHistoryQuery { InventoryId = assetId };

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(assetId, result.InventoryId);
        Assert.IsNotNull(result.Movements);
        Assert.IsTrue(result.TotalMovements > 0);
        Assert.IsNotNull(result.FirstRecordedDate);
    }
}
```

### Integration Tests

```csharp
[TestClass]
public class AuditTrailIntegrationTests : IAsyncLifetime
{
    private DbContextOptions<InventoryDbContext> _dbOptions;
    private InventoryDbContext _dbContext;

    public async Task InitializeAsync()
    {
        // Create in-memory database
        var options = new DbContextOptionsBuilder<InventoryDbContext>()
            .UseInMemoryDatabase("audit-trail-test")
            .Options;

        _dbContext = new InventoryDbContext(options);
        await _dbContext.Database.EnsureCreatedAsync();
    }

    [TestMethod]
    public async Task FullAuditTrailFlow()
    {
        // Arrange
        var repository = new InventoryMovementRepository(_dbContext);
        var assetId = Guid.NewGuid();
        var userId = "test-user";

        // Act - Record multiple movements
        await repository.AddAsync(assetId, 0, null, "IT", null, null,
            DateTime.UtcNow, userId, "Initial assignment");
        await repository.AddAsync(assetId, 1, "IT", "Finance", null, null,
            DateTime.UtcNow.AddDays(1), userId, "Department transfer");

        // Retrieve history
        var history = await repository.GetAssetHistoryAsync(assetId, CancellationToken.None);

        // Assert
        Assert.AreEqual(2, history.Count);
        Assert.AreEqual(userId, history[0].UserId);
        Assert.AreEqual(userId, history[1].UserId);
        Assert.IsNotNull(history[0].CreatedAt);
        Assert.IsNotNull(history[1].CreatedAt);
    }

    public async Task DisposeAsync()
    {
        await _dbContext.Database.EnsureDeletedAsync();
        _dbContext.Dispose();
    }
}
```

## Performance Tuning

### Enable Query Logging

```csharp
// In Startup/Program.cs for development
services.AddDbContext<InventoryDbContext>(options =>
{
    options.UseNpgsql(connectionString);

    if (env.IsDevelopment())
    {
        options.LogTo(Console.WriteLine, LogLevel.Information)
               .EnableSensitiveDataLogging();
    }
});
```

### Monitor Index Usage

```sql
-- Check index usage statistics
SELECT schemaname, tablename, indexname, idx_scan, idx_tup_read, idx_tup_fetch
FROM pg_stat_user_indexes
WHERE tablename IN ('inventory_movements', 'inventory_items')
ORDER BY idx_scan DESC;

-- Check for unused indexes
SELECT schemaname, tablename, indexname, idx_scan
FROM pg_stat_user_indexes
WHERE idx_scan = 0
ORDER BY pg_relation_size(indexrelid) DESC;
```

### Query Plan Analysis

```sql
-- Analyze query performance
EXPLAIN ANALYZE
SELECT * FROM inventory_movements
WHERE inventory_id = '...'
ORDER BY occurred_at;

EXPLAIN ANALYZE
SELECT * FROM inventory_movements
WHERE user_id = '...'
  AND created_at BETWEEN '...' AND '...'
ORDER BY created_at;
```

## Deployment Checklist

- [ ] Run and verify migration in staging environment
- [ ] Verify database schema matches expected structure
- [ ] Test audit trail recording in staging
- [ ] Test audit history retrieval in staging
- [ ] Update API documentation with new endpoints
- [ ] Configure logging for audit events
- [ ] Set up monitoring/alerts for audit table growth
- [ ] Create database backup before production migration
- [ ] Apply migration to production
- [ ] Test production queries after migration
- [ ] Monitor performance metrics
- [ ] Document audit trail access procedures

## Maintenance Tasks

### Weekly
- Monitor audit table size growth
- Check index fragmentation
- Review error logs for audit operations

### Monthly
- Analyze query performance
- Review audit trail usage patterns
- Check for soft-deleted items impact on history

### Quarterly
- Archive old audit records if applicable
- Review compliance requirements
- Update documentation as needed

### Annually
- Full audit trail integrity check
- Database statistics update
- Disaster recovery testing

## Troubleshooting

### Issue: Migration fails

```bash
# Check migration status
dotnet ef migrations list -p src/InventoryService/InventoryService.Infrastructure

# If needed, remove failed migration
dotnet ef migrations remove -p src/InventoryService/InventoryService.Infrastructure

# Reapply migration
dotnet ef database update
```

### Issue: Slow audit queries

```sql
-- Rebuild fragmented indexes
REINDEX TABLE inventory_movements;

-- Update statistics
ANALYZE inventory_movements;
ANALYZE inventory_items;

-- Check execution plan
EXPLAIN (ANALYZE, BUFFERS) SELECT * FROM inventory_movements WHERE inventory_id = '...';
```

### Issue: High disk usage

```sql
-- Check table and index sizes
SELECT
    tablename,
    pg_size_pretty(pg_total_relation_size(schemaname||'.'||tablename)) AS size
FROM pg_tables
WHERE schemaname = 'public'
ORDER BY pg_total_relation_size(schemaname||'.'||tablename) DESC;
```

## Monitoring and Alerts

### Recommended Metrics

1. **Audit Table Growth** - Alert if growing > 100MB/day
2. **Query Performance** - Alert if audit queries > 1 second
3. **Index Fragmentation** - Alert if any index > 30% fragmented
4. **Disk Usage** - Alert if audit table > available space
5. **Failed Audit Records** - Alert on any save failures

### Example Prometheus Queries

```promql
# Audit records per minute
rate(inventory_movements_created_total[1m])

# Average audit query latency
histogram_quantile(0.95, rate(audit_query_duration_seconds_bucket[5m]))

# Failed audit record saves
rate(inventory_movement_save_errors_total[5m])
```

---

**Guide Version:** 1.0  
**Last Updated:** November 3, 2026  
**Next Steps:** Follow the "Getting Started" section to begin implementation
