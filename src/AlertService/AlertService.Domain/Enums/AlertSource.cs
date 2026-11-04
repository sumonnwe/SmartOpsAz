namespace AlertService.Domain.Enums;

/// <summary>
/// Source that triggered the alert.
/// </summary>
public enum AlertSource
{
    DeviceOffline = 0,
    TemperatureThreshold = 1,
    DoorAccessUnauthorized = 2
}