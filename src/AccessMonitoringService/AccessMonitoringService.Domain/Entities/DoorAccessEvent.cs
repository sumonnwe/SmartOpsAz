using AccessMonitoringService.Domain.Enums;

namespace AccessMonitoringService.Domain.Entities;

/// <summary>
/// Immutable audit log record of a door access event.
/// Cannot be modified after creation (immutable entity pattern).
/// Part of Door aggregate.
/// </summary>
public class DoorAccessEvent
{
    /// <summary>
    /// Unique identifier for this event
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Reference to the door
    /// </summary>
    public Guid DoorId { get; private set; }

    /// <summary>
    /// Type of door event that occurred
    /// </summary>
    public int EventType { get; private set; } // DoorEventType enum value

    /// <summary>
    /// Masked access card number (PII protection)
    /// Format: XXXX-XXXX-XXXX-4567 (last 4 digits visible)
    /// </summary>
    public string? CardNumberMasked { get; private set; }

    /// <summary>
    /// User ID or access credential identifier (if available)
    /// </summary>
    public string? UserId { get; private set; }

    /// <summary>
    /// Whether access was granted or denied
    /// </summary>
    public bool AccessGranted { get; private set; }

    /// <summary>
    /// UTC timestamp when this access event occurred
    /// </summary>
    public DateTime AccessedAtUtc { get; private set; }

    /// <summary>
    /// Correlation ID for distributed tracing
    /// </summary>
    public string CorrelationId { get; private set; } = string.Empty;

    /// <summary>
    /// Unique message ID for idempotency
    /// </summary>
    public string MessageId { get; private set; } = string.Empty;

    /// <summary>
    /// Additional details or error message
    /// </summary>
    public string? Details { get; private set; }

    /// <summary>
    /// Timestamp this record was created (received by system)
    /// </summary>
    public DateTime CreatedAtUtc { get; private set; }

#pragma warning disable CS8618
    private DoorAccessEvent()
    {
        // EF Core constructor
    }
#pragma warning restore CS8618

    /// <summary>
    /// Factory method to create a new door access event (immutable)
    /// </summary>
    public static DoorAccessEvent Create(
        Guid doorId,
        int eventType,
        string? cardNumberMasked,
        string? userId,
        bool accessGranted,
        DateTime accessedAtUtc,
        string correlationId,
        string? messageId = null,
        string? details = null)
    {
        if (accessedAtUtc > DateTime.UtcNow.AddSeconds(5))
        {
            throw new ArgumentOutOfRangeException(nameof(accessedAtUtc), "Access time cannot be in the future");
        }

        if (string.IsNullOrWhiteSpace(correlationId))
        {
            throw new ArgumentException("Correlation ID is required", nameof(correlationId));
        }

        return new DoorAccessEvent
        {
            Id = Guid.NewGuid(),
            DoorId = doorId,
            EventType = eventType,
            CardNumberMasked = cardNumberMasked,
            UserId = userId,
            AccessGranted = accessGranted,
            AccessedAtUtc = accessedAtUtc,
            CorrelationId = correlationId,
            MessageId = messageId ?? Guid.NewGuid().ToString(),
            Details = details,
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Create a DoorAccessEvent with automatic card number masking
    /// </summary>
    public static DoorAccessEvent CreateWithMasking(
        Guid doorId,
        int eventType,
        string? fullCardNumber,
        string? userId,
        bool accessGranted,
        DateTime accessedAtUtc,
        string correlationId,
        string? messageId = null,
        string? details = null)
    {
        string? maskedCardNumber = null;

        if (!string.IsNullOrWhiteSpace(fullCardNumber) && fullCardNumber.Length >= 4)
        {
            // Show only last 4 digits: XXXX-XXXX-XXXX-1234
            string lastFour = fullCardNumber.Substring(fullCardNumber.Length - 4);
            maskedCardNumber = $"XXXX-XXXX-XXXX-{lastFour}";
        }

        return Create(
            doorId,
            eventType,
            maskedCardNumber,
            userId,
            accessGranted,
            accessedAtUtc,
            correlationId,
            messageId,
            details);
    }

    /// <summary>
    /// Get the event type as enum (convenience method)
    /// </summary>
    public DoorEventType GetEventTypeEnum() => (DoorEventType)EventType;
}
