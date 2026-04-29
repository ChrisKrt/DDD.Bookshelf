- We strongly use Domain Driven Design
- We Use REST, where each Aggregate Root is a resource.
- Each UserStory/Action in REST is e.g. POST /bookshelf/{id}/add-book, which is a command to the domain.
- In REST, Queries are classic GET endpoints, e.g. GET /bookshelf/{id} to get the bookshelf details.
- We use DDD Specifications (C# expressions) for querying the database, which allows us to keep the domain logic in the domain layer.
- We use Command Query Responsibility Segregation (CQRS) and Mediator pattern for application logic (but not MediatR)
- We use ASP.NET Core Minimal APIs for the Web API layer
- Each domain is a vertical slice, which is than organized in layers (hexagonal/ports and adapters).
- The dependency flow is always inwards, towards the domain. The WebApi and Infrastructure layers are adapters to the application and domain layers.
- The application layer contains the application logic, which is implemented in handlers.
- The domain layer contains the domain logic, which is implemented in entities, value objects, aggregates
- Value objects are immutable and do not have an identity, while entities have an identity and can change over time. (in c# we use records for value objects and classes for entities)
- We omit primitive obsession and use value objects instead of primitive types
- we use dependency injection, which is set up in the DDDArchitecture.Host project.
- We use design by contract approach
- We use REPR - Request / Response pattern
- there is also a AppHost project for Dotnet Aspire (DDDArchitecture.AppHost)
- we use 12 factor app principles for configuration and environment variables.
- we use xml slnx file format for c#/dotnet solutions
- Auth is Keycload (OIDC) based
- We use scopes for authorization, not roles. The Web API checks for the presence of specific scopes in the access token to authorize requests. Each API Endpoint needs specific scopes to be accessed.
- We use EF Core with Code First approach for data access. We want to use the migrations feature of EF Core to manage database schema changes. The DbContext is in the Infrastructure layer, but the entity configurations are in the Application layer, to keep the domain logic separate from the data access logic.
- We use pattern language for naming and structuring the code. For example, we use "Handlers" for application logic, "Repositories" for data access, etc. (based on software architecture patterns).
- We use modern C# features and best practices, such as records for DTOs/Value types, nullable reference types, async/await for asynchronous programming, etc.
- For integration tests we use test containers to spin up a real database (e.g., SQL Server) and test against it, instead of using in-memory databases. This allows us to catch issues that only occur with the real database provider.
- for E2E tests we use BDD and Gherkin syntax.
- we use vertcial slices based on features/domains. Each vertical slice is a self-contained module that includes all layers (Core, Application, Infrastructure, WebApi) for a specific feature or domain.
- Cross Cutting Concerns / Aspects can be handled in one or more shared c# class libraries, which can be referenced by the feature slices.
- The log levels are used as follows:
  - Trace: In each layer allowed.
  - Debug: In the application layer allowed (for individual steps in the handlers)
  - Information: In the application layer allowed. Only the final outcome of a Command/Query is logged, not the individual steps in the handlers.
  - Warning: In each layer allowed.
  - Error: In each layer allowed.
  - Critical: In each layer allowed.
- We use Structured logging
- The solution structure is as follows:
    - DDDArchitecture.AppHost/ (Aspire App Host)
    - DDDArchitecture.Host/ (Main ASP.NET Core Host with DI setup, composition root)
    - FeatureSlices/ (Vertical slices, each a feature)
        - {FeatureName}/{FeatureName}.csproj (e.g., Bookshelf/Bookshelf.csproj)
            - Application/ (Use Cases, Handlers, DTOs, Ports)
            - Core/ (Domain Entities, Value Objects, Domain Services)
            - Infrastructure/ (Data Access, Repositories, External Services)
            - WebApi/ (API Endpoints, Request/Response Models)
        - {FeatureName}.Gui/ (Frontend TypeScript project with Svelte, e.g., Bookshelf.Gui/)
        - {FeatureName}.Tests/ (Unit Test and Architectural Test projects for the feature)
    - Frontends/ (Cross-cutting frontend projects)
        - Shell/ (Module Federation host, application shell)
        - Shared/ (Shared state management, Svelte stores)
    - DDDArchitecture.slnx (Solution file)
    - AGENTS.md
    - README.md
- The architecture per domain can be visualized as follows:
            (außen) UI / WebAPI
                    |
                    v
        (innen)  Application (Use Cases)
                    |
                    v
        (innen)  Core / Domain (Entities, Domain Services, Ports)
                    ^
                    |
      (außen) Infrastructure (DB/ORM, Messaging)  -- implements Ports
- Vision:
        - Each domain gets a frontend module (e.g., Svelte) that communicates with the Web API of the domain
        - The frontend module is part of the feature slice.
        - The frontend module is a micro frontend.
        - There will be a shell frontend that composes the different micro frontends together and provides common UI components and navigation.
        - A Feature Slice is bigger feature (in agile terms) that can be developed and delivered independently. It is an own self containing C# project with its own layers (Core, Application, Infrastructure, WebApi) and its own frontend project (e.g., Svelte micro frontend). It is a vertical slice through the entire architecture for a specific feature or domain.
        - Future Feature Slices may be:
          - Bookshelf
          - AuthorOverview
          - Notes
          - Citations
        - The feature slices communicate with each other through events.They get composed in the Host Project.


# Implementation Details
- We use Postges.
- We use Docker for containerization, and Docker Compose for orchestrating the application and its dependencies (e.g., database, Keycloak).
- We use Document Database (with postgres extension).
- We use python for BDD E2E tests with pytest and pytest-bdd. (vision for the future, not implemented yet)
- We use C# and .NET for the application code. 
- We use Typescript and Svelte for teh frontend. (vision for the future, not implemented yet)
- The frontend shell and the mircofrntends will use module federation for composition and communication between the micro frontends (vision for the future, not implemented yet)
- We use OpenAPI/Swagger for API documentation and client generation.
- We use vite for the frontend build tool. (vision for the future, not implemented yet)
- We use Git for version control, and we follow a trunk based development approach with feature branches and pull requests.
- We use conventional commits and semantic versioning for commit messages and versioning.
- We use centralized package management (c#/nuget)
- We use Podman, instead of Docker, for containerization in development.

# Existing Feature Slices
- Bookshelf (template feature slice with clean architecture, ready for implementation)
  - Bookshelf/ - C# backend (Core, Application, Infrastructure, WebApi)
  - Bookshelf.Gui/ - TypeScript frontend (Svelte microfrontend)
  - Bookshelf.Tests/ - Backend tests