namespace EnvironmentService.Domain.Entities;

/// <summary>
/// Configurable temperature threshold for a specific location or sensor device.
/// Defines warning and critical boundaries for alert generation.
/// </summary>
public class TemperatureThreshold
{
    /// <summary>
    /// Unique identifier for this threshold
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Reference to the location this threshold applies to
    /// </summary>
    public Guid LocationId { get; private set; }

    /// <summary>
    /// Optional: Reference to a specific sensor device (null = applies to all devices in location)
    /// </summary>
    public Guid? SensorDeviceId { get; private set; }

    /// <summary>
    /// Minimum acceptable temperature in Celsius
    /// </summary>
    public decimal WarningMinCelsius { get; private set; }

    /// <summary>
    /// Maximum acceptable temperature in Celsius (warning level)
    /// </summary>
    public decimal WarningMaxCelsius { get; private set; }

    /// <summary>
    /// Minimum critical temperature in Celsius
    /// </summary>
    public decimal CriticalMinCelsius { get; private set; }

    /// <summary>
    /// Maximum critical temperature in Celsius
    /// </summary>
    public decimal CriticalMaxCelsius { get; private set; }

    /// <summary>
    /// If true, this threshold is actively enforced
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Display name or description
    /// </summary>
    public string Description { get; private set; } = string.Empty;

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
    /// User or system that last modified this threshold
    /// </summary>
    public string? ModifiedBy { get; private set; }

    /// <summary>
    /// Optimistic concurrency control token
    /// </summary>
    public int Version { get; private set; }

#pragma warning disable CS8618
    private TemperatureThreshold()
    {
        // EF Core constructor
    }
#pragma warning restore CS8618

    /// <summary>
    /// Factory method to create a new temperature threshold
    /// </summary>
    public static TemperatureThreshold Create(
        Guid locationId,
        Guid? sensorDeviceId,
        decimal warningMinCelsius,
        decimal warningMaxCelsius,
        decimal criticalMinCelsius,
        decimal criticalMaxCelsius,
        string description = "",
        string? modifiedBy = null)
    {
        // Validation: Critical ranges should be wider than warning ranges
        if (criticalMinCelsius > warningMinCelsius)
        {
            throw new ArgumentException(
                "Critical minimum must be less than or equal to warning minimum",
                nameof(criticalMinCelsius));
        }

        if (criticalMaxCelsius < warningMaxCelsius)
        {
            throw new ArgumentException(
                "Critical maximum must be greater than or equal to warning maximum",
                nameof(criticalMaxCelsius));
        }

        // Validation: Min should be less than Max for both ranges
        if (warningMinCelsius >= warningMaxCelsius)
        {
            throw new ArgumentException(
                "Warning minimum must be less than warning maximum",
                nameof(warningMinCelsius));
        }

        if (criticalMinCelsius >= criticalMaxCelsius)
        {
            throw new ArgumentException(
                "Critical minimum must be less than critical maximum",
                nameof(criticalMinCelsius));
        }

        // Reasonable bounds check
        if (warningMinCelsius < -50 || warningMaxCelsius > 100)
        {
            throw new ArgumentException(
                "Warning thresholds must be between -50 and 100 Celsius",
                nameof(warningMinCelsius));
        }

        return new TemperatureThreshold
        {
            Id = Guid.NewGuid(),
            LocationId = locationId,
            SensorDeviceId = sensorDeviceId,
            WarningMinCelsius = warningMinCelsius,
            WarningMaxCelsius = warningMaxCelsius,
            CriticalMinCelsius = criticalMinCelsius,
            CriticalMaxCelsius = criticalMaxCelsius,
            IsActive = true,
            Description = description,
            IsDeleted = false,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
            ModifiedBy = modifiedBy,
            Version = 1
        };
    }

    /// <summary>
    /// Update this threshold with new temperature ranges
    /// </summary>
    public void Update(
        decimal warningMinCelsius,
        decimal warningMaxCelsius,
        decimal criticalMinCelsius,
        decimal criticalMaxCelsius,
        string? modifiedBy = null)
    {
        // Validation: Critical ranges should be wider than warning ranges
        if (criticalMinCelsius > warningMinCelsius)
        {
            throw new ArgumentException(
                "Critical minimum must be less than or equal to warning minimum",
                nameof(criticalMinCelsius));
        }

        if (criticalMaxCelsius < warningMaxCelsius)
        {
            throw new ArgumentException(
                "Critical maximum must be greater than or equal to warning maximum",
                nameof(criticalMaxCelsius));
        }

        // Validation: Min should be less than Max for both ranges
        if (warningMinCelsius >= warningMaxCelsius)
        {
            throw new ArgumentException(
                "Warning minimum must be less than warning maximum",
                nameof(warningMinCelsius));
        }

        if (criticalMinCelsius >= criticalMaxCelsius)
        {
            throw new ArgumentException(
                "Critical minimum must be less than critical maximum",
                nameof(criticalMinCelsius));
        }

        WarningMinCelsius = warningMinCelsius;
        WarningMaxCelsius = warningMaxCelsius;
        CriticalMinCelsius = criticalMinCelsius;
        CriticalMaxCelsius = criticalMaxCelsius;
        ModifiedBy = modifiedBy;
        UpdatedAtUtc = DateTime.UtcNow;
        Version++;
    }

    /// <summary>
    /// Toggle the active state of this threshold
    /// </summary>
    public void SetActive(bool isActive, string? modifiedBy = null)
    {
        IsActive = isActive;
        ModifiedBy = modifiedBy;
        UpdatedAtUtc = DateTime.UtcNow;
        Version++;
    }

    /// <summary>
    /// Soft delete this threshold
    /// </summary>
    public void Delete()
    {
        IsDeleted = true;
        IsActive = false;
        UpdatedAtUtc = DateTime.UtcNow;
        Version++;
    }

    /// <summary>
    /// Evaluate a temperature reading against this threshold.
    /// Returns the severity level (1=Normal, 2=Warning, 3=Critical)
    /// </summary>
    public int EvaluateSeverity(decimal temperatureCelsius)
    {
        if (temperatureCelsius >= CriticalMinCelsius && temperatureCelsius <= CriticalMaxCelsius)
        {
            // Within critical range = normal
            return 1; // Normal
        }

        if (temperatureCelsius >= WarningMinCelsius && temperatureCelsius <= WarningMaxCelsius)
        {
            // Within warning range = normal
            return 1; // Normal
        }

        // Outside warning range but within critical = warning
        if ((temperatureCelsius >= CriticalMinCelsius && temperatureCelsius < WarningMinCelsius) ||
            (temperatureCelsius > WarningMaxCelsius && temperatureCelsius <= CriticalMaxCelsius))
        {
            return 2; // Warning
        }

        // Outside critical range = critical
        return 3; // Critical
    }
}
