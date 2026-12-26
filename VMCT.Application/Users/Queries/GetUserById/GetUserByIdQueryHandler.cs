using MediatR;
using VMCT.Application.Common.Persistence;
using VMCT.Application.Users;
using VMCT.Domain.Entities;

namespace VMCT.Application.Users.Queries.GetUserById;

public sealed class GetUserByIdQueryHandler(
    IRepository<User> users,
    IRepository<UserRole> userRoles,
    IRepository<Role> rolesRepository) : IRequestHandler<GetUserByIdQuery, UserDto?>
{
    public async Task<UserDto?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await users.FirstOrDefaultAsync(candidate => candidate.Id == request.Id, cancellationToken);
        if (user is null)
            return null;

        var mappings = await userRoles.FindAsync(mapping => mapping.UserId == user.Id, cancellationToken);
        var roleIds = mappings.Select(mapping => mapping.RoleId).Distinct().ToArray();
        var roles = roleIds.Length == 0
            ? []
            : await rolesRepository.FindAsync(role => roleIds.Contains(role.Id), cancellationToken);
        var roleNames = roles.ToDictionary(role => role.Id, role => role.Name);
        var assignedRoles = mappings.Where(mapping => roleNames.ContainsKey(mapping.RoleId))
            .Select(mapping => roleNames[mapping.RoleId]);
        return UserDto.From(user, assignedRoles);
    }
}
