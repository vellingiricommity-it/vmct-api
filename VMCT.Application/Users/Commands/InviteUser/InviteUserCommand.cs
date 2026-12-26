using MediatR;
using VMCT.Application.Users;

namespace VMCT.Application.Users.Commands.InviteUser;

public sealed record InviteUserCommand(
    string Name,
    string LoginIdentifier,
    string Password,
    IReadOnlyCollection<string> Roles,
    Guid InvitedByUserId) : IRequest<UserDto>;
