import { useMutation } from '@tanstack/react-query';
import { FormEvent, useState } from 'react';
import { Link } from 'react-router-dom';
import { authService } from '../services/authService';
import { AuthShell } from './AuthShell';

export function ForgotPasswordPage() {
  const [email, setEmail] = useState('');

  const mutation = useMutation({
    mutationFn: authService.forgotPassword,
  });

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    mutation.mutate(email);
  }

  return (
    <AuthShell title="Recuperar contraseña" subtitle="Recibe instrucciones para restablecer el acceso.">
      <form className="form-stack" onSubmit={handleSubmit}>
        <label>
          Correo
          <input type="email" value={email} onChange={(event) => setEmail(event.target.value)} required />
        </label>

        {mutation.isSuccess && <p className="form-success">{mutation.data.message}</p>}
        {mutation.isError && <p className="form-error">No se pudo enviar la solicitud.</p>}

        <button className="primary-button" type="submit" disabled={mutation.isPending}>
          {mutation.isPending ? 'Enviando...' : 'Enviar instrucciones'}
        </button>

        <div className="auth-links">
          <Link to="/login">Volver a login</Link>
        </div>
      </form>
    </AuthShell>
  );
}

