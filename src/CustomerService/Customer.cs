using Microsoft.EntityFrameworkCore;

namespace CustomerService;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string City { get; set; } = "";
}

public class CustomerDb(DbContextOptions<CustomerDb> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();

    // A couple of rows so the UI has something to show on first run.
    protected override void OnModelCreating(ModelBuilder b) =>
        b.Entity<Customer>().HasData(
            new Customer { Id = 1, Name = "Ayesha Khan",  Email = "ayesha@example.com", City = "Lahore" },
            new Customer { Id = 2, Name = "John Carter",  Email = "john@example.com",   City = "London" },
            new Customer { Id = 3, Name = "Mei Lin",      Email = "mei@example.com",    City = "Singapore" });
}
