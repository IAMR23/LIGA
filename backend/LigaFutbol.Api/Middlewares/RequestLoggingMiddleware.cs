using System.Diagnostics;
using System.Globalization;

namespace LigaFutbol.Api.Middlewares;

public sealed class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var startedAt = Stopwatch.GetTimestamp();
        context.Response.OnStarting(() =>
        {
            var elapsedMs = Stopwatch.GetElapsedTime(startedAt).TotalMilliseconds;
            context.Response.Headers["Server-Timing"] = $"app;dur={elapsedMs.ToString("F1", CultureInfo.InvariantCulture)}";
            return Task.CompletedTask;
        });

        try
        {
            await _next(context);
        }
        finally
        {
            var elapsedMs = Stopwatch.GetElapsedTime(startedAt).TotalMilliseconds;
            if (elapsedMs >= 500)
            {
                _logger.LogWarning(
                    "HTTP {Method} {Path} respondio {StatusCode} en {ElapsedMs:F1} ms",
                    context.Request.Method,
                    context.Request.Path,
                    context.Response.StatusCode,
                    elapsedMs);
            }
            else
            {
                _logger.LogInformation(
                    "HTTP {Method} {Path} respondio {StatusCode} en {ElapsedMs:F1} ms",
                    context.Request.Method,
                    context.Request.Path,
                    context.Response.StatusCode,
                    elapsedMs);
            }
        }
    }
}
