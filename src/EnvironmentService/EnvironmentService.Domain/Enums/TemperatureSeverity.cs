namespace EnvironmentService.Domain.Enums;

/// <summary>
/// Temperature severity levels for alert escalation
/// </summary>
public enum TemperatureSeverity
{
    /// <summary>
    /// Temperature is within normal operating range
    /// </summary>
    Normal = 1,

    /// <summary>
    /// Temperature warning threshold exceeded
    /// </summary>
    Warning = 2,

    /// <summary>
    /// Temperature critical threshold exceeded
    /// </summary>
    Critical = 3
}
