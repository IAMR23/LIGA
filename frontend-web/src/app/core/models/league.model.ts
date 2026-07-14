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
