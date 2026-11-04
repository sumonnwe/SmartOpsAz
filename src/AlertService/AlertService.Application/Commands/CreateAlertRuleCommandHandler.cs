using MediatR;
using AlertService.Application.Interfaces;
using AlertService.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace AlertService.Application.Commands;

public class CreateAlertRuleCommandHandler : IRequestHandler<CreateAlertRuleCommand, AlertRuleDto>
{
    private readonly IAlertRuleRepository _repository;
    private readonly ILogger<CreateAlertRuleCommandHandler> _logger;

    public CreateAlertRuleCommandHandler(
        IAlertRuleRepository repository,
        ILogger<CreateAlertRuleCommandHandler> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<AlertRuleDto> Handle(CreateAlertRuleCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Creating alert rule: {RuleName}", request.Name);

        var rule = new AlertRule
        {
            Name = request.Name,
            Description = request.Description,
            EventType = request.EventType,
            Condition = request.Condition,
            Severity = request.Severity,
            NotificationChannels = request.NotificationChannels
        };

        await _repository.AddAsync(rule, cancellationToken);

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