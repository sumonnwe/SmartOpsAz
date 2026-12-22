namespace AlertService.Domain.Enums;

/// <summary>
/// Current status/lifecycle state of an alert.
/// </summary>
public enum AlertStatus
{
    Active = 0,
    Acknowledged = 1,
    Resolved = 2,
    Reopened = 3
}