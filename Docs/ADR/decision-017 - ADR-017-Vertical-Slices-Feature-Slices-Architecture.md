---
id: decision-017
title: 'ADR-017: Vertical Slices / Feature Slices Architecture'
date: '2026-05-02'
status: accepted
---

## Context

Traditional layered architectures organize code by technical concerns (Controllers, Services, Repositories, Models). This leads to:

- Changes spanning multiple projects/folders
- Unclear feature boundaries
- Difficulty understanding complete features
- Coupling between unrelated features
- Hard to assign ownership of features to teams

Modern applications benefit from organizing around business capabilities rather than technical layers. For a document management application with multiple bounded contexts (Bookshelf, Documents, Notes, Citations), we need:

- Clear feature boundaries
- Independent deployability per feature
- Easy to understand and modify complete features
- Minimal coupling between features
- Team ownership of complete vertical slices

## Decision

The application is organized into **Vertical Slices** (also called **Feature Slices**), where each slice represents a complete business capability with all its layers.

### Structure

Each Feature Slice is a self-contained C# project containing:

```
FeatureSlices/
  {FeatureName}/                    # e.g., Bookshelf/
    {FeatureName}.csproj             # Main backend project
    Core/                            # Domain layer
      Entities/
      ValueObjects/
      Aggregates/
      DomainServices/
      Specifications/
    Application/                     # Application layer
      Commands/
        Handlers/
      Queries/
        Handlers/
      DTOs/
      Ports/ (interfaces)
      Validation/
      EntityConfigurations/          # EF Core mappings
    Infrastructure/                  # Infrastructure layer
      Data/
        Repositories/
        DbContext/
      ExternalServices/
    WebApi/                          # Presentation layer
      Endpoints/
      RequestModels/
      ResponseModels/
      OpenApi/
  {FeatureName}.Gui/                # Frontend microfrontend
    src/
      components/
      stores/
      routes/
  {FeatureName}.Tests/              # Tests
    UnitTests/
    IntegrationTests/
    ArchitectureTests/
```

### Example: Bookshelf Feature Slice

```
FeatureSlices/
  Bookshelf/
    Bookshelf.csproj
    Core/
      Entities/
        Bookshelf.cs
        Book.cs
      ValueObjects/
        BookshelfId.cs
        BookshelfName.cs
        BookId.cs
    Application/
      Commands/
        AddBook/
          AddBookCommand.cs
          AddBookCommandHandler.cs
        CreateBookshelf/
          CreateBookshelfCommand.cs
          CreateBookshelfCommandHandler.cs
      Queries/
        GetBookshelf/
          GetBookshelfQuery.cs
          GetBookshelfQueryHandler.cs
      DTOs/
        BookshelfDto.cs
        BookDto.cs
      Ports/
        IBookshelfRepository.cs
    Infrastructure/
      Data/
        BookshelfDbContext.cs
        Repositories/
          BookshelfRepository.cs
    WebApi/
      Endpoints/
        BookshelfEndpoints.cs
      RequestModels/
      ResponseModels/
  Bookshelf.Gui/               # Svelte microfrontend
  Bookshelf.Tests/             # Tests
```

### Composition

Feature Slices are composed in the **Host** project:

```csharp
// DDDArchitecture.Host/Program.cs
var builder = WebApplication.CreateBuilder(args);

// Register feature slices
builder.Services.AddBookshelfFeature(builder.Configuration);
builder.Services.AddDocumentsFeature(builder.Configuration);
builder.Services.AddNotesFeature(builder.Configuration);

var app = builder.Build();

// Map feature slice endpoints
app.MapBookshelfEndpoints();
app.MapDocumentsEndpoints();
app.MapNotesEndpoints();

app.Run();
```

Each feature slice provides extension methods:

```csharp
// Bookshelf/Application/ApplicationServiceExtensions.cs
public static class BookshelfServiceExtensions
{
    public static IServiceCollection AddBookshelfFeature(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddBookshelfApplication();
        services.AddBookshelfInfrastructure(configuration);
        services.AddBookshelfWebApi();
        return services;
    }
}
```

### Inter-Slice Communication

Feature Slices communicate via:

1. **Domain Events** (preferred):
   - Asynchronous, loosely coupled
   - Events published when business operations complete
   - Other slices subscribe to relevant events

2. **Shared Kernel** (sparingly):
   - Common value objects (e.g., UserId)
   - Shared interfaces
   - Cross-cutting concerns

3. **API Calls** (if necessary):
   - One slice calls another's public API
   - Via HTTP or direct handler invocation
   - Use sparingly to avoid tight coupling

### Benefits of Vertical Slices

1. **Feature Cohesion**: Everything for one feature in one place
2. **Independent Development**: Teams can work on features independently
3. **Easy to Understand**: Complete feature visible in one project
4. **Reduced Coupling**: Features isolated from each other
5. **Scalability**: Can extract to microservices if needed
6. **Clear Ownership**: Teams own complete vertical slices
7. **Easier Testing**: Test complete features in isolation

### Vertical vs Horizontal Slicing

**Traditional (Horizontal)**:
```
Controllers/ (all features mixed)
Services/ (all features mixed)
Repositories/ (all features mixed)
Models/ (all features mixed)
```
Problem: Feature logic scattered across layers

**Vertical Slices**:
```
Bookshelf/ (complete feature)
Documents/ (complete feature)
Notes/ (complete feature)
```
Benefit: Feature logic co-located

## Consequences

### Positive

- Clear feature boundaries and ownership
- Reduced coupling between features
- Easier to understand complete features
- Parallel team development
- Independent testing per feature
- Can extract to microservices if growth requires
- Simplified onboarding (focus on one slice)

### Negative

- Potential code duplication across slices
- Shared kernel management requires discipline
- More projects in solution
- Need clear guidelines for inter-slice communication
- May be overkill for very small applications

## Guidelines

1. **Minimize Dependencies**: Slices should have minimal dependencies on each other
2. **Shared Kernel**: Keep minimal, only truly shared concepts
3. **Domain Events**: Prefer events for inter-slice communication
4. **No Direct References**: Slices should not directly reference other slice internals
5. **API Contracts**: Define clear API contracts for each slice
6. **Independent Databases**: Each slice can have its own DbContext (or share if necessary)

## Related ADRs

- ADR-001: Server-Based Architecture with Backend APIs
- ADR-008: Domain-Driven Design with Clean Architecture
- ADR-012: CQRS with Direct Handler Invocation
- ADR-019: Ports and Adapters Architecture

## References

- Jimmy Bogard, "Vertical Slice Architecture"
- Derek Comartin, "Feature Folders and Vertical Slices"

## Authors

- Architecture Team
