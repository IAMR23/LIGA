import { HttpErrorResponse } from '@angular/common/http';
import { ApiError } from '../models/auth.model';

export function getApiErrorMessage(error: unknown, fallback: string): string {
  if (error instanceof HttpErrorResponse) {
    if (error.status === 0) {
      return 'No se pudo conectar con el servidor.';
    }

    const response = error.error as Partial<ApiError> | null;
    return response?.detail || response?.message || fallback;
  }

  return fallback;
}
