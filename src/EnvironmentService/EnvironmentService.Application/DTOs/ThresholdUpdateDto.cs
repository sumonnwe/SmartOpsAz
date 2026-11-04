namespace EnvironmentService.Application.DTOs;

/// <summary>
/// Data transfer object for updating sensor thresholds.
/// </summary>
public sealed class ThresholdUpdateDto
{
    public decimal MinimumThreshold { get; set; }
    public decimal MaximumThreshold { get; set; }
}