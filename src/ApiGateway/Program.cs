var builder = WebApplication.CreateBuilder(args);

// Reads the "ReverseProxy" section of appsettings.json.
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

app.MapGet("/", () => "API Gateway is running. Try /api/customers or /api/products");
app.MapReverseProxy();

app.Run();
