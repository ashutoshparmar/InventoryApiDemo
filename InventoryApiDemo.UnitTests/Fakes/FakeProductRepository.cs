using InventoryApiDemo.Application.Abstractions;
using InventoryApiDemo.Domain.Entities;

namespace InventoryApiDemo.UnitTests.Fakes;

public class FakeProductRepository : IProductRepository
{
    private readonly List<Product> _products = new();

    public FakeProductRepository(IEnumerable<Product>? products = null)
    {
        if (products is not null)
        {
            _products.AddRange(products);
        }
    }

    public Task<IReadOnlyList<Product>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Product> result = _products
            .OrderBy(x => x.Name)
            .ToList();

        return Task.FromResult(result);
    }

    public Task<Product?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var product = _products.FirstOrDefault(x => x.Id == id);

        return Task.FromResult(product);
    }

    public Task AddAsync(
        Product product,
        CancellationToken cancellationToken = default)
    {
        product.Id = _products.Count == 0
            ? 1
            : _products.Max(x => x.Id) + 1;

        _products.Add(product);

        return Task.CompletedTask;
    }

    public void Update(Product product)
    {
        // Entity is already referenced in our in-memory collection.
    }

    public void Delete(Product product)
    {
        _products.Remove(product);
    }

    public Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(1);
    }

    public Task<bool> ExistsByNameAsync(
        string name,
        int? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        var exists = _products.Any(x =>
            x.Name.Equals(name, StringComparison.OrdinalIgnoreCase)
            && (!excludeId.HasValue || x.Id != excludeId.Value));

        return Task.FromResult(exists);
    }
}