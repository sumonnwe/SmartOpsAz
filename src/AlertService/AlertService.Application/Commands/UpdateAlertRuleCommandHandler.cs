using MediatR;
using AlertService.Application.Interfaces;
using AlertService.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace AlertService.Application.Commands;

public class UpdateAlertRuleCommandHandler : IRequestHandler<UpdateAlertRuleCommand, AlertRuleDto>
{
    private readonly IAlertRuleRepository _repository;
    private readonly ILogger<UpdateAlertRuleCommandHandler> _logger;

    public UpdateAlertRuleCommandHandler(
        IAlertRuleRepository repository,
        ILogger<UpdateAlertRuleCommandHandler> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<AlertRuleDto> Handle(UpdateAlertRuleCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Updating alert rule: {RuleId}", request.Id);

        var rule = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (rule is null)
        {
            throw new InvalidOperationException($"Alert rule with id {request.Id} not found.");
        }

        // Update rule properties
        rule.Name = request.Name;
        rule.Description = request.Description;
        rule.EventType = request.EventType;
        rule.Condition = request.Condition;
        rule.Severity = request.Severity;
        rule.IsEnabled = request.IsEnabled;
        rule.NotificationChannels = request.NotificationChannels;
        rule.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(rule, cancellationToken);

        return new AlertRuleDto
        {
            Id = rule.Id,
            Name = rule.Name,
            Description = rule.Description,
            EventType = rule.EventType,
            Severity = rule.Severity,
            IsEnabled = rule.IsEnabled
        };
    }
}
