using Inventory.Api.Data;
using Inventory.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Api.Features.Products;

public sealed record CreateProductCommand(CreateProductRequest Request);
public sealed record GetProductsQuery;
public sealed record GetProductByIdQuery(int Id);
public sealed record UpdateProductCommand(int Id, UpdateProductRequest Request);
public sealed record DeleteProductCommand(int Id);

public sealed class CreateProductHandler(InventoryDbContext db)
{
    public async Task<Product> HandleAsync(CreateProductCommand command, CancellationToken cancellationToken)
    {
        var product = new Product
        {
            Name = command.Request.Name,
            Description = command.Request.Description,
            UnitPrice = command.Request.UnitPrice,
            Quantity = command.Request.Quantity,
            CreatedUtc = DateTimeOffset.UtcNow
        };

        db.Products.Add(product);
        await db.SaveChangesAsync(cancellationToken);
        return product;
    }
}

public sealed class GetProductsHandler(InventoryDbContext db)
{
    public Task<List<Product>> HandleAsync(GetProductsQuery query, CancellationToken cancellationToken) =>
        db.Products.AsNoTracking().OrderBy(product => product.Id).ToListAsync(cancellationToken);
}

public sealed class GetProductByIdHandler(InventoryDbContext db)
{
    public Task<Product?> HandleAsync(GetProductByIdQuery query, CancellationToken cancellationToken) =>
        db.Products.AsNoTracking().FirstOrDefaultAsync(product => product.Id == query.Id, cancellationToken);
}

public sealed class UpdateProductHandler(InventoryDbContext db)
{
    public async Task<Product?> HandleAsync(UpdateProductCommand command, CancellationToken cancellationToken)
    {
        var product = await db.Products.FindAsync([command.Id], cancellationToken);
        if (product is null)
        {
            return null;
        }

        product.Name = command.Request.Name;
        product.Description = command.Request.Description;
        product.UnitPrice = command.Request.UnitPrice;
        product.Quantity = command.Request.Quantity;

        await db.SaveChangesAsync(cancellationToken);
        return product;
    }
}

public sealed class DeleteProductHandler(InventoryDbContext db)
{
    public async Task<bool> HandleAsync(DeleteProductCommand command, CancellationToken cancellationToken)
    {
        var product = await db.Products.FindAsync([command.Id], cancellationToken);
        if (product is null)
        {
            return false;
        }

        db.Products.Remove(product);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
