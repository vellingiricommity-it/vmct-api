using MediatR;
using VMCT.Infrastructure.Interfaces.User;

namespace VMCT.Application.Users.Queries;

public sealed class GetUserByIdQueryHandler(IUserRepository users)
    : IRequestHandler<GetUserByIdQuery, UserDto?>
{
    public async Task<UserDto?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(request.Id, cancellationToken);
        return user is null ? null : UserDto.From(user);
    }
}
