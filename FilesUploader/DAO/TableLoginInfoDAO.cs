using FilesUploader.Constants;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace FilesUploader.DAO
{
    public class TableLoginInfoDAO :  DAO
    {
        // Database Table column numbers
        public const int TBL_COL_ID = 0;
        public const int TBL_COL_USERNAME = 1;
        public const int TBL_COL_SALT = 2;
        public const int TBL_COL_PASSWORD = 3;
        public const int TBL_COL_EMAIL = 4;
        public const int TBL_MAX_COLS = 4;

        /// <summary>
        /// Inserts a new row in the database
        /// </summary>
        /// <param name="username">username which user has provided</param>
        /// <param name="salt">salt to be entered for this user</param>
        /// <param name="password">hash of password + salt for this user</param>
        /// <param name="email">email address of user</param>
        public void InsertRow(string username, string salt, string password, string email)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@Username", username);
            sqlParams.Add("@Salt", salt);
            sqlParams.Add("@Password", password);
            sqlParams.Add("@Email", email);

            // fire the query
            InsertUpdateRow("INSERT INTO TblLoginInfo (Username, Salt, Password, Email) VALUES (@Username, @Salt, @Password, @Email)", sqlParams);
        }

        /// <summary>
        /// Gets a user from the database
        /// </summary>
        /// <param name="username">username whose row is to be fetched</param>
        /// <returns>All columns for the user</returns>
        public string[] Select(string username)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@Username", username);

            // Fetch rows against current user
            List<string[]> allRows = Select("Select * from TblLoginInfo where Username = @Username", sqlParams);

            // and return first one else nothing (btw there would be just onw row for a single user)
            return (allRows != null ? allRows[0] : null);
        }

        /// <summary>
        /// Gets a user from the database based on email
        /// </summary>
        /// <param name="email">username whose row is to be fetched</param>
        /// <returns>All columns for the user</returns>
        public string[] SelectByEmail(string email)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@Email", email);

            // Fetch rows against current user
            List<string[]> allRows = Select("Select * from TblLoginInfo where Email = @Email", sqlParams);

            // and return first one else nothing (btw there would be just onw row for a single user)
            return (allRows != null ? allRows[0] : null);
        }

        /// <summary>
        /// Gets a user from the database
        /// </summary>
        /// <param name="username">username whose row is to be fetched</param>
        /// <returns>All columns for the user</returns>
        public string[] Select(long userId)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@UserId", userId);

            // Fetch rows against current user
            List<string[]> allRows = Select("Select * from TblLoginInfo where Id = @UserId", sqlParams);

            // and return first one else nothing (btw there would be just onw row for a single user)
            return (allRows != null ? allRows[0] : null);
        }

        /// <summary>
        /// Gets all users from the database
        /// </summary>
        /// <returns>All columns for the users</returns>
        public List<string[]> SelectAll()
        {
            // Fetch rows against all users
            return Select("Select Id, Username from TblLoginInfo ORDER BY Username", null);
        }

        /// <summary>
        /// Gets an User Id for given username
        /// </summary>
        /// <param name="username">username for the user</param>
        /// <returns>UserId for the user</returns>
        public long GetUserId(string username)
        {
            // Get a row for this user
            string[] userRow = Select(username);

            // and return the id if we got
            return userRow != null ? Int64.Parse(userRow[TBL_COL_ID]) : -1;
        }

        /// <summary>
        /// Gets an User name for given username
        /// </summary>
        /// <param name="userId">user id for the user</param>
        /// <returns>username for the user</returns>
        public string GetUserName(long userId)
        {
            // Get a row for this user
            string[] userRow = Select(userId);

            // and return the id if we got
            return userRow != null ? userRow[TBL_COL_USERNAME] : null;
        }

        /// <summary>
        /// Updates a email number of given userId
        /// </summary>
        /// <param name="userId">user id of the user</param>
        /// <param name="email">email to be updated</param>
        public void UpdateEmail(long userId, string email)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@Id", userId);
            sqlParams.Add("@Email", email);

            // invoke via base
            InsertUpdateRow("UPDATE TblLoginInfo SET Email = @Email WHERE Id = @Id ", sqlParams);
        }
    }
}