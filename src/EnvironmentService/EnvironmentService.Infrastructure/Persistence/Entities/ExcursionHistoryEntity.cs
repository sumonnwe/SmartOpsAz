namespace EnvironmentService.Infrastructure.Persistence.Entities;

/// <summary>
/// Entity for excursion history persistence.
/// Tracks temperature excursions (readings outside thresholds) for analysis and reporting.
/// </summary>
public sealed class ExcursionHistoryEntity
{
    public string Id { get; set; } = null!;
    public string ZoneId { get; set; } = null!;
    public decimal Temperature { get; set; }
    public decimal MinThreshold { get; set; }
    public decimal MaxThreshold { get; set; }
    public DateTime OccurredAt { get; set; }
    public int DurationSeconds { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
}
