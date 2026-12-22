using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AccessMonitoringService.Application.Queries;

namespace AccessMonitoringService.Api.Controllers;

[ApiController]
[Route("api/v1/doors")]
[Authorize]
public class DoorStatusController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<DoorStatusController> _logger;

    public DoorStatusController(
        IMediator mediator,
        ILogger<DoorStatusController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpGet("{doorId}/status")]
    public async Task<ActionResult<DoorStatusDto>> GetDoorStatus(
        string doorId,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching door status for {DoorId}", doorId);
        var status = await _mediator.Send(new GetDoorStatusQuery { DoorId = doorId }, cancellationToken);
        if (status is null) return NotFound();
        return Ok(status);
    }

    [HttpGet("{doorId}/audit-log")]
    public async Task<ActionResult<List<DoorAccessAuditDto>>> GetDoorAuditLog(
        string doorId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Fetching audit log for door {DoorId}", doorId);
        var auditLog = await _mediator.Send(
            new GetDoorAuditLogQuery { DoorId = doorId, PageNumber = pageNumber, PageSize = pageSize },
            cancellationToken);
        return Ok(auditLog);
    }
}



