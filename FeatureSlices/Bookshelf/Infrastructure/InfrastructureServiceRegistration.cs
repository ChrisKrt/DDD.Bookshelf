namespace Bookshelf.Infrastructure;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Bookshelf.Infrastructure.Data;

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

        // Register repository implementations (adapters implementing ports) as they are added
        // Example: services.AddScoped<IBookRepository, BookRepository>();
        // Example: services.AddScoped<IAuthorRepository, AuthorRepository>();

        // Additional infrastructure services would be registered here
        // Example: services.AddScoped<IEmailService, EmailService>();
        // Example: services.AddScoped<IStorageService, BlobStorageService>();

        return services;
    }
}
