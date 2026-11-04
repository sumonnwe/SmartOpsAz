using System;

namespace EnvironmentService.Domain;

public class ExcursionEntity
{
    public string Id { get; set; } = string.Empty;
    public string ZoneId { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Temperature { get; set; }
    public decimal MinThreshold { get; set; }
    public decimal MaxThreshold { get; set; }
    public DateTime OccurredAt { get; set; }
    public int DurationSeconds { get; set; }
}
