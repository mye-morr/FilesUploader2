using NodaTime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Utilities
{
    public static class DateTimeExtensions
    {
        public static DateTime StartOfWeek(this DateTime dt, DayOfWeek startOfWeek)
        {
            int diff = (7 + (dt.DayOfWeek - startOfWeek)) % 7;
            return dt.AddDays(-1 * diff).Date;
        }

        public static DateTime EndOfDay(this DateTime dt)
        {
            return dt.AddHours(23).AddMinutes(59).AddSeconds(59);
        }
    }

    public static class NodaDateTimeExtensions
    {
        public static DateTime ToDateTime(this ZonedDateTime zdt)
        {
            return new DateTime(zdt.Year, zdt.Month, zdt.Day, zdt.Hour, zdt.Minute, zdt.Second);
        }
    }
}