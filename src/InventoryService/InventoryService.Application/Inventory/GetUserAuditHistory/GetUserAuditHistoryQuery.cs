using System;
using System.Collections.Generic;
using MediatR;

namespace InventoryService.Application.Inventory.GetUserAuditHistory;

/// <summary>
/// Query to retrieve all movements/activities recorded by a specific user within a date range.
/// Useful for generating user activity reports and audit compliance checks.
/// </summary>
public sealed class GetUserAuditHistoryQuery : IRequest<UserAuditHistoryResult>
{
    /// <summary>The user ID to filter audit records by.</summary>
    public string UserId { get; init; }

    /// <summary>Start of the date range for audit records (UTC).</summary>
    public DateTime StartDate { get; init; }

    /// <summary>End of the date range for audit records (UTC).</summary>
    public DateTime EndDate { get; init; }
}

/// <summary>
/// Result containing user audit history within a date range.
/// </summary>
public sealed class UserAuditHistoryResult
{
    /// <summary>The user ID that was queried.</summary>
    public string UserId { get; set; }

    /// <summary>The start date of the query range.</summary>
    public DateTime StartDate { get; set; }

    /// <summary>The end date of the query range.</summary>
    public DateTime EndDate { get; set; }

    /// <summary>All audit entries for this user within the date range.</summary>
    public List<UserAuditEntry> AuditEntries { get; set; } = new();

    /// <summary>Total count of audit entries found.</summary>
    public int TotalEntries { get; set; }
}

/// <summary>
/// Represents a single audit entry for a user's activity.
/// </summary>
public sealed class UserAuditEntry
{
    /// <summary>The inventory item ID affected by this activity.</summary>
    public Guid InventoryId { get; set; }

    /// <summary>The type of movement performed.</summary>
    public int MovementType { get; set; }

    /// <summary>Display name of the movement type.</summary>
    public string MovementTypeName { get; set; }

    /// <summary>Source department for the movement.</summary>
    public string? FromDepartment { get; set; }

    /// <summary>Destination department for the movement.</summary>
    public string? ToDepartment { get; set; }

    /// <summary>Source location for the movement.</summary>
    public string? FromLocation { get; set; }

    /// <summary>Destination location for the movement.</summary>
    public string? ToLocation { get; set; }

    /// <summary>When the movement occurred in business time.</summary>
    public DateTime OccurredAt { get; set; }

    /// <summary>When this record was created in the system.</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>Additional notes about this activity.</summary>
    public string? Notes { get; set; }
}
