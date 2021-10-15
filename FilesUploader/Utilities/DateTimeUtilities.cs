using FilesUploader.Constants;
using NodaTime;
using NodaTime.Text;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;

namespace FilesUploader.Utilities
{
    /// <summary>
    /// Contains functions to covert time and other date time utils
    /// </summary>
    public class DateTimeUtilities
    {
        #region public static DateTime GetStartOfTheWeek(DateTime date)
        /// <summary>
        /// Gets the start date of the week for given date
        /// </summary>
        /// <param name="date">date within a week</param>
        /// <returns></returns>
        public static DateTime GetStartOfTheWeek(DateTime date)
        {
            return date.StartOfWeek(DayOfWeek.Monday).Date;
        }
        #endregion

        #region public static DateTime GetEndofTheWeek()
        /// <summary>
        /// Gets the end date of the week for given date
        /// </summary>
        /// <returns></returns>
        public static DateTime GetEndofTheWeek(DateTime date)
        {
            return date.AddDays(6);
        }
        #endregion

        #region public static DateTime GetCurrentWeekStart()
        /// <summary>
        /// Gets the start date of the current week
        /// </summary>
        /// <returns></returns>
        public static DateTime GetCurrentWeekStart()
        {
            return GetStartOfTheWeek(DateTime.UtcNow);
        }
        #endregion

        /// <summary>
        /// Construct date time object from
        /// </summary>
        /// <param name="date"></param>
        /// <param name="format"></param>
        /// <returns></returns>
        public static DateTime FromString(string date, string format = DateTimeConstants.MM_DD_YY)
        {
            return DateTime.ParseExact(date, format, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// COnverts datetime object to string in given format
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public static string ToString(DateTime dateTime, string format = DateTimeConstants.MM_DD_YY_HH_MM_SS)
        {
            return dateTime.ToString(format);
        }

        /// <summary>
        /// Converts date to given format string
        /// </summary>
        /// <param name="date"></param>
        /// <param name="format">target format string/param>
        /// <returns></returns>
        public static string ToDate(DateTime date, string format = DateTimeConstants.MM_DD_YY)
        {
            return date.ToString(format);
        }

        /// <summary>
        /// Converts date to given format string
        /// </summary>
        /// <param name="date"></param>
        /// <param name="format">target format string/param>
        /// <returns></returns>
        public static string ToTime(DateTime date, string format = DateTimeConstants.HH_MM_SS_TT)
        {
            return date.ToString(format);
        }

        /// <summary>
        /// Considers the given (local) time as a time in given timezone
        /// and then converts it to UTC
        /// </summary>
        /// <param name="local">time in local timezone of server</param>
        /// <param name="userTimezoneName">user's timezone name</param>
        /// <returns></returns>
        public static DateTime ToUtc(DateTime local, string userTimezoneName)
        {
            var userTimeZone = DateTimeZoneProviders.Tzdb[userTimezoneName];
            var astime = userTimeZone.AtStrictly(new LocalDateTime(local.Year, local.Month, local.Day, local.Hour, local.Minute, local.Second));
            return astime.ToDateTimeUtc();
        }

        /// <summary>
        /// Forms datetime object from date and time string as a UTC
        /// </summary>
        /// <param name="date">date in string form</param>
        /// <param name="time">time part of date</param>
        /// <returns></returns>
        public static DateTime GetDateUtc(string date, string time)
        {
            var dateTimeUtc = $"{DateTime.Parse(date).ToString(GeneralConstants.DT_FORMAT)}T{time}Z";
            return DateTime.Parse(dateTimeUtc).ToUniversalTime();
        }

        /// <summary>
        /// Gets start date from date and time
        /// </summary>
        /// <param name="dateStr">date in string form</param>
        /// <param name="timeStr">time part of date</param>
        /// <returns></returns>
        public static DateTime GetStartDate(string dateStr, string timeStr)
        {
            return GetDateUtc(dateStr, timeStr);
        }

        /// <summary>
        /// Gets end date from date and time and approx time
        /// </summary>
        /// <param name="dateStr">date in string form</param>
        /// <param name="timeStr">time part of date</param>
        /// <param name="approxTime">time in minutes</param>
        /// <returns></returns>
        public static DateTime GetEndDate(string dateStr, string timeStr, int approxTime)
        {
            return GetDateUtc(dateStr, timeStr).AddMinutes(approxTime);
        }

        /// <summary>
        /// Converts a data string in ISO format to UTC datetime object
        /// </summary>
        /// <param name="dateTimeStr">date time string in ISO format</param>
        /// <returns></returns>
        public static DateTime TimeZoneToUtc(string dateTimeStr, string format = GeneralConstants.DATE_FORMAT_EVENTS_GUI)
        {
            return DateTimeOffset.ParseExact(dateTimeStr, format, CultureInfo.InvariantCulture).UtcDateTime;
        }

        /// <summary>
        /// Get integer hours from the minutes
        /// </summary>
        /// <param name="approxTime">time in minutes</param>
        /// <returns></returns>
        public static int ToHours(int approxTime)
        {
            return approxTime % 60;
        }

        /// <summary>
        /// Get integer minutes from the minutes
        /// </summary>
        /// <param name="approxTime">time in minutes</param>
        /// <returns></returns>
        public static int ToMins(int approxTime)
        {
            return approxTime - ((approxTime % 60) * 60);
        }

        /// <summary>
        /// Converts duration into minutes only
        /// </summary>
        /// <param name="hours">time in hours</param>
        /// <param name="minutes">time in minutes</param>
        /// <returns>minutes by adding hours in minutes</returns>
        public static int ToMins(int hours, int minutes)
        {
            return hours * 60 + minutes;
        }

        /// <summary>
        /// Gets incoming time in the particular timezone
        /// </summary>
        /// <param name=""></param>
        /// <param name=""></param>
        /// <returns></returns>
        public static bool IsMidnight(DateTime utcNow, string userTimeZoneName)
        {
            return true; // always for now
            /*
            // Get time at user's timezone
            var userTime = GetDateTime(utcNow, userTimeZoneName);

            // if there is midnight 00:XX
            // Consider midnight till 2:55 am
            if (userTime.Hour <= 2)
            {
                // return true indicating to caller
                // that it is midnight there
                return true;
            }

            // return true indicating to caller
            // that it is midnight there
            return false;
            */
        }

        /// <summary>
        /// Gets incoming time in the particular timezone
        /// </summary>
        /// <param name=""></param>
        /// <param name=""></param>
        /// <returns></returns>
        public static ZonedDateTime GetDateTime(DateTime utcNow, string userTimeZoneName)
        {
            var userTimeZone = DateTimeZoneProviders.Tzdb[userTimeZoneName];
            var instant = InstantPattern.CreateWithInvariantCulture(GeneralConstants.DATE_FORMAT_UTC);
            var timeInstant = instant.Parse(utcNow.ToString(GeneralConstants.DATE_FORMAT_UTC)).Value;
            return timeInstant.InZone(userTimeZone);
        }

        /// <summary>
        /// Gets ow time in the server timezone
        /// </summary>
        /// <param name=""></param>
        /// <param name=""></param>
        /// <returns></returns>
        public static ZonedDateTime GetServerDateTime(DateTime utcNow)
        {
            var serverTimeZone = DateTimeZoneProviders.Tzdb.GetSystemDefault();
            var instant = InstantPattern.CreateWithInvariantCulture(GeneralConstants.DATE_FORMAT_UTC);
            var timeInstant = instant.Parse(utcNow.ToString(GeneralConstants.DATE_FORMAT_UTC)).Value;
            return timeInstant.InZone(serverTimeZone);
        }

        /// <summary>
        /// Gets server timezone
        /// </summary>
        /// <param name=""></param>
        /// <param name=""></param>
        /// <returns></returns>
        public static DateTimeZone GetServerTimezone()
        {
            return DateTimeZoneProviders.Tzdb.GetSystemDefault();
        }

        /// <summary>
        /// Converts a value to date time
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static DateTime ToDateTime(string value)
        {
            return DateTime.Parse(value);
        }

        /// <summary>
        /// Converts a value to date time
        /// </summary>
        /// <param name="value"></param>
        /// <param name="format">format to be used for parsing</param>
        /// <returns></returns>
        public static DateTime ToDateTime(string value, string format)
        {
            return DateTime.ParseExact(value, format, CultureInfo.InvariantCulture);
        }
    }
}