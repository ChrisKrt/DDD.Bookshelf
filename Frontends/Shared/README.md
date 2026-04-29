# Shared State Management

This package provides shared Svelte stores for cross-microfrontend communication in the DDD Architecture application.

## Stores

### authStore

Manages authentication state across all microfrontends. The Shell is responsible for initializing and updating this store, while microfrontends consume it read-only (or use derived stores).

```typescript
import { authStore, accessToken, currentUser } from '@ddd-architecture/shared/stores';

// Subscribe to full auth state
authStore.subscribe($auth => {
  console.log($auth.isAuthenticated, $auth.user);
});

// Or use derived stores
accessToken.subscribe($token => {
  // Use in API calls
});

currentUser.subscribe($user => {
  // Display user info
});
```

### notificationStore

Allows any microfrontend to display notifications in the Shell UI.

```typescript
import { notificationStore } from '@ddd-architecture/shared/stores';

// Add notifications
notificationStore.success('Order created', 'Your order has been successfully placed');
notificationStore.error('Failed to save', 'Please try again later');
notificationStore.warning('Unsaved changes', 'You have unsaved changes');
notificationStore.info('New feature', 'Check out our new dashboard!');

// Custom duration (in ms, 0 = permanent)
notificationStore.add('info', 'Important', 'This stays until dismissed', 0);

// Remove specific notification
notificationStore.remove(notificationId);

// Clear all
notificationStore.clear();
```

## Usage

This package is consumed by both the Shell and individual microfrontends via Module Federation's shared dependencies.

## Development

```bash
# Build the package
npm run build

# Watch mode
npm run watch

# Clean build artifacts
npm run clean
```

## Architecture

- Written in TypeScript with full type definitions
- Uses Svelte stores for reactivity
- Shared via Module Federation singleton pattern
- No external dependencies except Svelte
