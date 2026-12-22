namespace AccessMonitoringService.Domain.Events;

/// <summary>
/// Domain event published when a security incident is detected at a door access point.
/// Will be converted to SecurityIncidentDetectedV1 integration event for RabbitMQ.
/// 
/// Types of incidents:
/// - UnauthorizedAccess: Invalid card/access code
/// - ForcedOpen: Door forced open
/// - DoorHeldOpen: Door held open for abnormal duration
/// - EmergencyUnlock: Emergency unlock triggered
/// </summary>
public sealed class SecurityIncidentEvent : DomainEvent
{
    /// <summary>
    /// ID of the door where the security incident occurred.
    /// </summary>
    public Guid DoorId { get; }

    /// <summary>
    /// Door code/identifier for operational reference.
    /// </summary>
    public string DoorCode { get; }

    /// <summary>
    /// Physical location of the door.
    /// </summary>
    public string Location { get; }

    /// <summary>
    /// Type of security incident.
    /// </summary>
    public string IncidentType { get; }

    /// <summary>
    /// Masked card number (if applicable). Last 4 digits visible, rest masked.
    /// </summary>
    public string? CardNumberMasked { get; }

    /// <summary>
    /// User reference or badge ID (if available).
    /// </summary>
    public string? UserReference { get; }

    /// <summary>
    /// Department ID associated with the access attempt (if available).
    /// </summary>
    public Guid? DepartmentId { get; }

    /// <summary>
    /// When the security incident was detected.
    /// </summary>
    public DateTimeOffset DetectedAtUtc { get; }

    public SecurityIncidentEvent(
        Guid doorId,
        string doorCode,
        string location,
        string incidentType,
        string? cardNumberMasked = null,
        string? userReference = null,
        Guid? departmentId = null,
        DateTimeOffset? detectedAtUtc = null)
    {
        DoorId = doorId;
        DoorCode = doorCode;
        Location = location;
        IncidentType = incidentType;
        CardNumberMasked = cardNumberMasked;
        UserReference = userReference;
        DepartmentId = departmentId;
        DetectedAtUtc = detectedAtUtc ?? DateTimeOffset.UtcNow;
    }
}
