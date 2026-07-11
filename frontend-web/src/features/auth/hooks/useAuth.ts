import { useSyncExternalStore } from 'react';
import { authStore } from '../../../app/store/authStore';

export function useAuth() {
  const session = useSyncExternalStore(
    authStore.subscribe,
    authStore.getSession,
    authStore.getSession,
  );

  return {
    session,
    isAuthenticated: Boolean(session?.accessToken),
    roles: session?.roles ?? [],
    logoutLocal: authStore.clearSession,
  };
}

