using VMCT.Domain.Entities;

namespace VMCT.Application.Identity;

public sealed record LoginResponse(
    string AccessToken,
    string TokenType,
    DateTimeOffset ExpiresAtUtc,
    LoginUser User);

public sealed record LoginUser(
    Guid Id,
    string Name,
    string LoginIdentifier,
    IReadOnlyCollection<string> Roles,
    IReadOnlyCollection<string> Permissions,
    bool MustChangePassword);

public sealed record IssuedToken(string Token, DateTimeOffset ExpiresAtUtc);

public interface IPasswordHashService
{
    string Hash(string password);
    bool Verify(string passwordHash, string password);
}

public interface IAccessTokenIssuer
{
    IssuedToken Issue(User user, IReadOnlyCollection<string> roles, IReadOnlyCollection<string> permissions);
}

