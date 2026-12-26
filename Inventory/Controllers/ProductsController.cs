using Inventory.Api.Features.Products;
using Inventory.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProductsController(
    CreateProductHandler createProduct,
    GetProductsHandler getProducts,
    GetProductByIdHandler getProductById,
    UpdateProductHandler updateProduct,
    DeleteProductHandler deleteProduct) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Product>>> GetAll(CancellationToken cancellationToken)
    {
        var products = await getProducts.HandleAsync(new GetProductsQuery(), cancellationToken);
        return Ok(products);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Product>> GetById(int id, CancellationToken cancellationToken)
    {
        var product = await getProductById.HandleAsync(new GetProductByIdQuery(id), cancellationToken);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<Product>> Create(
        CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        var product = await createProduct.HandleAsync(new CreateProductCommand(request), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Product>> Update(
        int id,
        UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        var product = await updateProduct.HandleAsync(new UpdateProductCommand(id, request), cancellationToken);
        return product is null ? NotFound() : Ok(product);
    }

    //[HttpDelete("{id:int}")]
    //public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    //{
    //    var deleted = await deleteProduct.HandleAsync(new DeleteProductCommand(id), cancellationToken);
    //    return deleted ? NoContent() : NotFound();
    //}
}
