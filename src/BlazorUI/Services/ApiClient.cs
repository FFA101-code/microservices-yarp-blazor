using System.Net.Http.Json;

namespace BlazorUI.Services;

// Talks only to the gateway. It has no idea the two services exist,
// or which ports they run on.
public class ApiClient(HttpClient http)
{
    // --- Customers ---
    public async Task<List<Customer>> GetCustomersAsync() =>
        await http.GetFromJsonAsync<List<Customer>>("api/customers") ?? [];

    public Task AddCustomerAsync(Customer c) =>
        http.PostAsJsonAsync("api/customers", c);

    public Task DeleteCustomerAsync(int id) =>
        http.DeleteAsync($"api/customers/{id}");

    // --- Products ---
    public async Task<List<Product>> GetProductsAsync() =>
        await http.GetFromJsonAsync<List<Product>>("api/products") ?? [];

    public Task AddProductAsync(Product p) =>
        http.PostAsJsonAsync("api/products", p);

    public Task DeleteProductAsync(int id) =>
        http.DeleteAsync($"api/products/{id}");
}
