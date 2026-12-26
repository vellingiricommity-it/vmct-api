using MediatR;
using VMCT.Application.Users;

namespace VMCT.Application.Users.Queries.GetUsers;

public sealed record GetUsersQuery : IRequest<IReadOnlyList<UserDto>>;
