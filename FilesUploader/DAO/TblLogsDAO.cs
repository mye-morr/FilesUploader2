using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.DAO
{
    /// <summary>
    /// Programmatic representation of the physical table
    /// in database - TblLogs
    /// </summary>
    public class TblLogsDAO : DAO
    {
        // Database Table column numbers
        public const int TBL_COL_ID                 = 0;
        public const int TBL_COL_TIMESTAMP          = 1;
        public const int TBL_COL_LEVEL              = 2;
        public const int TBL_COL_CLASS              = 3;
        public const int TBL_COL_CATERGORY          = 4;
        public const int TBL_COL_TEXT               = 5;
        public const int TBL_COL_CLOB               = 6;
        public const int TBL_COL_EXTRA_INFO         = 7;
        public const int TBL_MAX_COLS               = 8;

        // table name in database
        public const string TBL_NAME = "TblLogs";

        /// <summary>
        /// Inserts a row in table
        /// </summary>
        /// <param name="errorLevel">error level like Debug, Error, Verbose, Info</param>
        /// <param name="loggerClass">class name of logger</param>
        /// <param name="errorCategory">Category for the exception</param>
        /// <param name="errorTxt">text to be inserted</param>
        /// <param name="errorClob">Extra information to be stored</param>
        /// <param name="extraInfo">Additional context information to be stored</param>
        public void Insert(string errorLevel, string loggerClass, string errorCategory, string errorTxt, string errorClob, string extraInfo = "")
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@Level", errorLevel);
            sqlParams.Add("@Class", loggerClass);
            sqlParams.Add("@Category", errorCategory);
            sqlParams.Add("@Text", errorTxt);
            sqlParams.Add("@Clob", errorClob);
            sqlParams.Add("@ExtraInfo", extraInfo);

            // invoke via base
            InsertUpdateRow($"INSERT INTO { TBL_NAME } ([Timestamp], [Level], [Class], [Category], [Text], [Clob], [ExtraInfo]) VALUES(CURRENT_TIMESTAMP, @Level, @Class, @Category, @Text, @Clob, @ExtraInfo)", sqlParams);
        }

        /// <summary>
        /// Selects all rows from table
        /// </summary>
        /// <returns></returns>
        public List<string[]> SelectAll()
        {
            // fire via base
            return Select($"SELECT * FROM { TBL_NAME }", null);
        }

        /// <summary>
        /// Selects rows from table
        /// </summary>
        /// <param name="level">Error Level for logs</param>
        /// <returns></returns>
        public List<string[]> Select(string level)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@Level", level);

            // fire via base
            return Select($"SELECT * FROM { TBL_NAME } WHERE [Level] = @Level", sqlParams);
        }

        /// <summary>
        /// Selects rows from table
        /// </summary>
        /// <param name="category">Category of logs to select</param>
        /// <returns></returns>
        public List<string[]> SelectByCategory(string category)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@Category", category);

            // fire via base
            return Select($"SELECT * FROM { TBL_NAME } WHERE [Category] = @Category", sqlParams);
        }
    }
}