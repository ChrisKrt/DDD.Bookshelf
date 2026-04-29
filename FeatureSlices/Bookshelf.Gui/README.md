# Bookshelf.Gui

This is the Bookshelf frontend microfrontend module for the DDD Architecture application. It provides bookshelf management functionality and is loaded by the Shell via Module Federation.

This is a separate TypeScript project from the Bookshelf C# backend, maintaining clear separation between frontend and backend concerns while still being part of the Bookshelf feature slice.

## Features

- Placeholder UI for bookshelf management
- Ready for implementation of book management views
- Create, update, delete books (to be implemented)

## Development

```bash
# Install dependencies
npm install

# Start development server (standalone mode)
npm run dev

# Run tests
npm test

# Generate API client from OpenAPI spec
npm run generate:api
```

## Environment Variables

Copy `.env.example` to `.env` and configure:

- `VITE_API_BASE_URL` - Base URL for Bookshelf API

## Architecture

This microfrontend follows the Domain-Driven Design vertical slice pattern:

- Exposed as Module Federation remote
- Self-contained with own routing, state, and components
- Communicates with Bookshelf API via generated TypeScript client
- Uses WebAwesome components for UI
- CSS Modules for styling

## Module Federation Exports

- `./BookshelfModule` - Main module with routing

## Integration

This module is designed to be loaded by the Shell application. It can also run standalone for development purposes.
