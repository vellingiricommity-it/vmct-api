using VMCT.Domain.Entities;

namespace VMCT.Application.Users;

public sealed record UserDto(
    Guid Id,
    string Name,
    string LoginIdentifier,
    DateTimeOffset CreatedAtUtc,
    IReadOnlyList<string> Roles,
    bool IsActive)
{
    public static UserDto From(User user, IEnumerable<string> assignedRoles) => new(
        user.Id,
        user.Name,
        user.LoginIdentifier,
        user.CreatedAtUtc,
        assignedRoles.Order(StringComparer.Ordinal).ToArray(),
        user.IsActive);
}
