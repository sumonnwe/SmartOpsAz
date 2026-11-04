using EnvironmentService.Domain.Enums;

namespace EnvironmentService.Application.DTOs;

/// <summary>
/// Data transfer object for sensor responses.
/// </summary>
public sealed class SensorResponseDto
{
    public Guid SensorId { get; set; }
    public string SensorCode { get; set; } = null!;
    public string SensorName { get; set; } = null!;
    public string Location { get; set; } = null!;
    public Guid? LinkedDeviceId { get; set; }
    public Guid? LinkedAssetId { get; set; }
    public decimal MinimumThreshold { get; set; }
    public decimal MaximumThreshold { get; set; }
    public decimal? CurrentTemperature { get; set; }
    public DateTimeOffset? LastReadingAtUtc { get; set; }
    public SensorStatus Status { get; set; }
    public DateTimeOffset RegisteredAtUtc { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
}