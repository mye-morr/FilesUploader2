using FilesUploader.Constants;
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
        public static DateTime TimeZoneToUtc(string dateTimeStr)
        {
            return DateTimeOffset.ParseExact(dateTimeStr, GeneralConstants.DATE_FORMAT_EVENTS_GUI,
                                                          CultureInfo.InvariantCulture).DateTime.ToUniversalTime();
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
    }
}