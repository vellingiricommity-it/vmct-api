using FluentValidation;
using VMCT.Application.Common.Persistence;
using VMCT.Application.Identity;
using VMCT.Domain.Entities;

namespace VMCT.Application.Users.Commands.UpdateUser;

public sealed class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator(IRepository<User> users, IRepository<Role> roles)
    {
        RuleLevelCascadeMode = CascadeMode.Stop;
        RuleFor(command => command.Id).NotEmpty();
        RuleFor(command => command.Name)
            .Must(name => !string.IsNullOrWhiteSpace(name))
            .WithMessage("Name is required.")
            .MaximumLength(150);
        RuleFor(command => command.LoginIdentifier)
            .NotEmpty()
            .MaximumLength(250)
            .Must(LoginIdentifier.IsValid)
            .WithMessage("Enter a valid email address or phone number.")
            .MustAsync(async (command, identifier, cancellationToken) =>
            {
                var normalizedIdentifier = LoginIdentifier.Normalize(identifier);
                return !await users.AnyAsync(candidate =>
                    candidate.NormalizedLoginIdentifier == normalizedIdentifier && candidate.Id != command.Id,
                    cancellationToken);
            })
            .WithMessage("An account with this email address or phone number already exists.")
            .WithErrorCode("LoginIdentifierAlreadyExists");

        RuleFor(command => command.Roles)
            .Must(roleNames => roleNames is null || roleNames.Count > 0)
            .WithMessage("Select at least one role.")
            .Must(roleNames => roleNames is null || roleNames.All(name => !string.IsNullOrWhiteSpace(name)))
            .WithMessage("Select valid roles.")
            .Must(roleNames => roleNames is null || roleNames.Distinct(StringComparer.OrdinalIgnoreCase).Count() == roleNames.Count)
            .WithMessage("A role can only be selected once.")
            .MustAsync(async (roleNames, cancellationToken) =>
            {
                if (roleNames is null)
                    return true;
                var names = roleNames.Select(name => name.Trim()).ToArray();
                var existingRoles = await roles.FindAsync(role => names.Contains(role.Name), cancellationToken);
                return existingRoles.Count == names.Length;
            })
            .WithMessage("One or more selected roles are not available.");
    }
}
