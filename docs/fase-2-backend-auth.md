# Fase 2 - Backend Auth

Estado actual:

- Solucion .NET creada en `backend/LigaFutbol.sln`.
- Proyectos creados:
  - `LigaFutbol.Api`
  - `LigaFutbol.Application`
  - `LigaFutbol.Domain`
  - `LigaFutbol.Infrastructure`
  - `LigaFutbol.Tests`
- JWT Bearer configurado con politica global: todos los endpoints requieren token salvo los marcados con `AllowAnonymous`.
- Endpoints publicos creados:
  - `POST /api/auth/login`
  - `POST /api/auth/register`
  - `POST /api/auth/refresh-token`
  - `POST /api/auth/logout`
  - `POST /api/auth/forgot-password`
  - `POST /api/auth/reset-password`
  - `GET /api/public/onboarding`
  - `GET /api/public/torneos`
- Entidades base creadas:
  - `Usuario`
  - `Rol`
  - `Permiso`
  - `RefreshToken`
  - `PasswordResetToken`
  - `AuditLog`
  - `UserLoginLog`
  - `ErrorLog`
- Seed inicial de roles, permisos y SUPER_USUARIO.
- Login exitoso y fallido registra `user_login_logs`.
- Refresh token rota y revoca el token anterior.
- Logout revoca refresh token.
- Middleware global de errores registra `error_logs`.
- Unit of Work creado con transacciones.
- `database/schema.sql` agregado como referencia de tablas de autenticacion, roles, permisos y logs.

Pendiente para cerrar Fase 2 por completo:

- Instalar SDK .NET 8 y ejecutar `dotnet restore` / `dotnet build`.
- Generar migraciones EF Core reales.
- Reemplazar `EnsureCreatedAsync` por `MigrateAsync` cuando existan migraciones.
- Implementar endpoints completos de administracion de usuarios, roles y permisos.
- Agregar pruebas automatizadas de login, refresh token, logout y rutas protegidas.

Nota:

La app movil no se desarrolla en esta fase.

