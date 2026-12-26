namespace Inventory.Api.Models;

public sealed class Product
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public string? Description { get; set; }

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    public DateTimeOffset CreatedUtc { get; set; }
}

public sealed record CreateProductRequest(
    string Name,
    string? Description,
    decimal UnitPrice,
    int Quantity);

public sealed record UpdateProductRequest(
    string Name,
    string? Description,
    decimal UnitPrice,
    int Quantity);
