using FluentValidation;
using EnvironmentService.Application.UseCases;

namespace EnvironmentService.Application.Validators;

/// <summary>
/// Validator for RegisterSensorCommand.
/// </summary>
public sealed class RegisterSensorValidator : AbstractValidator<RegisterSensorCommand>
{
    public RegisterSensorValidator()
    {
        RuleFor(x => x.SensorCode)
            .NotEmpty().WithMessage("SensorCode is required.")
            .MaximumLength(50).WithMessage("SensorCode must not exceed 50 characters.");

        RuleFor(x => x.SensorName)
            .NotEmpty().WithMessage("SensorName is required.")
            .MaximumLength(255).WithMessage("SensorName must not exceed 255 characters.");

        RuleFor(x => x.Location)
            .NotEmpty().WithMessage("Location is required.")
            .MaximumLength(255).WithMessage("Location must not exceed 255 characters.");

        RuleFor(x => x.MinimumThreshold)
            .LessThan(x => x.MaximumThreshold)
            .WithMessage("MinimumThreshold must be less than MaximumThreshold.");

        RuleFor(x => x.MaximumThreshold)
            .GreaterThan(x => x.MinimumThreshold)
            .WithMessage("MaximumThreshold must be greater than MinimumThreshold.");
    }
}