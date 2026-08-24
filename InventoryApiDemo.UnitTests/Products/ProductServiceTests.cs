using InventoryApiDemo.Application.Common.Exceptions;
using InventoryApiDemo.Application.Products;
using InventoryApiDemo.Domain.Entities;
using InventoryApiDemo.UnitTests.Fakes;

namespace InventoryApiDemo.UnitTests.Products;

public class ProductServiceTests
{
    [Fact]
    public async Task GetByIdAsync_WhenProductExists_ReturnsProduct()
    {
        // Arrange
        var repository = new FakeProductRepository(
        [
            new Product
            {
                Id = 1,
                Name = "Wireless Keyboard",
                Price = 1499,
                StockQuantity = 25
            }
        ]);

        var service = new ProductService(repository);

        // Act
        var result = await service.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Wireless Keyboard", result.Name);
    }

    [Fact]
    public async Task GetByIdAsync_WhenProductDoesNotExist_ReturnsNull()
    {
        // Arrange
        var repository = new FakeProductRepository();
        var service = new ProductService(repository);

        // Act
        var result = await service.GetByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_WhenProductIsValid_CreatesProduct()
    {
        // Arrange
        var repository = new FakeProductRepository();
        var service = new ProductService(repository);

        var request = new CreateProductRequest
        {
            Name = "USB C Hub",
            Description = "7 in 1 USB C hub",
            Price = 1999,
            StockQuantity = 10
        };

        // Act
        var result = await service.CreateAsync(request);

        // Assert
        Assert.Equal(1, result.Id);
        Assert.Equal("USB C Hub", result.Name);
        Assert.Equal(1999, result.Price);
        Assert.Equal(10, result.StockQuantity);
    }

    [Fact]
    public async Task CreateAsync_WhenNameAlreadyExists_ThrowsDuplicateProductException()
    {
        // Arrange
        var repository = new FakeProductRepository(
        [
            new Product
            {
                Id = 1,
                Name = "Wireless Keyboard",
                Price = 1499,
                StockQuantity = 25
            }
        ]);

        var service = new ProductService(repository);

        var request = new CreateProductRequest
        {
            Name = "Wireless Keyboard",
            Price = 999,
            StockQuantity = 5
        };

        // Act
        var action = async () => await service.CreateAsync(request);

        // Assert
        await Assert.ThrowsAsync<DuplicateProductException>(action);
    }

    [Fact]
    public async Task UpdateAsync_WhenProductDoesNotExist_ReturnsFalse()
    {
        // Arrange
        var repository = new FakeProductRepository();
        var service = new ProductService(repository);

        var request = new UpdateProductRequest
        {
            Name = "Updated Product",
            Price = 1000,
            StockQuantity = 10
        };

        // Act
        var result = await service.UpdateAsync(999, request);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task DeleteAsync_WhenProductExists_DeletesProduct()
    {
        // Arrange
        var repository = new FakeProductRepository(
        [
            new Product
            {
                Id = 1,
                Name = "Wireless Mouse",
                Price = 799,
                StockQuantity = 40
            }
        ]);

        var service = new ProductService(repository);

        // Act
        var deleted = await service.DeleteAsync(1);

        // Assert
        Assert.True(deleted);

        var product = await service.GetByIdAsync(1);

        Assert.Null(product);
    }
}