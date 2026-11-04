# Inventory Service - Audit Trail Implementation

## Overview

The Inventory Service includes a comprehensive audit trail implementation that tracks all movements and changes to inventory items. This document describes the audit trail architecture, data structure, and usage.

## Components

### Domain Models

#### MovementType Enum
Located in `Domain/Enums/MovementType.cs`, defines all possible movement types:
- **DepartmentAssigned** (0) - Asset assigned to a department (initial intake)
- **DepartmentTransferred** (1) - Asset transferred between departments
- **LocationTransferred** (2) - Asset transferred between locations
- **Received** (3) - Asset received from external source
- **Returned** (4) - Asset returned from user/department
- **Damaged** (5) - Asset marked as damaged
- **Lost** (6) - Asset marked as lost
- **Disposed** (7) - Asset disposed/decommissioned
- **Repaired** (8) - Asset repaired and returned to service
- **StatusChanged** (9) - Asset status changed
- **Updated** (10) - Asset information was updated
- **Audited** (11) - Audit record of asset existence/verification

### Database Schema

#### InventoryMovementEntity
Represents audit trail records stored in the `inventory_movements` table.

**Columns:**
- `id` (UUID) - Primary key
- `inventory_id` (UUID) - Foreign key to inventory item
- `movement_type` (INT) - Type of movement
- `from_department` (VARCHAR 100) - Source department
- `to_department` (VARCHAR 100) - Destination department
- `from_location` (VARCHAR 200) - Source location
- `to_location` (VARCHAR 200) - Destination location
- `occurred_at` (TIMESTAMP) - When movement occurred (business time)
- `user_id` (VARCHAR 100) - User who recorded the movement (audit trail)
- `created_at` (TIMESTAMP) - System record creation timestamp
- `modified_by` (VARCHAR 100) - User who last modified the record
- `modified_at` (TIMESTAMP) - When record was last modified
- `notes` (VARCHAR 1000) - Additional notes/comments

**Indexes:**
- `PK_inventory_movements` (id) - Primary key
- `ix_inventory_movements_inventory_id` (inventory_id) - Fast lookups by asset
- `ix_inventory_movements_inventory_occurred` (inventory_id, occurred_at) - Range queries
- `ix_inventory_movements_user_id` (user_id) - Audit tracking queries
- `ix_inventory_movements_created_at` (created_at) - Temporal queries

#### InventoryItemEntity
Enhanced with additional constraints and indexes.

**New Indexes:**
- `ux_inventory_asset_tag_serial_number` - Composite unique index on AssetTag + SerialNumber
- `ix_inventory_status` - Performance index for status filtering
- `ix_inventory_department` - Performance index for department queries
- `ix_inventory_location` - Performance index for location queries
- `ix_inventory_department_status` - Composite index for department + status
- `ix_inventory_device_type_status` - Composite index for device type + status

### Application Layer

#### IInventoryMovementRepository
Interface in `Application/Interfaces/IInventoryMovementRepository.cs`

**Methods:**
- `AddAsync()` - Records a new movement with audit trail information
- `GetByInventoryIdAsync()` - Retrieves movements for an asset
- `GetAssetHistoryAsync()` - Retrieves complete audit trail with all details
- `GetHistoryByUserIdAsync()` - Retrieves audit entries for a specific user
- `GetMovementCountAsync()` - Gets movement count for an asset

#### Queries

**GetAssetHistoryQuery**
- Purpose: Retrieve complete audit trail for an inventory item
- Returns: `AssetHistoryResult` with detailed movement history
- Handler: `GetAssetHistoryHandler`

**GetUserAuditHistoryQuery**
- Purpose: Retrieve all activities performed by a user within a date range
- Returns: `UserAuditHistoryResult` with user's audit entries
- Handler: `GetUserAuditHistoryHandler`

### DTOs and Results

#### AssetHistoryResult
Contains complete audit trail for an asset:
- `InventoryId` - The asset ID
- `Movements` - List of movement entries
- `TotalMovements` - Count of movements
- `FirstRecordedDate` - When audit trail started
- `LastModifiedDate` - When last movement occurred

#### AssetHistoryEntry
Represents a single audit trail entry:
- `MovementType` - Type of movement (enum value)
- `MovementTypeName` - Display name of movement type
- `FromDepartment` / `ToDepartment` - Department transition
- `FromLocation` / `ToLocation` - Location transition
- `OccurredAt` - When movement occurred
- `UserId` - User who recorded it
- `CreatedAt` - System timestamp
- `ModifiedBy` - User who last modified
- `ModifiedAt` - Last modification timestamp
- `Notes` - Additional context

### Helper Classes

#### MovementTypeHelper
Located in `Application/Common/Helpers/MovementTypeHelper.cs`

**Static Methods:**
- `GetDisplayName(int)` - Convert enum value to display name
- `TryParse(string, out MovementType)` - Parse string to enum
- `GetAllMovementTypes()` - Get dictionary of all types and names

## Usage Examples

### Recording a Movement

```csharp
await _movementRepository.AddAsync(
    inventoryId: assetId,
    movementType: (int)MovementType.DepartmentTransferred,
    fromDepartment: "IT",
    toDepartment: "Finance",
    fromLocation: "Building A",
    toLocation: "Building B",
    occurredAt: DateTime.UtcNow,
    userId: currentUserId,
    notes: "Asset transferred per maintenance request"
);
```

### Retrieving Asset History

```csharp
var query = new GetAssetHistoryQuery { InventoryId = assetId };
var result = await _mediator.Send(query, cancellationToken);

foreach (var entry in result.Movements)
{
    Console.WriteLine($"{entry.OccurredAt:yyyy-MM-dd HH:mm}: {entry.MovementTypeName}");
    Console.WriteLine($"  By User: {entry.UserId}");
    Console.WriteLine($"  From: {entry.FromDepartment} ({entry.FromLocation})");
    Console.WriteLine($"  To: {entry.ToDepartment} ({entry.ToLocation})");
    if (!string.IsNullOrEmpty(entry.Notes))
        Console.WriteLine($"  Notes: {entry.Notes}");
}
```

### Retrieving User Audit History

```csharp
var query = new GetUserAuditHistoryQuery
{
    UserId = userId,
    StartDate = DateTime.UtcNow.AddDays(-30),
    EndDate = DateTime.UtcNow
};
var result = await _mediator.Send(query, cancellationToken);

Console.WriteLine($"User {result.UserId} performed {result.TotalEntries} actions");
```

## Database Migration

Migration `20260830120000_AddAuditTrailToInventoryMovements` adds:
- New audit columns to `inventory_movements` table
- Composite unique index on `AssetTag + SerialNumber`
- Performance indexes on both tables
- Proper column defaults and constraints

## Compliance and Audit Features

1. **User Tracking** - All movements are linked to the user who recorded them
2. **Audit Timestamps** - System timestamps (CreatedAt) track when records were created
3. **Modification History** - ModifiedBy and ModifiedAt track updates to records
4. **Comprehensive History** - Complete trail of all movements and status changes
5. **Temporal Queries** - Index support for date-range based audit reports
6. **Soft Deletes** - Inventory items can be soft-deleted while maintaining history
7. **Notes Field** - Context and justification for movements can be recorded

## Performance Considerations

1. **Indexes** - Strategic indexes on commonly queried columns
2. **AsNoTracking()** - Query filter used for read-only operations
3. **Pagination** - Recommended for large audit trails
4. **Archival** - Old records can be archived to separate tables if needed
5. **Batch Operations** - Consider batching for bulk movement recordings

## Security Notes

1. **User ID Validation** - Validate user IDs before recording movements
2. **Immutability** - Audit records should not be deleted (soft-delete recommended)
3. **Access Control** - Restrict who can view audit trails
4. **Encryption** - Consider encrypting sensitive movement details at rest
5. **Compliance** - Review audit trails regularly for compliance requirements

## Future Enhancements

1. **Soft Deletes** - Implement soft-delete for audit records if needed
2. **Pagination** - Add pagination to large audit trail queries
3. **Filtering** - Add advanced filtering by movement type, date range, etc.
4. **Encryption** - Encrypt sensitive notes field
5. **Archival** - Archive old audit records to separate tables
6. **Notifications** - Alert on specific movement types
7. **Analytics** - Generate audit reports and analytics
