import { useMutation } from '@tanstack/react-query';
import { Eye, EyeOff } from 'lucide-react';
import { FormEvent, useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { authStore } from '../../../app/store/authStore';
import { authService } from '../services/authService';
import { AuthShell } from './AuthShell';

export function LoginPage() {
  const navigate = useNavigate();
  const [showPassword, setShowPassword] = useState(false);
  const [form, setForm] = useState({ usuarioOCorreo: '', password: '' });

  const loginMutation = useMutation({
    mutationFn: authService.login,
    onSuccess: (session) => {
      authStore.setSession(session);
      navigate('/dashboard', { replace: true });
    },
  });

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    loginMutation.mutate({ ...form, platform: 'web' });
  }

  return (
    <AuthShell title="Ingresar" subtitle="Accede a tu panel segun el rol asignado.">
      <form className="form-stack" onSubmit={handleSubmit}>
        <label>
          Usuario o correo
          <input
            autoComplete="username"
            value={form.usuarioOCorreo}
            onChange={(event) => setForm((current) => ({ ...current, usuarioOCorreo: event.target.value }))}
            required
          />
        </label>

        <label>
          Contraseña
          <span className="password-field">
            <input
              autoComplete="current-password"
              type={showPassword ? 'text' : 'password'}
              value={form.password}
              onChange={(event) => setForm((current) => ({ ...current, password: event.target.value }))}
              required
            />
            <button
              type="button"
              className="icon-button input-action"
              onClick={() => setShowPassword((value) => !value)}
              aria-label={showPassword ? 'Ocultar contraseña' : 'Mostrar contraseña'}
              title={showPassword ? 'Ocultar contraseña' : 'Mostrar contraseña'}
            >
              {showPassword ? <EyeOff size={18} /> : <Eye size={18} />}
            </button>
          </span>
        </label>

        {loginMutation.isError && <p className="form-error">No se pudo iniciar sesion. Revisa tus credenciales.</p>}

        <button className="primary-button" type="submit" disabled={loginMutation.isPending}>
          {loginMutation.isPending ? 'Ingresando...' : 'Ingresar'}
        </button>

        <div className="auth-links">
          <Link to="/forgot-password">Recuperar contraseña</Link>
          <Link to="/register">Registrarse</Link>
        </div>
      </form>
    </AuthShell>
  );
}

