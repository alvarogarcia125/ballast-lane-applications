using FluentValidation;
using TaskManagement.Application.Abstractions;
using TaskManagement.Domain.Tasks;

namespace TaskManagement.Application.Tasks;

public class CreateTaskRequestValidator : AbstractValidator<CreateTaskRequest>
{
    public CreateTaskRequestValidator(IClock clock)
    {
        ArgumentNullException.ThrowIfNull(clock);

        RuleFor(x => x.Title)
            .Must(t => !string.IsNullOrWhiteSpace(t)).WithMessage("Title is required.")
            .Must(t => t is null || t.Trim().Length <= TaskItemRules.TitleMaxLength)
            .WithMessage($"Title cannot exceed {TaskItemRules.TitleMaxLength} characters.");

        RuleFor(x => x.Description)
            .MaximumLength(TaskItemRules.DescriptionMaxLength);

        RuleFor(x => x.DueDate)
            .Must(d => d is null || d.Value >= clock.TodayUtc)
            .WithMessage("Due date cannot be in the past.");
    }
}
