using System.Net;
using LigaFutbol.Application.Common.DTOs;
using LigaFutbol.Application.Common.Exceptions;
using LigaFutbol.Application.Common.Interfaces;

namespace LigaFutbol.Api.Middlewares;

public sealed class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            var traceId = context.TraceIdentifier;
            _logger.LogError(ex, "Error no controlado. TraceId: {TraceId}", traceId);

            try
            {
                var errorLogService = context.RequestServices.GetRequiredService<IErrorLogService>();
                await errorLogService.RegisterAsync(ex, traceId, context.RequestAborted);
            }
            catch (Exception logException)
            {
                _logger.LogError(logException, "No se pudo registrar error_logs. TraceId: {TraceId}", traceId);
            }

            var statusCode = ex is AppException appException
                ? appException.StatusCode
                : (int)HttpStatusCode.InternalServerError;

            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";

            var detail = _environment.IsDevelopment() ? ex.Message : null;
            var response = new ApiErrorResponse(
                false,
                statusCode == 500 ? "No se pudo completar la operacion" : ex.Message,
                detail,
                traceId);

            await context.Response.WriteAsJsonAsync(response, context.RequestAborted);
        }
    }
}

