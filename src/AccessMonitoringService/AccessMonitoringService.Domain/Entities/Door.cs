using AccessMonitoringService.Domain.Enums;

namespace AccessMonitoringService.Domain.Entities;

/// <summary>
/// Physical door with access control system.
/// Aggregate root for door-related entities.
/// </summary>
public class Door
{
    /// <summary>
    /// Unique identifier for this door
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Unique door identifier/code (e.g., "WARD_A_ROOM_101")
    /// </summary>
    public string DoorCode { get; private set; } = string.Empty;

    /// <summary>
    /// Human-readable name for this door
    /// </summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// Physical location/zone of this door
    /// </summary>
    public string Location { get; private set; } = string.Empty;

    /// <summary>
    /// Department responsible for this door
    /// </summary>
    public string? Department { get; private set; }

    /// <summary>
    /// Current operational status of the door
    /// </summary>
    public int Status { get; private set; } // DoorStatus enum value

    /// <summary>
    /// UTC timestamp of last access event
    /// </summary>
    public DateTime? LastAccessedAtUtc { get; private set; }

    /// <summary>
    /// UTC timestamp when door last reported healthy
    /// </summary>
    public DateTime? LastHealthCheckAtUtc { get; private set; }

    /// <summary>
    /// Is door currently in maintenance mode
    /// </summary>
    public bool IsInMaintenance { get; private set; }

    /// <summary>
    /// Access control system identifier
    /// </summary>
    public string? ControllerCode { get; private set; }

    /// <summary>
    /// Notes or configuration details
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Soft delete flag
    /// </summary>
    public bool IsDeleted { get; private set; }

    /// <summary>
    /// Timestamp of creation
    /// </summary>
    public DateTime CreatedAtUtc { get; private set; }

    /// <summary>
    /// Timestamp of last update
    /// </summary>
    public DateTime UpdatedAtUtc { get; private set; }

    /// <summary>
    /// Optimistic concurrency control token
    /// </summary>
    public int Version { get; private set; }

#pragma warning disable CS8618
    private Door()
    {
        // EF Core constructor
    }
#pragma warning restore CS8618

    /// <summary>
    /// Factory method to create a new door
    /// </summary>
    public static Door Create(
        string doorCode,
        string name,
        string location,
        string? department = null,
        string? controllerCode = null,
        string? notes = null)
    {
        if (string.IsNullOrWhiteSpace(doorCode))
        {
            throw new ArgumentException("Door code is required", nameof(doorCode));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Door name is required", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(location))
        {
            throw new ArgumentException("Door location is required", nameof(location));
        }

        return new Door
        {
            Id = Guid.NewGuid(),
            DoorCode = doorCode,
            Name = name,
            Location = location,
            Department = department,
            Status = (int)DoorStatus.Locked,
            LastAccessedAtUtc = null,
            LastHealthCheckAtUtc = DateTime.UtcNow,
            IsInMaintenance = false,
            ControllerCode = controllerCode,
            Notes = notes,
            IsDeleted = false,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
            Version = 1
        };
    }

    /// <summary>
    /// Update door status based on event
    /// </summary>
    public void UpdateStatus(int newStatus, string? notes = null)
    {
        Status = newStatus;
        LastAccessedAtUtc = DateTime.UtcNow;
        if (!string.IsNullOrEmpty(notes))
        {
            Notes = notes;
        }
        UpdatedAtUtc = DateTime.UtcNow;
        Version++;
    }

    /// <summary>
    /// Set door to maintenance mode
    /// </summary>
    public void SetMaintenance(bool inMaintenance)
    {
        IsInMaintenance = inMaintenance;
        if (inMaintenance)
        {
            Status = (int)DoorStatus.Maintenance;
        }
        UpdatedAtUtc = DateTime.UtcNow;
        Version++;
    }

    /// <summary>
    /// Record successful health check
    /// </summary>
    public void RecordHealthCheck()
    {
        LastHealthCheckAtUtc = DateTime.UtcNow;
        if (Status == (int)DoorStatus.Offline)
        {
            Status = (int)DoorStatus.Locked; // Assume locked when recovered from offline
        }
        UpdatedAtUtc = DateTime.UtcNow;
        Version++;
    }

    /// <summary>
    /// Mark door as offline due to controller failure
    /// </summary>
    public void MarkOffline()
    {
        Status = (int)DoorStatus.Offline;
        UpdatedAtUtc = DateTime.UtcNow;
        Version++;
    }

    /// <summary>
    /// Soft delete this door
    /// </summary>
    public void Delete()
    {
        IsDeleted = true;
        UpdatedAtUtc = DateTime.UtcNow;
        Version++;
    }
}
