using GodoyEssentials.MongoDB.Database;
using MongoDB.Driver;

namespace GodoyEssentials.MongoDB.Transactions;

public sealed class MongoUnitOfWork<TDbContext> : IMongoUnitOfWork<TDbContext>
    where TDbContext : MongoDbContext
{
    private readonly TDbContext _context;
    private readonly IMongoDatabase _database;
    private readonly IClientSessionHandle _session = null!;

    public MongoUnitOfWork(TDbContext context)
    {
        _context = context;
        _database = _context.Database;
        _session = _database.Client.StartSession();
    }

    public IClientSessionHandle BeginTransaction()
    {
        _session.StartTransaction();
        return _session;
    }

    public async Task CommitAsync()
    {
        try
        {
            await _session.CommitTransactionAsync();
        }
        catch (Exception)
        {
            await RollbackAsync();
            throw;
        }
    }

    public async Task RollbackAsync()
        => await _session.AbortTransactionAsync();

    public void Dispose()
    {
        _session.Dispose();
        GC.SuppressFinalize(this);
    }
}
