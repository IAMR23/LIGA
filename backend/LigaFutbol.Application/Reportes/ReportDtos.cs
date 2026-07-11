namespace LigaFutbol.Application.Reportes;

public sealed record ReportFilterRequest(
    Guid? TorneoId,
    Guid? EquipoId,
    Guid? JugadorId,
    DateOnly? FechaDesde,
    DateOnly? FechaHasta,
    Guid? UsuarioId,
    string? Tabla,
    string? Accion,
    bool? Success,
    string? IpAddress,
    string? Platform);

public sealed record ReportExportRequest(string Formato, ReportFilterRequest? Filtros);

public sealed record ReportFileResult(
    string FileName,
    string ContentType,
    byte[] Content);

