import { writable } from 'svelte/store';
import { UserManager, User, type UserManagerSettings } from 'oidc-client-ts';

interface AuthState {
  isAuthenticated: boolean;
  user: User | null;
  isLoading: boolean;
  error: string | null;
}

const initialState: AuthState = {
  isAuthenticated: false,
  user: null,
  isLoading: true,
  error: null,
};

function createAuthStore() {
  const { subscribe, set, update } = writable<AuthState>(initialState);

  // Get configuration from environment variables
  const authority = import.meta.env.VITE_KEYCLOAK_AUTHORITY || 'http://localhost:8080/realms/dddarchitecture';
  const clientId = import.meta.env.VITE_KEYCLOAK_CLIENT_ID || 'shell-frontend';
  const redirectUri = import.meta.env.VITE_REDIRECT_URI || window.location.origin + '/callback';

  const config: UserManagerSettings = {
    authority,
    client_id: clientId,
    redirect_uri: redirectUri,
    post_logout_redirect_uri: window.location.origin,
    response_type: 'code',
    scope: 'openid profile email orders:read orders:write',
    automaticSilentRenew: true,
    loadUserInfo: true,
  };

  let userManager: UserManager;

  try {
    userManager = new UserManager(config);

    // Setup event handlers
    userManager.events.addUserLoaded((user) => {
      update((state) => ({ ...state, isAuthenticated: true, user, isLoading: false }));
    });

    userManager.events.addUserUnloaded(() => {
      update((state) => ({ ...state, isAuthenticated: false, user: null }));
    });

    userManager.events.addAccessTokenExpiring(() => {
      console.log('Access token expiring, attempting silent renew...');
    });

    userManager.events.addAccessTokenExpired(() => {
      console.log('Access token expired');
      update((state) => ({ ...state, isAuthenticated: false, user: null }));
    });

    userManager.events.addSilentRenewError((error) => {
      console.error('Silent renew error:', error);
      update((state) => ({ ...state, error: 'Session renewal failed' }));
    });
  } catch (error) {
    console.error('Failed to initialize auth:', error);
    update((state) => ({
      ...state,
      isLoading: false,
      error: 'Authentication initialization failed',
    }));
  }

  return {
    subscribe,
    
    async initialize() {
      try {
        // Check if we're returning from a login redirect
        if (window.location.pathname === '/callback') {
          const user = await userManager.signinRedirectCallback();
          update((state) => ({ ...state, isAuthenticated: true, user, isLoading: false }));
          window.history.replaceState({}, document.title, '/');
          return;
        }

        // Try to get existing user
        const user = await userManager.getUser();
        if (user && !user.expired) {
          update((state) => ({ ...state, isAuthenticated: true, user, isLoading: false }));
        } else {
          update((state) => ({ ...state, isLoading: false }));
        }
      } catch (error) {
        console.error('Auth initialization error:', error);
        update((state) => ({
          ...state,
          isLoading: false,
          error: 'Failed to initialize authentication',
        }));
      }
    },

    async login() {
      try {
        await userManager.signinRedirect();
      } catch (error) {
        console.error('Login error:', error);
        update((state) => ({ ...state, error: 'Login failed' }));
      }
    },

    async logout() {
      try {
        await userManager.signoutRedirect();
      } catch (error) {
        console.error('Logout error:', error);
        update((state) => ({ ...state, error: 'Logout failed' }));
      }
    },

    getAccessToken(): string | null {
      let token: string | null = null;
      subscribe((state) => {
        token = state.user?.access_token || null;
      })();
      return token;
    },
  };
}

export const authStore = createAuthStore();
