import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AuthGuard } from './core/guards/auth.guard';
import { RoleGuard } from './core/guards/role.guard';
import { ForgotPasswordComponent } from './features/auth/pages/forgot-password/forgot-password.component';
import { LoginComponent } from './features/auth/pages/login/login.component';
import { RegisterComponent } from './features/auth/pages/register/register.component';
import { ResetPasswordComponent } from './features/auth/pages/reset-password/reset-password.component';
import { OnboardingComponent } from './features/onboarding/onboarding.component';
import { ForbiddenComponent } from './shared/components/forbidden/forbidden.component';
import { AppLayoutComponent } from './shared/layouts/app-layout/app-layout.component';

const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'onboarding' },
  { path: 'onboarding', component: OnboardingComponent },
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent },
  { path: 'forgot-password', component: ForgotPasswordComponent },
  { path: 'reset-password', component: ResetPasswordComponent },
  { path: '403', component: ForbiddenComponent },
  {
    path: '',
    component: AppLayoutComponent,
    canActivate: [AuthGuard],
    children: [
      { path: 'dashboard', loadChildren: () => import('./features/dashboard/dashboard.module').then((module) => module.DashboardModule) },
      {
        path: 'torneos',
        canActivate: [RoleGuard],
        data: { roles: ['SUPER_USUARIO', 'ADMIN'] },
        loadChildren: () => import('./features/torneos/torneos.module').then((module) => module.TorneosModule),
      },
      {
        path: 'equipos',
        canActivate: [RoleGuard],
        data: { roles: ['SUPER_USUARIO', 'ADMIN', 'DELEGADO'] },
        loadChildren: () => import('./features/equipos/equipos.module').then((module) => module.EquiposModule),
      },
      {
        path: 'jugadores',
        canActivate: [RoleGuard],
        data: { roles: ['SUPER_USUARIO', 'ADMIN', 'DELEGADO', 'JUGADOR'] },
        loadChildren: () => import('./features/jugadores/jugadores.module').then((module) => module.JugadoresModule),
      },
      { path: 'partidos', loadChildren: () => import('./features/partidos/partidos.module').then((module) => module.PartidosModule) },
      {
        path: 'partido-eventos',
        canActivate: [RoleGuard],
        data: { roles: ['SUPER_USUARIO', 'ADMIN', 'ARBITRO'] },
        loadChildren: () => import('./features/partido-eventos/partido-eventos.module').then((module) => module.PartidoEventosModule),
      },
      {
        path: 'vocalia',
        canActivate: [RoleGuard],
        data: { roles: ['SUPER_USUARIO', 'ADMIN', 'VOCAL'] },
        loadChildren: () => import('./features/vocalia/vocalia.module').then((module) => module.VocaliaModule),
      },
    ],
  },
  { path: '**', redirectTo: 'onboarding' },
];

@NgModule({ imports: [RouterModule.forRoot(routes, { scrollPositionRestoration: 'enabled' })], exports: [RouterModule] })
export class AppRoutingModule {}
