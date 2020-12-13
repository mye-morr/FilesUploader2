using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.DAO
{
    /// <summary>
    /// Programmatic representation of the physical table
    /// in database - TblUserTimezone
    /// </summary>
    public class TableUserTimezoneDAO : DAO
    {
        // Database Table column numbers
        public const int TBL_COL_USER_ID = 0;
        public const int TBL_COL_TIMEZONE_NAME = 1;
        public const int TBL_MAX_COLS = 2;

        // table name in database
        public const string TBL_NAME = "TblUserTimezone";

        /// <summary>
        /// Gets timezone mapped for all users
        /// </summary>
        /// <returns>tiemzone of all users</returns>
        public List<string[]> SelectAll()
        {
            // Fetch all rows
            List<string[]> allRows = Select($"Select * from { TBL_NAME }", null);

            // return that we got
            return allRows;
        }

        /// <summary>
        /// Gets timezone mapped to given user
        /// </summary>
        /// <param name="userId">user id of the user</param>
        /// <returns>tiemzone of this user</returns>
        public string Select(long userId)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@UserId", userId);

            // Fetch row against current user id
            List<string[]> allRows = Select("Select * from " + TBL_NAME + " where UserId = @UserId", sqlParams);

            // and return first one else nothing (btw there would be just one row for a user id)
            return allRows != null ? allRows[0][TBL_COL_TIMEZONE_NAME] : null;
        }

        /// <summary>
        /// Inserts a timezone against given userId
        /// </summary>
        /// <param name="userId">user id of the user</param>
        /// <param name="timezone">timezone of a user</param>
        public void Insert(long userId, string timezone)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@UserId", userId);
            sqlParams.Add("@TimezoneName", timezone);

            // invoke via base
            InsertUpdateRow("INSERT INTO " + TBL_NAME + " (UserId, TimezoneName) VALUES(@UserId, @TimezoneName)", sqlParams);
        }

        /// <summary>
        /// Updates a timezone of given userId
        /// </summary>
        /// <param name="userId">user id of the user</param>
        /// <param name="timezone">timezone to be updated</param>
        public void Update(long userId, string timezone)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@UserId", userId);
            sqlParams.Add("@TimezoneName", timezone);

            // invoke via base
            InsertUpdateRow("UPDATE " + TBL_NAME + " SET TimezoneName = @TimezoneName WHERE UserId = @UserId ", sqlParams);
        }

        /// <summary>
        /// Inserts or Updates a timezone against given userId
        /// </summary>
        /// <param name="userId">user id of the user</param>
        /// <param name="timezone">timezone of a user</param>
        public void InsertOrUpdate(long userId, string timezone)
        {
            // if we could not find a records
            if(Select(userId) == null)
            {
                // insert it
                Insert(userId, timezone);
            }            
            else
            {
                // Update it
                Update(userId, timezone);
            }
        }
    }
}