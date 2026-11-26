using Scalar.AspNetCore;
using Store.Api.Endpoints;
using Store.Api.Infrastructure;
using Store.Application;
using Store.Infrastructure;
using Store.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Aspire: OpenTelemetry, health checks, service discovery, resilient HTTP.
builder.AddServiceDefaults();

// Aspire reads the "storedb" connection string and registers AppDbContext with Npgsql.
builder.AddNpgsqlDbContext<AppDbContext>("storedb");

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddOpenApi();

// Turn broken business rules into 400 ProblemDetails responses.
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();

var app = builder.Build();

// DEMO ONLY: migrate and seed on startup so the sample runs with one command.
if (app.Environment.IsDevelopment())
{
    await app.Services.InitializeDatabaseAsync();
}

app.UseExceptionHandler();
app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapProductEndpoints();
app.MapOrderEndpoints();

app.Run();
