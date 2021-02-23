using System;
using System.Collections.Generic;
using System.Linq;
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
            // assume nothing initially
            string convertedValue = null;

            // if we got something
            if (value != null)
                convertedValue = value.ToString();

            // return what we converted
            return convertedValue;
        }

        /// <summary>
        /// Parses a value to long
        /// </summary>
        /// <param name="value">value to parse</param>
        /// <returns></returns>
        public static long ToLong(object value)
        {
            return Int64.Parse(value.ToString());
        }

        /// <summary>
        /// Parses a value to int
        /// </summary>
        /// <param name="value">value to parse</param>
        /// <returns></returns>
        public static int ToInt(object value)
        {
            return Int32.Parse(value.ToString());
        }
    }
}