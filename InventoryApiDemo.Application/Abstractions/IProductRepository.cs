using InventoryApiDemo.Domain.Entities;

namespace InventoryApiDemo.Application.Abstractions;

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<Product?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Product product,
        CancellationToken cancellationToken = default);

    void Update(Product product);

    void Delete(Product product);

    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByNameAsync(
    string name,
    int? excludeId = null,
    CancellationToken cancellationToken = default);
}