# DDDArchitecture

Modern .NET solution demonstrating Domain-Driven Design (DDD) with hexagonal architecture (ports & adapters), CQRS, and microfrontend architecture using Module Federation.

## Architecture

This solution follows ideal DDD principles with proper separation of concerns, extending the vertical slice pattern to include frontend microfrontends.

### Backend Projects

- **Bookshelf** - Feature-based class library with folder structure:
  - `Core/` - Pure domain logic (entities, value objects, aggregates)
  - `Application/` - Use cases, CQRS handlers, ports (interfaces), entity configurations
  - `Infrastructure/` - Adapters implementing ports (DbContext, repositories)
  - `WebApi/` - HTTP endpoints with Minimal APIs

- **Bookshelf.Gui** - TypeScript frontend project:
  - Svelte microfrontend (Module Federation remote)
  - Components, stores, API client
  - CSS Modules for styling
  
- **DDDArchitecture.Host** - Composition root (ASP.NET Core application)
  - Dependency injection setup
  - Service defaults (OpenTelemetry, health checks)
  - .NET Aspire integration
  - CORS configuration for frontend development

- **DDDArchitecture.AppHost** - .NET Aspire orchestrator
  - Service orchestration
  - PostgreSQL database
  - Keycloak authentication
  - Frontend dev servers (Shell, Bookshelf)

- **Bookshelf.Tests** - Architecture and unit tests using NetArchTest.Rules
  - Enforces dependency rules
  - Validates layer boundaries
  - Ensures hexagonal architecture compliance

### Frontend Projects

- **Frontends/Shell** - Module Federation host application
  - Application shell with navigation and layout
  - OIDC authentication via Keycloak
  - Global error boundaries
  - Loads domain microfrontends dynamically
  - WebAwesome UI components
  - CSS Modules for styling

- **FeatureSlices/Bookshelf.Gui** - Bookshelf microfrontend (Module Federation remote)
  - Book management views
  - TypeScript API client (OpenAPI-generated)
  - Self-contained with own routing and state
  - Exposed via Module Federation

- **Frontends/Shared** - Shared state management
  - Svelte stores for cross-MFE communication
  - Auth state shared from Shell
  - Notification system

## Dependency Flow

### Backend
```
        (outer) WebApi
                |
                v
        (inner) Application (defines ports/interfaces)
                |
                v
        (inner) Core (pure domain)
                ^
                |
    (outer) Infrastructure (implements ports)
```

### Frontend
```
        Shell (Module Federation Host)
                |
                v
        Bookshelf MFE (Module Federation Remote)
                |
                v
        Shared Stores (Auth, Notifications)
```

## Key Patterns

### Backend
- **CQRS** - Command Query Responsibility Segregation without MediatR
- **Vertical Slices** - Features organized by use case, not technical layers
- **Ports & Adapters** - Repository interfaces in Application, implementations in Infrastructure
- **Entity Configurations** - IEntityTypeConfiguration in Application layer (not Infrastructure)
- **Scope-Based Authorization** - Keycloak OIDC with scopes (e.g., "bookshelf:read")
- **12-Factor App** - Configuration via environment variables

### Frontend
- **Module Federation** - Runtime composition of microfrontends using @module-federation/vite
- **Vertical Slices** - Each domain includes its own frontend within the slice
- **Shared State** - Cross-MFE communication via shared Svelte stores
- **WebAwesome Components** - Consistent UI with web components
- **CSS Modules** - Component-scoped styling
- **OpenAPI Code Generation** - Type-safe API clients generated from Swagger

## Running the Solution

### Option 1: Run with .NET Aspire (Recommended)
```powershell
# Run everything (backend, frontends, database, Keycloak)
dotnet run --project DDDArchitecture.AppHost
```

This will start:
- PostgreSQL database on port 5432
- PgAdmin on dynamically assigned port
- Keycloak on port 8080
- WebApi on dynamically assigned port
- Shell frontend on port 5173
- Bookshelf frontend on port 5174

Access the application:
- **Shell UI**: http://localhost:5173
- **API**: Check Aspire dashboard for dynamically assigned port
- **Aspire Dashboard**: Displayed in console output

### Option 2: Run Components Separately

```powershell
# Terminal 1: Backend API
dotnet run --project DDDArchitecture.Host

# Terminal 2: Shell frontend
cd Frontends/Shell
npm install
npm run dev

# Terminal 3: Bookshelf frontend
cd FeatureSlices/Bookshelf.Gui
npm install
npm run dev
```

### Initial Setup

1. **Install dependencies**:
```powershell
# Restore .NET packages
dotnet restore

# Install frontend dependencies
cd Frontends/Shell && npm install
cd ../../FeatureSlices/Bookshelf.Gui && npm install
cd ../../Frontends/Shared && npm install
```

2. **Configure environment variables**:
- Copy `.env.example` to `.env` in Shell and Bookshelf Frontend directories
- Update if needed (Aspire handles this automatically)

3. **Run database migrations** (if needed):
```powershell
cd FeatureSlices/Bookshelf
dotnet ef migrations add InitialCreate --project Infrastructure --startup-project ../../DDDArchitecture.Host
dotnet ef database update --project Infrastructure --startup-project ../../DDDArchitecture.Host
```

### Build and Test

```powershell
# Build entire solution
dotnet build DDDArchitecture.slnx

# Run backend tests
dotnet test

# Run frontend tests (Shell)
cd Frontends/Shell
npm test

# Run frontend tests (Bookshelf)
cd FeatureSlices/Bookshelf.Gui
npm test
```

## Technology Stack

### Backend
- .NET 9.0
- ASP.NET Core Minimal APIs
- Entity Framework Core
- PostgreSQL
- Keycloak (OIDC)
- .NET Aspire
- NetArchTest.Rules

### Frontend
- Svelte 5
- TypeScript
- Vite 6
- Module Federation (@module-federation/vite)
- WebAwesome UI Components
- CSS Modules
- OIDC Client (oidc-client-ts)
- Vitest (unit testing)
- Playwright (E2E testing)

## Project Structure

```
DDDArchitecture/
├── DDDArchitecture.AppHost/          # Aspire orchestration
├── DDDArchitecture.Host/             # ASP.NET Core host (composition root)
├── FeatureSlices/
│   ├── Bookshelf/
│   │   ├── Core/                     # Domain entities
│   │   ├── Application/              # Use cases, handlers, ports
│   │   ├── Infrastructure/           # Data access, repositories
│   │   └── WebApi/                   # API endpoints
│   ├── Bookshelf.Gui/                # Svelte microfrontend (TypeScript)
│   └── Bookshelf.Tests/              # Backend tests
├── Frontends/
│   ├── Shell/                        # Module Federation host
│   └── Shared/                       # Shared state management
└── DDDArchitecture.slnx              # Solution file
```

## Development Workflow

1. **Start Aspire**: `dotnet run --project DDDArchitecture.AppHost`
2. **Access Shell**: http://localhost:5173
3. **Login via Keycloak**: Click Login button, use Keycloak credentials
4. **Navigate to Bookshelf**: Click "Bookshelf" in navigation
5. **Frontend watches for changes**: Vite HMR applies changes automatically
6. **Backend watches for changes**: dotnet watch applies changes automatically

## Adding a New Feature Slice

1. Create new feature folder under `FeatureSlices/` (e.g., `FeatureSlices/Products/`)
2. Add C# projects: Core, Application, Infrastructure, WebApi
3. Create TypeScript frontend project: `FeatureSlices/Products.Gui/`
4. Register backend services in DDDArchitecture.Host
5. Add frontend as npm app in DDDArchitecture.AppHost
6. Configure Module Federation remote in Shell vite.config.ts
7. Add route in Shell Layout.svelte

See `FeatureSlices/Bookshelf/` and `FeatureSlices/Bookshelf.Gui/` as reference implementation.
