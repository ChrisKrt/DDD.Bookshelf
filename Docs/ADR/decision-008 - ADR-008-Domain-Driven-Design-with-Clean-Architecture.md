---
id: decision-008
title: 'ADR-008: Domain-Driven Design with Clean Architecture'
date: '2026-05-02'
status: accepted
---

## Context

The application manages complex business logic around document collections, organization, search, and metadata management. This domain complexity requires:

- Clear separation of business logic from infrastructure concerns
- Maintainable, testable code structure
- Explicit modeling of domain concepts
- Protection of business invariants
- Flexibility to change infrastructure without affecting business rules

Traditional layered architectures often lead to:
- Business logic leaking into presentation or data layers
- Tight coupling to databases and frameworks
- Difficulty testing business logic in isolation
- Unclear boundaries between concerns

## Decision

The application implements **Domain-Driven Design (DDD) principles** within a **Clean Architecture** structure (also known as Hexagonal Architecture or Ports and Adapters).

### Core Principles

**Domain-Driven Design:**
- Ubiquitous Language: Shared vocabulary between developers and domain experts
- Bounded Contexts: Clear boundaries for domain models
- Entities: Objects with identity that can change over time
- Value Objects: Immutable objects without identity
- Aggregates: Clusters of entities/value objects with consistency boundaries
- Domain Services: Operations that don't naturally fit in entities
- Domain Events: Capture important business occurrences

**Clean Architecture Layers:**

```
Core/Domain (innermost)
    ↑
Application (use cases)
    ↑
Infrastructure ← WebApi (outer adapters)
```

### Layer Structure

**Core/Domain Layer** (innermost, no dependencies):
- Entities (classes with identity)
- Value Objects (records, immutable)
- Aggregates and Aggregate Roots
- Domain Services
- Domain Events
- Interfaces (ports) for repositories and external services
- No framework dependencies
- Only pure C# and domain logic

**Application Layer** (depends only on Core):
- CQRS Handlers (commands and queries)
- DTOs for data transfer
- Application Services
- Validation logic (FluentValidation)
- Interfaces (ports) for infrastructure services
- Entity configurations for EF Core (mapping domain to persistence)
- Result types for operation outcomes

**Infrastructure Layer** (depends on Application and Core):
- Repository implementations
- DbContext and EF Core configuration
- External service integrations
- File system access
- Messaging implementations
- Adapters implementing ports defined in inner layers

**WebApi Layer** (depends on Application):
- REST API endpoints (Minimal APIs)
- Request/Response models
- OpenAPI/Swagger configuration
- Authentication/Authorization setup
- HTTP-specific concerns

### Dependency Flow

Dependencies **always point inward**:
- WebApi → Application → Core
- Infrastructure → Application → Core
- Core has **zero dependencies** on outer layers
- Application depends only on Core
- Outer layers implement interfaces (ports) defined by inner layers

### DDD Tactical Patterns

**Entities:**
```csharp
public class Bookshelf
{
    public BookshelfId Id { get; private set; }
    public UserId OwnerId { get; private set; }
    public BookshelfName Name { get; private set; }
    private readonly List<Book> _books = new();
    public IReadOnlyCollection<Book> Books => _books.AsReadOnly();
    
    public void AddBook(Book book) { /* enforce invariants */ }
}
```

**Value Objects:**
```csharp
public record BookshelfId(Guid Value);
public record BookshelfName(string Value);
```

**Aggregates:**
- Bookshelf is an Aggregate Root
- Controls access to Book entities
- Enforces business rules and invariants
- Transaction boundary

**Repositories:**
```csharp
// Port (interface in Core)
public interface IBookshelfRepository
{
    Task<Bookshelf?> GetByIdAsync(BookshelfId id);
    Task SaveAsync(Bookshelf bookshelf);
}

// Adapter (implementation in Infrastructure)
public class BookshelfRepository : IBookshelfRepository { }
```

### Design by Contract

- Guard clauses validate input at method entry
- Private setters protect invariants
- Factory methods ensure valid object creation
- Value objects are immutable
- Aggregates maintain consistency

### Anti-Primitive Obsession

- Use Value Objects instead of primitives
- `BookshelfId` instead of `Guid`
- `BookshelfName` instead of `string`
- Type safety and domain clarity

## Consequences

### Positive

- Business logic isolated and testable
- Clear boundaries between concerns
- Framework-independent domain model
- Easy to understand and maintain
- Flexibility to change infrastructure
- Domain model reflects business concepts
- Strong typing prevents errors
- Testable without database or framework dependencies

### Negative

- More upfront design required
- More files and types (higher initial complexity)
- Learning curve for DDD concepts
- Potential over-engineering for simple CRUD operations
- Mapping between layers requires effort

## Implementation Notes

- Use records for Value Objects and DTOs
- Use classes for Entities and Aggregates
- Guard clauses library for validation (e.g., Ardalis.GuardClauses)
- FluentValidation for complex validation
- EF Core entity configurations in Application layer
- Result types for error handling (Railway Oriented Programming)
- Specifications pattern for queries

## Related ADRs

- ADR-001: Server-Based Architecture with Backend APIs
- ADR-012: CQRS without MediatR
- ADR-017: Vertical Slices / Feature Slices
- ADR-019: Ports and Adapters Architecture

## References

- Eric Evans, "Domain-Driven Design"
- Robert C. Martin, "Clean Architecture"
- Alistair Cockburn, "Hexagonal Architecture"

## Authors

- Architecture Team
