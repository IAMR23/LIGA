# Fases 3 y 4 - Modulos de liga y reportes

Estado actual:

- Entidades de dominio agregadas:
  - `Torneo`
  - `Equipo`
  - `Jugador`
  - `Partido`
  - `PartidoEvento`
  - `PartidoEventoCorreccion`
  - `Vocalia`
  - `Sancion`
  - `Pago`
  - `Reporte`
  - `ReporteEjecucion`
  - `UsuarioTorneo`
  - `SyncOperation`
  - `SyncConflict`
  - `SyncLog`
- `LigaFutbolDbContext` actualizado con DbSets, relaciones e indices principales.
- Seeder ampliado con:
  - Reportes iniciales.
  - Torneo demo.
  - Dos equipos demo.
  - Jugadores demo.
  - Partido demo.
  - Asignacion de SUPER_USUARIO al torneo demo.
- Endpoints base agregados para:
  - `/api/torneos`
  - `/api/equipos`
  - `/api/jugadores`
  - `/api/partidos`
  - `/api/partido-eventos`
  - `/api/vocalia`
  - `/api/sanciones`
  - `/api/pagos`
  - `/api/arbitraje/partidos`
  - `/api/sync/push`
  - `/api/sync/pull`
  - `/api/sync/conflictos`
- Reglas iniciales:
  - Partido cerrado no recibe eventos directamente.
  - Solo `SUPER_USUARIO` puede corregir eventos.
  - Correccion de evento registra `partido_evento_correcciones` y `audit_logs`.
  - Exportacion de reporte registra `reporte_ejecuciones` y `audit_logs`.
- Reportes:
  - `GET /api/reportes`
  - `GET /api/reportes/{codigo}`
  - `POST /api/reportes/{codigo}/export`
  - Exportacion PDF minima.
  - Exportacion Excel-compatible por CSV.

Pendiente:

- Instalar SDK .NET 8 para compilar, restaurar paquetes y generar migraciones EF Core.
- Mover CRUD a comandos/queries MediatR.
- Agregar FluentValidation por caso de uso.
- Completar reglas por torneo asignado para `ADMIN`.
- Generar PDF/Excel enriquecidos con librerias dedicadas.
- Agregar pruebas automatizadas.

Nota:

La app movil sigue fuera del alcance de desarrollo actual. Solo se dejaron tablas/endpoints backend de sync para integracion futura.

