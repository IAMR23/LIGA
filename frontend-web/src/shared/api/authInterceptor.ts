import type { AxiosError, InternalAxiosRequestConfig } from 'axios';
import { authStore } from '../../app/store/authStore';
import type { AuthSession } from '../types/auth';
import { API_URL, httpClient } from './httpClient';

let refreshPromise: Promise<AuthSession> | null = null;

function addToken(config: InternalAxiosRequestConfig) {
  const token = authStore.getAccessToken();
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }

  return config;
}

async function refreshSession() {
  const refreshToken = authStore.getRefreshToken();
  if (!refreshToken) {
    throw new Error('No refresh token');
  }

  refreshPromise ??= fetch(`${API_URL}/auth/refresh-token`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ refreshToken }),
  })
    .then(async (response) => {
      if (!response.ok) {
        throw new Error('Refresh token rejected');
      }

      return (await response.json()) as AuthSession;
    })
    .then((session) => {
      authStore.setSession(session);
      return session;
    })
    .finally(() => {
      refreshPromise = null;
    });

  return refreshPromise;
}

export function configureAuthInterceptor() {
  httpClient.interceptors.request.use(addToken);

  httpClient.interceptors.response.use(
    (response) => response,
    async (error: AxiosError) => {
      const originalRequest = error.config as (InternalAxiosRequestConfig & { _retry?: boolean }) | undefined;

      if (error.response?.status !== 401 || !originalRequest || originalRequest._retry) {
        return Promise.reject(error);
      }

      originalRequest._retry = true;

      try {
        const session = await refreshSession();
        originalRequest.headers.Authorization = `Bearer ${session.accessToken}`;
        return httpClient(originalRequest);
      } catch (refreshError) {
        authStore.clearSession();
        window.location.assign('/login');
        return Promise.reject(refreshError);
      }
    },
  );
}

