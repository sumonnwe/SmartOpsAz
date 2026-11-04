using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NotificationService.Application.DTOs;
using NotificationService.Application.Interfaces;
using NotificationService.Domain.Enums;

namespace NotificationService.Api.Controllers;

/// <summary>
/// API controller for notification management and querying.
/// </summary>
[ApiController]
[Route("api/notifications")]
[Authorize]
public sealed class NotificationController : ControllerBase
{
    private readonly INotificationRepository _repository;
    private readonly ILogger<NotificationController> _logger;

    public NotificationController(INotificationRepository repository, ILogger<NotificationController> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    /// <summary>
    /// Get a notification by ID.
    /// </summary>
    [HttpGet("{notificationId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<NotificationDto>> GetNotification(
        Guid notificationId,
        CancellationToken cancellationToken)
    {
        var notification = await _repository.GetByIdAsync(notificationId, cancellationToken)
            ?? throw new InvalidOperationException($"Notification with ID {notificationId} not found.");

        return Ok(MapToDto(notification));
    }

    /// <summary>
    /// Get notifications for an alert.
    /// </summary>
    [HttpGet("alert/{alertId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<NotificationDto>>> GetNotificationsForAlert(
        Guid alertId,
        CancellationToken cancellationToken)
    {
        var notifications = await _repository.GetNotificationsForAlertAsync(alertId, cancellationToken);
        var dtos = notifications.Select(MapToDto).ToList();
        return Ok(dtos);
    }

    /// <summary>
    /// Get all notifications with optional filtering.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<NotificationDto>>> GetNotifications(
        [FromQuery] int? status,
        [FromQuery] int? channel,
        [FromQuery] DateTimeOffset? from,
        [FromQuery] DateTimeOffset? to,
        CancellationToken cancellationToken)
    {
        var notifications = await _repository.GetNotificationsAsync(
            status: status.HasValue ? (NotificationStatus)status.Value : null,
            channel: channel.HasValue ? (NotificationChannel)channel.Value : null,
            from: from,
            to: to,
            cancellationToken: cancellationToken);

        var dtos = notifications.Select(MapToDto).ToList();
        return Ok(dtos);
    }

    /// <summary>
    /// Get pending notifications (for manual processing if needed).
    /// </summary>
    [HttpGet("pending")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<NotificationDto>>> GetPendingNotifications(
        CancellationToken cancellationToken)
    {
        var notifications = await _repository.GetPendingNotificationsAsync(cancellationToken);
        var dtos = notifications.Select(MapToDto).ToList();
        return Ok(dtos);
    }

    private static NotificationDto MapToDto(dynamic notification)
    {
        return new NotificationDto
        {
            NotificationId = notification.Id,
            AlertId = notification.AlertId,
            AlertTitle = notification.AlertTitle,
            AlertSeverity = notification.AlertSeverity,
            Channel = notification.Channel,
            Status = notification.Status,
            Recipient = notification.Recipient,
            Subject = notification.Subject,
            Body = notification.Body,
            CreatedAtUtc = notification.CreatedAtUtc,
            SentAtUtc = notification.SentAtUtc,
            FailedAtUtc = notification.FailedAtUtc,
            FailureReason = notification.FailureReason,
            RetryCount = notification.RetryCount
        };
    }
}