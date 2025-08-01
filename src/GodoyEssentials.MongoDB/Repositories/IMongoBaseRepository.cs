using GodoyEssentials.Api.IoC;
using GodoyEssentials.Api.Primitives;
using MongoDB.Driver;
using System.Linq.Expressions;

namespace GodoyEssentials.MongoDB.Repositories;

public interface IMongoBaseRepository<TEntity> : IScopedService where TEntity : BaseEntity<TEntity>
{
    Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<IEnumerable<TEntity>> GetAllAsync(int skip, int take, CancellationToken cancellationToken = default);

    Task<IEnumerable<TEntity>> GetWhereAsync(Expression<Func<TEntity, bool>> condition, CancellationToken cancellationToken = default);

    Task<IEnumerable<TEntity>> GetWhereAsync(FilterDefinition<TEntity> condition, CancellationToken cancellationToken = default);

    Task<IEnumerable<TEntity>> GetWhereAsync(
        Expression<Func<TEntity, bool>> condition,
        int skip,
        int take,
        CancellationToken cancellationToken = default);

    Task<IEnumerable<TEntity>> GetWhereAsync(
        FilterDefinition<TEntity> condition,
        int skip,
        int take,
        CancellationToken cancellationToken = default);

    Task<TEntity> GetOneWhereAsync(Expression<Func<TEntity, bool>> condition, CancellationToken cancellationToken = default);

    Task<long> CountAsync(CancellationToken cancellationToken = default);

    Task<long> CountWhereAsync(Expression<Func<TEntity, bool>> condition, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> condition, CancellationToken cancellationToken = default);

    Task CreateAsync(TEntity entity, CancellationToken cancellationToken = default);

    Task CreateAsync(TEntity entity, IClientSessionHandle session, CancellationToken cancellationToken = default);

    Task CreateManyAsync(List<TEntity> entities, CancellationToken cancellationToken = default);

    Task CreateManyAsync(List<TEntity> entities, IClientSessionHandle session, CancellationToken cancellationToken = default);

    Task UpdateAsync(TEntity entity, CancellationToken cancellationToken = default);

    Task UpdateAsync(TEntity entity, IClientSessionHandle session, CancellationToken cancellationToken = default);

    Task UpdateManyAsync(List<TEntity> entities, CancellationToken cancellationToken = default);

    Task UpdateManyAsync(List<TEntity> entities, IClientSessionHandle session, CancellationToken cancellationToken = default);

    Task RemoveAsync(Ulid id, CancellationToken cancellationToken = default);

    Task RemoveAsync(Ulid id, IClientSessionHandle session, CancellationToken cancellationToken = default);

    Task RemoveManyAsync(List<Ulid> ids, CancellationToken cancellationToken = default);

    Task RemoveManyAsync(List<Ulid> ids, IClientSessionHandle session, CancellationToken cancellationToken = default);
}