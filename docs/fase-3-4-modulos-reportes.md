# Fases 3 y 4 - Modulos de liga y reportes

## Fase 3 - completada

Modulos de liga disponibles:

- Torneos: CRUD backend y modulo Angular.
- Equipos: CRUD backend y modulo Angular por torneo.
- Jugadores: CRUD backend y modulo Angular por equipo.
- Partidos: CRUD, marcador, estados controlados y modulo Angular.
- Eventos: goles, tarjetas, sustituciones, observaciones, correccion auditada y eliminacion logica.
- Vocalia: creacion, asignacion de vocal, observaciones, firma, cierre y eliminacion logica.

### Eventos de partido

API:

- `GET /api/partido-eventos?partidoId={id}`
- `POST /api/partido-eventos`
- `POST /api/partido-eventos/{id}/corregir`
- `DELETE /api/partido-eventos/{id}`

Reglas principales:

- Solo admite equipos que participan en el partido y jugadores de esos equipos.
- El minuto debe estar entre 0 y 150.
- Un gol actualiza el marcador dentro de la misma transaccion.
- Corregir o eliminar un gol revierte y recalcula el marcador.
- Solo `SUPER_USUARIO` corrige eventos y queda historial en `partido_evento_correcciones`.
- `SUPER_USUARIO`, `ADMIN` y `ARBITRO` acceden al modulo Angular `/partido-eventos`.

### Vocalia

API:

- `GET /api/vocalia?partidoId={id}`
- `GET /api/vocalia/vocales`
- `POST /api/vocalia`
- `PUT /api/vocalia/{id}`
- `POST /api/vocalia/{id}/firmar`
- `POST /api/vocalia/{id}/cerrar`
- `DELETE /api/vocalia/{id}`

Reglas principales:

- Existe una vocalia activa por partido.
- Una vocalia debe firmarse antes de cerrarse.
- Una vocalia cerrada no puede editarse.
- El vocal asignado, `ADMIN` o `SUPER_USUARIO` pueden operar el acta.
- Los registros eliminados pueden restaurarse al crear nuevamente la vocalia del partido.
- `SUPER_USUARIO`, `ADMIN` y `VOCAL` acceden al modulo Angular `/vocalia`.

### Verificacion

- Backend: `dotnet build LigaFutbol.sln -c Release --no-restore` sin errores ni advertencias.
- Frontend: `npm.cmd run build` genera los modulos lazy de Partidos, Eventos y Vocalia.
- API: rutas privadas responden `401` sin JWT; las validaciones de evento y vocalia responden `400` y `404` de forma controlada.

## Fase 4 - estado actual

- Catalogo de reportes y endpoints de exportacion disponibles.
- Registro de ejecuciones y auditoria disponible.
- Exportacion PDF minima y Excel compatible mediante CSV.

Pendiente de mejora en Fase 4:

- Plantillas PDF enriquecidas.
- Archivos XLSX nativos con estilos y hojas especializadas.
- Pruebas automatizadas de contenido y filtros.

La app movil permanece fuera del alcance actual.

## Pendiente transversal

- El backend aun inicializa la base con `Database.EnsureCreatedAsync` y no tiene migraciones EF Core versionadas. Antes de produccion debe crearse una migracion base y cambiar el arranque a `Database.MigrateAsync`, incluyendo una estrategia para adoptar bases locales ya creadas.
