using InventoryApiDemo.Application.Abstractions;
using InventoryApiDemo.Domain.Entities;
using InventoryApiDemo.Application.Common.Exceptions;

namespace InventoryApiDemo.Application.Products;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<IReadOnlyList<ProductDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var products =
            await _productRepository.GetAllAsync(cancellationToken);

        return products
            .Select(MapToDto)
            .ToList();
    }

    public async Task<ProductDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var product =
            await _productRepository.GetByIdAsync(
                id,
                cancellationToken);

        return product is null
            ? null
            : MapToDto(product);
    }

    public async Task<ProductDto> CreateAsync(
    CreateProductRequest request,
    CancellationToken cancellationToken = default)
    {
        var name = request.Name.Trim();

        var alreadyExists =
            await _productRepository.ExistsByNameAsync(
                name,
                cancellationToken: cancellationToken);

        if (alreadyExists)
        {
            throw new DuplicateProductException(name);
        }

        var product = new Product
        {
            Name = name,
            Description = request.Description?.Trim(),
            Price = request.Price,
            StockQuantity = request.StockQuantity,
            CreatedAt = DateTime.UtcNow
        };

        await _productRepository.AddAsync(
            product,
            cancellationToken);

        await _productRepository.SaveChangesAsync(
            cancellationToken);

        return MapToDto(product);
    }

    public async Task<bool> UpdateAsync(
    int id,
    UpdateProductRequest request,
    CancellationToken cancellationToken = default)
    {
        var product =
            await _productRepository.GetByIdAsync(
                id,
                cancellationToken);

        if (product is null)
        {
            return false;
        }

        var name = request.Name.Trim();

        var duplicateExists =
            await _productRepository.ExistsByNameAsync(
                name,
                excludeId: id,
                cancellationToken: cancellationToken);

        if (duplicateExists)
        {
            throw new DuplicateProductException(name);
        }

        product.Name = name;
        product.Description = request.Description?.Trim();
        product.Price = request.Price;
        product.StockQuantity = request.StockQuantity;

        _productRepository.Update(product);

        await _productRepository.SaveChangesAsync(
            cancellationToken);

        return true;
    }

    public async Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var product =
            await _productRepository.GetByIdAsync(
                id,
                cancellationToken);

        if (product is null)
        {
            return false;
        }

        _productRepository.Delete(product);

        await _productRepository.SaveChangesAsync(
            cancellationToken);

        return true;
    }

    private static ProductDto MapToDto(Product product)
    {
        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            CreatedAt = product.CreatedAt
        };
    }
}