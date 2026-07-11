import { useQuery } from '@tanstack/react-query';
import { Download, FileSpreadsheet, FileText, RefreshCw } from 'lucide-react';
import { reportService } from '../services/reportService';

export function ReportLibraryPage() {
  const reportsQuery = useQuery({
    queryKey: ['reports'],
    queryFn: reportService.list,
  });

  async function handleExport(codigo: string, formato: 'PDF' | 'EXCEL') {
    const blob = await reportService.export(codigo, formato);
    const extension = formato === 'PDF' ? 'pdf' : 'xlsx';
    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = `${codigo}.${extension}`;
    link.click();
    URL.revokeObjectURL(url);
  }

  return (
    <section className="page-stack">
      <div className="page-heading">
        <div>
          <span className="eyebrow">Exportaciones</span>
          <h1>Libreria de Reportes</h1>
        </div>
        <button className="secondary-button" type="button" onClick={() => reportsQuery.refetch()}>
          <RefreshCw size={16} />
          Actualizar
        </button>
      </div>

      <div className="report-grid">
        {(reportsQuery.data ?? []).map((report) => (
          <article className="report-card" key={report.codigo}>
            <div>
              <span className="eyebrow">{report.modulo}</span>
              <h2>{report.nombre}</h2>
              <p>{report.descripcion}</p>
            </div>
            <div className="filter-row">
              {report.filtros.map((filter) => (
                <span key={filter}>{filter}</span>
              ))}
            </div>
            <div className="card-actions">
              <button className="secondary-button" type="button" onClick={() => handleExport(report.codigo, 'PDF')}>
                <FileText size={16} />
                PDF
              </button>
              <button className="secondary-button" type="button" onClick={() => handleExport(report.codigo, 'EXCEL')}>
                <FileSpreadsheet size={16} />
                Excel
              </button>
            </div>
          </article>
        ))}

        {reportsQuery.isLoading && (
          <article className="report-card">
            <Download size={22} />
            <p>Cargando reportes...</p>
          </article>
        )}
      </div>
    </section>
  );
}

