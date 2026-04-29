# Shell Frontend

The Shell is the host application for the DDD Architecture microfrontend ecosystem. It provides:

- Application shell with navigation and layout
- Authentication via Keycloak (OIDC)
- Module Federation host for loading domain microfrontends
- Global error boundaries and fallback UI
- Shared routing

## Development

```bash
# Install dependencies
npm install

# Start development server
npm run dev

# Run tests
npm test

# Run tests with UI
npm run test:ui

# Run tests with coverage
npm run test:coverage
```

## Environment Variables

Copy `.env.example` to `.env` and configure:

- `VITE_KEYCLOAK_AUTHORITY` - Keycloak realm URL
- `VITE_KEYCLOAK_CLIENT_ID` - Client ID for this frontend
- `VITE_REDIRECT_URI` - OAuth callback URL
- `VITE_API_BASE_URL` - Base URL for API calls

## Architecture

- **Module Federation**: Loads domain microfrontends dynamically
- **WebAwesome Components**: UI component library
- **CSS Modules**: Component-scoped styling
- **Svelte 5**: Reactive framework
- **OIDC Client**: Authentication with Keycloak

## Adding New Microfrontends

1. Add remote configuration to `vite.config.ts`
2. Add route in `src/components/Layout.svelte`
3. Use `<MfeLoader>` component to load the remote
