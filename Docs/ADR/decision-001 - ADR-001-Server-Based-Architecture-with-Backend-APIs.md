---
id: decision-001
title: 'ADR-001: Server-Based Architecture with Backend APIs'
date: '2026-05-02'
status: accepted
---

## Context

The application is a PDF document management system for end users (individuals, students, researchers, companies) who need to organize, search, and extract information from their document collections. 

Key requirements:
- Multi-user support with proper authentication and authorization
- Centralized data storage and management
- Full-text search across document collections
- Document metadata and indexing
- Business logic enforcement (domain rules, validation)
- Data integrity and consistency
- Scalability for growing document collections

## Decision

The application will use a **server-based architecture** with a clear separation between backend and frontend:

- **Backend**: ASP.NET Core Web API
  - Hosts business logic in a layered architecture (Core/Domain, Application, Infrastructure, WebApi)
  - Provides RESTful APIs for client consumption
  - Manages data persistence using PostgreSQL with EF Core
  - Enforces authentication and authorization server-side
  - Handles document processing, text extraction, and indexing
  
- **Frontend**: Progressive Web App (PWA)
  - Client-side rendering with modern web technologies (Svelte)
  - Consumes backend REST APIs
  - Provides responsive, desktop-like user experience
  - Can be installed locally for offline-capable features

The backend is deployed as a containerized application using .NET Aspire for orchestration, along with PostgreSQL and Keycloak services.

## Rationale

### Why Server-Based vs. Fat Client:

1. **Multi-User Requirements**: Centralized server enables proper user management, access control, and data sharing
2. **Data Integrity**: Server-side business logic ensures consistency and enforces domain rules
3. **Scalability**: Server can handle growing document collections and computational tasks (text extraction, indexing)
4. **Security**: Sensitive operations and data validation occur on the server, not in the client
5. **Resource-Intensive Operations**: Document processing and full-text search are better suited for server execution
6. **Database Access**: Direct database access from server is more secure and efficient than client-side approaches

### Benefits of Hybrid Approach:

- Backend provides robust, scalable, secure API
- Frontend PWA provides excellent UX with offline-capable features
- Clear separation of concerns between layers
- Industry-standard client-server architecture patterns

## Consequences

### Positive

- Robust multi-user support with centralized data management
- Server-side enforcement of business rules and data integrity
- Scalable architecture for growing document collections
- Secure authentication and authorization
- Efficient handling of resource-intensive operations
- Proven architectural pattern with excellent tooling support

### Negative

- Requires server infrastructure and deployment
- Additional complexity compared to pure fat client
- Network dependency for most operations
- Server maintenance and monitoring required

## Implementation Notes

- Backend built with ASP.NET Core 9.0+
- PostgreSQL database for document metadata and full-text search
- Keycloak for OIDC-based authentication
- .NET Aspire for local development orchestration
- Docker/Podman for containerization
- Frontend communicates via REST APIs only
- Server validates all authentication tokens and enforces authorization

## Related ADRs

- ADR-002: Progressive Web App (PWA) - Frontend architecture
- ADR-006: Claim and Scope-Based Access Control - Authorization approach
- ADR-008: Domain-Driven Design with Clean Architecture
- ADR-019: Ports and Adapters Architecture (Hexagonal)
- ADR-024: REST with HATEOAS

## Authors

- Architecture Team
