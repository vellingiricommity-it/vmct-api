using VMCT.Domain.Entities;

namespace VMCT.Application.Users;

public sealed record UserDto(Guid Id, string Name, string Email, DateTime? CreatedAt)
{
    public static UserDto From(User user) => new(user.Id, user.Name, user.Email, user.CreatedAt);
}
