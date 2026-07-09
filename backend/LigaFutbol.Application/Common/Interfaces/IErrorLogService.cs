namespace LigaFutbol.Application.Common.Interfaces;

public interface IErrorLogService
{
    Task RegisterAsync(Exception exception, string traceId, CancellationToken cancellationToken = default);
}

