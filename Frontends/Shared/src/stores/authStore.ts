import { writable, derived } from 'svelte/store';

export interface AuthUser {
  id: string;
  name: string;
  email: string;
  profile?: Record<string, any>;
}

export interface AuthState {
  isAuthenticated: boolean;
  user: AuthUser | null;
  accessToken: string | null;
  isLoading: boolean;
  error: string | null;
}

const initialState: AuthState = {
  isAuthenticated: false,
  user: null,
  accessToken: null,
  isLoading: true,
  error: null,
};

/**
 * Shared authentication store
 * This store is managed by the Shell and consumed by all microfrontends
 */
function createAuthStore() {
  const { subscribe, set, update } = writable<AuthState>(initialState);

  return {
    subscribe,

    setAuth(user: AuthUser, accessToken: string) {
      update((state) => ({
        ...state,
        isAuthenticated: true,
        user,
        accessToken,
        isLoading: false,
        error: null,
      }));
    },

    clearAuth() {
      set({
        isAuthenticated: false,
        user: null,
        accessToken: null,
        isLoading: false,
        error: null,
      });
    },

    setLoading(loading: boolean) {
      update((state) => ({ ...state, isLoading: loading }));
    },

    setError(error: string | null) {
      update((state) => ({ ...state, error }));
    },

    updateToken(accessToken: string) {
      update((state) => ({ ...state, accessToken }));
    },
  };
}

export const authStore = createAuthStore();

// Derived store for access token (convenience)
export const accessToken = derived(authStore, ($auth) => $auth.accessToken);

// Derived store for user (convenience)
export const currentUser = derived(authStore, ($auth) => $auth.user);
