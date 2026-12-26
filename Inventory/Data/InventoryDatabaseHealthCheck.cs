using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Inventory.Api.Data;

public sealed class InventoryDatabaseHealthCheck(InventoryDbContext db) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        var canConnect = await db.Database.CanConnectAsync(cancellationToken);
        return canConnect
            ? HealthCheckResult.Healthy()
            : HealthCheckResult.Unhealthy("The inventory database is unavailable.");
    }
}
