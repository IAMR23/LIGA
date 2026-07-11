import { Navigate, Route, Routes } from 'react-router-dom';
import { AuthGuard } from '../../shared/guards/AuthGuard';
import { RoleGuard } from '../../shared/guards/RoleGuard';
import { AppLayout } from '../../shared/layouts/AppLayout';
import { LoginPage } from '../../features/auth/pages/LoginPage';
import { RegisterPage } from '../../features/auth/pages/RegisterPage';
import { ForgotPasswordPage } from '../../features/auth/pages/ForgotPasswordPage';
import { ResetPasswordPage } from '../../features/auth/pages/ResetPasswordPage';
import { DashboardPage } from '../../features/dashboard/DashboardPage';
import { LogsPage } from '../../features/logs/pages/LogsPage';
import { OnboardingPage } from '../../features/onboarding/pages/OnboardingPage';
import { ReportLibraryPage } from '../../features/reportes/pages/ReportLibraryPage';
import { ForbiddenPage } from '../../shared/components/ForbiddenPage';
import { ModulePage } from '../../shared/components/ModulePage';

export function AppRoutes() {
  return (
    <Routes>
      <Route path="/" element={<Navigate to="/onboarding" replace />} />
      <Route path="/onboarding" element={<OnboardingPage />} />
      <Route path="/login" element={<LoginPage />} />
      <Route path="/register" element={<RegisterPage />} />
      <Route path="/forgot-password" element={<ForgotPasswordPage />} />
      <Route path="/reset-password" element={<ResetPasswordPage />} />
      <Route path="/403" element={<ForbiddenPage />} />

      <Route element={<AuthGuard />}>
        <Route element={<AppLayout />}>
          <Route path="/dashboard" element={<DashboardPage />} />
          <Route path="/torneos" element={<ModulePage title="Torneos" module="torneos" />} />
          <Route path="/equipos" element={<ModulePage title="Equipos" module="equipos" />} />
          <Route path="/jugadores" element={<ModulePage title="Jugadores" module="jugadores" />} />
          <Route path="/partidos" element={<ModulePage title="Partidos" module="partidos" />} />
          <Route path="/arbitraje" element={<ModulePage title="Arbitraje" module="arbitraje" />} />
          <Route path="/vocalia" element={<ModulePage title="Vocalia" module="vocalia" />} />
          <Route path="/sanciones" element={<ModulePage title="Sanciones" module="sanciones" />} />
          <Route path="/pagos" element={<ModulePage title="Pagos" module="pagos" />} />
          <Route path="/estadisticas" element={<ModulePage title="Estadisticas" module="estadisticas" />} />
          <Route path="/usuarios" element={<ModulePage title="Usuarios" module="usuarios" />} />
          <Route path="/roles" element={<ModulePage title="Roles" module="roles" />} />
          <Route path="/sync-conflictos" element={<ModulePage title="Conflictos de sincronizacion" module="sync/conflictos" />} />

          <Route element={<RoleGuard roles={['SUPER_USUARIO', 'ADMIN']} />}>
            <Route path="/reportes" element={<ReportLibraryPage />} />
          </Route>

          <Route element={<RoleGuard roles={['SUPER_USUARIO']} />}>
            <Route path="/logs" element={<LogsPage />} />
          </Route>
        </Route>
      </Route>

      <Route path="*" element={<Navigate to="/onboarding" replace />} />
    </Routes>
  );
}

