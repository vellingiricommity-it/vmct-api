using MediatR;

namespace VMCT.Application.Users.Queries.GetUserRoles;

public sealed record GetUserRolesQuery : IRequest<IReadOnlyList<string>>;
