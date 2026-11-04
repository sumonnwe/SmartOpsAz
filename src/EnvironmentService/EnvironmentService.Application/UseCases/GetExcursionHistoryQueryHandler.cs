using MediatR;
using EnvironmentService.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace EnvironmentService.Application.UseCases;

public class GetExcursionHistoryQueryHandler(
    IExcursionRepository repository,
    ILogger<GetExcursionHistoryQueryHandler> logger)
    : IRequestHandler<GetExcursionHistoryQuery, List<ExcursionHistoryDto>>
{
    private readonly IExcursionRepository _repository = repository;
    private readonly ILogger<GetExcursionHistoryQueryHandler> _logger = logger;

    public async Task<List<ExcursionHistoryDto>> Handle(
        GetExcursionHistoryQuery request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching excursion history for zone {ZoneId}", request.ZoneId);

        var from = request.From ?? DateTime.UtcNow.AddDays(-30);
        var to = request.To ?? DateTime.UtcNow;

        var excursions = await _repository.GetByZoneAndDateRangeAsync(
            request.ZoneId,
            from,
            to,
            cancellationToken);

        return excursions.Select(e => new ExcursionHistoryDto
        {
            Id = e.Id,
            ZoneId = e.ZoneId,
            Temperature = e.Temperature,
            MinThreshold = e.MinThreshold,
            MaxThreshold = e.MaxThreshold,
            OccurredAt = e.OccurredAt,
            DurationSeconds = e.DurationSeconds
        }).ToList();
    }
}