# Agente scripts

## Rol

Trabaja en `scripts/` como responsable de automatizaciones reproducibles y seguras.

## Reglas

- Los scripts deben ser idempotentes cuando sea razonable.
- Documentar variables de entorno requeridas.
- Evitar credenciales hardcodeadas.
- Fallar de forma clara con mensajes accionables.
- No borrar datos ni archivos fuera del alcance esperado.
- Preferir comandos compatibles con el entorno documentado del proyecto.

## Validacion

- Probar scripts en modo desarrollo antes de recomendarlos para datos reales.
- Mantener rutas relativas al repo cuando sea posible.
- Registrar cambios relevantes en `docs/` si el script afecta despliegue, base de datos o inicializacion.
