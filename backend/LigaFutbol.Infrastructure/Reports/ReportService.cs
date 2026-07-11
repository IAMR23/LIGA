using System.Text;
using LigaFutbol.Application.Common.Interfaces;
using LigaFutbol.Application.Reportes;
using LigaFutbol.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LigaFutbol.Infrastructure.Reports;

public sealed class ReportService : IReportService
{
    private readonly LigaFutbolDbContext _dbContext;

    public ReportService(LigaFutbolDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ReportFileResult> GeneratePdfAsync(string codigo, ReportFilterRequest? filtros, CancellationToken cancellationToken = default)
    {
        var lines = await BuildLinesAsync(codigo, filtros, cancellationToken);
        var text = string.Join("\\n", lines).Replace("(", "[").Replace(")", "]");
        var stream = $"%PDF-1.4\n1 0 obj << /Type /Catalog /Pages 2 0 R >> endobj\n2 0 obj << /Type /Pages /Kids [3 0 R] /Count 1 >> endobj\n3 0 obj << /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Contents 4 0 R /Resources << /Font << /F1 5 0 R >> >> >> endobj\n4 0 obj << /Length {text.Length + 80} >> stream\nBT /F1 12 Tf 40 740 Td ({text}) Tj ET\nendstream endobj\n5 0 obj << /Type /Font /Subtype /Type1 /BaseFont /Helvetica >> endobj\ntrailer << /Root 1 0 R >>\n%%EOF";
        return new ReportFileResult($"{codigo}.pdf", "application/pdf", Encoding.UTF8.GetBytes(stream));
    }

    public async Task<ReportFileResult> GenerateExcelAsync(string codigo, ReportFilterRequest? filtros, CancellationToken cancellationToken = default)
    {
        var lines = await BuildLinesAsync(codigo, filtros, cancellationToken);
        var csv = new StringBuilder();
        csv.AppendLine("reporte,detalle");
        foreach (var line in lines)
        {
            csv.Append('"').Append(codigo).Append("\",\"").Append(line.Replace("\"", "\"\"")).AppendLine("\"");
        }

        return new ReportFileResult($"{codigo}.csv", "text/csv", Encoding.UTF8.GetBytes(csv.ToString()));
    }

    private async Task<IReadOnlyCollection<string>> BuildLinesAsync(string codigo, ReportFilterRequest? filtros, CancellationToken cancellationToken)
    {
        return codigo.ToUpperInvariant() switch
        {
            "PARTIDOS_TORNEO" => await _dbContext.Partidos
                .Include(x => x.EquipoLocal)
                .Include(x => x.EquipoVisitante)
                .Where(x => filtros == null || filtros.TorneoId == null || x.TorneoId == filtros.TorneoId)
                .OrderBy(x => x.FechaProgramada)
                .Select(x => $"{x.FechaProgramada:u} - {x.EquipoLocal.Nombre} {x.GolesLocal} vs {x.GolesVisitante} {x.EquipoVisitante.Nombre}")
                .ToListAsync(cancellationToken),
            "GOLES_JUGADOR" => await _dbContext.PartidoEventos
                .Include(x => x.Jugador)
                .Where(x => x.Tipo == "GOL")
                .GroupBy(x => x.Jugador != null ? x.Jugador.NombreCompleto : "Sin jugador")
                .Select(x => $"{x.Key}: {x.Count()} goles")
                .ToListAsync(cancellationToken),
            "GOLES_EQUIPO" => await _dbContext.PartidoEventos
                .Include(x => x.Equipo)
                .Where(x => x.Tipo == "GOL")
                .GroupBy(x => x.Equipo != null ? x.Equipo.Nombre : "Sin equipo")
                .Select(x => $"{x.Key}: {x.Count()} goles")
                .ToListAsync(cancellationToken),
            "TARJETAS" => await _dbContext.PartidoEventos
                .Include(x => x.Jugador)
                .Where(x => x.Tipo.Contains("TARJETA"))
                .Select(x => $"{x.Minuto}' {x.Tipo} - {(x.Jugador != null ? x.Jugador.NombreCompleto : "Sin jugador")}")
                .ToListAsync(cancellationToken),
            "SANCIONES" => await _dbContext.Sanciones
                .Include(x => x.Jugador)
                .Select(x => $"{x.Tipo} - {x.Motivo} - {x.FechasSuspension} fechas")
                .ToListAsync(cancellationToken),
            "VOCALIAS" => await _dbContext.Vocalias
                .Select(x => $"Partido {x.PartidoId} - Firmada: {x.Firmada} - Cerrada: {x.Cerrada}")
                .ToListAsync(cancellationToken),
            "LOGS_INGRESO" => await _dbContext.UserLoginLogs
                .OrderByDescending(x => x.FechaIngreso)
                .Take(500)
                .Select(x => $"{x.FechaIngreso:u} - {x.Username} - success: {x.Success} - {x.FailureReason}")
                .ToListAsync(cancellationToken),
            "AUDITORIA" => await _dbContext.AuditLogs
                .OrderByDescending(x => x.CreatedAt)
                .Take(500)
                .Select(x => $"{x.CreatedAt:u} - {x.Tabla} - {x.Accion} - {x.RegistroId}")
                .ToListAsync(cancellationToken),
            _ => new[] { $"Reporte {codigo}", "Sin datos disponibles para este reporte." }
        };
    }
}

