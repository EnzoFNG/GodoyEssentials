using GodoyEssentials.Api.Primitives;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GodoyEssentials.EFCore.Repositories;

public abstract class BaseRepository<TEntity, TContext> : IBaseRepository<TEntity>
    where TEntity : BaseEntity<TEntity>
    where TContext : DbContext
{
    protected readonly TContext DbContext;
    public DbSet<TEntity> DbSet { get; }

    protected BaseRepository(TContext dbContext)
    {
        DbContext = dbContext;
        DbSet = DbContext.Set<TEntity>();
    }

    #region Queries
    public async ValueTask<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await DbSet.ToListAsync(cancellationToken);
    }

    public async ValueTask<IEnumerable<TEntity>> GetAllAsync(int skip, int take, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async ValueTask<IEnumerable<TEntity>> GetWhereAsync(
        Expression<Func<TEntity, bool>> condition,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(condition)
            .ToListAsync(cancellationToken);
    }

    public async ValueTask<IEnumerable<TEntity>> GetWhereAsync(
        Expression<Func<TEntity, bool>> condition,
        int skip,
        int take,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
           .Where(condition)
           .Skip(skip)
           .Take(take)
           .ToListAsync(cancellationToken);
    }

    public async ValueTask<TEntity?> GetOneWhereAsync(
        Expression<Func<TEntity, bool>> condition,
        CancellationToken cancellationToken = default)
    {
        return await DbSet.FirstOrDefaultAsync(condition, cancellationToken);
    }

    public async ValueTask<bool> ExistsAsync(Expression<Func<TEntity, bool>> condition, CancellationToken cancellationToken = default)
    {
        return await DbSet.AnyAsync(condition, cancellationToken);
    }

    public async ValueTask<long> CountAsync(CancellationToken cancellationToken = default)
    {
        return await DbSet.LongCountAsync(cancellationToken);
    }

    public async ValueTask<long> CountWhereAsync(
        Expression<Func<TEntity, bool>> condition,
        CancellationToken cancellationToken = default)
    {
        return await DbSet.LongCountAsync(condition, cancellationToken);
    }
    #endregion

    #region Commands
    public async ValueTask CreateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        await DbSet.AddAsync(entity, cancellationToken);
    }

    public async ValueTask CreateManyAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default)
    {
        await DbSet.AddRangeAsync(entities, cancellationToken);
    }

    public void Update(TEntity entity)
    {
        DbSet.Update(entity);
    }

    public void UpdateMany(IEnumerable<TEntity> entities)
    {
        DbSet.UpdateRange(entities);
    }

    public void Remove(TEntity entity)
    {
        DbSet.Remove(entity);
    }

    public void RemoveMany(IEnumerable<TEntity> entities)
    {
        DbSet.RemoveRange(entities);
    }
    #endregion
}