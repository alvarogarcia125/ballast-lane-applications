using FluentValidation;

namespace TaskManagement.Application.Tasks;

public class ListTasksRequestValidator : AbstractValidator<ListTasksRequest>
{
    public const int MaxPageSize = 100;

    public ListTasksRequestValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, MaxPageSize);
        RuleFor(x => x.Status)
            .Must(s => s is null || TaskStatusParser.TryParse(s, out _))
            .WithMessage("Status must be one of: Pending, InProgress, Done.");
    }
}
