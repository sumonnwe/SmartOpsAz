using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NotificationService.Application.Notifications.SendNotification;
using NotificationService.Application.Notifications.GetNotificationById;
using NotificationService.Contracts.Notifications;

namespace NotificationService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class NotificationsController : ControllerBase
{
    private readonly ISender _sender;
    private readonly ILogger<NotificationsController> _logger;

    public NotificationsController(ISender sender, ILogger<NotificationsController> logger)
    {
        _sender = sender;
        _logger = logger;
    }

    /// <summary>
    /// Send a notification.
    /// </summary>
    /// <response code="201">Notification queued for sending</response>
    /// <response code="400">Invalid request</response>
    [HttpPost]
    public async Task<IActionResult> SendNotification(
        [FromBody] SendNotificationRequest request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("POST /api/notifications Send request for recipients {Recipients}", request.Recipients);

        var command = new SendNotificationCommand
        {
            Recipients = request.Recipients,
            Subject = request.Subject,
            Body = request.Body,
            Channel = request.Channel,
            Priority = request.Priority,
            RelatedEventId = request.RelatedEventId
        };

        var result = await _sender.Send(command, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = result.NotificationId }, result);
    }

    /// <summary>
    /// Get notification by id.
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        _logger.LogInformation("GET /api/notifications/{Id}", id);

        var query = new GetNotificationByIdQuery(id);
        var result = await _sender.Send(query, cancellationToken);

        if (result is null)
            return NotFound();

        return Ok(result);
    }
}
