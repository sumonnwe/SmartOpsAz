using FluentValidation;

namespace AccessMonitoringService.Application.AccessLogs.RecordDoorAccess;

public sealed class RecordDoorAccessValidator : AbstractValidator<RecordDoorAccessCommand>
{
    public RecordDoorAccessValidator()
    {
        RuleFor(x => x.DoorId)
            .NotEmpty().WithMessage("DoorId is required.");

        RuleFor(x => x.DoorName)
            .NotEmpty().WithMessage("DoorName is required.")
            .MaximumLength(255).WithMessage("DoorName must not exceed 255 characters.");

        RuleFor(x => x.AccessType)
            .Must(a => a >= 0 && a <= 3).WithMessage("AccessType must be a valid access type.");

        RuleFor(x => x.AccessTime)
            .NotEmpty().WithMessage("AccessTime is required.")
            .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("AccessTime cannot be in the future.");
    }
}
