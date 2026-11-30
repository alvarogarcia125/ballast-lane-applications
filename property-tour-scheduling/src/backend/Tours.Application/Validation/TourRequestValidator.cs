using FluentValidation;
using Tours.Application.DTOs;
using Tours.Domain.Helpers;
using Tours.Domain.Prospects;
using Tours.Domain.Tours;

namespace Tours.Application.Validation;

/// <summary>
/// Shape of a schedule/edit request. Time rules that depend on "now" and business hours
/// (future, on the hour, 9 to 18) stay in the domain, where they also guard reschedules.
/// </summary>
public sealed class TourRequestValidator : AbstractValidator<TourRequest>
{
    public TourRequestValidator()
    {
        RuleFor(r => r.PropertyId).GreaterThan(0).WithMessage("Choose a property.");
        RuleFor(r => r.ProspectName).NotEmpty().MaximumLength(Prospect.FullNameMaxLength);
        RuleFor(r => r.ProspectEmail).NotEmpty().EmailAddress().MaximumLength(EmailAddress.MaxLength);
        RuleFor(r => r.ProspectPhone).MaximumLength(Prospect.PhoneMaxLength);
        RuleFor(r => r.ScheduledAt).NotNull().WithMessage("Choose a date and time.");
        RuleFor(r => r.Notes).MaximumLength(Tour.NotesMaxLength);
    }
}

public sealed class ChangeStatusRequestValidator : AbstractValidator<ChangeStatusRequest>
{
    public ChangeStatusRequestValidator()
    {
        RuleFor(r => r.Status).NotNull().IsInEnum();
    }
}
