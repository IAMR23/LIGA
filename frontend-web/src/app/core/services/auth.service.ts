import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ApiMessage, AuthSession, LoginRequest, RegisterRequest } from '../models/auth.model';
import { TokenStorageService } from './token-storage.service';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly apiUrl = `${environment.apiUrl}/auth`;

  constructor(
    private readonly http: HttpClient,
    private readonly tokenStorage: TokenStorageService,
  ) {}

  login(request: LoginRequest): Observable<AuthSession> {
    return this.http.post<AuthSession>(`${this.apiUrl}/login`, request).pipe(
      tap((session) => this.tokenStorage.setSession(session)),
    );
  }

  register(request: RegisterRequest): Observable<AuthSession> {
    return this.http.post<AuthSession>(`${this.apiUrl}/register`, request).pipe(
      tap((session) => this.tokenStorage.setSession(session)),
    );
  }

  forgotPassword(email: string): Observable<ApiMessage> {
    return this.http.post<ApiMessage>(`${this.apiUrl}/forgot-password`, { email });
  }

  resetPassword(token: string, newPassword: string, confirmPassword: string): Observable<ApiMessage> {
    return this.http.post<ApiMessage>(`${this.apiUrl}/reset-password`, {
      token,
      newPassword,
      confirmPassword,
    });
  }

  logout(): Observable<ApiMessage> {
    const refreshToken = this.tokenStorage.session?.refreshToken ?? '';
    return this.http.post<ApiMessage>(`${this.apiUrl}/logout`, { refreshToken }).pipe(
      tap(() => this.tokenStorage.clear()),
    );
  }
}
