using Store001Api.Application.Abstractions;

namespace Store001Api.Infrastructure.Services;

internal sealed class DateTimeProvider : IDateTimeProvider
{
    private static readonly TimeZoneInfo PhoenixZone =
        TimeZoneInfo.FindSystemTimeZoneById("America/Phoenix");

    public DateTime UtcNow => DateTime.UtcNow;

    public DateTime Now => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, PhoenixZone);
}
