namespace Bookshelf.Application;

using Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Service registration for Application layer.
/// Registers handlers following proper dependency inversion.
/// </summary>
public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Register handlers (CQRS without MediatR) as they are added
        // Example: services.AddScoped<CreateBookHandler>();
        // Example: services.AddScoped<UpdateBookHandler>();
        // Example: services.AddScoped<GetBooksHandler>();

        return services;
    }
}
