# MicroService Demo

[![CI](https://github.com/FFA101-code/microservices-yarp-blazor/actions/workflows/ci.yml/badge.svg)](https://github.com/FFA101-code/microservices-yarp-blazor/actions/workflows/ci.yml)

A deliberately small microservice setup in .NET 10: two independent APIs, one gateway, one Blazor front end.

![The Products page of the Blazor UI, with data served by ProductService through the gateway](docs/products.png)

## Architecture

```
Browser
   |
   v
BlazorUI  :5200          Blazor Server. Knows ONE url: the gateway.
   |
   v
ApiGateway :5000         YARP. Routes by URL path only.
   |
   +-- /api/customers/*  --> CustomerService :5101  --> customers.db
   +-- /api/products/*   --> ProductService  :5102  --> products.db
```

Each service owns its own SQLite database and has no reference to the other.
That is the point of the exercise: you can stop, move, or rewrite one service
without touching anything else.

## Projects

| Project           | Port | What it does                                          |
|-------------------|------|-------------------------------------------------------|
| `CustomerService` | 5101 | Minimal-API CRUD over `Customer`, EF Core + SQLite    |
| `ProductService`  | 5102 | Minimal-API CRUD over `Product`, EF Core + SQLite     |
| `ApiGateway`      | 5000 | YARP reverse proxy; the only address the UI knows     |
| `BlazorUI`        | 5200 | Blazor Server pages for customers and products        |

## Running it

```powershell
.\run-all.ps1
```

Opens four windows, then browse to <http://localhost:5200>.

To run one at a time instead:

```powershell
dotnet run --project src\CustomerService
dotnet run --project src\ProductService
dotnet run --project src\ApiGateway
dotnet run --project src\BlazorUI
```

Start order does not matter much, but the gateway is only useful once the two
services are listening.

## Databases

`customers.db` and `products.db` are created automatically on first run
(`Database.EnsureCreated()`) and seeded with a few rows. Delete the files to
start fresh. They are gitignored.

Because this uses `EnsureCreated()` rather than migrations, changing a model
means deleting the `.db` file. That is the right trade for a demo; swap in
`dotnet ef migrations` if you grow it.

## API

Everything is reachable through the gateway on port 5000:

```
GET    /api/customers
GET    /api/customers/{id}
POST   /api/customers        { "name": "...", "email": "...", "city": "..." }
PUT    /api/customers/{id}
DELETE /api/customers/{id}

GET    /api/products
GET    /api/products/{id}
POST   /api/products         { "name": "...", "category": "...", "price": 0, "stock": 0 }
PUT    /api/products/{id}
DELETE /api/products/{id}
```

Quick check:

```powershell
curl http://localhost:5000/api/products
```

## Tests

```powershell
dotnet test
```

17 xUnit tests start `CustomerService` and `ProductService` in memory with
`WebApplicationFactory` and call their real endpoints over HTTP: list, get, create,
update, delete, the 404 cases, and that prices keep their decimals. Each test gets its own
in-memory SQLite database, so the tests never touch `customers.db` or `products.db`.

The gateway and the Blazor UI are built by CI but have no tests yet.

## Where things are configured

- **Gateway routes** - `src/ApiGateway/appsettings.json`, the `ReverseProxy` section.
  Adding a third service is a new route + cluster there; the UI does not change.
- **Gateway address used by the UI** - `src/BlazorUI/appsettings.json`, key `GatewayUrl`.
- **Ports** - each project's `Properties/launchSettings.json`.

## Notes

- Everything is plain HTTP to keep dev certificates out of the picture. Add HTTPS
  before this goes anywhere real.
- No authentication. The gateway is the natural place to add it, so that neither
  service has to.

## Licence

[MIT](LICENSE)
