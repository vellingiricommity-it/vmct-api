using MediatR;
using VMCT.Infrastructure.Interfaces.User;

namespace VMCT.Application.Users.Queries;

public sealed class GetUsersQueryHandler(IUserRepository users)
    : IRequestHandler<GetUsersQuery, IReadOnlyList<UserDto>>
{
    public async Task<IReadOnlyList<UserDto>> Handle(
        GetUsersQuery request,
        CancellationToken cancellationToken)
    {
        var results = await users.GetAllAsync(cancellationToken);
        return results.OrderBy(user => user.Id).Select(UserDto.From).ToArray();
    }
}
