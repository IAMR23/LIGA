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

