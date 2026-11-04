using EnvironmentService.Domain.Enums;

namespace EnvironmentService.Infrastructure.Persistence.Entities;

/// <summary>
/// Entity for temperature sensor persistence.
/// </summary>
public sealed class TemperatureSensorEntity
{
    public Guid Id { get; set; }
    public string SensorCode { get; set; } = null!;
    public string SensorName { get; set; } = null!;
    public string Location { get; set; } = null!;
    public Guid? LinkedDeviceId { get; set; }
    public Guid? LinkedAssetId { get; set; }
    public decimal MinimumThreshold { get; set; }
    public decimal MaximumThreshold { get; set; }
    public decimal? CurrentTemperature { get; set; }
    public DateTimeOffset? LastReadingAtUtc { get; set; }
    public int Status { get; set; } // SensorStatus as int
    public DateTimeOffset RegisteredAtUtc { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public bool IsDeleted { get; set; }
    public DateTimeOffset? LastAlertPublishedAtUtc { get; set; }
    public decimal? LastAlertTemperature { get; set; }

    // Navigation
    public   ICollection<TemperatureReadingEntity> Readings { get; set; } = new List<TemperatureReadingEntity>();
}