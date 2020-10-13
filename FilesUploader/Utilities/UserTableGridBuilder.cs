using FilesUploader.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Utilities
{
    /// <summary>
    /// This is where the logic to retrieve data from DB 
    /// and building the Grid happens for user custom tables
    /// </summary>
    public class UserTableGridBuilder
    {
        // reference to DAO
        private UserTablesDAO userTablesDAO;

        // Just a contructor
        public UserTableGridBuilder(UserTablesDAO userTablesDAO)
        {
            this.userTablesDAO = userTablesDAO;
        }

        /// <summary>
        /// Builds a User Table in Tabular Form containing columns as per schema
        /// These data is stored in List
        /// </summary>
        /// <param name="tableName">name of table for which data is to be retrieved</param>
        /// <returns>Collection of data rows of this table</returns>
        public List<string[]> RetrieveData(string tableName)
        {
            // return rows by querying DAO
            return userTablesDAO.SelectAll(tableName);
        }
    }
}