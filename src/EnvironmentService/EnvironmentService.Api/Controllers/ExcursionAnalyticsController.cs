using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EnvironmentService.Application.UseCases;

namespace EnvironmentService.Api.Controllers;

[ApiController]
[Route("api/v1/excursion-analytics")]
[Authorize]
public class ExcursionAnalyticsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ExcursionAnalyticsController> _logger;

    public ExcursionAnalyticsController(
        IMediator mediator,
        ILogger<ExcursionAnalyticsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpGet("zones/{zoneId}/history")]
    public async Task<ActionResult<List<ExcursionHistoryDto>>> GetExcursionHistory(
        string zoneId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching excursion history for zone {ZoneId}", zoneId);
        var history = await _mediator.Send(
            new GetExcursionHistoryQuery { ZoneId = zoneId, From = from, To = to },
            cancellationToken);
        return Ok(history);
    }
}