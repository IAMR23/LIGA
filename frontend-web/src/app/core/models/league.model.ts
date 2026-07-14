export interface Torneo {
  id: string;
  nombre: string;
  descripcion?: string | null;
  fechaInicio: string;
  fechaFin?: string | null;
  activo: boolean;
}

export interface TorneoRequest {
  nombre: string;
  descripcion: string | null;
  fechaInicio: string;
  fechaFin: string | null;
  activo: boolean;
}

export interface Equipo {
  id: string;
  torneoId: string;
  nombre: string;
  siglas?: string | null;
  colorPrincipal?: string | null;
  activo: boolean;
  torneo?: Torneo;
}

export interface EquipoRequest {
  torneoId: string;
  nombre: string;
  siglas: string | null;
  colorPrincipal: string | null;
  activo: boolean;
}

export interface Jugador {
  id: string;
  equipoId: string;
  usuarioId?: string | null;
  nombreCompleto: string;
  documento?: string | null;
  numeroCamiseta?: number | null;
  posicion?: string | null;
  activo: boolean;
  equipo?: Equipo;
}

export interface JugadorRequest {
  equipoId: string;
  usuarioId: string | null;
  nombreCompleto: string;
  documento: string | null;
  numeroCamiseta: number | null;
  posicion: string | null;
  activo: boolean;
}

export interface Partido {
  id: string;
  torneoId: string;
  equipoLocalId: string;
  equipoVisitanteId: string;
  fechaProgramada: string;
  cancha?: string | null;
  estado: string;
  golesLocal: number;
  golesVisitante: number;
  observacion?: string | null;
  torneo?: Torneo;
  equipoLocal?: Equipo;
  equipoVisitante?: Equipo;
}

export interface PartidoRequest {
  torneoId: string;
  equipoLocalId: string;
  equipoVisitanteId: string;
  fechaProgramada: string;
  cancha: string | null;
}

export type EstadoPartido =
  | 'PROGRAMADO'
  | 'EN_CURSO'
  | 'PENDIENTE_ACTA'
  | 'CERRADO'
  | 'OBSERVADO'
  | 'CORREGIDO'
  | 'CANCELADO';

export interface CambiarEstadoPartidoRequest {
  estado: EstadoPartido;
  observacion: string | null;
}

export type TipoPartidoEvento =
  | 'GOL'
  | 'TARJETA_AMARILLA'
  | 'TARJETA_ROJA'
  | 'SUSTITUCION'
  | 'OBSERVACION';

export interface PartidoEvento {
  id: string;
  partidoId: string;
  equipoId?: string | null;
  jugadorId?: string | null;
  tipo: TipoPartidoEvento;
  minuto: number;
  descripcion?: string | null;
  partido?: Partido;
  equipo?: Equipo | null;
  jugador?: Jugador | null;
}

export interface PartidoEventoRequest {
  partidoId: string;
  equipoId: string | null;
  jugadorId: string | null;
  tipo: TipoPartidoEvento;
  minuto: number;
  descripcion: string | null;
}

export interface CorregirPartidoEventoRequest {
  equipoId: string | null;
  jugadorId: string | null;
  tipo: TipoPartidoEvento;
  minuto: number;
  descripcion: string | null;
  motivo: string;
}

export interface UsuarioResumen {
  id: string;
  nombreCompleto: string;
  username: string;
}

export interface Vocalia {
  id: string;
  partidoId: string;
  vocalUsuarioId?: string | null;
  observaciones?: string | null;
  firmada: boolean;
  firmadaAt?: string | null;
  cerrada: boolean;
  cerradaAt?: string | null;
  partido?: Partido;
  vocalUsuario?: UsuarioResumen | null;
}

export interface VocaliaRequest {
  partidoId: string;
  vocalUsuarioId: string | null;
  observaciones: string | null;
}

export interface ActualizarVocaliaRequest {
  vocalUsuarioId: string | null;
  observaciones: string | null;
}
