using InventoryApiDemo.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventoryApiDemo.Infrastructure.Persistence;

public class InventoryDbContext : DbContext
{
	public InventoryDbContext(
		DbContextOptions<InventoryDbContext> options)
		: base(options)
	{
	}

	public DbSet<Product> Products => Set<Product>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		modelBuilder.Entity<Product>().HasData(
	new Product
	{
		Id = 1,
		Name = "Wireless Keyboard",
		Description = "Compact wireless keyboard",
		Price = 1499.00m,
		StockQuantity = 25,
		CreatedAt = new DateTime(2026, 8, 1, 0, 0, 0, DateTimeKind.Utc)
	},
	new Product
	{
		Id = 2,
		Name = "Wireless Mouse",
		Description = "Ergonomic wireless mouse",
		Price = 799.00m,
		StockQuantity = 40,
		CreatedAt = new DateTime(2026, 8, 1, 0, 0, 0, DateTimeKind.Utc)
	},
	new Product
	{
		Id = 3,
		Name = "Laptop Stand",
		Description = "Adjustable aluminium laptop stand",
		Price = 1299.00m,
		StockQuantity = 15,
		CreatedAt = new DateTime(2026, 8, 1, 0, 0, 0, DateTimeKind.Utc)
	});

		modelBuilder.Entity<Product>(entity =>
		{
			entity.HasKey(x => x.Id);

			entity.Property(x => x.Name)
				.HasMaxLength(100)
				.IsRequired();

			entity.Property(x => x.Description)
				.HasMaxLength(500);

			entity.Property(x => x.Price)
				.HasPrecision(18, 2);

			entity.Property(x => x.CreatedAt)
				.IsRequired();

			entity.HasIndex(x => x.Name)
	.IsUnique();
		});
	}
}