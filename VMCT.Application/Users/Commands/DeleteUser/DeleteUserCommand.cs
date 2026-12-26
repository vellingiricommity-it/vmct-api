using MediatR;

namespace VMCT.Application.Users.Commands.DeleteUser;

public sealed record DeleteUserCommand(Guid Id) : IRequest<bool>;
