import { HttpBackend, HttpClient, HttpErrorResponse, HttpEvent, HttpHandler, HttpInterceptor, HttpRequest } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, catchError, finalize, shareReplay, switchMap, throwError } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthSession } from '../models/auth.model';
import { TokenStorageService } from '../services/token-storage.service';

@Injectable()
export class AuthInterceptor implements HttpInterceptor {
  private readonly rawHttp: HttpClient;
  private refreshRequest$: Observable<AuthSession> | null = null;

  constructor(
    backend: HttpBackend,
    private readonly tokenStorage: TokenStorageService,
    private readonly router: Router,
  ) {
    this.rawHttp = new HttpClient(backend);
  }

  intercept(request: HttpRequest<unknown>, next: HttpHandler): Observable<HttpEvent<unknown>> {
    const authenticatedRequest = this.withAccessToken(request);

    return next.handle(authenticatedRequest).pipe(
      catchError((error: unknown) => {
        if (!(error instanceof HttpErrorResponse) || error.status !== 401 || this.isAuthRequest(request.url)) {
          return throwError(() => error);
        }

        return this.refresh().pipe(
          switchMap((session) => next.handle(request.clone({
            setHeaders: { Authorization: `Bearer ${session.accessToken}` },
          }))),
          catchError((refreshError: unknown) => {
            this.tokenStorage.clear();
            void this.router.navigate(['/login']);
            return throwError(() => refreshError);
          }),
        );
      }),
    );
  }

  private withAccessToken(request: HttpRequest<unknown>): HttpRequest<unknown> {
    const token = this.tokenStorage.accessToken;
    return token
      ? request.clone({ setHeaders: { Authorization: `Bearer ${token}` } })
      : request;
  }

  private refresh(): Observable<AuthSession> {
    const refreshToken = this.tokenStorage.session?.refreshToken;
    if (!refreshToken) {
      return throwError(() => new Error('No existe refresh token'));
    }

    this.refreshRequest$ ??= this.rawHttp
      .post<AuthSession>(`${environment.apiUrl}/auth/refresh-token`, { refreshToken })
      .pipe(
        switchMap((session) => {
          this.tokenStorage.setSession(session);
          return [session];
        }),
        finalize(() => { this.refreshRequest$ = null; }),
        shareReplay(1),
      );

    return this.refreshRequest$;
  }

  private isAuthRequest(url: string): boolean {
    return ['/auth/login', '/auth/register', '/auth/refresh-token'].some((path) => url.endsWith(path));
  }
}
