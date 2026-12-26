using Inventory.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Api.Data;

public static class InventoryDbInitializer
{
    public static async Task SeedAsync(
        InventoryDbContext db,
        CancellationToken cancellationToken = default)
    {
        if (await db.Products.AnyAsync(cancellationToken))
        {
            return;
        }

        var createdUtc = DateTimeOffset.UtcNow;
        db.Products.AddRange(
            new Product
            {
                Name = "Wireless Mouse",
                Description = "Ergonomic wireless mouse",
                UnitPrice = 29.99m,
                Quantity = 45,
                CreatedUtc = createdUtc
            },
            new Product
            {
                Name = "Mechanical Keyboard",
                Description = "Compact mechanical keyboard",
                UnitPrice = 89.50m,
                Quantity = 18,
                CreatedUtc = createdUtc
            },
            new Product
            {
                Name = "USB-C Dock",
                Description = "Multi-port USB-C docking station",
                UnitPrice = 129.99m,
                Quantity = 12,
                CreatedUtc = createdUtc
            });

        await db.SaveChangesAsync(cancellationToken);
    }
}
