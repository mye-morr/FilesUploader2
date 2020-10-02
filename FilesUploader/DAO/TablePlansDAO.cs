using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.DAO
{
    /// <summary>
    /// Programmatic representation of the physical table
    /// in database - TblPlans
    /// </summary>
    public class TablePlansDAO : DAO
    {
        // Database Table column numbers
        public const int TBL_COL_ID         = 0;
        public const int TBL_COL_NAME       = 1;
        public const int TBL_COL_DT_DUE     = 2;
        public const int TBL_COL_USER_ID    = 3;
        public const int TBL_MAX_COLS       = 4;

        /// <summary>
        /// Gets current rows for given user id
        /// </summary>
        /// <param name="userId">Id of the user for whom operation is to be performed</param>
        /// <returns>rows present in database</returns>
        public List<string[]> SelectAll(long userId)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@UserId", userId);

            return Select("SELECT * FROM TblPlans WHERE UserId = @UserId", sqlParams);
        }

        /// <summary>
        /// Inserts a new row in the database
        /// </summary>
        /// <param name="name">name for the plan</param>
        /// <param name="datetime">due date time for plan</param>
        public void InsertRow(string name, DateTime datetime, long userId)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@Name", name);
            sqlParams.Add("@DtDue", datetime);
            sqlParams.Add("@UserId", userId);

            // fire the query
            InsertUpdateRow("INSERT INTO TblPlans (Name, DtDue, UserId) VALUES (@Name, @DtDue, @UserId)", sqlParams);
        }
    }
}