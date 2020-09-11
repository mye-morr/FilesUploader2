using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.DAO
{
    /// <summary>
    /// DAO for database table
    /// </summary>
    public class TableOverseesInfoDAO : DAO
    {
        // Database Table column numbers
        public const int TBL_COL_USERID = 0;
        public const int TBL_COL_OVERSEES_USERID = 1;
        public const int TBL_MAX_COLS = 2;

        /// <summary>
        /// Inserts a new row in the database
        /// </summary>
        /// <param name="userId">id which user has been provided</param>
        /// <param name="overseesUserId">Id of the user whom to oversee</param>
        public void InsertRow(long userId, long overseesUserId)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@UserId", userId);
            sqlParams.Add("@OverseesUserId", overseesUserId);

            // fire the query
            InsertUpdateRow("INSERT INTO TblOverseesInfo (UserId, OverseesUserId) VALUES (@UserId, @OverseesUserId)", sqlParams);
        }

        /// <summary>
        /// Deletes a row from the database
        /// </summary>
        /// <param name="userId">id which user has been provided</param>
        /// <param name="overseesUserId">Id of the user whom to oversee</param>
        public void DeleteRow(long userId, long overseesUserId)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@UserId", userId);
            sqlParams.Add("@OverseesUserId", overseesUserId);

            // fire the query
            InsertUpdateRow("DELETE FROM TblOverseesInfo WHEER UserId @UserId = AND OverseesUserId = @OverseesUserId", sqlParams);
        }

        /// <summary>
        /// Gets all users oversee info from the database
        /// </summary>
        /// <returns>All columns for the users</returns>
        public List<string[]> SelectAll()
        {
            // Fetch rows against all users
            return Select("Select UserId, OverseesUserId from TblOverseesInfo ORDER BY UserId", null);
        }

        /// <summary>
        /// Gets all users oversee info from the database
        /// </summary>
        /// <returns>All columns for the users</returns>
        public List<string[]> SelectAll(long userId)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@UserId", userId);

            // Fetch rows against all users
            return Select("Select UserId, OverseesUserId from TblOverseesInfo WHERE UserId = @UserId", sqlParams);
        }
    }
}