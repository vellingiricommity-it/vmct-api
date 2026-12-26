using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using VMCT.Application.Identity;
using VMCT.Domain.Entities;
using VMCT.Infrastructure.Identity;

namespace VMCT.API.Identity;

public sealed class JwtAccessTokenIssuer(IOptions<JwtOptions> options) : IAccessTokenIssuer
{
    private readonly JwtOptions _options = options.Value;

    public IssuedToken Issue(User user, IReadOnlyCollection<string> roles, IReadOnlyCollection<string> permissions)
    {
        var expiresAt = DateTimeOffset.UtcNow.AddMinutes(_options.ExpiryMinutes);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new("login_identifier", user.LoginIdentifier),
            new("name", user.Name),
            new("must_change_password", user.MustChangePassword.ToString().ToLowerInvariant())
        };
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
        claims.AddRange(permissions.Select(permission => new Claim("permission", permission)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SigningKey));
        var signingCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var jwt = new JwtSecurityToken(_options.Issuer, _options.Audience, claims,
            expires: expiresAt.UtcDateTime, signingCredentials: signingCredentials);
        return new IssuedToken(new JwtSecurityTokenHandler().WriteToken(jwt), expiresAt);
    }
}
