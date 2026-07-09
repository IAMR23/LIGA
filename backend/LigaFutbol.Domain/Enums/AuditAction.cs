namespace LigaFutbol.Domain.Enums;

public static class AuditAction
{
    public const string Create = "CREATE";
    public const string Update = "UPDATE";
    public const string Delete = "DELETE";
    public const string Login = "LOGIN";
    public const string Logout = "LOGOUT";
    public const string ExportPdf = "EXPORT_PDF";
    public const string ExportExcel = "EXPORT_EXCEL";
    public const string Sync = "SYNC";
    public const string CorreccionEvento = "CORRECCION_EVENTO";
    public const string Error = "ERROR";
}

