using Microsoft.EntityFrameworkCore;
using VMCT.Domain.Entities;

namespace VMCT.Infrastructure.DbContext;

public sealed class VmctDbContext(DbContextOptions<VmctDbContext> options)
    : Microsoft.EntityFrameworkCore.DbContext(options)
{
    public DbSet<User> Users => Set<User>();
}
