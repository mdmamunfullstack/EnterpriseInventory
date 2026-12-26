using System.Net;
using System.Net.Http.Json;
using Inventory.Api.Data;
using Inventory.Api.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Inventory.Api.Tests;

public class UnitTest1
{
    [Fact]
    public async Task Create_product_returns_created()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        using var factory = new WebApplicationFactory<Inventory.Program>()
            .WithWebHostBuilder(builder => builder.ConfigureServices(services =>
            {
                services.RemoveAll<InventoryDbContext>();
                services.RemoveAll<DbContextOptions<InventoryDbContext>>();
                services.AddDbContext<InventoryDbContext>(options => options.UseSqlite(connection));
            }));
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/products", new CreateProductRequest(
            "Test Product",
            "Created by an integration test",
            12.50m,
            7));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var product = await response.Content.ReadFromJsonAsync<Product>();
        Assert.NotNull(product);
        Assert.True(product.Id > 0);
        Assert.Equal("Test Product", product.Name);
        Assert.Equal("Created by an integration test", product.Description);
        Assert.Equal(12.50m, product.UnitPrice);
        Assert.Equal(7, product.Quantity);
        Assert.NotEqual(default, product.CreatedUtc);
    }
}
