using FluentValidation;
using EnvironmentService.Application.UseCases;

namespace EnvironmentService.Application.Validators;

/// <summary>
/// Validator for RecordTemperatureReadingCommand.
/// </summary>
public sealed class RecordTemperatureReadingValidator : AbstractValidator<RecordTemperatureReadingCommand>
{
    public RecordTemperatureReadingValidator()
    {
        RuleFor(x => x.SensorId)
            .NotEmpty().WithMessage("SensorId is required.");

        RuleFor(x => x.Temperature)
            .InclusiveBetween(-50m, 150m)
            .WithMessage("Temperature must be between -50 and 150 degrees Celsius.");

        RuleFor(x => x.ReadingAtUtc)
            .LessThanOrEqualTo(DateTimeOffset.UtcNow)
            .WithMessage("ReadingAtUtc must not be in the future.");
    }
}