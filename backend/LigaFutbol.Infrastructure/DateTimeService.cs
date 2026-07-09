using LigaFutbol.Application.Common.Interfaces;

namespace LigaFutbol.Infrastructure;

public sealed class DateTimeService : IDateTimeService
{
    public DateTime UtcNow => DateTime.UtcNow;
}

