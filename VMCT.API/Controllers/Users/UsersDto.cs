namespace VMCT.API.Controllers.Users;

public sealed record CreateUserRequestDto(
    string Name,
    string LoginIdentifier,
    string Password,
    IReadOnlyList<string>? Roles = null);

public sealed record UpdateUserRequestDto(string Name, string LoginIdentifier, IReadOnlyList<string>? Roles = null);
