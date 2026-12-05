using CustomerService;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<CustomerDb>(o => o.UseSqlite("Data Source=customers.db"));

var app = builder.Build();

// Create the SQLite file (with seed rows) on first run.
using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<CustomerDb>().Database.EnsureCreated();

var api = app.MapGroup("/api/customers");

api.MapGet("/", async (CustomerDb db) =>
    await db.Customers.AsNoTracking().ToListAsync());

api.MapGet("/{id:int}", async (int id, CustomerDb db) =>
    await db.Customers.FindAsync(id) is { } c ? Results.Ok(c) : Results.NotFound());

api.MapPost("/", async (Customer input, CustomerDb db) =>
{
    db.Customers.Add(input);
    await db.SaveChangesAsync();
    return Results.Created($"/api/customers/{input.Id}", input);
});

api.MapPut("/{id:int}", async (int id, Customer input, CustomerDb db) =>
{
    var c = await db.Customers.FindAsync(id);
    if (c is null) return Results.NotFound();

    c.Name = input.Name;
    c.Email = input.Email;
    c.City = input.City;
    await db.SaveChangesAsync();
    return Results.NoContent();
});

api.MapDelete("/{id:int}", async (int id, CustomerDb db) =>
{
    var c = await db.Customers.FindAsync(id);
    if (c is null) return Results.NotFound();

    db.Customers.Remove(c);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();
