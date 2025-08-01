using GodoyEssentials.Api.IoC;
using GodoyEssentials.MongoDB.Database;
using MongoDB.Driver;

namespace GodoyEssentials.MongoDB.Transactions;

public interface IMongoUnitOfWork<TDbContext> : IDisposable, IScopedService
    where TDbContext : MongoDbContext
{
    IClientSessionHandle BeginTransaction();
    Task CommitAsync();
    Task RollbackAsync();
}