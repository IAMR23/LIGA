namespace LigaFutbol.Application.Common.Exceptions;

public sealed class UnauthorizedAppException : AppException
{
    public UnauthorizedAppException(string message = "Credenciales invalidas") : base(message, 401)
    {
    }
}

