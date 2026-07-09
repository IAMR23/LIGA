Actúa como arquitecto de software senior y desarrollador fullstack.

Necesito construir un sistema completo para una liga de fútbol.

NOMBRE DEL PROYECTO:
LigaFutbol

OBJETIVO GENERAL:
Construir una plataforma integral para administrar una liga de fútbol, incluyendo torneos, equipos, jugadores, partidos, arbitraje, vocalía, sanciones, pagos, estadísticas, reportes, auditoría, logs y sincronización offline desde app móvil.

==================================================
ARQUITECTURA GENERAL
====================

Backend:

* C#.
* ASP.NET Core Web API.
* Arquitectura Hexagonal + Clean Architecture.
* Entity Framework Core.
* PostgreSQL.
* REST API.
* JWT Bearer Authentication.
* Refresh Token.
* FluentValidation.
* MediatR.
* Swagger/OpenAPI.
* Serilog.
* Unit of Work.
* Global Exception Middleware.
* Audit logs.
* Soft delete.
* Manejo transaccional con rollback.

Frontend Web:

* React.
* Vite.
* TypeScript.
* Axios.
* TanStack React Query.
* Clean Architecture por features/módulos.
* Rutas protegidas por autenticación y roles.

App Móvil:

* Flutter.
* Dart.
* Clean Architecture.
* Offline First.
* SQLite local.
* Secure Storage para tokens.
* Sincronización con backend.
* Manejo de conflictos offline.

Base de datos central:

* PostgreSQL.

Base local móvil:

* SQLite.

Reportes:

* Generados desde backend.
* Exportación PDF.
* Exportación Excel.

Transacciones:

* Unit of Work con rollback ante errores.
* Pipeline transaccional con MediatR para operaciones críticas cuando aplique.
* Las operaciones con archivos deben usar compensación si falla la base de datos.

==================================================
SEGURIDAD Y TOKENS
==================

Todas las peticiones privadas del sistema deben estar protegidas por JWT Bearer Token.

Endpoints públicos permitidos:

* POST /api/auth/login
* POST /api/auth/register
* POST /api/auth/forgot-password
* POST /api/auth/reset-password
* POST /api/auth/refresh-token
* GET /api/public/onboarding
* GET /api/public/torneos

Todos los demás endpoints deben requerir token.

Implementar:

* Access Token.
* Refresh Token.
* Expiración configurable desde variables de entorno.
* Middleware de autenticación.
* Middleware de autorización por roles.
* Revocación de refresh tokens.
* Rotación de refresh tokens.
* Validación de token en cada request protegida.
* Respuesta 401 si no hay token o el token es inválido.
* Respuesta 403 si el usuario no tiene permisos.
* Logout con revocación del refresh token.

Endpoints de autenticación:

* POST /api/auth/login
* POST /api/auth/register
* POST /api/auth/refresh-token
* POST /api/auth/logout
* POST /api/auth/forgot-password
* POST /api/auth/reset-password

El frontend web y la app móvil deben enviar el token en cada petición protegida:

Authorization: Bearer {token}

Frontend Web:

* Crear cliente HTTP con Axios.
* Crear authInterceptor para agregar token.
* Si el access token expira, intentar refresh token.
* Si refresh token falla, cerrar sesión y redirigir a /login.
* No guardar refresh token en localStorage si hay una alternativa más segura.
* Manejar estado de sesión global.

App Móvil:

* Guardar access token y refresh token en secure storage.
* Usar interceptor para enviar token.
* Si la app está offline, permitir operar con datos locales.
* Si el token expiró mientras estaba offline, permitir guardar operaciones localmente.
* Al sincronizar, exigir renovación de token.
* Si no puede renovar, mantener los datos locales y solicitar login antes de sincronizar.

==================================================
ROLES Y PERMISOS
================

Crear roles iniciales:

1. SUPER_USUARIO
2. ADMIN
3. ARBITRO
4. VOCAL
5. DELEGADO
6. DELEGADO_PENDIENTE
7. JUGADOR
8. PUBLICO

Regla crítica:
El rol SUPER_USUARIO puede ver, crear, editar, eliminar, corregir, exportar y administrar todo el sistema.

SUPER_USUARIO debe poder:

* Ver todos los torneos.
* Ver todos los equipos.
* Ver todos los jugadores.
* Ver todos los partidos.
* Ver todos los reportes.
* Ver logs.
* Ver auditoría.
* Ver errores.
* Ver conflictos de sincronización.
* Administrar usuarios.
* Administrar roles y permisos.
* Exportar datos.
* Corregir eventos de partido.
* Ver información de cualquier módulo.

ADMIN:

* Administra torneos asignados.
* Administra equipos asignados a sus torneos.
* Administra jugadores.
* Administra partidos.
* Administra vocalía.
* Administra arbitraje.
* Administra sanciones.
* Consulta reportes.
* No puede modificar permisos del SUPER_USUARIO.
* No puede eliminar o degradar al SUPER_USUARIO.

ARBITRO:

* Ve partidos asignados.
* Registra eventos del partido.
* Registra goles.
* Registra tarjetas.
* Registra sustituciones.
* Registra observaciones.
* Cierra partido.

VOCAL:

* Ve partidos asignados.
* Llena vocalía.
* Registra observaciones.
* Registra pagos o valores asociados al partido.
* Firma acta.

DELEGADO:

* Ve su equipo.
* Ve jugadores de su equipo.
* Consulta partidos.
* Firma acta si corresponde.
* Consulta sanciones de su equipo.

DELEGADO_PENDIENTE:

* Usuario registrado que solicitó rol de delegado.
* No puede administrar equipo hasta ser aprobado.
* Puede ver su estado de aprobación.

JUGADOR:

* Consulta información propia.
* Consulta partidos.
* Consulta estadísticas propias.
* Consulta sanciones propias.

PUBLICO:

* Usuario autenticado con acceso limitado.
* Puede ver información pública autorizada.
* No debe acceder a módulos administrativos.
* Puede tener un dashboard limitado.

Visitante anónimo:

* No tiene token.
* Solo puede acceder a onboarding, login, registro, recuperación de contraseña y endpoints públicos.

Crear una matriz de permisos explícita para:

* Módulo.
* Acción.
* Roles permitidos.

Acciones mínimas:

* Ver.
* Crear.
* Editar.
* Eliminar.
* Exportar.
* Aprobar.
* Corregir.
* Cerrar.
* Firmar.

==================================================
ONBOARDING, LOGIN, REGISTRO Y RECUPERACIÓN
==========================================

Crear pantalla de onboarding para frontend web y app móvil.

La pantalla de onboarding debe ser pública.

Requisitos visuales:

* Pantalla completa.
* Presentar información inicial de la liga.
* Mostrar nombre o logo del sistema.
* Mostrar resumen de funcionalidades:

  * Torneos.
  * Equipos.
  * Partidos.
  * Estadísticas.
  * Resultados.
* En la esquina superior derecha debe existir un ícono de usuario o login.
* Al presionar el ícono, debe navegar a la pantalla de ingreso de cuenta.

Pantalla de login:

* Pantalla completa.
* Campo usuario o correo.
* Campo contraseña.
* Botón “Ingresar”.
* Link “Recuperar contraseña”.
* Link “Registrarse”.
* Manejo de errores.
* Loading al iniciar sesión.
* Si login es correcto, guardar tokens y redirigir según rol.

Pantalla recuperar contraseña:

* Pantalla completa.
* Campo correo.
* Botón enviar instrucciones.
* Mostrar mensaje de éxito o error.

Pantalla reset password:

* Pantalla completa.
* Campo nueva contraseña.
* Campo confirmar contraseña.
* Validar token de recuperación.
* Mostrar mensaje de éxito o error.

Pantalla registro:

* Pantalla completa.
* Campos mínimos:

  * Nombre completo.
  * Correo.
  * Usuario.
  * Contraseña.
  * Confirmar contraseña.
* El registro debe crear usuario con rol PUBLICO o DELEGADO_PENDIENTE según configuración.
* Un ADMIN o SUPER_USUARIO puede aprobar o cambiar el rol posteriormente.

Rutas frontend públicas:

* /onboarding
* /login
* /register
* /forgot-password
* /reset-password

Rutas privadas:

* /dashboard
* /torneos
* /equipos
* /jugadores
* /partidos
* /arbitraje
* /vocalia
* /sanciones
* /pagos
* /estadisticas
* /reportes
* /logs
* /usuarios
* /roles
* /sync-conflictos

Reglas de navegación:

* Si el usuario no tiene token, redirigir a /onboarding o /login según el flujo.
* Si tiene token válido, permitir ingreso al dashboard según rol.
* Si tiene rol PUBLICO, mostrar dashboard limitado.
* Si intenta acceder a una ruta sin permiso, mostrar pantalla 403.

==================================================
BACKEND - ESTRUCTURA
====================

Crear backend con esta estructura:

backend/
├── LigaFutbol.Api/
│   ├── Controllers/
│   │   ├── AuthController.cs
│   │   ├── UsuariosController.cs
│   │   ├── RolesController.cs
│   │   ├── PermisosController.cs
│   │   ├── TorneosController.cs
│   │   ├── EquiposController.cs
│   │   ├── JugadoresController.cs
│   │   ├── PartidosController.cs
│   │   ├── PartidoEventosController.cs
│   │   ├── ArbitrajeController.cs
│   │   ├── VocaliaController.cs
│   │   ├── SancionesController.cs
│   │   ├── PagosController.cs
│   │   ├── EstadisticasController.cs
│   │   ├── ReportesController.cs
│   │   ├── SyncController.cs
│   │   ├── LogsController.cs
│   │   └── PublicController.cs
│   │
│   ├── Middlewares/
│   │   ├── GlobalExceptionMiddleware.cs
│   │   └── RequestLoggingMiddleware.cs
│   │
│   ├── Filters/
│   ├── Extensions/
│   ├── Program.cs
│   └── appsettings.json
│
├── LigaFutbol.Application/
│   ├── Common/
│   │   ├── Interfaces/
│   │   │   ├── IUnitOfWork.cs
│   │   │   ├── ICurrentUserService.cs
│   │   │   ├── IAuditService.cs
│   │   │   ├── ITokenService.cs
│   │   │   ├── IReportService.cs
│   │   │   ├── IDateTimeService.cs
│   │   │   ├── IFileStorageService.cs
│   │   │   └── IErrorLogService.cs
│   │   ├── Exceptions/
│   │   ├── DTOs/
│   │   └── Behaviors/
│   │       ├── ValidationBehavior.cs
│   │       └── TransactionBehavior.cs
│   │
│   ├── Auth/
│   │   ├── Commands/
│   │   │   ├── Login/
│   │   │   ├── Register/
│   │   │   ├── RefreshToken/
│   │   │   ├── Logout/
│   │   │   ├── ForgotPassword/
│   │   │   └── ResetPassword/
│   │   ├── DTOs/
│   │   └── Validators/
│   │
│   ├── Usuarios/
│   ├── Roles/
│   ├── Permisos/
│   ├── Torneos/
│   ├── Equipos/
│   ├── Jugadores/
│   ├── Partidos/
│   ├── PartidoEventos/
│   ├── Arbitraje/
│   ├── Vocalia/
│   ├── Sanciones/
│   ├── Pagos/
│   ├── Estadisticas/
│   ├── Reportes/
│   ├── Logs/
│   └── Sincronizacion/
│
├── LigaFutbol.Domain/
│   ├── Common/
│   ├── Entities/
│   ├── Enums/
│   ├── ValueObjects/
│   ├── Events/
│   ├── Services/
│   └── Exceptions/
│
├── LigaFutbol.Infrastructure/
│   ├── Persistence/
│   ├── Repositories/
│   ├── UnitOfWork/
│   ├── Auth/
│   ├── Reports/
│   │   ├── Pdf/
│   │   ├── Excel/
│   │   └── Templates/
│   ├── Audit/
│   ├── Logs/
│   ├── Notifications/
│   ├── Storage/
│   └── Sync/
│
└── LigaFutbol.Tests/

==================================================
ESTADOS DE PARTIDO Y FLUJO OPERATIVO
====================================

Crear enum EstadoPartido:

* PROGRAMADO
* EN_CURSO
* PENDIENTE_ACTA
* CERRADO
* OBSERVADO
* CORREGIDO
* CANCELADO

Reglas:

* Un partido PROGRAMADO puede pasar a EN_CURSO.
* Un partido EN_CURSO puede recibir eventos.
* Un partido EN_CURSO puede pasar a PENDIENTE_ACTA.
* Un partido PENDIENTE_ACTA puede ser firmado por vocal/delegados según corresponda.
* Un partido PENDIENTE_ACTA puede pasar a CERRADO.
* Un partido CERRADO no puede editarse directamente.
* Solo SUPER_USUARIO puede corregir eventos de un partido cerrado.
* Toda corrección debe generar audit_log y registro en partido_evento_correcciones.
* Un partido OBSERVADO debe permitir registrar motivo de observación.
* Un partido CANCELADO debe registrar motivo.

==================================================
REPORTES
========

Crear módulo de reportes.

Debe existir un apartado llamado “Librería de Reportes”.

Ruta frontend:

* /reportes

Endpoints backend:

* GET /api/reportes
* GET /api/reportes/{codigo}
* POST /api/reportes/{codigo}/export

El endpoint de exportación debe recibir:

{
"formato": "PDF" | "EXCEL",
"filtros": {
"torneoId": "uuid opcional",
"equipoId": "uuid opcional",
"jugadorId": "uuid opcional",
"fechaDesde": "date opcional",
"fechaHasta": "date opcional"
}
}

No usar GET para generar reportes con efectos secundarios, porque exportar registra auditoría y ejecución.

Reportes mínimos:

1. Reporte de partidos por torneo.
2. Reporte de goles por jugador.
3. Reporte de goles por equipo.
4. Reporte de tarjetas.
5. Reporte de sanciones.
6. Reporte de tabla de posiciones.
7. Reporte de vocalías.
8. Reporte de arbitraje.
9. Reporte de logs de ingreso.
10. Reporte de auditoría.

Cada reporte debe declarar sus filtros aplicables.

No todos los reportes usan los mismos filtros:

* Reportes deportivos pueden filtrar por torneo, equipo, jugador y fechas.
* Reportes de logs pueden filtrar por usuario, éxito/error, rango de fechas, IP y plataforma.
* Reportes de auditoría pueden filtrar por tabla, acción, usuario y rango de fechas.

Implementar servicio:

IReportService:

* GeneratePdfAsync(...)
* GenerateExcelAsync(...)

Los reportes deben generarse desde backend.
El frontend solo debe consumir el archivo y permitir descarga.

Cuando se exporta un reporte:

* Registrar en reporte_ejecuciones.
* Registrar audit_log con acción EXPORT_PDF o EXPORT_EXCEL.
* Si falla la generación del archivo, no debe quedar ejecución como exitosa.
* Si se creó archivo temporal y luego falla la base de datos, eliminar archivo temporal.

==================================================
AUDITORÍA, LOGS Y ERRORES
=========================

La base de datos debe tener logs de creación y actualización.

Todas las tablas principales deben tener:

* created_at
* created_by
* updated_at
* updated_by
* deleted_at
* deleted_by
* is_deleted

Usar soft delete cuando aplique.

Tablas principales con auditoría:

* usuarios
* roles
* permisos
* torneos
* equipos
* jugadores
* partidos
* partido_eventos
* partido_evento_correcciones
* vocalias
* sanciones
* pagos
* tabla_posiciones
* estadistica_jugadores
* estadistica_equipos

Crear tabla audit_logs:

audit_logs:

* id uuid pk
* tabla varchar
* registro_id uuid nullable
* accion varchar
* valores_anteriores jsonb nullable
* valores_nuevos jsonb nullable
* usuario_id uuid nullable
* ip_address varchar nullable
* user_agent text nullable
* created_at timestamp

Acciones:

* CREATE
* UPDATE
* DELETE
* LOGIN
* LOGOUT
* EXPORT_PDF
* EXPORT_EXCEL
* SYNC
* CORRECCION_EVENTO
* ERROR

Crear logs automáticos en:

* Creación de registros.
* Actualización de registros.
* Eliminación lógica.
* Exportación de reportes.
* Corrección de eventos.
* Sincronización desde móvil.
* Errores controlados y no controlados.

Crear tabla user_login_logs:

user_login_logs:

* id uuid pk
* usuario_id uuid nullable
* username varchar nullable
* email varchar nullable
* success boolean
* failure_reason text nullable
* ip_address varchar nullable
* user_agent text nullable
* device_id varchar nullable
* platform varchar nullable
* fecha_ingreso timestamp

Debe registrar:

* Login exitoso.
* Login fallido.
* Usuario inexistente.
* Contraseña incorrecta.
* Token refrescado.
* Logout, si aplica.

Importante:
Los logs de login fallido no deben perderse por rollback de la operación principal. Deben registrarse en una operación independiente o confirmarse antes de devolver el error.

Crear tabla error_logs:

error_logs:

* id uuid pk
* trace_id varchar
* usuario_id uuid nullable
* endpoint varchar nullable
* metodo_http varchar nullable
* mensaje text
* detalle text nullable
* stack_trace text nullable
* ip_address varchar nullable
* user_agent text nullable
* created_at timestamp

El SUPER_USUARIO debe poder consultar:

* GET /api/logs/auditoria
* GET /api/logs/ingresos
* GET /api/logs/sync
* GET /api/logs/errores

==================================================
SINCRONIZACIÓN OFFLINE
======================

La app móvil debe operar offline con SQLite.

Debe permitir:

* Consultar datos sincronizados.
* Registrar eventos locales.
* Registrar vocalías locales.
* Guardar operaciones pendientes.
* Sincronizar cuando vuelva internet.

Crear tablas backend para sincronización:

sync_operations:

* id uuid pk
* usuario_id uuid
* device_id varchar
* entidad varchar
* entidad_id uuid nullable
* operacion varchar
* payload jsonb
* estado varchar
* error text nullable
* created_at timestamp
* synced_at timestamp nullable

sync_conflicts:

* id uuid pk
* sync_operation_id uuid fk
* entidad varchar
* entidad_id uuid
* datos_servidor jsonb
* datos_cliente jsonb
* estado varchar
* resolucion text nullable
* resuelto_por uuid nullable
* resuelto_at timestamp nullable
* created_at timestamp

sync_logs:

* id uuid pk
* usuario_id uuid nullable
* device_id varchar nullable
* total_operaciones int
* exitosas int
* fallidas int
* conflictos int
* created_at timestamp

Estados de sync_operations:

* PENDIENTE
* PROCESADA
* FALLIDA
* CONFLICTO

Estados de sync_conflicts:

* PENDIENTE
* RESUELTO
* DESCARTADO

Endpoint:

* POST /api/sync/push
* GET /api/sync/pull
* GET /api/sync/conflictos
* POST /api/sync/conflictos/{id}/resolver

Reglas:

* Si hay conflicto, no sobrescribir silenciosamente.
* SUPER_USUARIO puede ver y resolver todos los conflictos.
* ADMIN puede ver conflictos de torneos asignados.
* Toda sincronización debe registrar audit_log con acción SYNC.
* Toda sincronización debe registrar sync_logs.

==================================================
BASE DE DATOS ACTUALIZADA
=========================

Agregar estas tablas al schema.sql y migraciones EF Core:

refresh_tokens:

* id uuid pk
* usuario_id uuid fk
* token_hash text
* expires_at timestamp
* revoked_at timestamp nullable
* created_at timestamp
* created_by_ip varchar nullable
* revoked_by_ip varchar nullable
* replaced_by_token_id uuid nullable

password_reset_tokens:

* id uuid pk
* usuario_id uuid fk
* token_hash text
* expires_at timestamp
* used_at timestamp nullable
* created_at timestamp

audit_logs:

* id uuid pk
* tabla varchar
* registro_id uuid nullable
* accion varchar
* valores_anteriores jsonb nullable
* valores_nuevos jsonb nullable
* usuario_id uuid nullable
* ip_address varchar nullable
* user_agent text nullable
* created_at timestamp

user_login_logs:

* id uuid pk
* usuario_id uuid nullable
* username varchar nullable
* email varchar nullable
* success boolean
* failure_reason text nullable
* ip_address varchar nullable
* user_agent text nullable
* device_id varchar nullable
* platform varchar nullable
* fecha_ingreso timestamp

error_logs:

* id uuid pk
* trace_id varchar
* usuario_id uuid nullable
* endpoint varchar nullable
* metodo_http varchar nullable
* mensaje text
* detalle text nullable
* stack_trace text nullable
* ip_address varchar nullable
* user_agent text nullable
* created_at timestamp

reportes:

* id uuid pk
* codigo varchar unique
* nombre varchar
* descripcion text
* modulo varchar
* activo boolean
* created_at timestamp
* created_by uuid nullable
* updated_at timestamp
* updated_by uuid nullable

reporte_ejecuciones:

* id uuid pk
* reporte_id uuid fk
* usuario_id uuid fk
* formato varchar
* filtros jsonb
* archivo_url text nullable
* estado varchar
* error text nullable
* ip_address varchar nullable
* user_agent text nullable
* created_at timestamp

usuario_torneos:

* id uuid pk
* usuario_id uuid fk
* torneo_id uuid fk
* rol_contextual varchar nullable
* activo boolean
* created_at timestamp

partido_evento_correcciones:

* id uuid pk
* partido_evento_id uuid fk
* corregido_por uuid fk
* valores_anteriores jsonb
* valores_nuevos jsonb
* motivo text
* created_at timestamp

sync_operations:

* id uuid pk
* usuario_id uuid
* device_id varchar
* entidad varchar
* entidad_id uuid nullable
* operacion varchar
* payload jsonb
* estado varchar
* error text nullable
* created_at timestamp
* synced_at timestamp nullable

sync_conflicts:

* id uuid pk
* sync_operation_id uuid fk
* entidad varchar
* entidad_id uuid
* datos_servidor jsonb
* datos_cliente jsonb
* estado varchar
* resolucion text nullable
* resuelto_por uuid nullable
* resuelto_at timestamp nullable
* created_at timestamp

sync_logs:

* id uuid pk
* usuario_id uuid nullable
* device_id varchar nullable
* total_operaciones int
* exitosas int
* fallidas int
* conflictos int
* created_at timestamp

Agregar columnas de auditoría a tablas principales:

created_at timestamp not null default now()
created_by uuid nullable
updated_at timestamp nullable
updated_by uuid nullable
deleted_at timestamp nullable
deleted_by uuid nullable
is_deleted boolean not null default false

Índices adicionales:

* audit_logs(tabla, registro_id)
* audit_logs(usuario_id)
* audit_logs(created_at)
* user_login_logs(usuario_id)
* user_login_logs(success)
* user_login_logs(fecha_ingreso)
* refresh_tokens(usuario_id)
* reportes(codigo)
* reporte_ejecuciones(usuario_id)
* reporte_ejecuciones(created_at)
* error_logs(trace_id)
* error_logs(created_at)
* usuario_torneos(usuario_id)
* usuario_torneos(torneo_id)
* sync_operations(usuario_id)
* sync_operations(device_id)
* sync_operations(estado)
* sync_conflicts(estado)
* sync_logs(usuario_id)

==================================================
TRANSACCIONES Y ROLLBACK
========================

Toda operación crítica debe usar UnitOfWork y transacción.

Operaciones obligatorias con transacción:

* Registro de usuario.
* Refresh token con rotación.
* Logout con revocación de token.
* Registro de gol.
* Registro de tarjeta.
* Registro de sustitución.
* Cierre de partido.
* Creación de vocalía.
* Cierre de vocalía.
* Registro de sanción.
* Registro de pago.
* Sincronización offline.
* Exportación de reporte con registro de ejecución.
* Corrección de evento.
* Eliminación lógica.

El login debe registrar user_login_logs tanto en éxito como en fallo.
Los intentos fallidos de login deben persistirse aunque falle la autenticación.

Implementar TransactionBehavior con MediatR para comandos críticos.

Ejemplo base:

try
{
await unitOfWork.BeginTransactionAsync();

```
// lógica del caso de uso

await unitOfWork.SaveChangesAsync();
await unitOfWork.CommitAsync();

return result;
```

}
catch (Exception ex)
{
await unitOfWork.RollbackAsync();
logger.LogError(ex, "Error en operación transaccional");
throw;
}

Respuesta de error estándar:

{
"success": false,
"message": "No se pudo completar la operación",
"detail": "Motivo específico del error",
"traceId": "..."
}

El GlobalExceptionMiddleware debe:

* Capturar excepciones no controladas.
* Registrar en Serilog.
* Registrar en error_logs cuando aplique.
* Devolver respuesta estándar.
* No exponer stack trace en producción.

==================================================
FRONTEND WEB - REACT + VITE
===========================

Crear estructura:

frontend-web/
├── src/
│   ├── app/
│   │   ├── routes/
│   │   ├── providers/
│   │   └── store/
│   │
│   ├── shared/
│   │   ├── api/
│   │   │   ├── httpClient.ts
│   │   │   └── authInterceptor.ts
│   │   ├── components/
│   │   ├── layouts/
│   │   ├── guards/
│   │   │   ├── AuthGuard.tsx
│   │   │   └── RoleGuard.tsx
│   │   ├── hooks/
│   │   └── types/
│   │
│   ├── features/
│   │   ├── onboarding/
│   │   │   ├── pages/
│   │   │   │   └── OnboardingPage.tsx
│   │   │   ├── components/
│   │   │   └── types/
│   │   │
│   │   ├── auth/
│   │   │   ├── pages/
│   │   │   │   ├── LoginPage.tsx
│   │   │   │   ├── RegisterPage.tsx
│   │   │   │   ├── ForgotPasswordPage.tsx
│   │   │   │   └── ResetPasswordPage.tsx
│   │   │   ├── services/
│   │   │   ├── hooks/
│   │   │   └── types/
│   │   │
│   │   ├── dashboard/
│   │   ├── torneos/
│   │   ├── equipos/
│   │   ├── jugadores/
│   │   ├── partidos/
│   │   ├── partido-eventos/
│   │   ├── arbitraje/
│   │   ├── vocalia/
│   │   ├── sanciones/
│   │   ├── pagos/
│   │   ├── estadisticas/
│   │   ├── reportes/
│   │   │   ├── pages/
│   │   │   │   └── ReportLibraryPage.tsx
│   │   │   ├── components/
│   │   │   ├── services/
│   │   │   ├── hooks/
│   │   │   └── types/
│   │   │
│   │   ├── logs/
│   │   │   ├── pages/
│   │   │   │   ├── AuditLogsPage.tsx
│   │   │   │   ├── LoginLogsPage.tsx
│   │   │   │   ├── ErrorLogsPage.tsx
│   │   │   │   └── SyncLogsPage.tsx
│   │   │   ├── services/
│   │   │   └── types/
│   │   │
│   │   ├── sync-conflictos/
│   │   ├── usuarios/
│   │   └── roles/
│   │
│   └── main.tsx

El frontend debe:

* Tener pantalla onboarding pública.
* Tener ícono de login en esquina superior derecha.
* Tener login full screen.
* Tener register full screen.
* Tener forgot password full screen.
* Tener reset password full screen.
* Proteger rutas privadas con AuthGuard.
* Proteger rutas por rol con RoleGuard.
* Agregar token automáticamente en Axios.
* Intentar refresh token cuando expire el access token.
* Cerrar sesión si falla el refresh token.
* Mostrar opción de reportes solo a roles autorizados.
* Mostrar logs solo a SUPER_USUARIO.
* Mostrar conflictos de sincronización a SUPER_USUARIO y ADMIN autorizado.
* Mostrar pantalla 403 cuando el usuario no tenga permiso.

==================================================
APP MÓVIL - FLUTTER
===================

Crear estructura:

mobile/
├── lib/
│   ├── core/
│   │   ├── config/
│   │   ├── database/
│   │   ├── network/
│   │   │   ├── api_client.dart
│   │   │   ├── auth_interceptor.dart
│   │   │   └── token_refresh_interceptor.dart
│   │   ├── storage/
│   │   │   └── secure_token_storage.dart
│   │   ├── sync/
│   │   ├── errors/
│   │   └── utils/
│   │
│   ├── features/
│   │   ├── onboarding/
│   │   │   ├── presentation/
│   │   │   │   ├── screens/
│   │   │   │   │   └── onboarding_screen.dart
│   │   │   │   └── widgets/
│   │   │   ├── domain/
│   │   │   └── data/
│   │   │
│   │   ├── auth/
│   │   │   ├── presentation/
│   │   │   │   ├── screens/
│   │   │   │   │   ├── login_screen.dart
│   │   │   │   │   ├── register_screen.dart
│   │   │   │   │   ├── forgot_password_screen.dart
│   │   │   │   │   └── reset_password_screen.dart
│   │   │   │   ├── widgets/
│   │   │   │   └── providers/
│   │   │   ├── domain/
│   │   │   └── data/
│   │   │
│   │   ├── partidos/
│   │   ├── partido_eventos/
│   │   ├── vocalia/
│   │   ├── arbitraje/
│   │   ├── sanciones/
│   │   ├── pagos/
│   │   ├── estadisticas/
│   │   ├── reportes/
│   │   └── sync/
│   │
│   ├── app.dart
│   └── main.dart

La app móvil debe:

* Iniciar en onboarding si no hay sesión.
* Mostrar ícono de login arriba a la derecha.
* Navegar a login full screen.
* Guardar tokens de forma segura.
* Enviar token en cada request protegida.
* Operar offline con SQLite.
* Sincronizar cuando vuelva internet.
* Si el token expira, renovar con refresh token.
* Si no se puede renovar, mantener datos locales y pedir login antes de sincronizar.
* Manejar conflictos de sincronización sin sobrescribir datos silenciosamente.

==================================================
ENV ACTUALIZADO
===============

Root .env.example:

POSTGRES_DB=liga_futbol
POSTGRES_USER=liga_user
POSTGRES_PASSWORD=liga_password
POSTGRES_PORT=5432

BACKEND_PORT=5000
FRONTEND_PORT=5173

JWT_SECRET=change_this_secret
JWT_ISSUER=LigaFutbol
JWT_AUDIENCE=LigaFutbolUsers
JWT_EXPIRES_MINUTES=120
REFRESH_TOKEN_EXPIRES_DAYS=7

SUPER_USER_EMAIL=[superadmin@ligafutbol.com](mailto:superadmin@ligafutbol.com)
SUPER_USER_USERNAME=superadmin
SUPER_USER_PASSWORD=ChangeMe123

Backend .env.example:

ASPNETCORE_ENVIRONMENT=Development
ASPNETCORE_URLS=http://+:5000

DATABASE_HOST=localhost
DATABASE_PORT=5432
DATABASE_NAME=liga_futbol
DATABASE_USER=liga_user
DATABASE_PASSWORD=liga_password

JWT_SECRET=change_this_secret
JWT_ISSUER=LigaFutbol
JWT_AUDIENCE=LigaFutbolUsers
JWT_EXPIRES_MINUTES=120
REFRESH_TOKEN_EXPIRES_DAYS=7

CORS_ALLOWED_ORIGINS=http://localhost:5173

REPORTS_STORAGE_PATH=./storage/reports

IMPORTANTE:
ASP.NET Core no carga archivos .env automáticamente. Implementar una de estas opciones:

* Configuración por variables de entorno reales.
* Docker Compose con environment.
* appsettings.Development.json.
* Librería DotNetEnv si se desea cargar .env en desarrollo.

Frontend .env.example:

VITE_API_URL=http://localhost:5000/api
VITE_APP_NAME=LigaFutbol

Mobile .env.example:

API_URL=http://10.0.2.2:5000/api
SYNC_INTERVAL_SECONDS=30
OFFLINE_DATABASE_NAME=liga_futbol_local.db

==================================================
SEED INICIAL
============

Crear seed.sql y seeders de EF Core con:

* Rol SUPER_USUARIO.
* Rol ADMIN.
* Rol ARBITRO.
* Rol VOCAL.
* Rol DELEGADO.
* Rol DELEGADO_PENDIENTE.
* Rol JUGADOR.
* Rol PUBLICO.
* Usuario superadmin inicial desde variables de entorno.
* Permisos principales.
* Matriz inicial de permisos por rol.
* Reportes iniciales.
* Torneo de prueba.
* Dos equipos de prueba.
* Jugadores de prueba.
* Partido de prueba.
* Asignación de ADMIN a torneo de prueba.
* Asignación de ARBITRO a partido de prueba.
* Asignación de VOCAL a partido de prueba.

El SUPER_USUARIO inicial debe poder ingresar al sistema y ver todos los módulos.

==================================================
CRITERIOS DE ACEPTACIÓN
=======================

El proyecto será aceptado si:

1. Todas las rutas privadas requieren JWT.
2. Login genera access token y refresh token.
3. Refresh token rota y revoca el token anterior.
4. Logout revoca refresh token.
5. Login exitoso registra user_login_logs.
6. Login fallido registra user_login_logs.
7. Los logs de login fallido no se pierden por rollback.
8. Existe rol SUPER_USUARIO.
9. Existe rol DELEGADO_PENDIENTE.
10. SUPER_USUARIO puede ver todos los módulos.
11. Existe pantalla onboarding pública.
12. El ícono de login aparece en la esquina superior derecha del onboarding.
13. Login, registro, recuperación y reset password son pantallas completas.
14. Existe módulo de reportes.
15. La librería de reportes permite exportar PDF.
16. La librería de reportes permite exportar Excel.
17. Exportar PDF o Excel registra audit_log.
18. Exportar PDF o Excel registra reporte_ejecuciones.
19. Las tablas principales tienen created_at, created_by, updated_at, updated_by, deleted_at, deleted_by e is_deleted.
20. Existe audit_logs.
21. Existe user_login_logs.
22. Existe error_logs.
23. Existe sync_operations.
24. Existe sync_conflicts.
25. Existe sync_logs.
26. El frontend usa Axios interceptor para enviar token.
27. La app móvil usa token en todas las peticiones protegidas.
28. Si el token expira, se intenta refresh token.
29. Si falla cualquier operación crítica, se hace rollback.
30. Las operaciones de archivo de reportes usan archivo temporal o compensación.
31. Existe módulo de sanciones.
32. Existe módulo de pagos o pagos integrados formalmente a vocalía.
33. Existe matriz de permisos.
34. ADMIN solo administra torneos asignados.
35. Existe tabla usuario_torneos para asignación de administradores a torneos.
36. Existe flujo de estados de partido.
37. Un partido cerrado no puede editarse directamente.
38. Solo SUPER_USUARIO puede corregir eventos de partido cerrado.
39. Toda corrección de evento genera audit_log y partido_evento_correcciones.
40. Los reportes usan POST /api/reportes/{codigo}/export para generar PDF o Excel.
41. Los reportes no aplican filtros deportivos a reportes de logs o auditoría.
42. Las rutas sin permiso muestran 403.
43. Las rutas sin token redirigen a onboarding o login.
44. El rol PUBLICO tiene acceso limitado y no accede a módulos administrativos.
45. El visitante anónimo solo accede a rutas públicas.
