import type { AuthSession, Role } from '../../shared/types/auth';

const STORAGE_KEY = 'ligafutbol.session';

type Listener = (session: AuthSession | null) => void;

let currentSession: AuthSession | null = readStoredSession();
const listeners = new Set<Listener>();

function readStoredSession(): AuthSession | null {
  try {
    const raw = window.localStorage.getItem(STORAGE_KEY);
    return raw ? (JSON.parse(raw) as AuthSession) : null;
  } catch {
    return null;
  }
}

function emit() {
  listeners.forEach((listener) => listener(currentSession));
}

export const authStore = {
  getSession: () => currentSession,
  getAccessToken: () => currentSession?.accessToken ?? null,
  getRefreshToken: () => currentSession?.refreshToken ?? null,
  hasRole: (roles: Role[]) => {
    if (!currentSession) return false;
    if (currentSession.roles.includes('SUPER_USUARIO')) return true;
    return roles.some((role) => currentSession?.roles.includes(role));
  },
  setSession: (session: AuthSession) => {
    currentSession = session;
    window.localStorage.setItem(STORAGE_KEY, JSON.stringify(session));
    emit();
  },
  clearSession: () => {
    currentSession = null;
    window.localStorage.removeItem(STORAGE_KEY);
    emit();
  },
  subscribe: (listener: Listener) => {
    listeners.add(listener);
    return () => listeners.delete(listener);
  },
};

