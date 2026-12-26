using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using VMCT.Application.Common.Persistence;
using VMCT.Infrastructure.DbContext;

namespace VMCT.Infrastructure.Repository;

public sealed class Repository<TEntity>(VmctDbContext dbContext) : IRepository<TEntity>
    where TEntity : class
{
    public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken) =>
        await dbContext.Set<TEntity>().ToArrayAsync(cancellationToken);

    public async Task<IReadOnlyList<TEntity>> FindAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken) =>
        await dbContext.Set<TEntity>().Where(predicate).ToArrayAsync(cancellationToken);

    public Task<TEntity?> FirstOrDefaultAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken) =>
        dbContext.Set<TEntity>().FirstOrDefaultAsync(predicate, cancellationToken);

    public Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken) =>
        dbContext.Set<TEntity>().AnyAsync(predicate, cancellationToken);

    public void Add(TEntity entity) => dbContext.Set<TEntity>().Add(entity);

    public void AddRange(IEnumerable<TEntity> entities) => dbContext.Set<TEntity>().AddRange(entities);

    public void RemoveRange(IEnumerable<TEntity> entities) => dbContext.Set<TEntity>().RemoveRange(entities);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken) =>
        dbContext.SaveChangesAsync(cancellationToken);
}
