using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using FilesUploader.Constants;
using FilesUploader.DAO;
using FilesUploader.Models;

namespace FilesUploader.Utilities
{
    /// <summary>
    /// This is where the logic to retrieve data from DB 
    /// and building the Grid happens for Users
    /// </summary>
    public class UsersGridBuilder
    {
        // Reference to our DAOs
        TableLoginInfoDAO tableLoginInfoDAO = null;
        TableRoleInfoDAO tableRoleInfoDAO = null;
        TableOverseesInfoDAO tableOverseesInfoDAO = null;
        TableFilesDAO tableFilesDAO = null;

        /// <summary>
        /// Just a constructor
        /// </summary>
        public UsersGridBuilder(TableLoginInfoDAO tableLoginInfoDAO, TableRoleInfoDAO tableRoleInfoDAO, 
                                TableOverseesInfoDAO tableOverseesInfoDAO, TableFilesDAO tableFilesDAO)
        {
            // Instantiate our DAOs
            this.tableLoginInfoDAO = tableLoginInfoDAO;
            this.tableRoleInfoDAO = tableRoleInfoDAO;
            this.tableOverseesInfoDAO = tableOverseesInfoDAO;
            this.tableFilesDAO = tableFilesDAO;
        }

        /// <summary>
        /// Builds a UserInfo in Tabular Form containing below columns
        /// Id, Username, Role, Oversees User, Oversees Topics
        /// These columns are stored in UserInfo Object
        /// </summary>
        /// <returns>Collection of UserInfo Object, stored by a key (userId)</returns>
        public List<UserInfo> RetrieveData()
        {
            // Grid is simply a collection of rows of UserInfo
            Dictionary<long, UserInfo> usersInfo = new Dictionary<long, UserInfo>();

            // Get all data in user login info
            List<string[]> userLoginInfoList = tableLoginInfoDAO.SelectAll();           // Id, Username
            // and all data from roles info
            List<string[]> userRolesInfoList = tableRoleInfoDAO.SelectAll();            // Id, Roles
            // and all data from oversees users info
            List<string[]> userOverseesInfoList = tableOverseesInfoDAO.SelectAll();     // Id, OverseesId
            // and all topics data from files table
            List<string[]> userTopicInfoList = tableFilesDAO.SelectAllTopics();         // Id, Topic


            // Start with our master list of users i.e. userLoginInfoList
            // row[0] --> Id
            // row[1] --> Username
            foreach (string[] row in userLoginInfoList)
            {
                // add a user to map
                usersInfo.Add(Int64.Parse(row[0]),
                              new UserInfo() { Id = Int64.Parse(row[0]),
                                  Username = row[1],
                                  Roles = new List<string>(),
                                  OverseesTopics = new List<string>() { GeneralConstants.DEFAULT_TOPIC },
                                  OverseesUsers = new List<string>()
                              });
            }

            // Go over our user roles list
            // row[0] --> Id
            // row[1] --> Role
            foreach (string[] row in userRolesInfoList)
            {
                // Get a user object from map and add a role to the user
                usersInfo[Int64.Parse(row[0])].Roles.Add(row[1]);
            }

            // Go over our oversees user list
            // row[0] --> Id
            // row[1] --> Oversees UserId
            if (userOverseesInfoList != null)
            {
                foreach (string[] row in userOverseesInfoList)
                {
                    // Get a user object from map 
                    usersInfo[Int64.Parse(row[0])].
                        OverseesUsers. // and add to oversees user list of this user
                            Add( // the username of the user who is overseen
                                  usersInfo[Int64.Parse(row[1])].Username);
                }
            }

            // Go over our oversees user list
            // row[0] --> Id
            // row[1] --> Topic
            if (userTopicInfoList != null)
            {
                foreach (string[] row in userTopicInfoList)
                {
                    long userId = Int64.Parse(row[0]);

                    // Add a topic if it doesnt exist already
                    if (!usersInfo[userId].OverseesTopics.Contains(row[1]))
                    {
                        // Get a user object from map 
                        usersInfo[userId].
                            OverseesTopics. // and add to the usersees topics of this user
                                Add(row[1]); // the topics of this user
                    }
                }
            }

            // and finally the list of UserInfo objects
            return usersInfo.Values.ToList<UserInfo>();
        }
    }
}