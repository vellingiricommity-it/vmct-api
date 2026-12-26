using Microsoft.EntityFrameworkCore;
using VMCT.Domain.Entities;

namespace VMCT.Infrastructure.DbContext;

public sealed class VmctDbContext(DbContextOptions<VmctDbContext> options)
    : Microsoft.EntityFrameworkCore.DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<UserActivityLog> UserActivityLogs => Set<UserActivityLog>();
}
