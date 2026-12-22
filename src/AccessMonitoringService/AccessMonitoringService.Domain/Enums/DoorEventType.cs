namespace AccessMonitoringService.Domain.Enums;

/// <summary>
/// Types of door access events that can occur
/// </summary>
public enum DoorEventType
{
    /// <summary>
    /// Door was opened normally with valid access
    /// </summary>
    DoorOpened = 1,

    /// <summary>
    /// Door was closed normally
    /// </summary>
    DoorClosed = 2,

    /// <summary>
    /// Door was forced open (alarm triggered)
    /// </summary>
    ForcedOpen = 3,

    /// <summary>
    /// Door was held open too long
    /// </summary>
    DoorHeldOpen = 4,

    /// <summary>
    /// Access denied - invalid card or credentials
    /// </summary>
    AccessDenied = 5,

    /// <summary>
    /// Unauthorized access attempt detected
    /// </summary>
    UnauthorizedAccess = 6,

    /// <summary>
    /// Door lock malfunction detected
    /// </summary>
    LockMalfunction = 7,

    /// <summary>
    /// Door sensor malfunction detected
    /// </summary>
    SensorMalfunction = 8
}

/// <summary>
/// Current operational status of a door
/// </summary>
public enum DoorStatus
{
    /// <summary>
    /// Door is locked and secure
    /// </summary>
    Locked = 1,

    /// <summary>
    /// Door is unlocked but closed
    /// </summary>
    Unlocked = 2,

    /// <summary>
    /// Door is open
    /// </summary>
    Open = 3,

    /// <summary>
    /// Forced open or security alarm triggered
    /// </summary>
    ForcedOpen = 4,

    /// <summary>
    /// Door is in maintenance mode
    /// </summary>
    Maintenance = 5,

    /// <summary>
    /// Door sensor/controller offline
    /// </summary>
    Offline = 6
}

/// <summary>
/// Type of security incident detected
/// </summary>
public enum SecurityIncidentType
{
    /// <summary>
    /// Unauthorized access attempt
    /// </summary>
    UnauthorizedAccess = 1,

    /// <summary>
    /// Door was forcibly opened
    /// </summary>
    ForcedOpen = 2,

    /// <summary>
    /// Door held open beyond threshold
    /// </summary>
    DoorHeldOpen = 3,

    /// <summary>
    /// Multiple failed access attempts
    /// </summary>
    BruteForceAttempt = 4,

    /// <summary>
    /// Access card/credential revoked but used
    /// </summary>
    RevokedCredentialUsed = 5,

    /// <summary>
    /// Off-hours access attempt
    /// </summary>
    UnscheduledAccess = 6,

    /// <summary>
    /// Hardware malfunction or sensor failure
    /// </summary>
    HardwareMalfunction = 7
}

/// <summary>
/// Status of a security incident lifecycle
/// </summary>
public enum SecurityIncidentStatus
{
    /// <summary>
    /// Incident detected, awaiting response
    /// </summary>
    Open = 1,

    /// <summary>
    /// Incident acknowledged by security personnel
    /// </summary>
    Acknowledged = 2,

    /// <summary>
    /// Incident has been investigated and resolved
    /// </summary>
    Resolved = 3,

    /// <summary>
    /// Incident is being investigated
    /// </summary>
    InProgress = 4,

    /// <summary>
    /// Incident requires escalation
    /// </summary>
    Escalated = 5
}

/// <summary>
/// Severity level of a security incident
/// </summary>
public enum SecurityIncidentSeverity
{
    /// <summary>
    /// Low-priority incident
    /// </summary>
    Low = 1,

    /// <summary>
    /// Medium-priority incident requiring attention
    /// </summary>
    Medium = 2,

    /// <summary>
    /// High-priority critical security event
    /// </summary>
    High = 3,

    /// <summary>
    /// Critical security breach requiring immediate action
    /// </summary>
    Critical = 4
}
