import { useMutation } from '@tanstack/react-query';
import { FormEvent, useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { authStore } from '../../../app/store/authStore';
import { authService } from '../services/authService';
import { AuthShell } from './AuthShell';

export function RegisterPage() {
  const navigate = useNavigate();
  const [form, setForm] = useState({
    nombreCompleto: '',
    email: '',
    username: '',
    password: '',
    confirmPassword: '',
  });

  const registerMutation = useMutation({
    mutationFn: authService.register,
    onSuccess: (session) => {
      authStore.setSession(session);
      navigate('/dashboard', { replace: true });
    },
  });

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    registerMutation.mutate(form);
  }

  return (
    <AuthShell title="Registro" subtitle="Crea una cuenta para solicitar acceso a la liga.">
      <form className="form-stack" onSubmit={handleSubmit}>
        <label>
          Nombre completo
          <input value={form.nombreCompleto} onChange={(event) => setForm((current) => ({ ...current, nombreCompleto: event.target.value }))} required />
        </label>
        <label>
          Correo
          <input type="email" value={form.email} onChange={(event) => setForm((current) => ({ ...current, email: event.target.value }))} required />
        </label>
        <label>
          Usuario
          <input value={form.username} onChange={(event) => setForm((current) => ({ ...current, username: event.target.value }))} required />
        </label>
        <label>
          Contraseña
          <input type="password" value={form.password} onChange={(event) => setForm((current) => ({ ...current, password: event.target.value }))} required />
        </label>
        <label>
          Confirmar contraseña
          <input
            type="password"
            value={form.confirmPassword}
            onChange={(event) => setForm((current) => ({ ...current, confirmPassword: event.target.value }))}
            required
          />
        </label>

        {registerMutation.isError && <p className="form-error">No se pudo completar el registro.</p>}

        <button className="primary-button" type="submit" disabled={registerMutation.isPending}>
          {registerMutation.isPending ? 'Registrando...' : 'Registrarse'}
        </button>

        <div className="auth-links">
          <Link to="/login">Ya tengo cuenta</Link>
        </div>
      </form>
    </AuthShell>
  );
}

