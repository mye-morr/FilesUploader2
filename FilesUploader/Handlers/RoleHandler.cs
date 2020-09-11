using FilesUploader.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;

namespace FilesUploader.Handlers
{
    /// <summary>
    /// This class handles all the Role Information
    /// which is used throughout the application to ascertain the
    /// appropriate role for a current authenticated user
    /// </summary>
    public class RoleHandler : RoleProvider
    {
        // Holds reference to table which has roles stored for all users
        private TableRoleInfoDAO tableRoleInfoDAO;

        // Holds reference to table which has user information like userId stored for all users
        private TableLoginInfoDAO tableLoginInfoDAO;

        /// <summary>
        /// Just a constructor
        /// </summary>
        public RoleHandler()
        {
            // instantiate our DAOs
            tableRoleInfoDAO = new TableRoleInfoDAO();
            tableLoginInfoDAO = new TableLoginInfoDAO();
        }

        /// <summary>
        /// Just a constructor
        /// </summary>
        public RoleHandler(TableLoginInfoDAO tableLoginInfoDAO, TableRoleInfoDAO tableRoleInfoDAO)
        {
            // instantiate our DAOs
            this.tableRoleInfoDAO = tableRoleInfoDAO;
            this.tableLoginInfoDAO = tableLoginInfoDAO;
        }

        public override string ApplicationName { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public override void AddUsersToRoles(string[] usernames, string[] roleNames)
        {
            throw new NotImplementedException();
        }

        public override void CreateRole(string roleName)
        {
            throw new NotImplementedException();
        }

        public override bool DeleteRole(string roleName, bool throwOnPopulatedRole)
        {
            throw new NotImplementedException();
        }

        public override string[] FindUsersInRole(string roleName, string usernameToMatch)
        {
            throw new NotImplementedException();
        }

        public override string[] GetAllRoles()
        {
            // get all roles defined in application
            return TableRoleInfoDAO.ALL_ROLES;
        }

        public override string[] GetRolesForUser(string username)
        {
            // Get user id for this user and return the roles
            return GetRolesForUser(tableLoginInfoDAO.GetUserId(username));
        }

        public string[] GetRolesForUser(long userId)
        {
            // If we got valid userId, move ahead
            if (userId > 0)
            {
                // fetch all roles for this user from DAO
                return tableRoleInfoDAO.SelectAll(userId).ToArray<string>();
            }

            // this means user doesn't exist
            return new string[1] { TableRoleInfoDAO.ROLE_NO_ROLE };
        }

        public override string[] GetUsersInRole(string roleName)
        {
            throw new NotImplementedException();
        }

        public override bool IsUserInRole(string username, string roleName)
        {
            // Get user id for this user
            long userId = tableLoginInfoDAO.GetUserId(username);

            // If we got valid userId, move ahead
            if (userId > 0)
            {
                // Find all roles for a given user
                foreach (string roleInDb in tableRoleInfoDAO.SelectAll(userId))
                {
                    // and if one of the roles matches with the provided role
                    if (roleInDb.Equals(roleName))
                        return true; // return true as user has that role
                }
            }

            // if we reach here user doesn't belong to that role
            return false;
        }

        public override void RemoveUsersFromRoles(string[] usernames, string[] roleNames)
        {
            throw new NotImplementedException();
        }

        public override bool RoleExists(string roleName)
        {
            // check if this role exists in our list of roles
            return TableRoleInfoDAO.ALL_ROLES.Contains(roleName);
        }
    }
}