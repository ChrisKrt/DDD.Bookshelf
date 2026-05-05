---
id: decision-006
title: 'ADR-006: Claim and Scope-Based Access Control with OpenID Connect'
date: '2026-02-09 18:06'
status: accepted
updated: '2026-05-02'
---

## Context

The application requires access control to:

- Control access to backend API endpoints
- Gate functionality based on user permissions
- Support multi-user scenarios with different permission levels
- Integrate with enterprise identity providers (Keycloak/OIDC)
- Enforce authorization consistently across all API operations

Requirements:
- Server-side enforcement (security boundary on backend)
- OpenID Connect integration for authentication
- Fine-grained authorization beyond simple roles
- Clear separation between authentication and authorization
- Auditable access control decisions

Traditional role-based access control (RBAC) is too rigid and does not integrate well with OpenID Connect scopes. A more flexible, fine-grained model is required.

## Decision

The application uses **scope-based authorization** validated server-side, with Keycloak as the OpenID Connect identity provider.

### Architecture

**Authentication:**
- Keycloak provides OpenID Connect authentication
- Users authenticate via Authorization Code Flow with PKCE (frontend)
- Access tokens (JWT) are issued by Keycloak containing scopes and claims
- Frontend includes access token in HTTP Authorization header for API requests

**Authorization:**
- Backend validates JWT signatures and token validity
- Each API endpoint requires specific scopes
- Scopes define permissions (e.g., `bookshelf:read`, `bookshelf:write`, `bookshelf:delete`)
- Backend enforces scope requirements before executing operations
- No trust in client-side checks - all validation is server-side

### Scope Model

Scopes follow a hierarchical naming pattern:
```
{domain}:{operation}
```

Examples:
- `bookshelf:read` - Read bookshelf data
- `bookshelf:write` - Create/update bookshelves
- `bookshelf:delete` - Delete bookshelves
- `documents:upload` - Upload documents
- `documents:process` - Trigger document processing

## Implementation

### Backend Authorization (ASP.NET Core)

- JWT Bearer authentication middleware validates tokens from Keycloak
- Authorization policies check for required scopes
- API endpoints use `[Authorize(Policy = "RequireBookshelfRead")]` attributes or similar
- Custom policy handlers extract and validate scopes from access tokens
- Minimal API endpoints can use `.RequireAuthorization("PolicyName")` 

### Keycloak Configuration

- Client scopes defined per feature domain (e.g., `bookshelf`, `documents`)
- Scopes mapped to client roles or user attributes
- Access tokens include scope claims
- Token validation uses Keycloak's public keys (JWKS endpoint)
- Token lifetime and refresh token handling configured

### Frontend Integration

- Frontend obtains access token via OIDC library (e.g., oidc-client-ts)
- Token included in `Authorization: Bearer {token}` header on all API requests
- Frontend may hide/show UI elements based on token scopes (UX only, not security)
- All security enforcement happens on backend
- Token refresh handled transparently by OIDC library

## Consequences

### Positive

- Strong security boundary - all validation server-side
- Integrates naturally with OpenID Connect and Keycloak
- Provides fine-grained, flexible authorization
- Clear separation between authentication and authorization
- Easy to audit and monitor access control decisions
- Scalable to enterprise scenarios
- Industry-standard OAuth 2.0 scopes model
- Claims provide rich context for authorization decisions

### Negative

- Requires Keycloak infrastructure and configuration
- Token expiration requires refresh token handling
- Network dependency for authentication
- Scope management complexity grows with application features
- Requires careful scope design to avoid over-privileged access

## Security Considerations

- Access tokens are short-lived (configurable in Keycloak)
- Refresh tokens enable obtaining new access tokens without re-authentication
- Backend never trusts client-provided authorization information
- All authorization decisions made server-side with validated tokens
- HTTPS required for all communication

## Related ADRs

- ADR-001: Server-Based Architecture with Backend APIs
- ADR-024: REST with HATEOAS

## Authors

- Architecture Team
