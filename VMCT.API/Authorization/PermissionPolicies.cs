using Microsoft.AspNetCore.Authorization;
using VMCT.Application.Identity;

namespace VMCT.API.Authorization;

public static class PermissionPolicies
{
    public static void AddPermissionPolicies(AuthorizationOptions options)
    {
        foreach (var permission in PermissionNames.All)
            options.AddPolicy(permission, policy => policy.RequireClaim("permission", permission));
    }
}
