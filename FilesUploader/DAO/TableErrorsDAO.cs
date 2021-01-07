using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.DAO
{
    /// <summary>
    /// Programmatic representation of the physical table
    /// in database - TblErrors
    /// </summary>
    public class TableErrorsDAO : DAO
    {
        // Database Table column numbers
        public const int TBL_COL_ID = 0;
        public const int TBL_COL_TIMESTAMP = 1;
        public const int TBL_COL_CATERGORY = 2;
        public const int TBL_COL_ERROR_TEXT = 3;
        public const int TBL_COL_ERROR_CLOB = 4;
        public const int TBL_COL_ERROR_EXTRA_INFO = 5;
        public const int TBL_MAX_COLS = 6;

        // table name in database
        public const string TBL_NAME = "TblErrors";

        /// <summary>
        /// Inserts a row in table
        /// </summary>
        /// <param name="errorCategory">Category for the exception</param>
        /// <param name="errorTxt">text to be inserted</param>
        /// <param name="errorClob">Extra information to be stored</param>
        /// <param name="extraInfo">Additional context information to be stored</param>
        public void Insert(string errorCategory, string errorTxt, string errorClob, string extraInfo = "")
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@ErrorCategory", errorCategory);
            sqlParams.Add("@ErrorText", errorTxt);
            sqlParams.Add("@ErrorClob", errorClob);
            sqlParams.Add("@ErrorExtraInfo", extraInfo);

            // invoke via base
            InsertUpdateRow($"INSERT INTO { TBL_NAME } (Timestamp, ErrorCategory, ErrorText, ErrorClob, ErrorExtraInfo) VALUES(CURRENT_TIMESTAMP, @ErrorCategory, @ErrorText, @ErrorClob, @ErrorExtraInfo)", sqlParams);
        }

        /// <summary>
        /// Selects a row from table
        /// </summary>
        /// <param name="errorCategory">Category for the logs</param>
        /// <returns></returns>
        public List<string[]> Select(string errorCategory)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@ErrorCategory", errorCategory);

            // fire via base
            return Select($"SELECT * FROM { TBL_NAME } WHERE ErrorCategory = @ErrorCategory", sqlParams);
        }
    }
}