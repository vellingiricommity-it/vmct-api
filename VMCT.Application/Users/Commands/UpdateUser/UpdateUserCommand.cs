using MediatR;
using VMCT.Application.Users;

namespace VMCT.Application.Users.Commands.UpdateUser;

public sealed record UpdateUserCommand(
    Guid Id,
    string Name,
    string LoginIdentifier,
    IReadOnlyCollection<string>? Roles) : IRequest<UserDto?>;
