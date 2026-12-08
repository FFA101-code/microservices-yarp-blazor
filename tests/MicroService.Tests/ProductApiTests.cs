using System.Net;
using System.Net.Http.Json;
using ProductService;

namespace MicroService.Tests;

public class ProductApiTests
{
    private static readonly Product NewProduct = new() { Name = "Webcam", Category = "Accessories", Price = 59.90m, Stock = 12 };

    [Fact]
    public async Task List_returns_the_seeded_products()
    {
        using var factory = new ServiceFactory<ProductDb>();
        var client = factory.CreateClient();

        var products = await client.GetFromJsonAsync<List<Product>>("/api/products");

        Assert.Equal(4, products!.Count);
        Assert.Contains(products, p => p.Name == "USB-C Dock" && p.Stock == 30);
    }

    [Fact]
    public async Task Prices_keep_their_decimals_through_the_database_and_json()
    {
        using var factory = new ServiceFactory<ProductDb>();
        var client = factory.CreateClient();

        var seeded = await client.GetFromJsonAsync<Product>("/api/products/1");
        var response = await client.PostAsJsonAsync("/api/products", NewProduct);
        var created = await client.GetFromJsonAsync<Product>(response.Headers.Location);

        Assert.Equal(25.99m, seeded!.Price);
        Assert.Equal(59.90m, created!.Price);
    }

    [Fact]
    public async Task Get_by_unknown_id_returns_404()
    {
        using var factory = new ServiceFactory<ProductDb>();
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/products/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Post_creates_a_product_and_points_to_it()
    {
        using var factory = new ServiceFactory<ProductDb>();
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/products", NewProduct);
        var created = await response.Content.ReadFromJsonAsync<Product>();

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.True(created!.Id > 4, "a new product gets an id after the four seeded ones");
        Assert.Equal($"/api/products/{created.Id}", response.Headers.Location!.OriginalString);
    }

    [Fact]
    public async Task Put_updates_every_field()
    {
        using var factory = new ServiceFactory<ProductDb>();
        var client = factory.CreateClient();

        var response = await client.PutAsJsonAsync("/api/products/2", NewProduct);
        var updated = await client.GetFromJsonAsync<Product>("/api/products/2");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(("Webcam", "Accessories", 59.90m, 12), (updated!.Name, updated.Category, updated.Price, updated.Stock));
    }

    [Fact]
    public async Task Put_on_an_unknown_id_returns_404()
    {
        using var factory = new ServiceFactory<ProductDb>();
        var client = factory.CreateClient();

        var response = await client.PutAsJsonAsync("/api/products/999", NewProduct);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_removes_the_product()
    {
        using var factory = new ServiceFactory<ProductDb>();
        var client = factory.CreateClient();

        var response = await client.DeleteAsync("/api/products/4");
        var products = await client.GetFromJsonAsync<List<Product>>("/api/products");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(3, products!.Count);
        Assert.DoesNotContain(products, p => p.Id == 4);
    }

    [Fact]
    public async Task Each_test_host_has_its_own_database()
    {
        using var first = new ServiceFactory<ProductDb>();
        using var second = new ServiceFactory<ProductDb>();

        await first.CreateClient().DeleteAsync("/api/products/1");
        var untouched = await second.CreateClient().GetAsync("/api/products/1");

        Assert.Equal(HttpStatusCode.OK, untouched.StatusCode);
    }
}
