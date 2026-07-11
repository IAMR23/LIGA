import type { PropsWithChildren } from 'react';
import { Link } from 'react-router-dom';

interface AuthShellProps extends PropsWithChildren {
  title: string;
  subtitle: string;
}

export function AuthShell({ title, subtitle, children }: AuthShellProps) {
  return (
    <main className="auth-screen">
      <section className="auth-panel" aria-label={title}>
        <Link className="brand-inline" to="/onboarding">
          <span className="brand-mark">LF</span>
          <span>LigaFutbol</span>
        </Link>
        <div className="auth-heading">
          <h1>{title}</h1>
          <p>{subtitle}</p>
        </div>
        {children}
      </section>
    </main>
  );
}

