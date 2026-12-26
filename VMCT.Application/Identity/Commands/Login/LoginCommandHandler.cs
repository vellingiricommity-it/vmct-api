using MediatR;
using VMCT.Application.Common.Persistence;
using VMCT.Application.Identity;
using VMCT.Domain.Entities;

namespace VMCT.Application.Identity.Commands.Login;

public sealed class LoginCommandHandler(
    IRepository<User> users,
    IRepository<UserRole> userRoles,
    IRepository<Role> rolesRepository,
    IRepository<RolePermission> rolePermissions,
    IRepository<Permission> permissionsRepository,
    IRepository<UserActivityLog> activityLogs,
    IPasswordHashService passwordHasher,
    IAccessTokenIssuer accessTokens) : IRequestHandler<LoginCommand, LoginResponse?>
{
    public async Task<LoginResponse?> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var normalizedIdentifier = LoginIdentifier.Normalize(request.LoginIdentifier);
        var user = await users.FirstOrDefaultAsync(
            candidate => candidate.NormalizedLoginIdentifier == normalizedIdentifier, cancellationToken);
        if (user is null || !user.IsActive || string.IsNullOrEmpty(user.PasswordHash) ||
            !passwordHasher.Verify(user.PasswordHash, request.Password))
        {
            if (user is not null)
                await SaveLoginActivityAsync(user.Id, "login_failed", cancellationToken);
            return null;
        }

        var userRoleMappings = await userRoles.FindAsync(mapping => mapping.UserId == user.Id, cancellationToken);
        var roleIds = userRoleMappings.Select(mapping => mapping.RoleId).Distinct().ToArray();
        var assignedRoles = roleIds.Length == 0
            ? []
            : await rolesRepository.FindAsync(role => roleIds.Contains(role.Id), cancellationToken);
        var rolePermissionMappings = roleIds.Length == 0
            ? []
            : await rolePermissions.FindAsync(mapping => roleIds.Contains(mapping.RoleId), cancellationToken);
        var permissionIds = rolePermissionMappings.Select(mapping => mapping.PermissionId).Distinct().ToArray();
        var assignedPermissions = permissionIds.Length == 0
            ? []
            : await permissionsRepository.FindAsync(permission => permissionIds.Contains(permission.Id), cancellationToken);

        var roleNames = assignedRoles.Select(role => role.Name).Distinct().Order().ToArray();
        var permissionNames = assignedPermissions.Select(permission => permission.Name)
            .Distinct().Order(StringComparer.Ordinal).ToArray();

        var token = accessTokens.Issue(user, roleNames, permissionNames);
        await SaveLoginActivityAsync(user.Id, "login_succeeded", cancellationToken);
        return new LoginResponse(token.Token, "Bearer", token.ExpiresAtUtc,
            new LoginUser(user.Id, user.Name, user.LoginIdentifier, roleNames, permissionNames, user.MustChangePassword));
    }

    private async Task SaveLoginActivityAsync(Guid userId, string action, CancellationToken cancellationToken)
    {
        activityLogs.Add(new UserActivityLog
        {
            Id = Guid.NewGuid(),
            ActorUserId = userId,
            TargetUserId = userId,
            Action = action,
            CreatedAtUtc = DateTimeOffset.UtcNow
        });
        await activityLogs.SaveChangesAsync(cancellationToken);
    }
}
