export type Role =
  | 'SUPER_USUARIO'
  | 'ADMIN'
  | 'ARBITRO'
  | 'VOCAL'
  | 'DELEGADO'
  | 'DELEGADO_PENDIENTE'
  | 'JUGADOR'
  | 'PUBLICO';

export interface AuthSession {
  usuarioId: string;
  nombreCompleto: string;
  email: string;
  username: string;
  roles: Role[];
  accessToken: string;
  refreshToken: string;
  accessTokenExpiresAt: string;
  refreshTokenExpiresAt: string;
}

export interface LoginRequest {
  usuarioOCorreo: string;
  password: string;
  deviceId?: string;
  platform?: string;
}

export interface RegisterRequest {
  nombreCompleto: string;
  email: string;
  username: string;
  password: string;
  confirmPassword: string;
}

export interface ApiMessage {
  success: boolean;
  message: string;
}

export interface ApiError {
  success: false;
  message: string;
  detail?: string;
  traceId?: string;
}
