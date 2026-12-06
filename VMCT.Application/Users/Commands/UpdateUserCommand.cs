using MediatR;

namespace VMCT.Application.Users.Commands;

public sealed record UpdateUserCommand(Guid Id, string Name, string Email) : IRequest<UserDto?>;
