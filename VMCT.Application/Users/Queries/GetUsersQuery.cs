using MediatR;

namespace VMCT.Application.Users.Queries;

public sealed record GetUsersQuery : IRequest<IReadOnlyList<UserDto>>;
