using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MicroService.Tests;

/// <summary>
/// Starts one service in memory with its real endpoints and EF Core model, but on a private
/// in-memory SQLite database, so every test begins with the seed rows and nothing else.
/// </summary>
public sealed class ServiceFactory<TDb> : WebApplicationFactory<TDb> where TDb : DbContext
{
    // An in-memory SQLite database lives only as long as one connection to it stays open.
    private readonly SqliteConnection _connection = new("Data Source=:memory:");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        _connection.Open();

        builder.ConfigureServices(services =>
        {
            // Drop the service's own "Data Source=xxx.db" registration, then point it at the test database.
            var registered = services
                .Where(d => d.ServiceType.IsGenericType
                    ? d.ServiceType.GenericTypeArguments.Contains(typeof(TDb))
                    : d.ServiceType == typeof(TDb))
                .ToList();
            foreach (var descriptor in registered) services.Remove(descriptor);

            services.AddDbContext<TDb>(o => o.UseSqlite(_connection));
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing) _connection.Dispose();
    }
}
