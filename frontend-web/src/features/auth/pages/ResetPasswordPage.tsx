import { useMutation } from '@tanstack/react-query';
import { FormEvent, useMemo, useState } from 'react';
import { Link, useSearchParams } from 'react-router-dom';
import { authService } from '../services/authService';
import { AuthShell } from './AuthShell';

export function ResetPasswordPage() {
  const [searchParams] = useSearchParams();
  const initialToken = useMemo(() => searchParams.get('token') ?? '', [searchParams]);
  const [form, setForm] = useState({ token: initialToken, newPassword: '', confirmPassword: '' });

  const mutation = useMutation({
    mutationFn: () => authService.resetPassword(form.token, form.newPassword, form.confirmPassword),
  });

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    mutation.mutate();
  }

  return (
    <AuthShell title="Nueva contraseña" subtitle="Define una contraseña nueva para tu cuenta.">
      <form className="form-stack" onSubmit={handleSubmit}>
        <label>
          Token
          <input value={form.token} onChange={(event) => setForm((current) => ({ ...current, token: event.target.value }))} required />
        </label>
        <label>
          Nueva contraseña
          <input
            type="password"
            value={form.newPassword}
            onChange={(event) => setForm((current) => ({ ...current, newPassword: event.target.value }))}
            required
          />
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

        {mutation.isSuccess && <p className="form-success">{mutation.data.message}</p>}
        {mutation.isError && <p className="form-error">No se pudo actualizar la contraseña.</p>}

        <button className="primary-button" type="submit" disabled={mutation.isPending}>
          {mutation.isPending ? 'Actualizando...' : 'Actualizar contraseña'}
        </button>

        <div className="auth-links">
          <Link to="/login">Volver a login</Link>
        </div>
      </form>
    </AuthShell>
  );
}

