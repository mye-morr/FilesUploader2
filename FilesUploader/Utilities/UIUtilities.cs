using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Utilities
{
    public class UIUtilities
    {
        /// <summary>
        /// Formats a given number in +1 (321) 340-6388 form
        /// </summary>
        /// <param name="number"></param>
        /// <returns></returns>
        public static string FormatPhoneNumber(string number)
        {
            // placeholder for formatted number
            string formattedNumber = string.Empty;

            // if we have country code
            if(number.StartsWith("+1"))
            {
                formattedNumber += "+1 ";
                number = number.Substring(2, number.Length - 2);
            }

            // format the number
            formattedNumber += String.Format("{0:(###) ###-####}", Int64.Parse(number));

            // return what we formatted
            return formattedNumber;
        }
    }
}