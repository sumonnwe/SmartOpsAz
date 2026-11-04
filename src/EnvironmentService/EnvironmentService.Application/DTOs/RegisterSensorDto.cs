namespace EnvironmentService.Application.DTOs;

/// <summary>
/// Data transfer object for registering a new temperature sensor.
/// </summary>
public sealed class RegisterSensorDto
{
    public string SensorCode { get; set; } = null!;
    public string SensorName { get; set; } = null!;
    public string Location { get; set; } = null!;
    public decimal MinimumThreshold { get; set; }
    public decimal MaximumThreshold { get; set; }
    public Guid? LinkedDeviceId { get; set; }
    public Guid? LinkedAssetId { get; set; }
}