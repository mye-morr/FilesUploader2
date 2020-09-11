using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using FilesUploader.Constants;
using FilesUploader.DAO;
using FilesUploader.Models;

namespace FilesUploader.Handlers
{
    /// <summary>
    /// Handler to manage various operations of 
    /// user management
    /// </summary>
    public class UserManagementHandler
    {
        // Reference to our DAOs
        TableLoginInfoDAO tableLoginInfoDAO = null;
        TableRoleInfoDAO tableRoleInfoDAO = null;
        TableOverseesInfoDAO tableOverseesInfoDAO = null;
        TableFilesDAO tableFilesDAO = null;

        /// <summary>
        /// Just a constructor
        /// </summary>
        public UserManagementHandler(TableLoginInfoDAO tableLoginInfoDAO, TableRoleInfoDAO tableRoleInfoDAO, TableOverseesInfoDAO tableOverseesInfoDAO, TableFilesDAO tableFilesDAO)
        {
            // Instantiate our DAOs
            this.tableLoginInfoDAO = tableLoginInfoDAO;
            this.tableRoleInfoDAO = tableRoleInfoDAO;
            this.tableOverseesInfoDAO = tableOverseesInfoDAO;
            this.tableFilesDAO = tableFilesDAO;
        }

        /// <summary>
        /// Builds a data for single user
        /// </summary>
        /// <param name="username">username whose data is to be built</param>
        /// <returns></returns>
        public UserInfo BuildUser(string username)
        {
            // Get data in user login info
            string[] userLoginInfo = tableLoginInfoDAO.Select(username);          // Id, Username

            long userId = Int64.Parse(userLoginInfo[TableLoginInfoDAO.TBL_COL_ID]);

            // and data from roles info
            List<string> userRolesInfoList = tableRoleInfoDAO.SelectAll(userId);      // Id, Roles

            // and data from oversees
            List<string[]> userOverseesInfoList = tableOverseesInfoDAO.SelectAll(userId);     // Id, OverseesId

            // and all topics data from files table
            List<string> userTopicInfoList = tableFilesDAO.SelectAllTopics(userId);         // Id, Topic

            UserInfo userInfo = new UserInfo()
            {
                Id = userId,
                Username = username,
                Roles = userRolesInfoList,
                OverseesTopics = new List<string>() { GeneralConstants.DEFAULT_TOPIC },
                OverseesUsers = new List<string>()
            };

            // If we got some topics to add
            if (userTopicInfoList != null)
            {
                // add them
                userInfo.OverseesTopics.AddRange(userTopicInfoList);
            }

            // if this list doesnt have default topic, add it
            if (!userInfo.OverseesTopics.Contains(GeneralConstants.DEFAULT_TOPIC)){
                userInfo.OverseesTopics.Add(GeneralConstants.DEFAULT_TOPIC);
            }

            // if we have something is oversees users
            if (userOverseesInfoList != null)
            {
                // Go over the oversees user list
                foreach (string[] row in userOverseesInfoList)
                {
                    // obtain the user id in the row
                    long overseesUserId = Int64.Parse(row[TableOverseesInfoDAO.TBL_COL_OVERSEES_USERID]);
                    // obtain username for this user id
                    string overseesUserName = tableLoginInfoDAO.GetUserName(overseesUserId);
                    // and add to the list
                    userInfo.OverseesUsers.Add(overseesUserName);
                }
            }
            // return what we built
            return userInfo;
        }
    }
}