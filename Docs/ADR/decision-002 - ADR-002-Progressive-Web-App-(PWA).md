---
id: decision-002
title: "ADR-002: Progressive Web App (PWA)"
date: '2026-02-08 18:26'
status: accepted
updated: '2026-05-02'
---
## Context
The frontend GUI must:

- Provide a desktop-like user experience
- Be installable on desktop systems without app stores
- Work cross-platform (Windows, macOS, Linux)
- Access local files for upload/viewing
- Communicate with backend REST APIs

Native desktop applications would increase platform-specific maintenance and deployment complexity.

## Decision
The frontend GUI will be implemented as an installable Progressive Web App (PWA) that consumes backend REST APIs.

**Frontend Architecture:**
- Client-side rendering (CSR) with Svelte
- Installed locally as a PWA for desktop-like experience
- Local file access via File System Access API (with user permission)
- Communicates with backend via REST APIs
- No business logic in frontend (presentation layer only)

**Backend Separation:**
- All business logic resides in the ASP.NET Core backend (see ADR-001)
- Backend provides REST APIs for all operations
- Backend handles authentication, authorization, and data persistence

## Consequences

### Positive

- Cross-platform deployment with single codebase
- No installation via app stores required
- Automatic updates via web distribution
- Desktop-like user experience when installed
- Clear separation between frontend (presentation) and backend (business logic)
- Can leverage service workers for offline-capable features

### Negative

- Dependent on browser PWA capabilities
- Some OS-level integrations are limited
- Local file access requires user permission
- Network dependency for most operations (requires backend connectivity)

## Implementation Notes

- Built with Svelte and Vite (see ADR-009)
- Uses module federation for micro-frontend composition (see ADR-016)
- Service worker for caching and offline support
- Manifest.json for PWA installation
- Responsive design (mobile-first, see ADR-021)

## Related ADRs

- ADR-001: Server-Based Architecture with Backend APIs
- ADR-003: Client-Side Rendering with Modern Web Platform Features
- ADR-009: Build Tool Using Vite
- ADR-021: Responsive Design for Mobile and Tablet Devices

## Authors

- Architecture Team
