using Bookshelf.Application;
using Bookshelf.Infrastructure;
using Bookshelf.Infrastructure.Data;
using Bookshelf.WebApi;

var builder = WebApplication.CreateBuilder(args);

// Add Aspire service defaults (telemetry, health checks, service discovery)
builder.AddServiceDefaults();

// Add PostgreSQL DbContext with Aspire integration
builder.AddNpgsqlDbContext<BookshelfDbContext>("bookshelfdb");

// Add application layer services (handlers)
builder.Services.AddApplication();

// Add infrastructure layer services (repositories)
builder.Services.AddInfrastructure();

// Add WebApi layer services (authentication, authorization, OpenAPI)
builder.Services.AddWebApi(builder.Configuration);

var app = builder.Build();

// Map default Aspire endpoints (health checks)
app.MapDefaultEndpoints();

// Map WebApi endpoints
app.MapWebApiEndpoints();

app.Run();
