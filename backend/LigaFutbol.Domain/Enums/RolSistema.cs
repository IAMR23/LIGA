namespace LigaFutbol.Domain.Enums;

public static class RolSistema
{
    public const string SuperUsuario = "SUPER_USUARIO";
    public const string Admin = "ADMIN";
    public const string Arbitro = "ARBITRO";
    public const string Vocal = "VOCAL";
    public const string Delegado = "DELEGADO";
    public const string DelegadoPendiente = "DELEGADO_PENDIENTE";
    public const string Jugador = "JUGADOR";
    public const string Publico = "PUBLICO";

    public static readonly string[] Todos =
    [
        SuperUsuario,
        Admin,
        Arbitro,
        Vocal,
        Delegado,
        DelegadoPendiente,
        Jugador,
        Publico
    ];
}

