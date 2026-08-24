using InventoryApiDemo.Application.Products;
using Microsoft.AspNetCore.Mvc;

namespace InventoryApiDemo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(
    IProductService productService,
    ILogger<ProductsController> logger)
    {
        _productService = productService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProductDto>>> GetAll(
        CancellationToken cancellationToken)
    {
        var products =
            await _productService.GetAllAsync(cancellationToken);

        return Ok(products);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var product =
            await _productService.GetByIdAsync(
                id,
                cancellationToken);

        if (product is null)
        {
            return NotFound();
        }

        return Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create(
        CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        var product =
            await _productService.CreateAsync(
                request,
                cancellationToken);

        _logger.LogInformation(
    "Product {ProductId} created with name {ProductName}",
    product.Id,
    product.Name);

        return CreatedAtAction(
            nameof(GetById),
            new { id = product.Id },
            product);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        var updated =
            await _productService.UpdateAsync(
                id,
                request,
                cancellationToken);

        if (!updated)
        {
            return NotFound();
        }

        _logger.LogInformation(
    "Product {ProductId} updated",
    id);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        var deleted =
            await _productService.DeleteAsync(
                id,
                cancellationToken);

        if (!deleted)
        {
            return NotFound();
        }

        _logger.LogInformation(
    "Product {ProductId} deleted",
    id);

        return NoContent();
    }
}