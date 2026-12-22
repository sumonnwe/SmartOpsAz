namespace SmartOpsAz.IntegrationEvents.Events;

/// <summary>
/// Integration event published when a security incident is detected at a door access point.
/// Event Name: access.security-incident-detected.v1
/// Producers: AccessMonitoringService
/// Consumers: AlertService, DashboardService, NotificationService
/// 
/// Examples of security incidents:
/// - Unauthorized access attempt (invalid card/code)
/// - Forced door open
/// - Door held open for abnormal duration
/// - Emergency unlock triggered
/// </summary>
public sealed class SecurityIncidentDetectedV1 : IntegrationEventBase
{
    public SecurityIncidentDetectedV1()
    {
        EventType = "access.security-incident-detected.v1";
        Producer = "AccessMonitoringService";
    }

    /// <summary>
    /// ID of the door where the security incident occurred.
    /// </summary>
    public Guid DoorId { get; set; }

    /// <summary>
    /// Door code/identifier for operational reference.
    /// </summary>
    public string DoorCode { get; set; } = null!;

    /// <summary>
    /// Physical location of the door (e.g., "Main ICU Entrance", "Pharmacy Storage").
    /// </summary>
    public string Location { get; set; } = null!;

    /// <summary>
    /// Type of security incident:
    /// - UnauthorizedAccess: Invalid card/access code
    /// - ForcedOpen: Door forced open
    /// - DoorHeldOpen: Door held open for abnormal duration
    /// - EmergencyUnlock: Emergency unlock triggered
    /// </summary>
    public string IncidentType { get; set; } = null!;

    /// <summary>
    /// Masked card number (if applicable). Last 4 digits visible, rest masked.
    /// Example: "****7890"
    /// </summary>
    public string? CardNumberMasked { get; set; }

    /// <summary>
    /// User reference or badge ID (if available). May be "Unknown" for unauthorized access.
    /// </summary>
    public string? UserReference { get; set; }

    /// <summary>
    /// Department ID associated with the access attempt (if available).
    /// </summary>
    public Guid? DepartmentId { get; set; }

    /// <summary>
    /// Severity of the incident:
    /// - "Critical": Forced open, unauthorized access, emergency unlock
    /// - "Warning": Door held open
    /// </summary>
    public string Severity { get; set; } = "Critical";

    /// <summary>
    /// ISO 8601 timestamp when the incident occurred at the door.
    /// </summary>
    public DateTimeOffset IncidentOccurredAtUtc { get; set; }

    /// <summary>
    /// External event ID from the access control system (for idempotency).
    /// </summary>
    public string ExternalEventId { get; set; } = null!;
}
