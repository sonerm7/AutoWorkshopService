using AutoWorkshopService.Application.Options;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace AutoWorkshopService.Infrastructure.Mongo;

public class MongoContext
{
    public IMongoDatabase Database { get; }

    public MongoContext(IOptionsMonitor<MongoSettings> settings)
    {
        var client = new MongoClient(settings.CurrentValue.ConnectionString);
        Database = client.GetDatabase(settings.CurrentValue.Database);
    }
}
