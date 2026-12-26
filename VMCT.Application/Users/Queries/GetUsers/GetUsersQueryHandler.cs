using MediatR;
using VMCT.Application.Common.Persistence;
using VMCT.Application.Users;
using VMCT.Domain.Entities;

namespace VMCT.Application.Users.Queries.GetUsers;

public sealed class GetUsersQueryHandler(
    IRepository<User> users,
    IRepository<UserRole> userRoles,
    IRepository<Role> rolesRepository) : IRequestHandler<GetUsersQuery, IReadOnlyList<UserDto>>
{
    public async Task<IReadOnlyList<UserDto>> Handle(
        GetUsersQuery request,
        CancellationToken cancellationToken)
    {
        var userList = (await users.GetAllAsync(cancellationToken)).OrderBy(user => user.Name).ToArray();
        var userIds = userList.Select(user => user.Id).ToArray();
        var mappings = userIds.Length == 0
            ? []
            : await userRoles.FindAsync(mapping => userIds.Contains(mapping.UserId), cancellationToken);
        var roleIds = mappings.Select(mapping => mapping.RoleId).Distinct().ToArray();
        var roles = roleIds.Length == 0
            ? []
            : await rolesRepository.FindAsync(role => roleIds.Contains(role.Id), cancellationToken);
        var roleNames = roles.ToDictionary(role => role.Id, role => role.Name);

        return userList.Select(user => UserDto.From(user,
            mappings.Where(mapping => mapping.UserId == user.Id)
                .Where(mapping => roleNames.ContainsKey(mapping.RoleId))
                .Select(mapping => roleNames[mapping.RoleId]))).ToArray();
    }
}
