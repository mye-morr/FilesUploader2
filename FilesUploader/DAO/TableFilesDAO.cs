using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using FilesUploader.Constants;

namespace FilesUploader.DAO
{
    /// <summary>
    /// Programmatic representation of the physical table
    /// in database - TblFiles
    /// </summary>
    public class TableFilesDAO : DAO
    {
        // Database Table column numbers
        public const int TBL_COL_ID = 0;
        public const int TBL_COL_NAME = 1;
        public const int TBL_COL_FILE_NAME = 2;
        public const int TBL_COL_FILE_ICON = 3;
        public const int TBL_COL_USERID = 4;
        public const int TBL_COL_TOPIC = 5;
        public const int TBL_MAX_COLS = 6;

        /// <summary>
        /// Inserts a new row in database
        /// </summary>
        /// <param name="description">name of file as given by user input field</param>
        /// <param name="filePath">relative path where original file is uplaoded</param>
        /// <param name="iconPath">relative path where icon is created</param>
        /// <param name="userId">Id of the user against whom file is to be uploaded</param>
        /// <param name="topic">topic against which file is to be uploaded</param>
        public void InsertRow(long userId, string description, string filePath, string iconPath, 
                                string topic)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@Name", description);
            sqlParams.Add("@Path", filePath);
            sqlParams.Add("@Icon", iconPath);
            sqlParams.Add("@UserId", userId);
            sqlParams.Add("@Topic", topic);

            // Create the query to fire
            InsertUpdateRow("INSERT INTO TblFiles (Name, FilePath, IconPath, UserId, Topic) VALUES (@Name, @Path, @Icon, @UserId, @Topic)", sqlParams);
        }

        /// <summary>
        /// Updates a row in database
        /// </summary>
        /// <param name="userId">Id of the user against whom update is to be performed</param>
        /// <param name="oldFilePath">relative file old path acting as a key for update</param>
        /// <param name="newDescription">new description which is to be updated</param>
        /// <param name="newFilePath">relative file path which is to be updated</param>
        /// <param name="newIconPath">relative icon path which is to be updated</param>
        public int UpdateRow(long userId, string oldFilePath, string newDescription, string newFilePath, string newIconPath,
                             out string existingDescription)
        {
            // Find and set the existing description for the file path (old)
            existingDescription = GetCurrentRow(userId, oldFilePath)[TBL_COL_NAME];

            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@Name", newDescription);
            sqlParams.Add("@Path", newFilePath);
            sqlParams.Add("@Icon", newIconPath);
            sqlParams.Add("@oldPath", oldFilePath);
            sqlParams.Add("@UserId", userId);

            // fire the query
            return InsertUpdateRow("UPDATE TblFiles " +
                                   "SET Name = @Name, " +
                                        "FilePath = @Path, " +
                                        "IconPath = @Icon " +
                                   "WHERE FilePath = @oldPath " +
                                   "AND UserId = @UserId;", sqlParams);
        }


        /// <summary>
        /// Updates a row in database
        /// </summary>
        /// <param name="userId">Id of the user whom file is to be deleted</param>
        /// <param name="filePath">relative file old path acting as a key for update</param>
        public int DeleteRow(long userId, string filePath)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@Path", filePath);
            sqlParams.Add("@UserId", userId);

            // fire the query
            return InsertUpdateRow("DELETE FROM TblFiles " +
                                   "WHERE FilePath = @Path " +
                                   "AND UserId = @UserId;", sqlParams);
        }

        /// <summary>
        /// Gets current row for given id
        /// </summary>
        /// <param name="userId">Id of the user for whom operation is to be performed</param>
        /// <param name="id">ID of the file</param>
        /// <returns>Single row even if there are multiple rows</returns>
        public string[] GetCurrentRow(long userId, long id)
        {
            // Fetch rows against current file path
            List<string[]> allRows = GetCurrentRows(userId, id);

            // and return first one else nothing
            return allRows != null ? allRows[0] : null;
        }

        /// <summary>
        /// Gets current rows for given id
        /// </summary>
        /// <param name="userId">Id of the user for whom operation is to be performed</param>
        /// <param name="id">ID of the file</param>
        /// <returns>rows present in database</returns>
        public List<string[]> GetCurrentRows(long userId, long id)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@UserId", userId);
            sqlParams.Add("@Id", id);

            return Select("SELECT * FROM TblFiles WHERE Id = @Id AND UserId = @UserId", sqlParams);
        }

        /// <summary>
        /// Gets current row for input file path
        /// </summary>
        /// <param name="userId">Id of the user for whom operation is to be performed</param>
        /// <param name="filePath">relative file path</param>
        /// <returns>Single row even if there are multiple rows</returns>
        public string[] GetCurrentRow(long userId, string filePath)
        {
            // Fetch rows against current file path
            List<string[]> allRows =  GetCurrentRows(userId, filePath);

            // and return first one else nothing
            return allRows != null ? allRows[0] : null;
        }

        /// <summary>
        /// Gets current rows for input file path
        /// </summary>
        /// <param name="userId">Id of the user for whom operation is to be performed</param>
        /// <param name="filePath">relative file path</param>
        /// <returns>rows present in database</returns>
        public List<string[]> GetCurrentRows(long userId, string filePath)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@UserId", userId);
            sqlParams.Add("@FilePath", filePath);

            return Select("SELECT * FROM TblFiles WHERE FilePath = @FilePath AND UserId = @UserId", sqlParams);
        }

        /// <summary>
        /// Selects all rows in the current table
        /// ordered by Name, Id
        /// </summary>
        /// <param name="userId">Id of user for whom files are to be retrieved</param>
        /// <param name="topic">topic for which files are t be retrieved</param>
        /// <returns>All files for this user</returns>
        public List<string[]> SelectAll(long userId, string topic)
        {
            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@UserId", userId);
            sqlParams.Add("@Topic", topic);

            // select all rows
            return Select("SELECT * FROM TblFiles WHERE UserId = @UserId AND Topic = @Topic ORDER BY Name, Id", sqlParams);
        }

        /// <summary>
        /// Selects all topic for a user
        /// ordered by Name, Id
        /// </summary>
        /// <param name="userId">Id of user for whom files are to be retrieved</param>
        /// <returns>All topics for this user</returns>
        public List<string> SelectAllTopics(long userId)
        {
            // assume no topics initially
            List<string> topics = null;

            // create parameters for query
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            sqlParams.Add("@UserId", userId);

            // select all rows
            List<string[]> allRows = Select("SELECT DISTINCT Topic FROM TblFiles WHERE UserId = @UserId", sqlParams);

            // If we got something
            if(allRows != null && allRows.Count > 0)
            {
                // instantiate topics
                topics = new List<string>();

                // and go over each returned topic
                foreach (string[] aRow in allRows)
                {
                    // and add to our list
                    topics.Add(aRow[0]);
                }
            }

            // return what we populated
            return topics;
        }

        /// <summary>
        /// Selects all topics for all users
        /// ordered by Id
        /// </summary>
        /// <returns>All topics for this all users</returns>
        public List<string[]> SelectAllTopics()
        {
            // select all rows
            return Select("SELECT DISTINCT UserId, Topic FROM TblFiles ORDER BY UserId", null);
        }
    }
}