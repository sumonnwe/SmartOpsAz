using FluentValidation;

namespace NotificationService.Application.Notifications.SendNotification;

public sealed class SendNotificationValidator : AbstractValidator<SendNotificationCommand>
{
    public SendNotificationValidator()
    {
        RuleFor(x => x.Recipients)
            .NotEmpty().WithMessage("Recipients are required.");

        RuleFor(x => x.Subject)
            .NotEmpty().WithMessage("Subject is required.")
            .MaximumLength(500).WithMessage("Subject must not exceed 500 characters.");

        RuleFor(x => x.Body)
            .NotEmpty().WithMessage("Body is required.");

        RuleFor(x => x.Channel)
            .Must(c => c >= 0 && c <= 3).WithMessage("Channel must be a valid notification channel.");

        RuleFor(x => x.Priority)
            .Must(p => p >= 0 && p <= 2).WithMessage("Priority must be a valid notification priority.");
    }
}
