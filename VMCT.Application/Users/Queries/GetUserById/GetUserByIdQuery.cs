using MediatR;
using VMCT.Application.Users;

namespace VMCT.Application.Users.Queries.GetUserById;

public sealed record GetUserByIdQuery(Guid Id) : IRequest<UserDto?>;
