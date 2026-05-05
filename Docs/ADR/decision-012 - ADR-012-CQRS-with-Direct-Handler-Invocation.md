---
id: decision-012
title: 'ADR-012: CQRS with Direct Handler Invocation (No MediatR)'
date: '2026-05-02'
status: accepted
---

## Context

The application uses Command Query Responsibility Segregation (CQRS) to separate read and write operations in the application layer. CQRS provides:

- Clear separation between commands (write) and queries (read)
- Different optimization strategies for reads vs writes
- Explicit request/response contracts
- Testable, focused handlers

Common CQRS implementations use the **MediatR library** as a mediator pattern to route commands/queries to their handlers. However, MediatR introduces:

- Additional abstraction layer
- Runtime type resolution overhead
- "Magic" routing that hides direct dependencies
- Harder to trace code flow (especially for newcomers)
- Additional NuGet dependency

## Decision

The application implements **CQRS without MediatR**, using **direct handler invocation** via dependency injection.

### Architecture

**Command/Query Pattern:**
- Commands represent write operations (create, update, delete)
- Queries represent read operations
- Each has a dedicated handler
- Handlers implement a simple interface

**Direct Invocation:**
- API endpoints inject specific handler interfaces directly
- No mediator or message bus
- Explicit dependencies visible in constructor
- Standard dependency injection patterns

### Implementation Structure

**Command Example:**
```csharp
// Command (request)
public record AddBookCommand(BookshelfId BookshelfId, BookData BookData);

// Handler interface
public interface ICommandHandler<TCommand, TResult>
{
    Task<Result<TResult>> HandleAsync(TCommand command, CancellationToken ct);
}

// Concrete handler
public class AddBookCommandHandler : ICommandHandler<AddBookCommand, BookId>
{
    private readonly IBookshelfRepository _repository;
    
    public AddBookCommandHandler(IBookshelfRepository repository)
    {
        _repository = repository;
    }
    
    public async Task<Result<BookId>> HandleAsync(
        AddBookCommand command, 
        CancellationToken ct)
    {
        // Implementation
    }
}

// Registration (in Application layer DI setup)
services.AddScoped<ICommandHandler<AddBookCommand, BookId>, AddBookCommandHandler>();

// Usage (in WebApi endpoint)
app.MapPost("/bookshelves/{id}/books", async (
    BookshelfId id,
    BookData data,
    ICommandHandler<AddBookCommand, BookId> handler,
    CancellationToken ct) =>
{
    var command = new AddBookCommand(id, data);
    var result = await handler.HandleAsync(command, ct);
    return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
});
```

**Query Example:**
```csharp
// Query (request)
public record GetBookshelfQuery(BookshelfId Id);

// Handler interface
public interface IQueryHandler<TQuery, TResult>
{
    Task<Result<TResult>> HandleAsync(TQuery query, CancellationToken ct);
}

// Concrete handler
public class GetBookshelfQueryHandler : IQueryHandler<GetBookshelfQuery, BookshelfDto>
{
    private readonly IBookshelfRepository _repository;
    
    public GetBookshelfQueryHandler(IBookshelfRepository repository)
    {
        _repository = repository;
    }
    
    public async Task<Result<BookshelfDto>> HandleAsync(
        GetBookshelfQuery query,
        CancellationToken ct)
    {
        // Implementation
    }
}

// Registration
services.AddScoped<IQueryHandler<GetBookshelfQuery, BookshelfDto>, GetBookshelfQueryHandler>();

// Usage
app.MapGet("/bookshelves/{id}", async (
    BookshelfId id,
    IQueryHandler<GetBookshelfQuery, BookshelfDto> handler,
    CancellationToken ct) =>
{
    var query = new GetBookshelfQuery(id);
    var result = await handler.HandleAsync(query, ct);
    return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound();
});
```

### Dependency Injection Setup

Each feature slice registers its handlers:

```csharp
// In Bookshelf.Application/ApplicationServiceExtensions.cs
public static IServiceCollection AddApplication(this IServiceCollection services)
{
    // Register all handlers for this feature
    services.AddScoped<ICommandHandler<AddBookCommand, BookId>, AddBookCommandHandler>();
    services.AddScoped<ICommandHandler<RemoveBookCommand, Unit>, RemoveBookCommandHandler>();
    services.AddScoped<IQueryHandler<GetBookshelfQuery, BookshelfDto>, GetBookshelfQueryHandler>();
    services.AddScoped<IQueryHandler<ListBookshelvesQuery, PagedResult<BookshelfSummaryDto>>, ListBookshelvesQueryHandler>();
    
    return services;
}
```

### Benefits of Direct Invocation

1. **Explicit Dependencies**: Constructor clearly shows what handler is used
2. **Compile-Time Safety**: Typos and missing registrations caught at compile time
3. **Better IDE Support**: Go-to-definition, find usages work perfectly
4. **Easier to Learn**: Standard DI patterns, no "magic"
5. **Performance**: No reflection or runtime type resolution
6. **Debugging**: Simpler call stack, easier to trace
7. **Less Dependencies**: One less NuGet package to maintain

## Consequences

### Positive

- Clear, explicit code flow
- Better IDE navigation and tooling support
- Compile-time safety for handler resolution
- No runtime reflection overhead
- Standard dependency injection patterns
- Easier for new developers to understand
- Simpler debugging experience

### Negative

- More verbose endpoint code (explicitly inject each handler)
- No cross-cutting behaviors (would need decorators or middleware)
- More manual DI registrations (but can use source generators if needed)
- No built-in request/response pipeline

## Alternatives Considered

**MediatR:**
- Pros: Convention-based, pipeline behaviors, less boilerplate
- Cons: Runtime resolution, "magic", harder to trace, additional dependency
- Rejected: Prefer explicitness and simplicity

**Custom Mediator:**
- Pros: Tailored to our needs
- Cons: Reinventing the wheel, maintenance burden
- Rejected: Direct invocation is simpler

## Workarounds for Cross-Cutting Concerns

If cross-cutting behaviors are needed (logging, validation, etc.), use:

1. **Decorator Pattern**: Wrap handlers with cross-cutting logic
2. **Middleware**: ASP.NET Core middleware for HTTP-level concerns
3. **AOP Libraries**: PostSharp or similar (if justified)

Currently, we handle cross-cutting concerns via:
- Logging: Structured logging in handlers
- Validation: FluentValidation in handlers
- Authorization: Attributes/policies on endpoints

## Related ADRs

- ADR-008: Domain-Driven Design with Clean Architecture
- ADR-017: Vertical Slices / Feature Slices

## Authors

- Architecture Team
