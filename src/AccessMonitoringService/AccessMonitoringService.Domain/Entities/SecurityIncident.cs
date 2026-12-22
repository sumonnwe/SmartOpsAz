using AccessMonitoringService.Domain.Enums;

namespace AccessMonitoringService.Domain.Entities;

/// <summary>
/// Security incident detected from door access events.
/// Aggregate root for incident-related concerns.
/// </summary>
public class SecurityIncident
{
    /// <summary>
    /// Unique identifier for this incident
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Reference to the door where incident occurred
    /// </summary>
    public Guid DoorId { get; private set; }

    /// <summary>
    /// Type of security incident
    /// </summary>
    public int IncidentType { get; private set; } // SecurityIncidentType enum value

    /// <summary>
    /// Severity level of the incident
    /// </summary>
    public int Severity { get; private set; } // SecurityIncidentSeverity enum value

    /// <summary>
    /// Current status of this incident
    /// </summary>
    public int Status { get; private set; } // SecurityIncidentStatus enum value

    /// <summary>
    /// UTC timestamp when incident was detected/raised
    /// </summary>
    public DateTime RaisedAtUtc { get; private set; }

    /// <summary>
    /// UTC timestamp when incident was acknowledged by security
    /// </summary>
    public DateTime? AcknowledgedAtUtc { get; private set; }

    /// <summary>
    /// User who acknowledged this incident
    /// </summary>
    public string? AcknowledgedBy { get; private set; }

    /// <summary>
    /// UTC timestamp when incident was resolved
    /// </summary>
    public DateTime? ResolvedAtUtc { get; private set; }

    /// <summary>
    /// User who resolved this incident
    /// </summary>
    public string? ResolvedBy { get; private set; }

    /// <summary>
    /// Detailed description of the incident
    /// </summary>
    public string Description { get; private set; } = string.Empty;

    /// <summary>
    /// Resolution notes from security personnel
    /// </summary>
    public string? ResolutionNotes { get; private set; }

    /// <summary>
    /// Unique deduplication key to prevent duplicate incidents
    /// Format: doorId:incidentType:timeWindow
    /// </summary>
    public string DeduplicationKey { get; private set; } = string.Empty;

    /// <summary>
    /// Related access event ID (if applicable)
    /// </summary>
    public Guid? RelatedAccessEventId { get; private set; }

    /// <summary>
    /// Masked card number from incident (PII protected)
    /// </summary>
    public string? CardNumberMasked { get; private set; }

    /// <summary>
    /// Correlation ID for distributed tracing
    /// </summary>
    public string CorrelationId { get; private set; } = string.Empty;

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
    private SecurityIncident()
    {
        // EF Core constructor
    }
#pragma warning restore CS8618

    /// <summary>
    /// Factory method to create a new security incident
    /// </summary>
    public static SecurityIncident Create(
        Guid doorId,
        int incidentType,
        int severity,
        DateTime raisedAtUtc,
        string description,
        string correlationId,
        string? cardNumberMasked = null,
        Guid? relatedAccessEventId = null)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Description is required", nameof(description));
        }

        if (string.IsNullOrWhiteSpace(correlationId))
        {
            throw new ArgumentException("Correlation ID is required", nameof(correlationId));
        }

        if (raisedAtUtc > DateTime.UtcNow.AddSeconds(5))
        {
            throw new ArgumentOutOfRangeException(nameof(raisedAtUtc), "Raised time cannot be in the future");
        }

        // Create deduplication key: doorId:incidentType:hourBucket
        string hourBucket = raisedAtUtc.ToString("yyyy-MM-dd-HH");
        string deduplicationKey = $"{doorId}:{incidentType}:{hourBucket}";

        return new SecurityIncident
        {
            Id = Guid.NewGuid(),
            DoorId = doorId,
            IncidentType = incidentType,
            Severity = severity,
            Status = (int)SecurityIncidentStatus.Open,
            RaisedAtUtc = raisedAtUtc,
            AcknowledgedAtUtc = null,
            AcknowledgedBy = null,
            ResolvedAtUtc = null,
            ResolvedBy = null,
            Description = description,
            ResolutionNotes = null,
            DeduplicationKey = deduplicationKey,
            RelatedAccessEventId = relatedAccessEventId,
            CardNumberMasked = cardNumberMasked,
            CorrelationId = correlationId,
            IsDeleted = false,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
            Version = 1
        };
    }

    /// <summary>
    /// Acknowledge this security incident
    /// </summary>
    public void Acknowledge(string acknowledgedBy, string? notes = null)
    {
        if (Status != (int)SecurityIncidentStatus.Open && Status != (int)SecurityIncidentStatus.Escalated)
        {
            throw new InvalidOperationException("Can only acknowledge open or escalated incidents");
        }

        Status = (int)SecurityIncidentStatus.Acknowledged;
        AcknowledgedAtUtc = DateTime.UtcNow;
        AcknowledgedBy = acknowledgedBy;
        if (!string.IsNullOrEmpty(notes))
        {
            ResolutionNotes = notes;
        }
        UpdatedAtUtc = DateTime.UtcNow;
        Version++;
    }

    /// <summary>
    /// Resolve this security incident
    /// </summary>
    public void Resolve(string resolvedBy, string resolutionNotes)
    {
        if (Status != (int)SecurityIncidentStatus.Acknowledged && Status != (int)SecurityIncidentStatus.InProgress)
        {
            throw new InvalidOperationException("Can only resolve acknowledged or in-progress incidents");
        }

        if (string.IsNullOrWhiteSpace(resolutionNotes))
        {
            throw new ArgumentException("Resolution notes are required", nameof(resolutionNotes));
        }

        Status = (int)SecurityIncidentStatus.Resolved;
        ResolvedAtUtc = DateTime.UtcNow;
        ResolvedBy = resolvedBy;
        ResolutionNotes = resolutionNotes;
        UpdatedAtUtc = DateTime.UtcNow;
        Version++;
    }

    /// <summary>
    /// Mark this incident for escalation
    /// </summary>
    public void Escalate(string escalationReason)
    {
        if (Status != (int)SecurityIncidentStatus.Open && Status != (int)SecurityIncidentStatus.Acknowledged)
        {
            throw new InvalidOperationException("Can only escalate open or acknowledged incidents");
        }

        Status = (int)SecurityIncidentStatus.Escalated;
        ResolutionNotes = $"Escalated: {escalationReason}";
        UpdatedAtUtc = DateTime.UtcNow;
        Version++;
    }

    /// <summary>
    /// Mark as in progress
    /// </summary>
    public void MarkInProgress(string investigatedBy, string? notes = null)
    {
        Status = (int)SecurityIncidentStatus.InProgress;
        AcknowledgedBy = investigatedBy;
        if (!string.IsNullOrEmpty(notes))
        {
            ResolutionNotes = notes;
        }
        UpdatedAtUtc = DateTime.UtcNow;
        Version++;
    }

    /// <summary>
    /// Soft delete this incident
    /// </summary>
    public void Delete()
    {
        IsDeleted = true;
        UpdatedAtUtc = DateTime.UtcNow;
        Version++;
    }

    /// <summary>
    /// Get incident type as enum (convenience)
    /// </summary>
    public SecurityIncidentType GetIncidentTypeEnum() => (SecurityIncidentType)IncidentType;

    /// <summary>
    /// Get severity as enum (convenience)
    /// </summary>
    public SecurityIncidentSeverity GetSeverityEnum() => (SecurityIncidentSeverity)Severity;

    /// <summary>
    /// Get status as enum (convenience)
    /// </summary>
    public SecurityIncidentStatus GetStatusEnum() => (SecurityIncidentStatus)Status;
}
