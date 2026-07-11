import { Navigate, Outlet } from 'react-router-dom';
import { authStore } from '../../app/store/authStore';
import type { Role } from '../types/auth';

interface RoleGuardProps {
  roles: Role[];
}

export function RoleGuard({ roles }: RoleGuardProps) {
  if (!authStore.hasRole(roles)) {
    return <Navigate to="/403" replace />;
  }

  return <Outlet />;
}

