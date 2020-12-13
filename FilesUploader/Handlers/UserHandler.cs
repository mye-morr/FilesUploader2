using FilesUploader.DAO;
using FilesUploader.Utilities;
using System;

namespace FilesUploader.Handlers
{
    /// <summary>
    /// This class is a handler for doing operations in the database
    /// by making use of DAO for the purpose of creating users, checking
    /// login credentails etc.
    /// </summary>
    public class UserHandler
    {
        // Reference to the DAOs
        private TableLoginInfoDAO tableLoginInfoDAO;
        private TableRoleInfoDAO roleInfoDAO;
        private TableUserDevicesDAO tableUserDevicesDAO;

        /// <summary>
        /// Just a constructor
        /// </summary>
        public UserHandler(TableLoginInfoDAO tableLoginInfoDAO, TableRoleInfoDAO roleInfoDAO, TableUserDevicesDAO tableUserDevicesDAO)
        {
            // instantiate the DAOs
            this.tableLoginInfoDAO = tableLoginInfoDAO;
            this.roleInfoDAO = roleInfoDAO;
            this.tableUserDevicesDAO = tableUserDevicesDAO;
        }

        /// <summary>
        /// Creates a User account in the database with provided username
        /// and passed is hashed
        /// </summary>
        /// <param name="username">username to be stored</param>
        /// <param name="password">password to be hashed</param>
        /// <param name="email">email address of user</param>
        /// <param name="role">role to be given to user, default is 'User' tole</param>
        /// <returns>id of created user</returns>
        public long CreateAccount(string username, string password, string mobile, string email,
                                    string role = TableRoleInfoDAO.ROLE_USER) 
        {
            // userId placeholder
            long userId = 0;

            // if we have some username / password provided
            if (!string.IsNullOrWhiteSpace(username) &&
                !string.IsNullOrWhiteSpace(password) &&
                !string.IsNullOrWhiteSpace(mobile) &&
                !string.IsNullOrWhiteSpace(email))
            {
                // then create a salt for the user
                string salt = Guid.NewGuid().ToString();

                // and compute hash of password and salt together
                string computedHash = GeneralUtilities.ComputeSha256Hash(password + salt);

                // and insert the data in the login info table
                tableLoginInfoDAO.InsertRow(username, salt, computedHash, email);

                // get id of the user we just created
                userId = tableLoginInfoDAO.GetUserId(username);

                // and also insert the data in the role
                roleInfoDAO.InsertRow(userId, role);

                // and insert data into the user devices
                tableUserDevicesDAO.Insert(userId, mobile);
            }

            // return what we got
            return userId;
        }

        /// <summary>
        /// Checks if the user account exists with the given username
        /// and password
        /// </summary>
        /// <param name="username">username to be checked</param>
        /// <param name="password">password for the username</param>
        /// <param name="userId">OUT PARAM: populated with userId</param>
        /// <returns>true, if user is valid</returns>
        public bool IsValid(string username, string password, out long userId)
        {
            // if we got non-empty username / password
            if(!string.IsNullOrWhiteSpace(username) &&
                !string.IsNullOrWhiteSpace(password))
            {
                // then first assume salt to be empty
                // it will be fetched from database
                string salt = string.Empty;

                // now fetch a row for this user from database
                string[] userRow = tableLoginInfoDAO.Select(username);

                // if we got a user
                if (userRow != null)
                {
                    // extract fields from the row
                    salt = userRow[TableLoginInfoDAO.TBL_COL_SALT];
                    string storedHash = userRow[TableLoginInfoDAO.TBL_COL_PASSWORD];

                    // and compute hash of password given by user and salt from database 
                    // together
                    string computedHash = GeneralUtilities.ComputeSha256Hash(password + salt);

                    // If both the hashed match
                    if (computedHash.Equals(storedHash))
                    {
                        // populate the out field userId
                        userId = Int64.Parse(userRow[TableLoginInfoDAO.TBL_COL_ID]);

                        // user is a valid user
                        return true;
                    }
                }
            }

            // if we reach here, user isn't a valid one with such credentials
            userId = -1; // nothing
            return false;
        }

        /// <summary>
        /// Checks if the user alerady exists in database
        /// </summary>
        /// <param name="username">username which is to be checked for existence</param>
        /// <returns>true, if user already exists</returns>
        public bool UserExists(string username)
        {
            // try selecting row for this user, and return false on null
            return tableLoginInfoDAO.Select(username) == null ? false : true;
        }

        /// <summary>
        /// Checks if the user with email alerady exists in database
        /// </summary>
        /// <param name="email">email which is to be checked for existence</param>
        /// <returns>true, if email already exists</returns>
        public bool EmailExists(string email, ref bool emailExists)
        {
            // try selecting row for this email, and return false on null
            return emailExists = tableLoginInfoDAO.SelectByEmail(email) == null ? false : true;
        }
    }
}