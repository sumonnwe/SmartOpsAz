using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AlertService.Application.Commands;
using AlertService.Application.Interfaces;
using AlertService.Application.DTOs;

namespace AlertService.Api.Controllers;

[ApiController]
[Route("api/v1/alerts")]
[Authorize]
public class AlertsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IAlertRepository _repository;
    private readonly ILogger<AlertsController> _logger;

    public AlertsController(
        IMediator mediator,
        IAlertRepository repository,
        ILogger<AlertsController> logger)
    {
        _mediator = mediator;
        _repository = repository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<AlertDto>>> GetActiveAlerts(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching active alerts");
        var alerts = await _repository.GetActiveAlertsAsync(cancellationToken);

        var dtos = alerts.Select(a => new AlertDto
        {
            AlertId = a.Id,
            Source = a.Source,
            Severity = a.Severity,
            Title = a.Title,
            Message = a.Message,
            Status = a.Status,
            CreatedAtUtc = a.CreatedAtUtc
        }).ToList();

        return Ok(dtos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AlertDto>> GetAlertById(Guid id, CancellationToken cancellationToken)
    {
        var alert = await _repository.GetByIdAsync(id, cancellationToken);
        if (alert is null) return NotFound();

        var dto = new AlertDto
        {
            AlertId = alert.Id,
            Source = alert.Source,
            Severity = alert.Severity,
            Title = alert.Title,
            Message = alert.Message,
            Status = alert.Status,
            CreatedAtUtc = alert.CreatedAtUtc
        };

        return Ok(dto);
    }

    [HttpPost("{id}/acknowledge")]
    public async Task<IActionResult> AcknowledgeAlert(Guid id, CancellationToken cancellationToken)
    {
        var alert = await _repository.GetByIdAsync(id, cancellationToken);
        if (alert is null) return NotFound();

        var userId = User.FindFirst("sub")?.Value ?? "unknown";
        alert.Acknowledge(userId);
        await _repository.UpdateAsync(alert, cancellationToken);

        _logger.LogInformation("Alert {AlertId} acknowledged by {UserId}", id, userId);
        return NoContent();
    }

    [HttpPost("{id}/resolve")]
    public async Task<IActionResult> ResolveAlert(Guid id, CancellationToken cancellationToken)
    {
        var alert = await _repository.GetByIdAsync(id, cancellationToken);
        if (alert is null) return NotFound();

        var userId = User.FindFirst("sub")?.Value ?? "unknown";
        alert.Resolve(userId);
        await _repository.UpdateAsync(alert, cancellationToken);

        _logger.LogInformation("Alert {AlertId} resolved by {UserId}", id, userId);
        return NoContent();
    }
}
 