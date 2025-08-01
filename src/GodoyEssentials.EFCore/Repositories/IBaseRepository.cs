using GodoyEssentials.Api.IoC;
using GodoyEssentials.Api.Primitives;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GodoyEssentials.EFCore.Repositories;

public interface IBaseRepository<TEntity> : IScopedService where TEntity : BaseEntity<TEntity>
{
    public DbSet<TEntity> DbSet { get; }

    ValueTask<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);

    ValueTask<IEnumerable<TEntity>> GetAllAsync(int skip, int take, CancellationToken cancellationToken = default);

    ValueTask<IEnumerable<TEntity>> GetWhereAsync(Expression<Func<TEntity, bool>> condition, CancellationToken cancellationToken = default);

    ValueTask<IEnumerable<TEntity>> GetWhereAsync(
        Expression<Func<TEntity, bool>> condition,
        int skip,
        int take,
        CancellationToken cancellationToken = default);

    ValueTask<TEntity?> GetOneWhereAsync(Expression<Func<TEntity, bool>> condition, CancellationToken cancellationToken = default);

    ValueTask<long> CountAsync(CancellationToken cancellationToken = default);

    ValueTask<long> CountWhereAsync(Expression<Func<TEntity, bool>> condition, CancellationToken cancellationToken = default);

    ValueTask<bool> ExistsAsync(Expression<Func<TEntity, bool>> condition, CancellationToken cancellationToken = default);

    ValueTask CreateAsync(TEntity entity, CancellationToken cancellationToken = default);

    ValueTask CreateManyAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default);

    void Update(TEntity entity);

    void UpdateMany(IEnumerable<TEntity> entities);

    void Remove(TEntity entity);

    void RemoveMany(IEnumerable<TEntity> entities);
}