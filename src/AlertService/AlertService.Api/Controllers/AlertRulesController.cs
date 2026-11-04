using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AlertService.Application.Commands;
using AlertService.Application.Interfaces;

namespace AlertService.Api.Controllers;

[ApiController]
[Route("api/v1/alert-rules")]
[Authorize(Roles = "Admin")]
public class AlertRulesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IAlertRuleRepository _repository;
    private readonly ILogger<AlertRulesController> _logger;

    public AlertRulesController(
        IMediator mediator,
        IAlertRuleRepository repository,
        ILogger<AlertRulesController> logger)
    {
        _mediator = mediator;
        _repository = repository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<AlertRuleDto>>> GetAllRules(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching all alert rules");
        var rules = await _repository.GetAllAsync(cancellationToken);

        var dtos = rules.Select(r => new AlertRuleDto
        {
            Id = r.Id,
            Name = r.Name,
            Description = r.Description,
            EventType = r.EventType,
            Severity = r.Severity,
            IsEnabled = r.IsEnabled
        }).ToList();

        return Ok(dtos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AlertRuleDto>> GetRuleById(string id, CancellationToken cancellationToken)
    {
        var rule = await _repository.GetByIdAsync(id, cancellationToken);
        if (rule is null) return NotFound();

        var dto = new AlertRuleDto
        {
            Id = rule.Id,
            Name = rule.Name,
            Description = rule.Description,
            EventType = rule.EventType,
            Severity = rule.Severity,
            IsEnabled = rule.IsEnabled
        };

        return Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<AlertRuleDto>> CreateRule(CreateAlertRuleCommand command, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Creating alert rule: {RuleName}", command.Name);
        var result = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetRuleById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<AlertRuleDto>> UpdateRule(
        string id,
        UpdateAlertRuleCommand command,
        CancellationToken cancellationToken)
    {
        command.Id = id;
        var result = await _mediator.Send(command, cancellationToken);
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRule(string id, CancellationToken cancellationToken)
    {
        var rule = await _repository.GetByIdAsync(id, cancellationToken);
        if (rule is null) return NotFound();

        await _repository.DeleteAsync(id, cancellationToken);
        _logger.LogInformation("Alert rule {RuleId} deleted", id);
        return NoContent();
    }
}