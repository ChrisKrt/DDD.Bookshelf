namespace Bookshelf.Application;

using Bookshelf.Application.Commands.AddBook;
using Bookshelf.Application.Commands.CreateBookshelf;
using Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Service registration for Application layer.
/// Registers handlers following proper dependency inversion.
/// </summary>
public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<CreateBookshelfHandler>();
        services.AddScoped<AddBookHandler>();

        return services;
    }
}
