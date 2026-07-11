create extension if not exists "uuid-ossp";

create table if not exists usuarios (
    id uuid primary key,
    nombre_completo varchar(200) not null,
    email varchar(200) not null unique,
    username varchar(80) not null unique,
    password_hash text not null,
    activo boolean not null default true,
    ultimo_ingreso_at timestamp null,
    created_at timestamp not null default now(),
    created_by uuid null,
    updated_at timestamp null,
    updated_by uuid null,
    deleted_at timestamp null,
    deleted_by uuid null,
    is_deleted boolean not null default false
);

create table if not exists roles (
    id uuid primary key,
    nombre varchar(80) not null unique,
    descripcion varchar(250) not null,
    activo boolean not null default true,
    created_at timestamp not null default now(),
    created_by uuid null,
    updated_at timestamp null,
    updated_by uuid null,
    deleted_at timestamp null,
    deleted_by uuid null,
    is_deleted boolean not null default false
);

create table if not exists permisos (
    id uuid primary key,
    modulo varchar(80) not null,
    accion varchar(80) not null,
    codigo varchar(160) not null unique,
    descripcion varchar(250) not null,
    activo boolean not null default true,
    created_at timestamp not null default now(),
    created_by uuid null,
    updated_at timestamp null,
    updated_by uuid null,
    deleted_at timestamp null,
    deleted_by uuid null,
    is_deleted boolean not null default false
);

create table if not exists usuario_roles (
    usuario_id uuid not null references usuarios(id),
    rol_id uuid not null references roles(id),
    primary key (usuario_id, rol_id)
);

create table if not exists rol_permisos (
    rol_id uuid not null references roles(id),
    permiso_id uuid not null references permisos(id),
    primary key (rol_id, permiso_id)
);

create table if not exists refresh_tokens (
    id uuid primary key,
    usuario_id uuid not null references usuarios(id),
    token_hash text not null,
    expires_at timestamp not null,
    revoked_at timestamp null,
    created_at timestamp not null default now(),
    created_by_ip varchar null,
    revoked_by_ip varchar null,
    replaced_by_token_id uuid null
);

create table if not exists password_reset_tokens (
    id uuid primary key,
    usuario_id uuid not null references usuarios(id),
    token_hash text not null,
    expires_at timestamp not null,
    used_at timestamp null,
    created_at timestamp not null default now()
);

create table if not exists audit_logs (
    id uuid primary key,
    tabla varchar(120) not null,
    registro_id uuid null,
    accion varchar(80) not null,
    valores_anteriores jsonb null,
    valores_nuevos jsonb null,
    usuario_id uuid null,
    ip_address varchar null,
    user_agent text null,
    created_at timestamp not null default now()
);

create table if not exists user_login_logs (
    id uuid primary key,
    usuario_id uuid null,
    username varchar null,
    email varchar null,
    success boolean not null,
    failure_reason text null,
    ip_address varchar null,
    user_agent text null,
    device_id varchar null,
    platform varchar null,
    fecha_ingreso timestamp not null default now()
);

create table if not exists error_logs (
    id uuid primary key,
    trace_id varchar not null,
    usuario_id uuid null,
    endpoint varchar null,
    metodo_http varchar null,
    mensaje text not null,
    detalle text null,
    stack_trace text null,
    ip_address varchar null,
    user_agent text null,
    created_at timestamp not null default now()
);

create index if not exists ix_audit_logs_tabla_registro_id on audit_logs(tabla, registro_id);
create index if not exists ix_audit_logs_usuario_id on audit_logs(usuario_id);
create index if not exists ix_audit_logs_created_at on audit_logs(created_at);
create index if not exists ix_user_login_logs_usuario_id on user_login_logs(usuario_id);
create index if not exists ix_user_login_logs_success on user_login_logs(success);
create index if not exists ix_user_login_logs_fecha_ingreso on user_login_logs(fecha_ingreso);
create index if not exists ix_refresh_tokens_usuario_id on refresh_tokens(usuario_id);
create index if not exists ix_error_logs_trace_id on error_logs(trace_id);
create index if not exists ix_error_logs_created_at on error_logs(created_at);

create table if not exists torneos (
    id uuid primary key,
    nombre varchar(160) not null,
    descripcion text null,
    fecha_inicio date not null,
    fecha_fin date null,
    activo boolean not null default true,
    created_at timestamp not null default now(),
    created_by uuid null,
    updated_at timestamp null,
    updated_by uuid null,
    deleted_at timestamp null,
    deleted_by uuid null,
    is_deleted boolean not null default false
);

create table if not exists equipos (
    id uuid primary key,
    torneo_id uuid not null references torneos(id),
    nombre varchar(160) not null,
    siglas varchar null,
    color_principal varchar null,
    activo boolean not null default true,
    created_at timestamp not null default now(),
    created_by uuid null,
    updated_at timestamp null,
    updated_by uuid null,
    deleted_at timestamp null,
    deleted_by uuid null,
    is_deleted boolean not null default false
);

create table if not exists jugadores (
    id uuid primary key,
    equipo_id uuid not null references equipos(id),
    usuario_id uuid null references usuarios(id),
    nombre_completo varchar(200) not null,
    documento varchar null,
    numero_camiseta int null,
    posicion varchar null,
    activo boolean not null default true,
    created_at timestamp not null default now(),
    created_by uuid null,
    updated_at timestamp null,
    updated_by uuid null,
    deleted_at timestamp null,
    deleted_by uuid null,
    is_deleted boolean not null default false
);

create table if not exists partidos (
    id uuid primary key,
    torneo_id uuid not null references torneos(id),
    equipo_local_id uuid not null references equipos(id),
    equipo_visitante_id uuid not null references equipos(id),
    fecha_programada timestamp not null,
    cancha varchar null,
    estado varchar(40) not null,
    goles_local int not null default 0,
    goles_visitante int not null default 0,
    observacion text null,
    created_at timestamp not null default now(),
    created_by uuid null,
    updated_at timestamp null,
    updated_by uuid null,
    deleted_at timestamp null,
    deleted_by uuid null,
    is_deleted boolean not null default false
);

create table if not exists partido_eventos (
    id uuid primary key,
    partido_id uuid not null references partidos(id),
    equipo_id uuid null references equipos(id),
    jugador_id uuid null references jugadores(id),
    tipo varchar(80) not null,
    minuto int not null,
    descripcion text null,
    created_at timestamp not null default now(),
    created_by uuid null,
    updated_at timestamp null,
    updated_by uuid null,
    deleted_at timestamp null,
    deleted_by uuid null,
    is_deleted boolean not null default false
);

create table if not exists partido_evento_correcciones (
    id uuid primary key,
    partido_evento_id uuid not null references partido_eventos(id),
    corregido_por uuid not null,
    valores_anteriores jsonb not null,
    valores_nuevos jsonb not null,
    motivo text not null,
    created_at timestamp not null default now()
);

create table if not exists vocalias (
    id uuid primary key,
    partido_id uuid not null unique references partidos(id),
    vocal_usuario_id uuid null references usuarios(id),
    observaciones text null,
    firmada boolean not null default false,
    firmada_at timestamp null,
    cerrada boolean not null default false,
    cerrada_at timestamp null,
    created_at timestamp not null default now(),
    created_by uuid null,
    updated_at timestamp null,
    updated_by uuid null,
    deleted_at timestamp null,
    deleted_by uuid null,
    is_deleted boolean not null default false
);

create table if not exists sanciones (
    id uuid primary key,
    jugador_id uuid null references jugadores(id),
    equipo_id uuid null references equipos(id),
    partido_id uuid null references partidos(id),
    tipo varchar(80) not null,
    motivo text not null,
    fechas_suspension int not null default 0,
    activa boolean not null default true,
    created_at timestamp not null default now(),
    created_by uuid null,
    updated_at timestamp null,
    updated_by uuid null,
    deleted_at timestamp null,
    deleted_by uuid null,
    is_deleted boolean not null default false
);

create table if not exists pagos (
    id uuid primary key,
    partido_id uuid null references partidos(id),
    equipo_id uuid null references equipos(id),
    concepto varchar(160) not null,
    valor numeric(12,2) not null,
    estado varchar not null,
    pagado_at timestamp null,
    created_at timestamp not null default now(),
    created_by uuid null,
    updated_at timestamp null,
    updated_by uuid null,
    deleted_at timestamp null,
    deleted_by uuid null,
    is_deleted boolean not null default false
);

create table if not exists reportes (
    id uuid primary key,
    codigo varchar(80) not null unique,
    nombre varchar(180) not null,
    descripcion text null,
    modulo varchar not null,
    activo boolean not null default true,
    created_at timestamp not null default now(),
    created_by uuid null,
    updated_at timestamp null,
    updated_by uuid null,
    deleted_at timestamp null,
    deleted_by uuid null,
    is_deleted boolean not null default false
);

create table if not exists reporte_ejecuciones (
    id uuid primary key,
    reporte_id uuid not null references reportes(id),
    usuario_id uuid not null,
    formato varchar not null,
    filtros jsonb not null,
    archivo_url text null,
    estado varchar not null,
    error text null,
    ip_address varchar null,
    user_agent text null,
    created_at timestamp not null default now()
);

create table if not exists usuario_torneos (
    id uuid primary key,
    usuario_id uuid not null references usuarios(id),
    torneo_id uuid not null references torneos(id),
    rol_contextual varchar null,
    activo boolean not null default true,
    created_at timestamp not null default now()
);

create table if not exists sync_operations (
    id uuid primary key,
    usuario_id uuid not null,
    device_id varchar not null,
    entidad varchar not null,
    entidad_id uuid null,
    operacion varchar not null,
    payload jsonb not null,
    estado varchar not null,
    error text null,
    created_at timestamp not null default now(),
    synced_at timestamp null
);

create table if not exists sync_conflicts (
    id uuid primary key,
    sync_operation_id uuid not null references sync_operations(id),
    entidad varchar not null,
    entidad_id uuid not null,
    datos_servidor jsonb not null,
    datos_cliente jsonb not null,
    estado varchar not null,
    resolucion text null,
    resuelto_por uuid null,
    resuelto_at timestamp null,
    created_at timestamp not null default now()
);

create table if not exists sync_logs (
    id uuid primary key,
    usuario_id uuid null,
    device_id varchar null,
    total_operaciones int not null,
    exitosas int not null,
    fallidas int not null,
    conflictos int not null,
    created_at timestamp not null default now()
);

create index if not exists ix_equipos_torneo_id on equipos(torneo_id);
create index if not exists ix_jugadores_equipo_id on jugadores(equipo_id);
create index if not exists ix_partidos_torneo_id on partidos(torneo_id);
create index if not exists ix_partidos_fecha_programada on partidos(fecha_programada);
create index if not exists ix_partido_eventos_partido_id on partido_eventos(partido_id);
create index if not exists ix_reportes_codigo on reportes(codigo);
create index if not exists ix_reporte_ejecuciones_usuario_id on reporte_ejecuciones(usuario_id);
create index if not exists ix_reporte_ejecuciones_created_at on reporte_ejecuciones(created_at);
create index if not exists ix_usuario_torneos_usuario_id on usuario_torneos(usuario_id);
create index if not exists ix_usuario_torneos_torneo_id on usuario_torneos(torneo_id);
create index if not exists ix_sync_operations_usuario_id on sync_operations(usuario_id);
create index if not exists ix_sync_operations_device_id on sync_operations(device_id);
create index if not exists ix_sync_operations_estado on sync_operations(estado);
create index if not exists ix_sync_conflicts_estado on sync_conflicts(estado);
create index if not exists ix_sync_logs_usuario_id on sync_logs(usuario_id);
