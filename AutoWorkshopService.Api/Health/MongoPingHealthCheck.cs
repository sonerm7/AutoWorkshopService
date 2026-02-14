using AutoWorkshopService.Application.Options;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace AutoWorkshopService.Api.Health;

public class MongoPingHealthCheck : IHealthCheck
{
    private readonly IOptionsMonitor<MongoSettings> _mongo;

    public MongoPingHealthCheck(IOptionsMonitor<MongoSettings> mongo)
    {
        _mongo = mongo;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            var client = new MongoClient(_mongo.CurrentValue.ConnectionString);
            using var cursor = await client.ListDatabaseNamesAsync(cancellationToken);
            await cursor.FirstOrDefaultAsync(cancellationToken);
            return HealthCheckResult.Healthy("MongoDB reachable.");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("MongoDB not reachable.", ex);
        }
    }
}
