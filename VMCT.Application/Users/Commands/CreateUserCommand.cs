using MediatR;

namespace VMCT.Application.Users.Commands;

public sealed record CreateUserCommand(string Name, string Email) : IRequest<UserDto>;
