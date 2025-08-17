using IVS.CommonLib;
using System;
using System.Globalization;

namespace IVS.BonusServices.IvsMediator.Extensions
{
    public static class Culturalization
    {
        public static void GetCulturalTimeFormat(DateTime timeInUtc, string timeZoneId, out string dateInLocalTime, out string timeInLocalTime, CultureInfo cultureInfo, bool isShortTime = true)
        {
            DateTime dateTimeInLocalTime;
            var zoneInfo = CommonUtils.FindSystemTimeZoneByIdWithUTCDefault(timeZoneId);
            dateTimeInLocalTime = zoneInfo.Equals(TimeZoneInfo.Utc) ? timeInUtc : TimeZoneInfo.ConvertTimeFromUtc(timeInUtc, zoneInfo);
            dateInLocalTime = dateTimeInLocalTime.ToString(cultureInfo.DateTimeFormat.ShortDatePattern);
            timeInLocalTime = dateTimeInLocalTime.ToString(isShortTime ? cultureInfo.DateTimeFormat.ShortTimePattern : cultureInfo.DateTimeFormat.LongTimePattern);
        }
    }
}