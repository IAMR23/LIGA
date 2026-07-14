import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { finalize } from 'rxjs';
import { Role } from '../../../core/models/auth.model';
import { AuthService } from '../../../core/services/auth.service';
import { TokenStorageService } from '../../../core/services/token-storage.service';

interface NavigationItem {
  label: string;
  route: string;
  icon: string;
  roles?: Role[];
}

@Component({
  selector: 'app-layout',
  standalone: false,
  templateUrl: './app-layout.component.html',
  styleUrl: './app-layout.component.css',
})
export class AppLayoutComponent {
  sidebarOpen = false;
  loggingOut = false;

  readonly navigation: NavigationItem[] = [
    { label: 'Dashboard', route: '/dashboard', icon: 'layout-dashboard' },
    { label: 'Torneos', route: '/torneos', icon: 'trophy', roles: ['SUPER_USUARIO', 'ADMIN'] },
    { label: 'Equipos', route: '/equipos', icon: 'shield', roles: ['SUPER_USUARIO', 'ADMIN', 'DELEGADO'] },
    { label: 'Jugadores', route: '/jugadores', icon: 'users', roles: ['SUPER_USUARIO', 'ADMIN', 'DELEGADO'] },
    { label: 'Partidos', route: '/partidos', icon: 'calendar-days' },
    { label: 'Eventos', route: '/partido-eventos', icon: 'activity', roles: ['SUPER_USUARIO', 'ADMIN', 'ARBITRO'] },
    { label: 'Vocalia', route: '/vocalia', icon: 'clipboard-check', roles: ['SUPER_USUARIO', 'ADMIN', 'VOCAL'] },
  ];

  constructor(
    readonly tokenStorage: TokenStorageService,
    private readonly authService: AuthService,
    private readonly router: Router,
  ) {}

  get visibleNavigation(): NavigationItem[] {
    return this.navigation.filter((item) => !item.roles || this.tokenStorage.hasAnyRole(item.roles));
  }

  closeSidebar(): void {
    this.sidebarOpen = false;
  }

  logout(): void {
    this.loggingOut = true;
    this.authService.logout().pipe(
      finalize(() => {
        this.tokenStorage.clear();
        this.loggingOut = false;
        void this.router.navigate(['/login']);
      }),
    ).subscribe({ error: () => undefined });
  }
}
