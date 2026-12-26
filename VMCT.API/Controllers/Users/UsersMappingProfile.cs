using VMCT.Application.Users.Commands.DeleteUser;
using VMCT.Application.Users.Commands.InviteUser;
using VMCT.Application.Users.Commands.UpdateUser;
using VMCT.Application.Users.Queries.GetUserById;
using VMCT.Application.Users.Queries.GetUserRoles;
using VMCT.Application.Users.Queries.GetUsers;

namespace VMCT.API.Controllers.Users;

public static class UsersMappingProfile
{
    public static InviteUserCommand ToCommand(this CreateUserRequestDto request,
        IReadOnlyCollection<string> roles, Guid invitedByUserId) =>
        new(request.Name, request.LoginIdentifier, request.Password, roles, invitedByUserId);

    public static UpdateUserCommand ToCommand(this UpdateUserRequestDto request, Guid id, IReadOnlyCollection<string>? roles) =>
        new(id, request.Name, request.LoginIdentifier, roles);

    public static GetUserByIdQuery ToQuery(Guid id) => new(id);

    public static GetUsersQuery ToQuery() => new();

    public static GetUserRolesQuery ToRolesQuery() => new();

    public static DeleteUserCommand ToDeleteCommand(Guid id) => new(id);
}
