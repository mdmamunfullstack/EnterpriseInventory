using Inventory.Api.Data;
using Inventory.Api.Features.Products;
using Microsoft.EntityFrameworkCore;

namespace Inventory
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<InventoryDbContext>(options =>
                options.UseSqlite(builder.Configuration.GetConnectionString("InventoryDatabase")));
            builder.Services.AddScoped<CreateProductHandler>();
            builder.Services.AddScoped<GetProductsHandler>();
            builder.Services.AddScoped<GetProductByIdHandler>();
            builder.Services.AddScoped<UpdateProductHandler>();
            builder.Services.AddScoped<DeleteProductHandler>();
            builder.Services.AddHealthChecks()
                .AddCheck<InventoryDatabaseHealthCheck>("database");

            var app = builder.Build();

            await using (var scope = app.Services.CreateAsyncScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();
                await db.Database.EnsureCreatedAsync();
                await InventoryDbInitializer.SeedAsync(db);
            }

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();

            app.MapControllers();
            app.MapHealthChecks("/health");

            await app.RunAsync();
        }
    }
}
