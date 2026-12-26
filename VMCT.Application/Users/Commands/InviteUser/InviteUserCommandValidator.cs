using FluentValidation;
using VMCT.Application.Common.Persistence;
using VMCT.Application.Identity;
using VMCT.Domain.Entities;

namespace VMCT.Application.Users.Commands.InviteUser;

public sealed class InviteUserCommandValidator : AbstractValidator<InviteUserCommand>
{
    public InviteUserCommandValidator(IRepository<User> users, IRepository<Role> roles)
    {
        RuleLevelCascadeMode = CascadeMode.Stop;
        RuleFor(command => command.Name)
            .Must(name => !string.IsNullOrWhiteSpace(name))
            .WithMessage("Name is required.")
            .MaximumLength(150);
        RuleFor(command => command.LoginIdentifier)
            .NotEmpty()
            .MaximumLength(250)
            .Must(LoginIdentifier.IsValid)
            .WithMessage("Enter a valid email address or phone number.")
            .MustAsync(async (identifier, cancellationToken) =>
            {
                var normalizedIdentifier = LoginIdentifier.Normalize(identifier);
                return !await users.AnyAsync(
                    user => user.NormalizedLoginIdentifier == normalizedIdentifier, cancellationToken);
            })
            .WithMessage("An account with this email address or phone number already exists.")
            .WithErrorCode("LoginIdentifierAlreadyExists");
        RuleFor(command => command.Password)
            .NotEmpty()
            .Length(12, 128)
            .Must(password => password.Any(char.IsUpper) && password.Any(char.IsLower) &&
                password.Any(char.IsDigit) && password.Any(character => !char.IsLetterOrDigit(character)))
            .WithMessage("Password must include upper/lowercase letters, a number, and a symbol.");
        RuleFor(command => command.InvitedByUserId).NotEmpty();
        RuleFor(command => command.Roles)
            .NotNull()
            .NotEmpty()
            .Must(roleNames => roleNames.All(name => !string.IsNullOrWhiteSpace(name)))
            .WithMessage("Select at least one valid role.")
            .Must(roleNames => roleNames.Distinct(StringComparer.OrdinalIgnoreCase).Count() == roleNames.Count)
            .WithMessage("A role can only be selected once.")
            .MustAsync(async (roleNames, cancellationToken) =>
            {
                var names = roleNames.Select(name => name.Trim()).ToArray();
                var existingRoles = await roles.FindAsync(role => names.Contains(role.Name), cancellationToken);
                return existingRoles.Count == names.Length;
            })
            .WithMessage("One or more selected roles are not available.");
    }
}
