using LigaFutbol.Application.Common.Interfaces;
using LigaFutbol.Domain.Entities;
using LigaFutbol.Infrastructure.Persistence;

namespace LigaFutbol.Infrastructure.Logs;

public sealed class ErrorLogService : IErrorLogService
{
    private readonly LigaFutbolDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;

    public ErrorLogService(LigaFutbolDbContext dbContext, ICurrentUserService currentUserService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
    }

    public async Task RegisterAsync(Exception exception, string traceId, CancellationToken cancellationToken = default)
    {
        _dbContext.ErrorLogs.Add(new ErrorLog
        {
            TraceId = traceId,
            UsuarioId = _currentUserService.UserId,
            Mensaje = exception.Message,
            Detalle = exception.InnerException?.Message,
            StackTrace = exception.StackTrace,
            IpAddress = _currentUserService.IpAddress,
            UserAgent = _currentUserService.UserAgent
        });

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}

