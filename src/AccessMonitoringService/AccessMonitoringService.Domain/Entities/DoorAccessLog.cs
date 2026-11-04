using AccessMonitoringService.Domain.Enums;
using AccessMonitoringService.Domain.Exceptions;

namespace AccessMonitoringService.Domain.Entities;

public sealed class DoorAccessLog
{
    public Guid Id { get; private set; }
    public string DoorId { get; private set; } = null!;
    public string DoorName { get; private set; } = null!;
    public string? CardId { get; private set; }
    public string? UserId { get; private set; }
    public string? PersonName { get; private set; }
    public DoorAccessType AccessType { get; private set; }
    public DateTime AccessTime { get; private set; }
    public string? Location { get; private set; }
    public string? Notes { get; private set; }
    public bool IsAlertGenerated { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public bool IsDeleted { get; private set; }

    private readonly List<object> _events = new();
    public IReadOnlyCollection<object> Events => _events.AsReadOnly();

    private DoorAccessLog() { }

    private DoorAccessLog(
        Guid id,
        string doorId,
        string doorName,
        DoorAccessType accessType,
        DateTime accessTime,
        string? cardId = null,
        string? userId = null,
        string? personName = null,
        string? location = null,
        string? notes = null)
    {
        Id = id;
        DoorId = doorId;
        DoorName = doorName;
        CardId = cardId;
        UserId = userId;
        PersonName = personName;
        AccessType = accessType;
        AccessTime = accessTime;
        Location = location;
        Notes = notes;
        IsAlertGenerated = false;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
        IsDeleted = false;
    }

    public static DoorAccessLog Create(
        string doorId,
        string doorName,
        DoorAccessType accessType,
        DateTime accessTime,
        string? cardId = null,
        string? userId = null,
        string? personName = null,
        string? location = null,
        string? notes = null)
    {
        if (string.IsNullOrWhiteSpace(doorId))
            throw new DomainException("DoorAccess.InvalidDoorId", "DoorId is required.");

        if (string.IsNullOrWhiteSpace(doorName))
            throw new DomainException("DoorAccess.InvalidDoorName", "DoorName is required.");

        return new DoorAccessLog(
            Guid.NewGuid(),
            doorId.Trim(),
            doorName.Trim(),
            accessType,
            accessTime,
            cardId?.Trim(),
            userId?.Trim(),
            personName?.Trim(),
            location?.Trim(),
            notes?.Trim());
    }

    // Reconstitute an existing database record without generating a new identity.
    public static DoorAccessLog Restore(
        Guid id, string doorId, string doorName, DoorAccessType accessType,
        DateTime accessTime, string? cardId, string? userId, string? personName,
        string? location, string? notes, bool isAlertGenerated,
        DateTime createdAt, DateTime updatedAt, bool isDeleted)
    {
        var log = new DoorAccessLog(
            id, doorId, doorName, accessType, accessTime,
            cardId, userId, personName, location, notes);
        log.IsAlertGenerated = isAlertGenerated;
        log.CreatedAt = createdAt;
        log.UpdatedAt = updatedAt;
        log.IsDeleted = isDeleted;
        return log;
    }

    public void MarkAlertGenerated()
    {
        IsAlertGenerated = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        UpdatedAt = DateTime.UtcNow;
    }
}
