using AlertService.Application.Interfaces;
using AlertService.Domain.Entities;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace AlertService.Application.Services;

public class AlertRuleEngine : IAlertRuleEngine
{
    private readonly IAlertRuleRepository _ruleRepository;
    private readonly IAlertRepository _alertRepository;
    private readonly ILogger<AlertRuleEngine> _logger;

    public AlertRuleEngine(
        IAlertRuleRepository ruleRepository,
        IAlertRepository alertRepository,
        ILogger<AlertRuleEngine> logger)
    {
        _ruleRepository = ruleRepository;
        _alertRepository = alertRepository;
        _logger = logger;
    }

    // Replace the direct instantiation of Alert with a suitable factory method, since Alert's constructor is not accessible.
    // You must use one of the provided static factory methods, such as Alert.FromDeviceOffline or Alert.FromTemperatureAlert,
    // or create a new static factory method in Alert if neither fits your use case. 
    // For demonstration, here's how you might use Alert.FromDeviceOffline if your eventData contains the required fields:

    public async Task<Alert?> EvaluateAndCreateAlertAsync(
        string eventType,
        string resourceId,
        Dictionary<string, object> eventData,
        CancellationToken cancellationToken = default)
    {
        var rules = await _ruleRepository.GetByEventTypeAsync(eventType, cancellationToken);

        foreach (var rule in rules.Where(r => r.IsEnabled))
        {
            if (EvaluateCondition(rule.Condition, eventData))
            {
                _logger.LogInformation(
                    "Alert rule {RuleId} triggered for resource {ResourceId}",
                    rule.Id,
                    resourceId);

                // Example: Use a static factory method instead of new Alert
                // You must map your eventData to the parameters required by the factory method.
                // This example assumes a device offline alert.
                if (eventData.TryGetValue("DeviceId", out var deviceIdObj) &&
                    eventData.TryGetValue("DeviceCode", out var deviceCodeObj) &&
                    eventData.TryGetValue("SourceEventId", out var sourceEventIdObj) &&
                    deviceIdObj is Guid deviceId &&
                    deviceCodeObj is string deviceCode &&
                    sourceEventIdObj is string sourceEventId)
                {
                    var alert = Alert.FromDeviceOffline(
                        deviceId,
                        deviceCode,
                        sourceEventId
                    );

                    await _alertRepository.AddAsync(alert, cancellationToken);
                    return alert;
                }

                // If you have a temperature alert, use Alert.FromTemperatureAlert similarly.
                // Otherwise, you may need to add a new static factory method to Alert.
            }
        }

        return null;
    }

    private bool EvaluateCondition(string condition, Dictionary<string, object> eventData)
    {
        try
        {
            var conditionObj = JsonSerializer.Deserialize<JsonElement>(condition);
            return EvaluateJsonCondition(conditionObj, eventData);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error evaluating condition");
            return false;
        }
    }

    private bool EvaluateJsonCondition(JsonElement condition, Dictionary<string, object> eventData)
    {
        if (condition.ValueKind != JsonValueKind.Object)
            return false;

        foreach (var prop in condition.EnumerateObject())
        {
            if (!eventData.TryGetValue(prop.Name, out var value))
                return false;

            if (!CompareValues(value, prop.Value))
                return false;
        }

        return true;
    }

    private bool CompareValues(object? value, JsonElement jsonElement)
    {
        return jsonElement.ValueKind switch
        {
            JsonValueKind.String => value?.ToString() == jsonElement.GetString(),
            JsonValueKind.Number => CompareNumbers(value, jsonElement),
            JsonValueKind.True => value is true,
            JsonValueKind.False => value is false,
            _ => false
        };
    }

    private bool CompareNumbers(object? value, JsonElement jsonElement)
    {
        if (!jsonElement.TryGetDecimal(out var jsonNum))
            return false;

        return value switch
        {
            int i => i == (int)jsonNum,
            decimal d => d == jsonNum,
            double d => (decimal)d == jsonNum,
            _ => false
        };
    }
}   