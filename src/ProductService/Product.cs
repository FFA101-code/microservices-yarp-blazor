using Microsoft.EntityFrameworkCore;

namespace ProductService;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal Price { get; set; }
    public int Stock { get; set; }
}

public class ProductDb(DbContextOptions<ProductDb> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder b) =>
        b.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Wireless Mouse", Category = "Accessories", Price = 25.99m,   Stock = 120 },
            new Product { Id = 2, Name = "Mechanical Keyboard", Category = "Accessories", Price = 89.50m, Stock = 45 },
            new Product { Id = 3, Name = "27\" Monitor",   Category = "Displays",    Price = 219.00m, Stock = 18 },
            new Product { Id = 4, Name = "USB-C Dock",     Category = "Accessories", Price = 149.99m, Stock = 30 });
}
