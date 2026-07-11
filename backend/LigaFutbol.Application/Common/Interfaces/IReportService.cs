using LigaFutbol.Application.Reportes;

namespace LigaFutbol.Application.Common.Interfaces;

public interface IReportService
{
    Task<ReportFileResult> GeneratePdfAsync(string codigo, ReportFilterRequest? filtros, CancellationToken cancellationToken = default);
    Task<ReportFileResult> GenerateExcelAsync(string codigo, ReportFilterRequest? filtros, CancellationToken cancellationToken = default);
}

