namespace LigaFutbol.Application.Common.DTOs;

public sealed record ApiErrorResponse(
    bool Success,
    string Message,
    string? Detail,
    string TraceId);

