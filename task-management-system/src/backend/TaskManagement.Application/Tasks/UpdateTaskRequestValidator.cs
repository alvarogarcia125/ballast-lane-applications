using FluentValidation;
using TaskManagement.Domain.Tasks;

namespace TaskManagement.Application.Tasks;

/// <summary>
/// Shape checks only. The past due date rule depends on the stored value, so the domain enforces it on update.
/// </summary>
public class UpdateTaskRequestValidator : AbstractValidator<UpdateTaskRequest>
{
    public UpdateTaskRequestValidator()
    {
        RuleFor(x => x.Title)
            .Must(t => !string.IsNullOrWhiteSpace(t)).WithMessage("Title is required.")
            .Must(t => t is null || t.Trim().Length <= TaskItemRules.TitleMaxLength)
            .WithMessage($"Title cannot exceed {TaskItemRules.TitleMaxLength} characters.");

        RuleFor(x => x.Description)
            .MaximumLength(TaskItemRules.DescriptionMaxLength);

        RuleFor(x => x.Status)
            .Must(s => TaskStatusParser.TryParse(s, out _))
            .WithMessage("Status must be one of: Pending, InProgress, Done.");

        RuleFor(x => x.RowVersion)
            .NotEmpty()
            .Must(BeBase64).WithMessage("Row version is not valid.");
    }

    private static bool BeBase64(string? value) =>
        !string.IsNullOrEmpty(value) && Convert.TryFromBase64String(value, new byte[value.Length], out _);
}
