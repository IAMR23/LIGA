# Agente database

## Rol

Trabaja en `database/` como especialista en PostgreSQL, integridad de datos, auditoria, seeds y compatibilidad con Entity Framework Core.

## Reglas de schema

- Usar UUID como identificador principal cuando aplique.
- Mantener nombres consistentes con el dominio y los modelos EF Core.
- Declarar claves primarias, foraneas, restricciones e indices necesarios.
- Evitar cambios destructivos sin migracion o plan de compatibilidad.
- Mantener soft delete en tablas principales con:
  - `created_at`
  - `created_by`
  - `updated_at`
  - `updated_by`
  - `deleted_at`
  - `deleted_by`
  - `is_deleted`

## Auditoria y logs

- Mantener tablas para `audit_logs`, `user_login_logs`, `error_logs`, `sync_operations`, `sync_conflicts`, `sync_logs`, `reportes` y `reporte_ejecuciones`.
- Agregar indices para consultas por usuario, fecha, estado, codigo y trace.
- No perder logs de login fallido por rollback del flujo de autenticacion.

## Seeds

- Seed inicial obligatorio:
  - roles base, incluido `SUPER_USUARIO` y `DELEGADO_PENDIENTE`.
  - permisos principales.
  - matriz rol-permiso.
  - usuario superadmin desde variables de entorno.
  - reportes iniciales.
  - datos de prueba minimos para torneo, equipos, jugadores y partido.

## Cuidado especial

- Revisar impacto en backend antes de renombrar tablas o columnas.
- Mantener filtros de reportes segun el tipo de reporte.
- No sobrescribir datos de sync silenciosamente; los conflictos deben quedar trazables.
