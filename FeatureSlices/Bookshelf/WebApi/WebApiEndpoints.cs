namespace Bookshelf.WebApi;

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;

/// <summary>
/// Endpoint orchestration - maps all WebApi endpoints.
/// </summary>
public static class WebApiEndpoints
{
    public static WebApplication MapWebApiEndpoints(this WebApplication app)
    {
        // Configure the HTTP request pipeline
        if (app.Environment.IsDevelopment())
        {
            // Enable CORS for frontend development
            app.UseCors("AllowFrontends");

            // Map OpenAPI endpoint and Swagger UI
            app.MapOpenApi();

            // Optionally add Swagger UI endpoint
            // app.UseSwaggerUI(options =>
            // {
            //     options.SwaggerEndpoint("/openapi/v1.json", "Bookshelf API v1");
            // });
        }

        app.UseHttpsRedirection();

        // Use authentication and authorization
        app.UseAuthentication();
        app.UseAuthorization();

        // Map API endpoints as they are created
        // Example: app.MapBookEndpoints();
        // Example: app.MapAuthorEndpoints();

        return app;
    }
}
