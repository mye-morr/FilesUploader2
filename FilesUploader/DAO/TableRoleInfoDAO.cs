using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace FilesUploader.DAO
{
    public class TableRoleInfoDAO : DAO
    {
        // Database Table column numbers
        public const int TBL_COL_USERID = 0;
        public const int TBL_COL_ROLE = 1;
        public const int TBL_MAX_COLS = 2;

        public static readonly string[] ALL_ROLES     = new string[] { ROLE_USER, ROLE_SUPERUSER, ROLE_ADMIN };
        public const string ROLE_USER_SUPERUSER_ADMIN = TableRoleInfoDAO.ROLE_USER + "," + TableRoleInfoDAO.ROLE_SUPERUSER + "," + TableRoleInfoDAO.ROLE_ADMIN;
        public const string ROLE_USER_SUPERUSER       = TableRoleInfoDAO.ROLE_USER + "," + TableRoleInfoDAO.ROLE_SUPERUSER;
        public const string ROLE_USER_ADMIN           = TableRoleInfoDAO.ROLE_USER + "," + TableRoleInfoDAO.ROLE_ADMIN;
        public const string ROLE_ADMIN_SUPERUSER      = TableRoleInfoDAO.ROLE_ADMIN + "," + TableRoleInfoDAO.ROLE_SUPERUSER;
        public const string ROLE_USER                 = "User";
        public const string ROLE_SUPERUSER            = "Superuser";
        public const string ROLE_ADMIN                = "Admin";
        public const string ROLE_NO_ROLE              = "No Role";

        // Assign priorty to the roles. Larger number means higher priority
        public static readonly Dictionary<string, int> ROLE_PRIORITY = new Dictionary<string, int>() 
                                                                        {
                                                                                {ROLE_NO_ROLE   , 0 },
                                                                                {ROLE_USER      , 1 },
                                                                                {ROLE_SUPERUSER , 2 },
                                                                                {ROLE_ADMIN     , 3 }
                                                                        };

        /// <summary>
        /// Inserts a new row in the database
        /// </summary>
        /// <param name="userId">Id which user has been provided</param>
        /// <param name="role">role to be provided to this user</param>
        public void InsertRow(long userId, string role)
        {
            // Create the query to fire
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "INSERT INTO TblRoleInfo (UserId, Role) VALUES (@UserId, @Role)";

            // Create parameters for the query
            SqlParameter paramUserId = new SqlParameter();
            paramUserId.ParameterName = "@UserId";
            paramUserId.Value = userId;

            SqlParameter paramRole = new SqlParameter();
            paramRole.ParameterName = "@Role";
            paramRole.Value = role;

            cmd.Parameters.Add(paramUserId);
            cmd.Parameters.Add(paramRole);

            // and open the connection
            conn.Open();

            // and finally execute the query
            cmd.Connection = conn;
            cmd.ExecuteNonQuery();

            // finaly close the connection
            conn.Close();
        }

        /// <summary>
        /// Gets all roles for a user from the database
        /// </summary>
        /// <param name="userId">id of user whose row(s) is/are to be fetched</param>
        /// <returns>All roles for the user</returns>
        public List<string> SelectAll(long userId)
        {
            // that's what we will return
            List<string> roles = new List<string>();

            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@UserId", userId);

            // Fetch rows against current user
            List<string[]> allRows = Select("Select Role from TblRoleInfo where UserId = @UserId", sqlParams);
            
            // If we got any rows, go over them
            foreach (string[]row in allRows)
            {
                // and populate roles list
                roles.Add(row[0]);
            }

            // and return what we populated
            return roles;
        }

        /// <summary>
        /// Selects all records from the table
        /// </summary>
        /// <returns>all rows from the table</returns>
        public List<string[]> SelectAll()
        {
            // Fetch rows against all users
            return Select("Select * from TblRoleInfo ORDER BY UserId", null);
        }
    }
}