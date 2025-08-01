using GodoyEssentials.MongoDB.Attributes;
using MongoDB.Driver;

namespace GodoyEssentials.MongoDB.Database;

public abstract class MongoDbContext : IDisposable
{
    protected readonly IMongoDbSettings _mongoDbSettings;

    public MongoDbContext(IMongoDbSettings mongoDbSettings)
    {
        _mongoDbSettings = mongoDbSettings;

        try
        {
            Database = new MongoClient(_mongoDbSettings.ConnectionString)
                .GetDatabase(_mongoDbSettings.DatabaseName);
        }
        catch (Exception ex)
        {
            throw new Exception("Unable to connect to the server.", ex);
        }
    }

    public IMongoDatabase Database { get; } = null!;

    public static string GetCollectionName(Type documentType)
    {
        return ((BsonCollectionAttribute)documentType.GetCustomAttributes(
                typeof(BsonCollectionAttribute),
                true)
            .FirstOrDefault()!)?.CollectionName!;
    }

    public void Dispose()
        => GC.SuppressFinalize(this);
}