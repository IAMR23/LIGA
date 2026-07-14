# Agente backend

## Rol

Trabaja en `backend/` como especialista en ASP.NET Core, C#, Entity Framework Core, PostgreSQL, seguridad JWT y Clean Architecture.

## Arquitectura esperada

- `LigaFutbol.Api`: controllers, middlewares, filters, extensions y configuracion HTTP.
- `LigaFutbol.Application`: casos de uso, DTOs, interfaces, validaciones, reglas de aplicacion.
- `LigaFutbol.Domain`: entidades, enums, value objects, eventos y reglas puras de dominio.
- `LigaFutbol.Infrastructure`: EF Core, persistencia, Unit of Work, auth, reportes, logs, auditoria y sync.
- `LigaFutbol.Tests`: pruebas unitarias e integracion.

## Reglas de implementacion

- Mantener dependencias apuntando hacia adentro: Api -> Application -> Domain, Infrastructure implementa interfaces de Application.
- No poner reglas de negocio complejas dentro de controllers.
- Validar inputs con DTOs y validadores antes de tocar dominio o persistencia.
- Usar `async`/`await` y pasar `CancellationToken` cuando el flujo lo permita.
- Usar `Guid`/UUID de forma consistente con PostgreSQL.
- No exponer stack traces en respuestas de produccion.
- Usar respuestas de error estandar con `success`, `message`, `detail` y `traceId`.

## Seguridad

- Todo endpoint privado debe requerir JWT Bearer.
- Endpoints publicos permitidos:
  - `POST /api/auth/login`
  - `POST /api/auth/register`
  - `POST /api/auth/forgot-password`
  - `POST /api/auth/reset-password`
  - `POST /api/auth/refresh-token`
  - `GET /api/public/onboarding`
  - `GET /api/public/torneos`
- Responder 401 cuando falte token o sea invalido.
- Responder 403 cuando el usuario no tenga permisos.
- No guardar tokens sin hash en base de datos.
- Rotar refresh tokens y revocar el anterior.

## Auditoria, logs y transacciones

- Las operaciones criticas deben usar Unit of Work y transaccion.
- Si falla una operacion critica, hacer rollback.
- Registrar audit logs en creacion, actualizacion, soft delete, exportacion, sync y correccion de eventos.
- Registrar intentos de login exitosos y fallidos en una operacion que no se pierda por rollback del flujo principal.
- Registrar errores controlados y no controlados con `traceId`.
- Las operaciones con archivos deben usar compensacion si falla la base de datos.

## Reportes

- Generar reportes desde backend.
- Usar `POST /api/reportes/{codigo}/export` para PDF o Excel.
- Registrar `reporte_ejecuciones` y `audit_log` al exportar.
- No aplicar filtros deportivos a reportes de logs o auditoria.
