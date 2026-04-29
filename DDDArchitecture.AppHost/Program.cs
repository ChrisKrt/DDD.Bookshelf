var builder = DistributedApplication.CreateBuilder(args);

// Add PostgreSQL database
var postgres = builder.AddPostgres("postgres")
    .WithPgAdmin()
    .AddDatabase("bookshelfdb");

// Add Keycloak for authentication
var keycloak = builder.AddKeycloak("keycloak", 8080)
    .WithDataVolume();

// Add Host (WebApi) with references to PostgreSQL and Keycloak
var webapi = builder.AddProject<Projects.DDDArchitecture_Host>("webapi")
    .WithHttpEndpoint(name: "http-webapi")
    .WithReference(postgres)
    .WithReference(keycloak);

// Add Shell frontend (Module Federation host)
var shell = builder.AddViteApp("shell", "../Frontends/Shell", "dev")
    .WithHttpEndpoint(port: 5173, name: "http-shell", env: "PORT")
    .WithEnvironment("VITE_API_BASE_URL", webapi.GetEndpoint("http-webapi"))
    .WithEnvironment("VITE_KEYCLOAK_AUTHORITY", keycloak.GetEndpoint("http"))
    .WithEnvironment("VITE_KEYCLOAK_CLIENT_ID", "shell-frontend")
    .WithEnvironment("VITE_REDIRECT_URI", "http://localhost:5173/callback")
    .PublishAsDockerFile();

// Add Bookshelf frontend (Module Federation remote)
var bookshelfFrontend = builder.AddViteApp("bookshelf-frontend", "../FeatureSlices/Bookshelf.Gui", "dev")
    .WithHttpEndpoint(port: 5174, name: "http-bookshelf-frontend", env: "PORT")
    .WithEnvironment("VITE_API_BASE_URL", webapi.GetEndpoint("http-webapi"))
    .PublishAsDockerFile();

builder.Build().Run();
