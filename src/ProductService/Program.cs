using Microsoft.EntityFrameworkCore;
using ProductService;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ProductDb>(o => o.UseSqlite("Data Source=products.db"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<ProductDb>().Database.EnsureCreated();

var api = app.MapGroup("/api/products");

api.MapGet("/", async (ProductDb db) =>
    await db.Products.AsNoTracking().ToListAsync());

api.MapGet("/{id:int}", async (int id, ProductDb db) =>
    await db.Products.FindAsync(id) is { } p ? Results.Ok(p) : Results.NotFound());

api.MapPost("/", async (Product input, ProductDb db) =>
{
    db.Products.Add(input);
    await db.SaveChangesAsync();
    return Results.Created($"/api/products/{input.Id}", input);
});

api.MapPut("/{id:int}", async (int id, Product input, ProductDb db) =>
{
    var p = await db.Products.FindAsync(id);
    if (p is null) return Results.NotFound();

    p.Name = input.Name;
    p.Category = input.Category;
    p.Price = input.Price;
    p.Stock = input.Stock;
    await db.SaveChangesAsync();
    return Results.NoContent();
});

api.MapDelete("/{id:int}", async (int id, ProductDb db) =>
{
    var p = await db.Products.FindAsync(id);
    if (p is null) return Results.NotFound();

    db.Products.Remove(p);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();
