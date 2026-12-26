using MediatR;
using VMCT.Application.Common.Persistence;
using VMCT.Application.Identity;
using VMCT.Application.Users;
using VMCT.Domain.Entities;

namespace VMCT.Application.Users.Commands.InviteUser;

public sealed class InviteUserCommandHandler(
    IRepository<User> users,
    IRepository<Role> rolesRepository,
    IRepository<UserRole> userRoles,
    IRepository<UserActivityLog> activityLogs,
    IPasswordHashService passwords) : IRequestHandler<InviteUserCommand, UserDto>
{
    public async Task<UserDto> Handle(InviteUserCommand request, CancellationToken cancellationToken)
    {
        var loginIdentifier = request.LoginIdentifier.Trim();
        var normalizedIdentifier = LoginIdentifier.Normalize(loginIdentifier);
        var roleNames = request.Roles.Select(name => name.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        var roles = await rolesRepository.FindAsync(role => roleNames.Contains(role.Name), cancellationToken);
        var name = request.Name.Trim();
        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = name,
            LoginIdentifier = loginIdentifier,
            NormalizedLoginIdentifier = normalizedIdentifier,
            PasswordHash = passwords.Hash(request.Password),
            IsActive = true,
            MustChangePassword = false
        };
        var mappings = roles.Select(role => new UserRole
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            RoleId = role.Id
        }).ToArray();
        var now = DateTimeOffset.UtcNow;
        var createdUserActivity = new UserActivityLog
        {
            Id = Guid.NewGuid(),
            ActorUserId = request.InvitedByUserId,
            TargetUserId = user.Id,
            Action = "user_created",
            Details = string.Join(',', roleNames),
            CreatedAtUtc = now
        };

        users.Add(user);
        userRoles.AddRange(mappings);
        activityLogs.Add(createdUserActivity);
        await users.SaveChangesAsync(cancellationToken);

        return UserDto.From(user, roleNames);
    }
}
