using GodoyEssentials.Api.Primitives;
using GodoyEssentials.MongoDB.Database;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Linq.Expressions;

namespace GodoyEssentials.MongoDB.Repositories;

public class MongoBaseRepository<TEntity, TContext> : IMongoBaseRepository<TEntity>
    where TEntity : BaseEntity<TEntity>
    where TContext : MongoDbContext
{
    private readonly TContext _context;
    protected readonly IMongoCollection<TEntity> _collection;

    public MongoBaseRepository(TContext context)
    {
        _context = context;
        _collection = _context!.Database.GetCollection<TEntity>(MongoDbContext.GetCollectionName(typeof(TEntity)));
    }

    #region Queries
    public virtual async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _collection
            .Find(_ => true)
            .ToListAsync(cancellationToken);
    }

    public virtual async Task<IEnumerable<TEntity>> GetAllAsync(int skip, int take, CancellationToken cancellationToken = default)
    {
        return await _collection
            .Find(_ => true)
            .Skip(skip)
            .Limit(take)
            .ToListAsync(cancellationToken);
    }

    public virtual async Task<TEntity> GetOneWhereAsync(Expression<Func<TEntity, bool>> condition, CancellationToken cancellationToken = default)
    {
        return await _collection
            .Find(condition)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public virtual async Task<IEnumerable<TEntity>> GetWhereAsync(
        Expression<Func<TEntity, bool>> condition,
        CancellationToken cancellationToken = default)
    {
        return await _collection
            .Find(condition)
            .ToListAsync(cancellationToken);
    }

    public virtual async Task<IEnumerable<TEntity>> GetWhereAsync(
        FilterDefinition<TEntity> condition,
        CancellationToken cancellationToken = default)
    {
        return await _collection
            .Find(condition)
            .ToListAsync(cancellationToken);
    }

    public virtual async Task<IEnumerable<TEntity>> GetWhereAsync(
        Expression<Func<TEntity, bool>> condition,
        int skip,
        int take,
        CancellationToken cancellationToken = default)
    {
        return await _collection
            .Find(condition)
            .Skip(skip)
            .Limit(take)
            .ToListAsync(cancellationToken);
    }

    public virtual async Task<IEnumerable<TEntity>> GetWhereAsync(
        FilterDefinition<TEntity> condition,
        int skip,
        int take,
        CancellationToken cancellationToken = default)
    {
        return await _collection
            .Find(condition)
            .Skip(skip)
            .Limit(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<long> CountAsync(CancellationToken cancellationToken = default)
    {
        return await _collection.CountDocumentsAsync(new BsonDocument(), cancellationToken: cancellationToken);
    }

    public async Task<long> CountWhereAsync(Expression<Func<TEntity, bool>> condition, CancellationToken cancellationToken = default)
    {
        return await _collection.CountDocumentsAsync(condition, cancellationToken: cancellationToken);
    }

    public async Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> condition, CancellationToken cancellationToken = default)
    {
        return await _collection
            .Find(condition)
            .AnyAsync(cancellationToken);
    }
    #endregion

    #region Commands
    public async Task CreateAsync(TEntity entity, IClientSessionHandle session, CancellationToken cancellationToken = default)
        => await _collection.InsertOneAsync(session, entity, cancellationToken: cancellationToken);

    public async Task CreateAsync(TEntity entity, CancellationToken cancellationToken = default)
       => await _collection.InsertOneAsync(entity, cancellationToken: cancellationToken);

    public async Task CreateManyAsync(List<TEntity> entities, CancellationToken cancellationToken = default)
       => await _collection.InsertManyAsync(entities, cancellationToken: cancellationToken);

    public async Task CreateManyAsync(List<TEntity> entities, IClientSessionHandle session, CancellationToken cancellationToken = default)
        => await _collection.InsertManyAsync(session, entities, cancellationToken: cancellationToken);

    public async Task UpdateAsync(TEntity entity, IClientSessionHandle session, CancellationToken cancellationToken = default)
    {
        var filter = Builders<TEntity>.Filter.Eq(x => x.Id, entity.Id);

        await _collection.ReplaceOneAsync(session, filter, entity, cancellationToken: cancellationToken);
    }

    public async Task UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        var filter = Builders<TEntity>.Filter.Eq(x => x.Id, entity.Id);

        await _collection.ReplaceOneAsync(filter, entity, cancellationToken: cancellationToken);
    }

    public async Task UpdateManyAsync(List<TEntity> entities, CancellationToken cancellationToken = default)
    {
        var filter = Builders<TEntity>.Filter.In(x => x.Id, entities.Select(e => e.Id));

        foreach (var entity in entities)
            await _collection.ReplaceOneAsync(filter, entity, cancellationToken: cancellationToken);
    }

    public async Task UpdateManyAsync(List<TEntity> entities, IClientSessionHandle session, CancellationToken cancellationToken = default)
    {
        var filter = Builders<TEntity>.Filter.In(x => x.Id, entities.Select(e => e.Id));

        foreach (var entity in entities)
            await _collection.ReplaceOneAsync(session, filter, entity, cancellationToken: cancellationToken);
    }

    public async Task RemoveAsync(Ulid id, CancellationToken cancellationToken = default)
    {
        var filter = Builders<TEntity>.Filter.Eq(x => x.Id, id);

        await _collection.DeleteOneAsync(filter, cancellationToken: cancellationToken);
    }

    public async Task RemoveAsync(Ulid id, IClientSessionHandle session, CancellationToken cancellationToken = default)
    {
        var filter = Builders<TEntity>.Filter.Eq(x => x.Id, id);

        await _collection.DeleteOneAsync(session, filter, cancellationToken: cancellationToken);
    }

    public async Task RemoveManyAsync(List<Ulid> ids, CancellationToken cancellationToken = default)
    {
        var filter = Builders<TEntity>.Filter.In(x => x.Id, ids);

        await _collection.DeleteManyAsync(filter, cancellationToken: cancellationToken);
    }

    public async Task RemoveManyAsync(List<Ulid> ids, IClientSessionHandle session, CancellationToken cancellationToken = default)
    {
        var filter = Builders<TEntity>.Filter.In(x => x.Id, ids);

        await _collection.DeleteManyAsync(session, filter, cancellationToken: cancellationToken);
    }
    #endregion
}