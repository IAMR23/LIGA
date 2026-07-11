import {
  Activity,
  BadgeDollarSign,
  BarChart3,
  CalendarDays,
  ClipboardList,
  FileText,
  Home,
  LogOut,
  ScrollText,
  Shield,
  Trophy,
  Users,
  type LucideIcon,
} from 'lucide-react';
import { NavLink, Outlet, useNavigate } from 'react-router-dom';
import { authStore } from '../../app/store/authStore';
import { useAuth } from '../../features/auth/hooks/useAuth';
import type { Role } from '../types/auth';

interface NavItem {
  to: string;
  label: string;
  icon: LucideIcon;
  roles?: Role[];
}

const navItems: NavItem[] = [
  { to: '/dashboard', label: 'Dashboard', icon: Home },
  { to: '/torneos', label: 'Torneos', icon: Trophy, roles: ['SUPER_USUARIO', 'ADMIN'] },
  { to: '/equipos', label: 'Equipos', icon: Shield, roles: ['SUPER_USUARIO', 'ADMIN', 'DELEGADO'] },
  { to: '/jugadores', label: 'Jugadores', icon: Users, roles: ['SUPER_USUARIO', 'ADMIN', 'DELEGADO'] },
  { to: '/partidos', label: 'Partidos', icon: CalendarDays },
  { to: '/arbitraje', label: 'Arbitraje', icon: ClipboardList, roles: ['SUPER_USUARIO', 'ADMIN', 'ARBITRO'] },
  { to: '/vocalia', label: 'Vocalia', icon: ScrollText, roles: ['SUPER_USUARIO', 'ADMIN', 'VOCAL'] },
  { to: '/sanciones', label: 'Sanciones', icon: Activity, roles: ['SUPER_USUARIO', 'ADMIN', 'DELEGADO', 'JUGADOR'] },
  { to: '/pagos', label: 'Pagos', icon: BadgeDollarSign, roles: ['SUPER_USUARIO', 'ADMIN', 'VOCAL'] },
  { to: '/estadisticas', label: 'Estadisticas', icon: BarChart3 },
  { to: '/reportes', label: 'Reportes', icon: FileText, roles: ['SUPER_USUARIO', 'ADMIN'] },
  { to: '/logs', label: 'Logs', icon: ScrollText, roles: ['SUPER_USUARIO'] },
  { to: '/usuarios', label: 'Usuarios', icon: Users, roles: ['SUPER_USUARIO', 'ADMIN'] },
  { to: '/roles', label: 'Roles', icon: Shield, roles: ['SUPER_USUARIO'] },
];

export function AppLayout() {
  const navigate = useNavigate();
  const { session } = useAuth();
  const visibleItems = navItems.filter((item) => !item.roles || authStore.hasRole(item.roles));

  function handleLogout() {
    authStore.clearSession();
    navigate('/login', { replace: true });
  }

  return (
    <div className="app-shell">
      <aside className="sidebar">
        <div className="brand-block">
          <div className="brand-mark">LF</div>
          <div>
            <strong>LigaFutbol</strong>
            <span>Administracion</span>
          </div>
        </div>

        <nav className="sidebar-nav" aria-label="Navegacion principal">
          {visibleItems.map((item) => {
            const Icon = item.icon;
            return (
              <NavLink key={item.to} to={item.to} className={({ isActive }) => (isActive ? 'nav-link active' : 'nav-link')}>
                <Icon size={18} />
                <span>{item.label}</span>
              </NavLink>
            );
          })}
        </nav>
      </aside>

      <div className="main-shell">
        <header className="topbar">
          <div>
            <span className="muted">Sesion activa</span>
            <strong>{session?.nombreCompleto ?? 'Usuario'}</strong>
          </div>
          <div className="topbar-actions">
            <span className="role-pill">{session?.roles[0] ?? 'PUBLICO'}</span>
            <button className="icon-button" type="button" onClick={handleLogout} aria-label="Cerrar sesion" title="Cerrar sesion">
              <LogOut size={18} />
            </button>
          </div>
        </header>

        <main className="content">
          <Outlet />
        </main>
      </div>
    </div>
  );
}
