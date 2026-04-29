namespace Bookshelf.WebApi;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

/// <summary>
/// Service registration for WebApi layer.
/// Configures authentication, authorization, and OpenAPI.
/// Does NOT register handlers - those are registered in Application layer.
/// </summary>
public static class WebApiServiceRegistration
{
    public static IServiceCollection AddWebApi(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Add CORS for frontend development
        services.AddCors(options =>
        {
            options.AddPolicy("AllowFrontends", policy =>
            {
                policy.WithOrigins(
                        "http://localhost:5173", // Shell
                        "http://localhost:5174"  // Bookshelf MFE
                    )
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .AllowCredentials();
            });
        });

        // Add OpenAPI with better configuration
        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, context, cancellationToken) =>
            {
                document.Info.Title = "Bookshelf API";
                document.Info.Version = "v1";
                document.Info.Description = "DDD Architecture - Bookshelf Feature API";
                return Task.CompletedTask;
            });
        });

        // Add Swagger UI
        services.AddEndpointsApiExplorer();

        // Add Keycloak JWT authentication
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                var keycloakUrl = configuration.GetConnectionString("keycloak")
                    ?? configuration["Keycloak:Authority"]
                    ?? "http://localhost:8080";

                var realm = configuration["Keycloak:Realm"] ?? "dddarchitecture";

                options.Authority = $"{keycloakUrl}/realms/{realm}";
                options.Audience = configuration["Keycloak:Audience"] ?? "bookshelf-api";
                options.RequireHttpsMetadata = false; // Set to true in production

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateAudience = false, // Keycloak doesn't always include aud claim
                    ValidateIssuer = true,
                    ValidIssuer = $"{keycloakUrl}/realms/{realm}",
                    ValidateLifetime = true
                };

                // Map scope claims for authorization
                options.MapInboundClaims = false;
                options.TokenValidationParameters.NameClaimType = "preferred_username";
                options.TokenValidationParameters.RoleClaimType = "scope";
            });

        services.AddAuthorization();

        return services;
    }
}
