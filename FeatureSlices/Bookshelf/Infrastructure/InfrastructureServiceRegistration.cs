namespace Bookshelf.Infrastructure;

using Bookshelf.Application.Ports;
using Bookshelf.Infrastructure.Data;
using Bookshelf.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Service registration for Infrastructure layer.
/// Registers adapters (DbContext, repositories) that implement Application ports.
/// </summary>
public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        Action<DbContextOptionsBuilder>? configureDbContext = null)
    {
        // Register DbContext if not already registered by Aspire
        // Note: In the Host project, this will be registered via Aspire's AddNpgsqlDbContext
        // This method allows for standalone testing or alternative registration
        if (configureDbContext != null)
        {
            services.AddDbContext<BookshelfDbContext>(configureDbContext);
        }

        // Register repository implementations (adapters implementing ports)
        services.AddScoped<IBookshelfRepository, BookshelfRepository>();

        return services;
    }
}
