import { useQuery } from '@tanstack/react-query';
import { Activity, CalendarClock, ShieldCheck, Trophy } from 'lucide-react';
import { httpClient } from '../../shared/api/httpClient';
import { useAuth } from '../auth/hooks/useAuth';

const stats = [
  { label: 'Torneos activos', value: '0', icon: Trophy },
  { label: 'Partidos programados', value: '0', icon: CalendarClock },
  { label: 'Equipos registrados', value: '0', icon: ShieldCheck },
  { label: 'Eventos recientes', value: '0', icon: Activity },
];

export function DashboardPage() {
  const { session } = useAuth();
  const healthQuery = useQuery({
    queryKey: ['dashboard-public-onboarding'],
    queryFn: async () => {
      const { data } = await httpClient.get('/public/onboarding');
      return data as { app: string };
    },
  });

  return (
    <section className="page-stack">
      <div className="page-heading">
        <div>
          <span className="eyebrow">Panel principal</span>
          <h1>Dashboard</h1>
        </div>
        <span className="status-chip">{healthQuery.isSuccess ? 'API conectada' : 'API pendiente'}</span>
      </div>

      <div className="stat-grid">
        {stats.map((item) => {
          const Icon = item.icon;
          return (
            <article className="stat-card" key={item.label}>
              <Icon size={22} />
              <div>
                <strong>{item.value}</strong>
                <span>{item.label}</span>
              </div>
            </article>
          );
        })}
      </div>

      <section className="work-panel">
        <h2>Resumen de acceso</h2>
        <div className="detail-grid">
          <span>Usuario</span>
          <strong>{session?.username}</strong>
          <span>Correo</span>
          <strong>{session?.email}</strong>
          <span>Roles</span>
          <strong>{session?.roles.join(', ')}</strong>
        </div>
      </section>
    </section>
  );
}

