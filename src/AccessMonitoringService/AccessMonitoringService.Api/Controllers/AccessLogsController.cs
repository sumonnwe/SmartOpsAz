using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AccessMonitoringService.Application.AccessLogs.RecordDoorAccess;
using AccessMonitoringService.Application.AccessLogs.GetAccessLogById;
using AccessMonitoringService.Contracts.AccessLogs;

namespace AccessMonitoringService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class AccessLogsController : ControllerBase
{
    private readonly ISender _sender;
    private readonly ILogger<AccessLogsController> _logger;

    public AccessLogsController(ISender sender, ILogger<AccessLogsController> logger)
    {
        _sender = sender;
        _logger = logger;
    }

    /// <summary>
    /// Record a door access event.
    /// </summary>
    /// <response code="201">Access logged successfully</response>
    /// <response code="400">Invalid request</response>
    [HttpPost]
    public async Task<IActionResult> RecordDoorAccess(
        [FromBody] RecordDoorAccessRequest request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("POST /api/access-logs Record door access for {DoorId}", request.DoorId);

        var command = new RecordDoorAccessCommand
        {
            DoorId = request.DoorId,
            DoorName = request.DoorName,
            CardId = request.CardId,
            UserId = request.UserId,
            PersonName = request.PersonName,
            AccessType = request.AccessType,
            AccessTime = request.AccessTime,
            Location = request.Location,
            Notes = request.Notes
        };

        var result = await _sender.Send(command, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = result.LogId }, result);
    }

    /// <summary>
    /// Get access log by id.
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        _logger.LogInformation("GET /api/access-logs/{Id}", id);

        var query = new GetAccessLogByIdQuery(id);
        var result = await _sender.Send(query, cancellationToken);

        if (result is null)
            return NotFound();

        return Ok(result);
    }
}
