using FluentValidation;

namespace TaskManagement.Application.Auth;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public const int PasswordMinLength = 8;

    public RegisterRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(PasswordMinLength).MaximumLength(128);
        RuleFor(x => x.FullName)
            .Must(n => !string.IsNullOrWhiteSpace(n)).WithMessage("Full name is required.")
            .MaximumLength(200);
    }
}
