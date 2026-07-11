import { httpClient } from '../../../shared/api/httpClient';
import type { AuthSession, LoginRequest, PublicMessageResponse, RegisterRequest } from '../../../shared/types/auth';

export const authService = {
  async login(request: LoginRequest) {
    const { data } = await httpClient.post<AuthSession>('/auth/login', request);
    return data;
  },
  async register(request: RegisterRequest) {
    const { data } = await httpClient.post<AuthSession>('/auth/register', request);
    return data;
  },
  async forgotPassword(email: string) {
    const { data } = await httpClient.post<PublicMessageResponse>('/auth/forgot-password', { email });
    return data;
  },
  async resetPassword(token: string, newPassword: string, confirmPassword: string) {
    const { data } = await httpClient.post<PublicMessageResponse>('/auth/reset-password', {
      token,
      newPassword,
      confirmPassword,
    });
    return data;
  },
};

