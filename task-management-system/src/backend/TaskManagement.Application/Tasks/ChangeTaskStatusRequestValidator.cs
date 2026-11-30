using FluentValidation;

namespace TaskManagement.Application.Tasks;

public class ChangeTaskStatusRequestValidator : AbstractValidator<ChangeTaskStatusRequest>
{
    public ChangeTaskStatusRequestValidator()
    {
        RuleFor(x => x.Status)
            .Must(s => TaskStatusParser.TryParse(s, out _))
            .WithMessage("Status must be one of: Pending, InProgress, Done.");
    }
}
