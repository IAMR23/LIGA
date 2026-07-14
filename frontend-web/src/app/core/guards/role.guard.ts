import { Injectable } from '@angular/core';
import { ActivatedRouteSnapshot, CanActivate, Router, UrlTree } from '@angular/router';
import { Role } from '../models/auth.model';
import { TokenStorageService } from '../services/token-storage.service';

@Injectable({ providedIn: 'root' })
export class RoleGuard implements CanActivate {
  constructor(
    private readonly tokenStorage: TokenStorageService,
    private readonly router: Router,
  ) {}

  canActivate(route: ActivatedRouteSnapshot): boolean | UrlTree {
    const roles = (route.data['roles'] as Role[] | undefined) ?? [];
    return roles.length === 0 || this.tokenStorage.hasAnyRole(roles)
      ? true
      : this.router.createUrlTree(['/403']);
  }
}
