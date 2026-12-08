using System.Net;
using System.Net.Http.Json;
using CustomerService;

namespace MicroService.Tests;

public class CustomerApiTests
{
    private static readonly Customer NewCustomer = new() { Name = "Lena Vogel", Email = "lena@example.com", City = "Dresden" };

    [Fact]
    public async Task List_returns_the_seeded_customers()
    {
        using var factory = new ServiceFactory<CustomerDb>();
        var client = factory.CreateClient();

        var customers = await client.GetFromJsonAsync<List<Customer>>("/api/customers");

        Assert.Equal(new[] { "Ayesha Khan", "John Carter", "Mei Lin" }, customers!.Select(c => c.Name).Order());
    }

    [Fact]
    public async Task Get_by_id_returns_one_customer()
    {
        using var factory = new ServiceFactory<CustomerDb>();
        var client = factory.CreateClient();

        var customer = await client.GetFromJsonAsync<Customer>("/api/customers/2");

        Assert.Equal("John Carter", customer!.Name);
        Assert.Equal("London", customer.City);
    }

    [Fact]
    public async Task Get_by_unknown_id_returns_404()
    {
        using var factory = new ServiceFactory<CustomerDb>();
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/customers/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Get_with_a_non_numeric_id_does_not_match_the_route()
    {
        using var factory = new ServiceFactory<CustomerDb>();
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/customers/abc");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Post_creates_a_customer_and_points_to_it()
    {
        using var factory = new ServiceFactory<CustomerDb>();
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/customers", NewCustomer);
        var created = await response.Content.ReadFromJsonAsync<Customer>();

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.True(created!.Id > 3, "a new customer gets an id after the three seeded ones");
        Assert.Equal($"/api/customers/{created.Id}", response.Headers.Location!.OriginalString);

        var stored = await client.GetFromJsonAsync<Customer>(response.Headers.Location);
        Assert.Equal("lena@example.com", stored!.Email);
    }

    [Fact]
    public async Task Put_updates_every_field()
    {
        using var factory = new ServiceFactory<CustomerDb>();
        var client = factory.CreateClient();

        var response = await client.PutAsJsonAsync("/api/customers/1", NewCustomer);
        var updated = await client.GetFromJsonAsync<Customer>("/api/customers/1");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(1, updated!.Id);
        Assert.Equal(("Lena Vogel", "lena@example.com", "Dresden"), (updated.Name, updated.Email, updated.City));
    }

    [Fact]
    public async Task Put_on_an_unknown_id_returns_404_and_creates_nothing()
    {
        using var factory = new ServiceFactory<CustomerDb>();
        var client = factory.CreateClient();

        var response = await client.PutAsJsonAsync("/api/customers/999", NewCustomer);
        var customers = await client.GetFromJsonAsync<List<Customer>>("/api/customers");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(3, customers!.Count);
    }

    [Fact]
    public async Task Delete_removes_the_customer()
    {
        using var factory = new ServiceFactory<CustomerDb>();
        var client = factory.CreateClient();

        var response = await client.DeleteAsync("/api/customers/3");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/api/customers/3")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.DeleteAsync("/api/customers/3")).StatusCode);
    }

    [Fact]
    public async Task The_customer_service_does_not_serve_products()
    {
        using var factory = new ServiceFactory<CustomerDb>();
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/products");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
