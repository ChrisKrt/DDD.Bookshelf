import { defineConfig } from 'vite';
import { svelte } from '@sveltejs/vite-plugin-svelte';
import { federation } from '@module-federation/vite';

// https://vitejs.dev/config/
export default defineConfig({
  plugins: [
    svelte(),
    federation({
      name: 'shell',
      remotes: {
        ordersApp: {
          type: 'module',
          name: 'ordersApp',
          entry: 'http://localhost:5174/remoteEntry.js',
          entryGlobalName: 'ordersApp',
          shareScope: 'default'
        }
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
    port: 5173,
    strictPort: true
  },
  preview: {
    port: 5173,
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
