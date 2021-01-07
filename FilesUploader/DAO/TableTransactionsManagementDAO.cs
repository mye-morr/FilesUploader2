using FilesUploader.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.DAO
{
    /// <summary>
    /// Programmatic representation of the physical table
    /// in database - TblTransactionsManagement
    /// </summary>
    public class TableTransactionsManagementDAO : DAO
    {
        // Database Table column numbers
        public const int TBL_COL_USER_ID    = 0;
        public const int TBL_COL_DEVICE_ID  = 1;
        public const int TBL_COL_TO_NUMBER  = 2;
        public const int TBL_COL_TABLE_NAME = 3;
        public const int TBL_MAX_COLS = 4;

        // table name in database
        public const string TBL_NAME = "TblTransactionsManagement";

        /// <summary>
        /// Gets tablenames mapped for this user's incoming SMS
        /// </summary>
        /// <param name="userId">user id of the user</param>
        /// <returns>All rows for this user</returns>
        public List<string[]> Select(long userId)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@UserId", userId);

            // Fetch rows against current user id
            return Select("Select * from " + TBL_NAME + " where UserId = @UserId", sqlParams);
        }

        /// <summary>
        /// Gets tablename mapped for this user's incoming SMS
        /// for the to number specified
        /// </summary>
        /// <param name="userId">user id of the user</param>
        /// <param name="toNumber">number to which SMS is sent</param>
        /// <returns>All rows for this user</returns>
        public string Select(long userId, string toNumber)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@UserId", userId);
            sqlParams.Add("@ToNumber", toNumber);

            // Fetch rows against current user id
            var rows =  Select("Select * from " + TBL_NAME + " where UserId = @UserId AND ToNumber = @ToNumber", sqlParams);

            // return first row's table name column
            return rows != null ? rows[0][TBL_COL_TABLE_NAME] : null;
        }

        /// <summary>
        /// Inserts a mobile number against given userId
        /// </summary>
        /// <param name="userId">user id of the user</param>
        /// <param name="deviceId">id of mobile number</param>
        /// <param name="toNumber">one of the phone number assigned to application</param>
        /// <param name="tablename">name of custom table</param>
        public void Insert(long userId, long deviceId, string toNumber, string tablename)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@UserId", userId);
            sqlParams.Add("@DeviceId", deviceId);
            sqlParams.Add("@ToNumber", toNumber);
            sqlParams.Add("@Tablename", tablename);

            // invoke via base
            InsertUpdateRow("INSERT INTO " + TBL_NAME + " (UserId, DeviceId, ToNumber, Tablename) VALUES(@UserId, @DeviceId, @ToNumber, @Tablename)", sqlParams);
        }

        /// <summary>
        /// Updates a mobile number against given userId
        /// </summary>
        /// <param name="userId">user id of the user</param>
        /// <param name="deviceId">id of mobile number</param>
        /// <param name="toNumber">one of the phone number assigned to application</param>
        /// <param name="tablename">name of custom table</param>
        public void Update(long userId, long deviceId, string toNumber, string tablename)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@UserId", userId);
            sqlParams.Add("@DeviceId", deviceId);
            sqlParams.Add("@Tablename", tablename);
            sqlParams.Add("@ToNumber", toNumber);
            
            // invoke via base
            InsertUpdateRow("UPDATE " + TBL_NAME + " SET DeviceId = @DeviceId, Tablename = @Tablename  WHERE UserId = @UserId AND ToNumber = @ToNumber ", sqlParams);
        }

        /// <summary>
        /// Inserts a mobile number against given userId
        /// </summary>
        /// <param name="userId">user id of the user</param>
        /// <param name="deviceId">id of mobile number</param>
        /// <param name="toNumber">one of the phone number assigned to application</param>
        /// <param name="tablename">name of custom table</param>
        public void InsertOrUpdate(long userId, long deviceId, string toNumber, string tablename)
        {
            // if there is no row already present
            if(Select(userId, toNumber) == null)
            {
                // then insert
                Insert(userId, deviceId, toNumber, tablename);
            }
            else
            {
                // otherwise update
                Update(userId, deviceId, toNumber, tablename);
            }
        }

    }
}