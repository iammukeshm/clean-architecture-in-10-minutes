# Online Store - Clean Architecture in .NET 10

Companion code for the YouTube video **Clean Architecture in 10 Minutes** on codewithmukesh.

A small online store API built with Clean Architecture. Placing an order checks stock, applies a 10% discount above $100, saves the order, and sends a confirmation email. The business rules live in the Domain layer, and every dependency points inward.

For a bigger, step-by-step build, read [Implementing Clean Architecture in .NET](https://codewithmukesh.com/blog/clean-architecture-dotnet/).

## Stack

- .NET 10 / C# 14
- EF Core 10 + PostgreSQL (Npgsql)
- Minimal APIs + Scalar for API docs
- Aspire 13 (AppHost + ServiceDefaults)
- xUnit v3 on Microsoft.Testing.Platform
- Central Package Management (`Directory.Packages.props`)

## Projects

```
src/
  Store.Domain           # Order, OrderItem, Product + the discount and stock rules. No dependencies.
  Store.Application      # PlaceOrderHandler, IAppDbContext, IEmailSender. Depends on Domain.
  Store.Infrastructure   # EF Core AppDbContext, configurations, FakeEmailSender + SendGridEmailSender. Depends on Application.
  Store.Api              # POST /orders, GET /products, composition root. Depends on Application + Infrastructure.
aspire/
  Store.AppHost          # Runs the API + a PostgreSQL container.
  Store.ServiceDefaults  # Shared telemetry, health checks, resilience.
tests/
  Store.Domain.Tests     # Domain rule tests. No database, no web host.
```

## Run it

You need the .NET 10 SDK and Docker Desktop.

```bash
dotnet run --project aspire/Store.AppHost
```

Open the API from the Aspire dashboard and browse to `/scalar/v1`. Call `GET /products` to grab a product id, then:

```json
POST /orders
{
  "customerEmail": "jane@example.com",
  "items": [ { "productId": "<Mechanical Keyboard id>", "quantity": 2 } ]
}
```

Two keyboards at $80 = $160, so you get back `"discount": 16.00, "total": 144.00`. Ask for 4 monitors (only 3 in stock) and you get a 400 with the reason.

The confirmation email is written to the API log by `FakeEmailSender`. To send real email through SendGrid, set an API key and a verified sender, and `SendGridEmailSender` takes over. Nothing outside `Store.Infrastructure` changes.

```bash
dotnet user-secrets set "SendGrid:ApiKey" "<your key>" --project src/Store.Api
dotnet user-secrets set "SendGrid:FromEmail" "orders@yourdomain.com" --project src/Store.Api
```

## Tests

```bash
dotnet test
```

## Migrations

```bash
dotnet ef migrations add <Name> --project src/Store.Infrastructure --startup-project src/Store.Api --output-dir Persistence/Migrations
```

The API applies migrations and seeds three products on startup in Development. That's for the demo only. In production, apply migrations from your deployment pipeline.
