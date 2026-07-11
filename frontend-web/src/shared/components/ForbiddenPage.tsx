import { ShieldAlert } from 'lucide-react';
import { Link } from 'react-router-dom';

export function ForbiddenPage() {
  return (
    <main className="center-screen">
      <section className="message-panel">
        <ShieldAlert size={34} />
        <h1>403</h1>
        <p>No tienes permisos para ver este modulo.</p>
        <Link className="primary-link" to="/dashboard">
          Volver al dashboard
        </Link>
      </section>
    </main>
  );
}

