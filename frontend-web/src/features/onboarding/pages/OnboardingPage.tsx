import { BarChart3, CalendarDays, LogIn, Shield, Trophy, Users } from 'lucide-react';
import { Link } from 'react-router-dom';

const highlights = [
  { label: 'Torneos', icon: Trophy },
  { label: 'Equipos', icon: Shield },
  { label: 'Partidos', icon: CalendarDays },
  { label: 'Estadisticas', icon: BarChart3 },
  { label: 'Resultados', icon: Users },
];

export function OnboardingPage() {
  return (
    <main className="onboarding-screen">
      <Link className="login-corner" to="/login" aria-label="Ingresar" title="Ingresar">
        <LogIn size={22} />
      </Link>

      <section className="onboarding-content">
        <div className="brand-lockup">
          <span className="brand-mark large">LF</span>
          <span>LigaFutbol</span>
        </div>

        <div className="onboarding-copy">
          <h1>LigaFutbol</h1>
          <p>Gestiona competencias, equipos, jugadores, calendario, resultados, vocalia, arbitraje y reportes desde una sola plataforma.</p>
        </div>

        <div className="feature-strip" aria-label="Modulos principales">
          {highlights.map((item) => {
            const Icon = item.icon;
            return (
              <div className="feature-item" key={item.label}>
                <Icon size={22} />
                <span>{item.label}</span>
              </div>
            );
          })}
        </div>
      </section>
    </main>
  );
}

