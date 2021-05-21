using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace FilesUploader.Utilities
{
    public class Utils
    {
        /// <summary>
        /// Converts a given value to double
        /// </summary>
        /// <param name="value">value to convert</param>
        /// <returns></returns>
        public static double? ToDouble(object value)
        {
            // assume nothing initially
            double? convertedValue = null;

            // if we got something
            if (value != null)
            {

                try { convertedValue = double.Parse(value.ToString()); }
                catch (Exception) { }
            }

            // return what we converted
            return convertedValue;
        }

        /// <summary>
        /// Converts a given value to decimal
        /// </summary>
        /// <param name="value">value to convert</param>
        /// <returns></returns>
        public static decimal? ToDecimal(object value)
        {
            // assume nothing initially
            decimal? convertedValue = null;

            // if we got something
            if (value != null)
            {
                try { convertedValue = decimal.Parse(value.ToString()); }
                catch (Exception) { }
            }

            // return what we converted
            return convertedValue;
        }

        /// <summary>
        /// Converts a given value to GUID
        /// </summary>
        /// <param name="value">value to convert</param>
        /// <returns></returns>
        public static Guid? ToGuid(object value)
        {
            // assume nothing initially
            Guid? convertedValue = null;

            // if we got something
            if (value != null)
            {
                try { convertedValue = Guid.Parse(value.ToString()); }
                catch (Exception) { }
            }

            // return what we converted
            return convertedValue;
        }

        /// <summary>
        /// Converts a given value to string
        /// </summary>
        /// <param name="value">value to convert</param>
        /// <returns></returns>
        public static string ToString(object value)
        {
            // return what we converted
            return value?.ToString();
        }

        /// <summary>
        /// Parses a value to long
        /// </summary>
        /// <param name="value">value to parse</param>
        /// <returns></returns>
        public static long ToLong(object value)
        {
            Int64.TryParse(value?.ToString(), out long longValue);
            return longValue;
        }

        /// <summary>
        /// Parses a value to int
        /// </summary>
        /// <param name="value">value to parse</param>
        /// <returns></returns>
        public static int ToInt(object value)
        {
            Int32.TryParse(value?.ToString(), out int intValue);
            return intValue; 
        }

        #region public static long ToCents(double amount)
        public static long ToCents(double amount)
        {
            return (long)(amount * 100);
        }
        #endregion

        #region public static double ToDollar(long amountInCents) 
        public static double ToDollar(long amountInCents)
        {
            return amountInCents / 100f;
        }
        #endregion

        #region public static string[] ToArray(GroupCollection groups)
        /// <summary>
        /// Converts regex expression groups to string array
        /// </summary>
        /// <param name="groups"></param>
        /// <returns></returns>
        public static string[] ToArray(GroupCollection groups)
        {
            string[] arr = new string[groups.Count - 1];

            for (int i = 1; i <= arr.Length; i++)
                arr[i - 1] = groups[i].Value.Trim();

            return arr;
        }
        #endregion

        #region public static string ToString(List<string> values)
        public static string ToString(List<string> values)
        {
            if (values == null || values.Count == 0)
                return null;

            string str = string.Empty;
            values.ForEach(value => str += $"{value}|");
            return str;
        }
        #endregion

        #region public static string ToString(string[] values)
        public static string ToString(string[] values)
        {
            if (values == null || values.Length == 0)
                return null;

            string str = string.Empty;
            Array.ForEach(values, value => str += $"{value}|");
            return str;
        }
        #endregion
    }
}