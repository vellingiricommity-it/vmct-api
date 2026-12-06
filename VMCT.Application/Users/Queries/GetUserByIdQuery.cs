using MediatR;

namespace VMCT.Application.Users.Queries;

public sealed record GetUserByIdQuery(Guid Id) : IRequest<UserDto?>;
