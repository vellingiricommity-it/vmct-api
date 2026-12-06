using VMCT.Infrastructure.Interfaces.UnitOfWork;
using VMCT.Infrastructure.DbContext;

namespace VMCT.Infrastructure.Repository.UnitOfWork;

public sealed class UnitOfWork(VmctDbContext dbContext) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}
