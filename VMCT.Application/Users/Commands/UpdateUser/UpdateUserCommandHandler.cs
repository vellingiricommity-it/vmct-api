using MediatR;
using VMCT.Application.Common.Persistence;
using VMCT.Application.Identity;
using VMCT.Application.Users;
using VMCT.Domain.Entities;

namespace VMCT.Application.Users.Commands.UpdateUser;

public sealed class UpdateUserCommandHandler(
    IRepository<User> users,
    IRepository<UserRole> userRoles,
    IRepository<Role> rolesRepository) : IRequestHandler<UpdateUserCommand, UserDto?>
{
    public async Task<UserDto?> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await users.FirstOrDefaultAsync(candidate => candidate.Id == request.Id, cancellationToken);
        if (user is null)
            return null;

        var loginIdentifier = request.LoginIdentifier.Trim();
        var normalizedIdentifier = LoginIdentifier.Normalize(loginIdentifier);
        var name = request.Name.Trim();
        user.Name = name;
        user.LoginIdentifier = loginIdentifier;
        user.NormalizedLoginIdentifier = normalizedIdentifier;

        var mappings = await userRoles.FindAsync(mapping => mapping.UserId == user.Id, cancellationToken);
        IReadOnlyList<Role> assignedRoles;
        if (request.Roles is null)
        {
            var roleIds = mappings.Select(mapping => mapping.RoleId).Distinct().ToArray();
            assignedRoles = roleIds.Length == 0
                ? []
                : await rolesRepository.FindAsync(role => roleIds.Contains(role.Id), cancellationToken);
        }
        else
        {
            var requestedNames = request.Roles.Select(role => role.Trim()).ToArray();
            assignedRoles = await rolesRepository.FindAsync(role => requestedNames.Contains(role.Name), cancellationToken);
            var requestedRoleIds = assignedRoles.Select(role => role.Id).ToHashSet();
            var removedMappings = mappings.Where(mapping => !requestedRoleIds.Contains(mapping.RoleId)).ToArray();
            var existingRoleIds = mappings.Select(mapping => mapping.RoleId).ToHashSet();
            userRoles.RemoveRange(removedMappings);
            userRoles.AddRange(assignedRoles
                .Where(role => !existingRoleIds.Contains(role.Id))
                .Select(role => new UserRole { Id = Guid.NewGuid(), UserId = user.Id, RoleId = role.Id }));
        }

        await users.SaveChangesAsync(cancellationToken);
        return UserDto.From(user, assignedRoles.Select(role => role.Name));
    }
}
