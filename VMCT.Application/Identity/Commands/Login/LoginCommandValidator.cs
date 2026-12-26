using FluentValidation;
using VMCT.Application.Identity;

namespace VMCT.Application.Identity.Commands.Login;

public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(command => command.LoginIdentifier)
            .NotEmpty()
            .MaximumLength(250)
            .Must(LoginIdentifier.IsValid)
            .WithMessage("Enter a valid email address or phone number.");
        RuleFor(command => command.Password).NotEmpty().MaximumLength(128);
    }
}
