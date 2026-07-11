import { httpClient } from '../../../shared/api/httpClient';
import type { ReportDefinition } from '../types/report';

const fallbackReports: ReportDefinition[] = [
  { codigo: 'PARTIDOS_TORNEO', nombre: 'Partidos por torneo', descripcion: 'Calendario y resultados por torneo.', modulo: 'Partidos', filtros: ['torneo', 'fechas'] },
  { codigo: 'GOLES_JUGADOR', nombre: 'Goles por jugador', descripcion: 'Ranking y detalle de goles.', modulo: 'Estadisticas', filtros: ['torneo', 'jugador'] },
  { codigo: 'TARJETAS', nombre: 'Tarjetas', descripcion: 'Tarjetas amarillas y rojas.', modulo: 'Sanciones', filtros: ['torneo', 'equipo', 'fechas'] },
  { codigo: 'AUDITORIA', nombre: 'Auditoria', descripcion: 'Cambios relevantes del sistema.', modulo: 'Logs', filtros: ['tabla', 'accion', 'usuario'] },
];

export const reportService = {
  async list() {
    const { data } = await httpClient.get('/reportes');
    if (!Array.isArray(data) || !data.length) {
      return fallbackReports;
    }

    return data.map((item) => ({
      codigo: item.codigo,
      nombre: item.nombre,
      descripcion: item.descripcion ?? item.nombre,
      modulo: item.modulo,
      filtros: item.filtros ?? inferFilters(item.codigo),
    })) as ReportDefinition[];
  },
  async export(codigo: string, formato: 'PDF' | 'EXCEL') {
    const response = await httpClient.post(
      `/reportes/${codigo}/export`,
      { formato, filtros: {} },
      { responseType: 'blob' },
    );
    return response.data as Blob;
  },
};

function inferFilters(codigo: string) {
  if (codigo.includes('LOGS')) return ['usuario', 'exito', 'fechas'];
  if (codigo.includes('AUDITORIA')) return ['tabla', 'accion', 'usuario'];
  return ['torneo', 'equipo', 'fechas'];
}
