namespace Scool_Tech.Helpers;

public static class DateTimeHelper
{
    public static (DateTime StartUtc, DateTime EndUtc) GetUtcDayBounds(DateTimeOffset date)
    {
        var localDate = date.LocalDateTime.Date;
        return (ToUtc(localDate), ToUtc(localDate.AddDays(1)));
    }

    public static DateTime CombineLocalDateAndTimeToUtc(DateTimeOffset? date, TimeSpan? time)
    {
        var localDate = (date ?? DateTimeOffset.Now).LocalDateTime.Date;
        return ToUtc(localDate.Add(time ?? TimeSpan.Zero));
    }

    public static DateTimeOffset ToLocalOffset(DateTime value)
    {
        if (value == default)
        {
            return DateTimeOffset.Now;
        }

        return new DateTimeOffset(ToLocal(value));
    }

    public static DateTime ToLocal(DateTime value)
    {
        return value.Kind switch
        {
            DateTimeKind.Utc => value.ToLocalTime(),
            DateTimeKind.Local => value,
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc).ToLocalTime()
        };
    }

    public static DateTime ToUtc(DateTime value)
    {
        return value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Local).ToUniversalTime()
        };
    }
}
