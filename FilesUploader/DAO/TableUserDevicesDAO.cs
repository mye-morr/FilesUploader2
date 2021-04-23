using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.DAO
{
    /// <summary>
    /// Programmatic representation of the physical table
    /// in database - TblUserDevices
    /// </summary>
    public class TableUserDevicesDAO : DAO
    {
        // Database Table column numbers
        public const int TBL_COL_ID = 0;
        public const int TBL_COL_USER_ID = 1;
        public const int TBL_COL_MOBILE = 2;
        public const int TBL_MAX_COLS = 3;

        // table name in database
        public const string TBL_NAME = "TblUserDevices";

        /// <summary>
        /// Gets username mapped to given mobile
        /// </summary>
        /// <param name="mobile">mobile number of the user whose userid is to be fetched</param>
        /// <returns>userid of this user</returns>
        public long Select(string mobile)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@Mobile", mobile);

            // Fetch row against current mobile number
            List<string[]> allRows = Select("Select * from " + TBL_NAME + " where Mobile = @Mobile", sqlParams);

            // and return first one else nothing (btw there would be just one row for a single mobile number)
            return (allRows != null ? Int64.Parse(allRows[0][TBL_COL_USER_ID]) : -1);
        }

        /// <summary>
        /// Gets mobile mapped to given user
        /// </summary>
        /// <param name="userId">user id of the user</param>
        /// <returns>mobile of this user</returns>
        public string Select(long userId)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@UserId", userId);

            // Fetch row against current user id
            List<string[]> allRows = Select("Select * from " + TBL_NAME + " where UserId = @UserId", sqlParams);

            // and return first one else nothing (btw there would be just one row for a user id)
            return allRows != null ? allRows[0][TBL_COL_MOBILE] : null;
        }

        /// <summary>
        /// Gets device id of first mobile mapped to given user
        /// </summary>
        /// <param name="userId">user id of the user</param>
        /// <returns>mobile of this user</returns>
        public string GetDeviceId(long userId)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@UserId", userId);

            // Fetch row against current user id
            List<string[]> allRows = Select("Select * from " + TBL_NAME + " where UserId = @UserId", sqlParams);

            // and return first one else nothing (btw there would be just one row for a user id)
            return allRows != null ? allRows[0][TBL_COL_ID] : null;
        }

        /// <summary>
        /// Inserts a mobile number against given userId
        /// </summary>
        /// <param name="userId">user id of the user</param>
        /// <param name="mobile">mobile number to be registered</param>
        public void Insert(long userId, string mobile)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@UserId", userId);
            sqlParams.Add("@Mobile", mobile);

            // invoke via base
            InsertUpdateRow("INSERT INTO " + TBL_NAME + " (UserId, Mobile) VALUES(@UserId, @Mobile)", sqlParams);
        }

        /// <summary>
        /// Updates a mobile number of given userId
        /// </summary>
        /// <param name="userId">user id of the user</param>
        /// <param name="mobile">mobile number to be updated</param>
        public void Update(long userId, string mobile)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@UserId", userId);
            sqlParams.Add("@Mobile", mobile);

            // invoke via base
            int updated = InsertUpdateRow("UPDATE " + TBL_NAME + " SET Mobile = @Mobile WHERE UserId = @UserId ", sqlParams);

            // if we culdn't update means record doesn't exist
            if(updated == 0)
            {
                // so insert a new record
                Insert(userId, mobile);
            }
        }
    }
}