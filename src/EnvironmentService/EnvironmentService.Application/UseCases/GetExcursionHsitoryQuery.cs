using MediatR;

namespace EnvironmentService.Application.UseCases;

public class GetExcursionHistoryQuery : IRequest<List<ExcursionHistoryDto>>
{
    public string ZoneId { get; set; } = string.Empty;
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
}

public class ExcursionHistoryDto
{
    public string Id { get; set; } = string.Empty;
    public string ZoneId { get; set; } = string.Empty;
    public decimal Temperature { get; set; }
    public decimal MinThreshold { get; set; }
    public decimal MaxThreshold { get; set; }
    public DateTime OccurredAt { get; set; }
    public int DurationSeconds { get; set; }
}