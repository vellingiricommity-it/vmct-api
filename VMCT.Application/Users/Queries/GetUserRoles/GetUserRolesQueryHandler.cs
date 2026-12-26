using MediatR;
using VMCT.Application.Common.Persistence;
using VMCT.Domain.Entities;

namespace VMCT.Application.Users.Queries.GetUserRoles;

public sealed class GetUserRolesQueryHandler(IRepository<Role> roles) : IRequestHandler<GetUserRolesQuery, IReadOnlyList<string>>
{
    public async Task<IReadOnlyList<string>> Handle(GetUserRolesQuery request, CancellationToken cancellationToken) =>
        (await roles.GetAllAsync(cancellationToken))
            .Select(role => role.Name)
            .Order(StringComparer.Ordinal)
            .ToArray();
}
