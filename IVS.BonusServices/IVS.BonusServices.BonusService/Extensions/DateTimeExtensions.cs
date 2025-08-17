namespace IVS.BonusServices.BonusService.Extensions;

public static class DateTimeExtensions
{
    public static  DateTime ToStartOfMonthDate(this DateTime utcTime)
    {
        return new DateTime(utcTime.Year, utcTime.Month, 1, 0, 0, 0, DateTimeKind.Utc);
    }
}