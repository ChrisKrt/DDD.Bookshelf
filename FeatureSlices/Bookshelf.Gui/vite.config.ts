import { defineConfig } from 'vite';
import { svelte } from '@sveltejs/vite-plugin-svelte';
import { federation } from '@module-federation/vite';

// https://vitejs.dev/config/
export default defineConfig({
  plugins: [
    svelte(),
    federation({
      name: 'bookshelfApp',
      filename: 'remoteEntry.js',
      exposes: {
        './BookshelfModule': './src/BookshelfModule.svelte',
      },
      shared: {
        svelte: {
          singleton: true,
          requiredVersion: '^5.0.0'
        },
        'svelte/store': {
          singleton: true
        }
      }
    })
  ],
  server: {
    port: 5174,
    strictPort: true
  },
  preview: {
    port: 5174,
    strictPort: true
  },
  css: {
    modules: {
      localsConvention: 'camelCaseOnly'
    }
  },
  build: {
    target: 'esnext',
    modulePreload: false,
    cssCodeSplit: false
  }
});
