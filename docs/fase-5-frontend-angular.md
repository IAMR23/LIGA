# Fase 5 - Frontend Angular modular

Estado actual:

- Frontend migrado de React/Vite a Angular 21 con `NgModule`.
- Componentes separados en archivos `.ts`, `.html` y `.css`.
- `CoreModule` con autenticacion, almacenamiento de sesion, guards e interceptor JWT.
- Refresh token automatico ante respuestas 401.
- `SharedModule` con layout, componentes compartidos e iconos.
- Modulos de onboarding, autenticacion y dashboard.
- CRUD funcional por modulo para:
  - Torneos.
  - Equipos.
  - Jugadores.
  - Partidos.
- Rutas privadas y restricciones por rol.
- Endpoints `PUT` y `DELETE` agregados al backend para equipos, jugadores y partidos.
- Compilacion Angular y backend verificadas sin errores.

Ejecucion:

```powershell
cd frontend-web
npm install
npm start
```

La aplicacion queda disponible en `http://localhost:5173` y consume la API en `http://localhost:5000/api`.

Pendiente de Fase 5:

- CRUD de vocalia, sanciones y pagos.
- Pantallas de arbitraje y eventos de partido.
- Libreria de reportes Angular.
- Administracion de usuarios, roles, logs y conflictos de sincronizacion.
