using MediatR;

namespace VMCT.Application.Users.Commands;

public sealed record DeleteUserCommand(Guid Id) : IRequest<bool>;
